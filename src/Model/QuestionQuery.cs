namespace AnswerSeek.Model;

public record QuestionQuery
{
    public string Token { get; set; } = "";
    public string Title { get; set; } = "";
    public string Options { get; set; } = "";
    public QuestionType Type { get; set; }

    public override string ToString()
    {
        return $"Title = {Title}, Options = {Options}, Type = {Type}";
    }
}