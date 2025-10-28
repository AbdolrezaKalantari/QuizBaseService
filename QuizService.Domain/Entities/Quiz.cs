namespace QuizService.Domain.Entities
{
    public class Quiz
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int DurationMinutes { get; set; }
        public bool IsPublished { get; set; } = false;
        public int MaxAttempts { get; set; } = 1;
        public bool ShuffleQuestions { get; set; } = true;
        public bool ShffleChoices { get; set; } = true;
        public bool NegativeMarking { get; set; } = false;
        public double PassingScore { get; set; } = 0;


        public ICollection<Question> Questions { get; set; } = new List<Question>();
        public ICollection<QuizAttempt> QuizAttempts { get; set; } = new List<QuizAttempt>();


    }
}
