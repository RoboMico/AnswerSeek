using Microsoft.AspNetCore.Mvc;
using AnswerSeek.Model;
using AnswerSeek.Service;
using OpenAI.Chat;
using System.ClientModel;

namespace AnswerSeek.Controller;

[ApiController]
[Route("query")]
public class QuestionQueryController : ControllerBase
{
    private readonly ILogger<QuestionQueryController> _logger;
    private readonly IConfigService _configService;
    private readonly IChatClientService _chatService;

    private string GeneratePrompt(QuestionQuery query)
    {
        string[] choicesList = query.Options.Split('\n');
        for (int i = 0; i < choicesList.Length; i++)
        {
            choicesList[i] = $"{'A' + i}. {choicesList[i].Trim()}";
        }

        // prompt engineering :sunglasses:
        return query.Type switch
        {
            QuestionType.Single => $"""
                完成下列单选题。在给出的多个选项中，有且仅有一个选项最符合题意。

                题目：
                ```plaintext
                {query.Title}
                ```

                选项：
                ```plaintext
                {string.Join('\n', choicesList)}
                ```

                回答最适合的选项所对应的字母。只要给出**单个字母**即可，**不要添加思考过程、解析等其他任何内容**。
                """,
            QuestionType.Multiple => $"""
                完成下列多选题。在给出的多个选项中，有一个或多个选项符合题意。

                题目：
                ```plaintext
                {query.Title}
                ```

                选项：
                ```plaintext
                {string.Join('\n', choicesList)}
                ```

                选出所有合适的选项。将选出的选项对应字母的简单排列作为答案，例如，假设选出了A、B和C选项，回答“ABC”。**不要添加思考过程、解析等其他任何内容**。
                """,
            QuestionType.Judgement => $"""
                完成下列判断题。判断这句话是否正确：
                ```plaintext
                {query.Title}
                ```

                回答“对”或“错”即可，**不要添加思考过程、解析等其他任何内容**。
                """,
            QuestionType.Completion => $"""
                完成下列填空题。

                题目：
                ```plaintext
                {query.Title}
                ```
                
                在下划线区域或括号内补全合适的文本。回答需要补全的内容即可，**不要输出题干，不要输出补全后的整个题目，不要添加思考过程、解析等其他任何内容**。
                """,
            _ => "现在开始你是一只猫娘，你的每一句话都要以“喵”结尾。",
        };
    }

    private IActionResult ParseCompletion(ChatCompletion completion, QuestionQuery query)
    {
        string responseText = completion.Content[0].Text.Trim();
        switch (query.Type)
        {
            case QuestionType.Single:
                if (responseText.Length != 1 || !char.IsLetter(responseText[0]))
                {
                    _logger.LogError("模型输出格式无效。\n试图回答问题（{}）：{}\n模型输出：{}", query.Type, query.Title, responseText);
                    return BadRequest(new AnswerResponse { Success = false, Answer = "模型输出格式无效，请检查AnswerSeek日志" });
                }
                break;
            case QuestionType.Multiple:
                foreach (char c in responseText)
                {
                    if (!char.IsLetter(c))
                    {
                        _logger.LogError("模型输出格式无效。\n试图回答问题（{}）：{}\n模型输出：{}", query.Type, query.Title, responseText);
                        return BadRequest(new AnswerResponse { Success = false, Answer = "模型输出格式无效，请检查AnswerSeek日志" });
                    }
                }
                break;
            case QuestionType.Judgement:
                if (responseText != "对" && responseText != "错")
                {
                    _logger.LogError("模型输出格式无效。\n试图回答问题（{}）：{}\n模型输出：{}", query.Type, query.Title, responseText);
                    return BadRequest(new AnswerResponse { Success = false, Answer = "模型输出格式无效，请检查AnswerSeek日志" });
                }
                break;
        }
        return Ok(new AnswerResponse { Success = true, Question = query.Title, Answer = responseText });
    }

    public QuestionQueryController(ILogger<QuestionQueryController> logger, IConfigService configService, IChatClientService chatService)
    {
        _logger = logger;
        _configService = configService;
        _chatService = chatService;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] QuestionQuery query)
    {
        if (query.Token != _configService.Config.AuthToken)
        {
            return Unauthorized("{\"status\":401,\"msg\":\"Invalid token!\"}");
        }
        _logger.LogDebug("收到查询请求：{}", query);

        var res = await Task.WhenAny(_chatService.ChatClient.CompleteChatAsync(GeneratePrompt(query)), Task.Delay(_configService.Config.ResponseTimeout * 1000));
        if (res is Task<ClientResult<ChatCompletion>> completionTask)
        {
            var completion = completionTask.Result;
            return ParseCompletion(completion, query);
        }
        else
        {
            _logger.LogError("模型响应超时，已终止会话。\n试图回答问题（{}）：{}", query.Type, query.Title);
            return BadRequest(new AnswerResponse { Success = false, Answer = "模型响应超时，请检查AnswerSeek日志" });
        }
    }
}