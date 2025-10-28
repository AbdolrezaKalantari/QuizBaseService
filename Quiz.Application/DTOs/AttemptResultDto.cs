namespace Quiz.Application.DTOs
{
    
    public class AttemptResultDto
    {
        public Guid AttemptId { get; set; }
        public string QuizTitle { get; set; } = string.Empty;
        public double? TotalScore { get; set; }
        public int TimeSpentSeconds { get; set; }
        public string Status { get; set; } = string.Empty;
        public List<AnswerResultDto> Answers { get; set; } = new();
    }
}
