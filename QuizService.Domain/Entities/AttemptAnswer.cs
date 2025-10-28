namespace QuizService.Domain.Entities
{
    public class AttemptAnswer
    {
        public Guid Id { get; set; }
        public Guid AttemptId { get; set; }
        public QuizAttempt Attempt { get; set; } = null!;
        public Guid QuestionId { get; set; }
        public Question Question { get; set; } = null!;
        public Guid? SelectedChoiceId { get; set; }
        public string? TextAnswer { get; set; }
        public double? AwardedScore { get; set; }
    }
}
