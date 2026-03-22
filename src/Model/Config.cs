namespace AnswerSeek.Model;

public class Config
{
    public string AuthToken { get; set; } = "";
    public string ApiBaseUrl { get; set; } = "";
    public string ApiKey { get; set; } = "";
    public string ModelName { get; set; } = "";
    public int ResponseTimeout { get; set; } = 45;
    public bool ConfigDone { get; set; } = false;
}