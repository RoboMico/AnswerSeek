namespace AnswerSeek.Model;

public record AnswerResponse
{
    public bool Success { get; set; }
    public string Question { get; set; } = "";
    public string Answer { get; set; } = "";
}