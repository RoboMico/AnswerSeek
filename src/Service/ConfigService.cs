using System.Text.Json;
using AnswerSeek.Model;

namespace AnswerSeek.Service;

public interface IConfigService
{
    public Config Config { get; set; }
    // public bool TryReloadConfig();
}

public class ConfigService : IConfigService
{
    const string CONFIG_FILE_NAME = "AnswerSeek.json";
    const string CONFIG_TOKEN_PLACEHOLDER = "{{TOKEN_PLACEHOLDER}}";
    const string CONFIG_TEMPLATE = """
    {
        // OCS脚本调用AnswerSeek服务时的认证令牌
        "AuthToken": "{{TOKEN_PLACEHOLDER}}",

        // 模型API的入口URL
        "ApiBaseUrl": "",

        // 模型提供商密钥
        "ApiKey": "",

        // 需要使用的模型名称
        "ModelName": "",

        // 模型回答单道题目允许等待的最大时间，单位为秒
        "ResponseTimeout": 45,

        // 完成配置后将此项修改为true，再次启动应用即可正常使用
        "ConfigDone": false
    }
    """;

    private readonly ILogger<ConfigService> _logger;
    private readonly IHostApplicationLifetime _appLifetime;

    public ConfigService(ILogger<ConfigService> logger, IHostApplicationLifetime appLifetime)
    {
        _logger = logger;
        _appLifetime = appLifetime;

        string configPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), CONFIG_FILE_NAME);
        _logger.LogInformation("读取配置文件：{0}", configPath);

        if (!File.Exists(configPath))
        {
            _logger.LogError("配置文件不存在。这可能是您初次使用AnswerSeek，请完成配置后再次启动应用。\n使用记事本等文本编辑器编辑该文件：{}\n配置编辑教程：coming soon",configPath);
            File.WriteAllText(configPath, CONFIG_TEMPLATE.Replace(CONFIG_TOKEN_PLACEHOLDER, Guid.NewGuid().ToString()));
            _appLifetime.StopApplication();
            return;
        }

        try
        {
            JsonSerializerOptions options = new()
            {
                ReadCommentHandling = JsonCommentHandling.Skip,
                AllowTrailingCommas = true
            };
            Config = JsonSerializer.Deserialize<Config>(File.ReadAllText(configPath), options) ?? throw new Exception();
            if (!Config.ConfigDone)
            {
                _logger.LogError("Baka⑨！！你还没有把ConfigDone字段设置为true呢！(╯‵□′)╯\n你可能根本没有去碰配置文件，或者只是太粗心忘记改了。");
                _appLifetime.StopApplication();
                return;
            }
        }
        catch
        {
            _logger.LogError("配置文件读取失败，请检查配置格式和文件读取权限后重试。");
            _appLifetime.StopApplication();
            return;
        }

    }

    public Config Config { get; set; } = new();
}