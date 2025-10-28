using MediatR;
using Quiz.Application.Features.Attempts.Commands;
using Quiz.Infrastructure.Persistence;
using QuizService.Domain.Entities;

namespace Quiz.Application.Features.Attempts.Handlers
{
    public class SaveAnswerHandler : IRequestHandler<SaveAnswerCommand>
    {
        private readonly QuizDbContext _context;

        public SaveAnswerHandler(QuizDbContext context)
        {
            _context = context;
        }

        public async Task Handle(SaveAnswerCommand request, CancellationToken cancellationToken)
        {
            var attempt = await _context.QuizAttempts.FindAsync(request.AttemptId);
            if (attempt == null)
                throw new Exception("Attempt not found.");

            var answer = new AttemptAnswer
            {
                Id = Guid.NewGuid(),
                AttemptId = request.AttemptId,
                QuestionId = request.QuestionId,
                SelectedChoiceId = request.SelectedChoiceId,
                TextAnswer = request.TextAnswer
            };

            _context.Answers.Add(answer);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
