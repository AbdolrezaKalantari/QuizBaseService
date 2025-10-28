using QuizService.Domain.Enums;

namespace QuizService.Domain.Entities
{
    
    public class QuizAttempt
    {
        public Guid Id { get; set; }
        public Guid QuizId { get; set; }
        public Quiz Quiz { get; set; } = null!;
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;
        public DateTime StartAt { get; set; }
        public DateTime? SubmittedAt { get; set; }
        public AttemptStatus Status { get; set; } = AttemptStatus.InProgress;
        public double? TotalScore { get; set; }
        public int TimeSpentSeconds { get; set; }


        public ICollection<AttemptAnswer> Answers { get; set; } = new List<AttemptAnswer>();
    }
}
