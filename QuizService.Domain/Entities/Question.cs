using QuizService.Domain.Enums;

namespace QuizService.Domain.Entities
{
    public class Question
    {
        public Guid Id { get; set; }
        public Guid QuizId { get; set; }
        public Quiz Quiz { get; set; } = null!;
        public string Text { get; set; } = string.Empty;
        public QuestionType Type { get; set; } = QuestionType.MultipleChoice;
        public double Score { get; set; }
        public int Order { get; set; }
        public ICollection<Choice> Choices { get; set; } = new List<Choice>();

    }
}
