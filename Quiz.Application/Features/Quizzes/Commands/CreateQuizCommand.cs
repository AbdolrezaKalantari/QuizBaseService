using MediatR;

namespace Quiz.Application.Features.Quizzes.Commands
{
    public class CreateQuizCommand : IRequest<Guid>
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int DurationMinutes { get; set; }
        public int MaxAttempts { get; set; } = 1;
        public bool ShuffleQuestions { get; set; } = true;
        public bool ShuffleChoices { get; set; } = true;
        public bool NegativeMarking { get; set; } = false;
        public double PassingScore { get; set; } = 0;
    }
}
