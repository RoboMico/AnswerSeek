using System.ClientModel;
using OpenAI;
using OpenAI.Chat;

namespace AnswerSeek.Service;

public interface IChatClientService
{
    public ChatClient ChatClient { get; set; }
}

public class ChatClientService : IChatClientService
{
    const string CLIENT_VALIDATING_PROMPT = "重复该字符串：`VALIDATE_OK`，不要添加任何其他内容";
    const string CLIENT_VALIDATING_EXPECTED_RESPONSE = "VALIDATE_OK";

    private readonly ILogger<ChatClientService> _logger;
    private readonly IHostApplicationLifetime _appLifetime;
    private readonly IConfigService _configService;
    private readonly IWebHostEnvironment _environment;

    public ChatClientService(
        ILogger<ChatClientService> logger,
        IHostApplicationLifetime appLifetime,
        IConfigService configService,
        IWebHostEnvironment environment)
    {
        _logger = logger;
        _appLifetime = appLifetime;
        _configService = configService;
        _environment = environment;

        _logger.LogInformation("创建并验证模型对话客户端…");
        ChatClient = new(
            model: _configService.Config.ModelName,
            credential: new ApiKeyCredential(_configService.Config.ApiKey),
            options: new OpenAIClientOptions()
            {
                Endpoint = new Uri(_configService.Config.ApiBaseUrl)
            }
        );

        if (environment.IsDevelopment())
        {
            _logger.LogWarning("当前为开发环境，跳过模型对话客户端验证。");
        }
        else
        {
            ChatCompletion completion = ChatClient.CompleteChat(CLIENT_VALIDATING_PROMPT);
            if (completion.Content[0].Text != CLIENT_VALIDATING_EXPECTED_RESPONSE)
            {
                _logger.LogError("模型对话客户端验证失败！请检查配置文件，并确保服务商Token额度充足。");
                _appLifetime.StopApplication();
                return;
            }
        }
    }

    public ChatClient ChatClient { get; set; }
}