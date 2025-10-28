namespace Quiz.Application.DTOs
{
   
    public class QuizDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int DurationMinutes { get; set; }
        public bool IsPublished { get; set; }
    }
}
