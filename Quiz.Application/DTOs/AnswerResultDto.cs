namespace Quiz.Application.DTOs
{
    
    public class AnswerResultDto
    {
        public string QuestionText { get; set; } = string.Empty;
        public string? SelectedChoiceText { get; set; }
        public string? TextAnswer { get; set; }
        public double? AwardedScore { get; set; }
        public bool IsGraded => AwardedScore.HasValue;
    }
}
