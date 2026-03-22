using AnswerSeek.Service;
using Microsoft.AspNetCore.Mvc;

namespace AnswerSeek.Controller;

[ApiController]
[Route("getOcsConfig")]
public class OcsConfigController : ControllerBase
{
    const string API_URL_PLACEHOLDER = "{{API_URL_PLACEHOLDER}}";
    const string TOKEN_PLACEHOLDER = "{{TOKNE_PLACEHOLDER}}";
    const string OCS_CONFIG_TEMPLATE = """
    [
        {
            "name": "AnswerSeek",
            "homepage": "https://github.com/RoboMico/AnswerSeek",
            "url": "{{API_URL_PLACEHOLDER}}",
            "method": "get",
            "type": "GM_xmlhttpRequest",
            "contentType": "json",
            "data": {
                "token": "{{TOKNE_PLACEHOLDER}}",
                "title": "${title}",
                "options": "${options}",
                "type": "${type}"
            },
            "handler": "return (res)=>res.success ? [res.question, res.answer] : [res.data.answer, undefined]"
        }
    ]
    """;

    private readonly ILogger<OcsConfigController> _logger;
    private readonly IConfigService _configService;

    public OcsConfigController(ILogger<OcsConfigController> logger, IConfigService configService)
    {
        _logger = logger;
        _configService = configService;
    }

    [HttpGet]
    public IActionResult Get([FromQuery] string token)
    {
        if (token != _configService.Config.AuthToken)
        {
            return Unauthorized("{\"status\":401,\"msg\":\"Invalid token!\"}");
        }

        string queryApiUrl = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host.Value}/query";

        var config = OCS_CONFIG_TEMPLATE
            .Replace(API_URL_PLACEHOLDER, queryApiUrl)
            .Replace(TOKEN_PLACEHOLDER, token);
        return Ok(config);
    }
}