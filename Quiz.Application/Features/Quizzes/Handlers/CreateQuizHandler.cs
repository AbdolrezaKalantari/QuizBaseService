using MediatR;
using Quiz.Application.Features.Quizzes.Commands;
using Quiz.Infrastructure.Persistence;

namespace Quiz.Application.Features.Quizzes.Handlers
{
    public class CreateQuizHandler : IRequestHandler<CreateQuizCommand, Guid>
    {
        private readonly QuizDbContext _context;

        public CreateQuizHandler(QuizDbContext context)
        {
            _context = context;
        }
        public async Task<Guid> Handle(CreateQuizCommand request, CancellationToken cancellationToken)
        {
            var quiz = new QuizService.Domain.Entities.Quiz
            {
                Id = Guid.NewGuid(),
                Title = request.Title,
                Description = request.Description,
                DurationMinutes = request.DurationMinutes,
                MaxAttempts = request.MaxAttempts,
                ShuffleQuestions = request.ShuffleQuestions,
                ShffleChoices = request.ShuffleChoices,
                NegativeMarking = request.NegativeMarking,
                PassingScore = request.PassingScore,
                IsPublished = false
            };

            _context.Quizzes.Add(quiz);
            await _context.SaveChangesAsync(cancellationToken);

            return quiz.Id;
        }
    }
}
