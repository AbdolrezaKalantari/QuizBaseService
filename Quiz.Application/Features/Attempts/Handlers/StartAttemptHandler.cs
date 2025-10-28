using MediatR;
using Quiz.Application.Features.Attempts.Commands;
using Quiz.Infrastructure.Persistence;
using QuizService.Domain.Entities;
using QuizService.Domain.Enums;

namespace Quiz.Application.Features.Attempts.Handlers
{

    public class StartAttemptHandler : IRequestHandler<StartAttemptCommand, Guid>
    {
        private readonly QuizDbContext _context;
        public StartAttemptHandler(QuizDbContext context)
        {
            _context = context;
        }
        public async Task<Guid> Handle(StartAttemptCommand request, CancellationToken cancellationToken)
        {
            var quiz = await _context.Quizzes.FindAsync(request.QuizId);
            if (quiz == null || !quiz.IsPublished)
                throw new Exception("Quiz not found or not published.");

            var attempt = new QuizAttempt
            {
                Id = Guid.NewGuid(),
                QuizId = quiz.Id,
                UserId = request.UserId,
                StartAt = DateTime.UtcNow,
                Status = AttemptStatus.InProgress
            };

            _context.QuizAttempts.Add(attempt);
            await _context.SaveChangesAsync(cancellationToken);

            return attempt.Id;
        }
    }
}
