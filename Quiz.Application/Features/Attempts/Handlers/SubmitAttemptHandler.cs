using MediatR;
using Microsoft.EntityFrameworkCore;
using Quiz.Application.Features.Attempts.Commands;
using Quiz.Infrastructure.Persistence;
using QuizService.Domain.Enums;

namespace Quiz.Application.Features.Attempts.Handlers
{
    public class SubmitAttemptHandler : IRequestHandler<SubmitAttemptCommand, double>
    {
        private readonly QuizDbContext _context;
        public SubmitAttemptHandler(QuizDbContext context)
        {
            _context = context;
        }
        public async Task<double> Handle(SubmitAttemptCommand request, CancellationToken cancellationToken)
        {
            var attempt = await _context.QuizAttempts
                  .Include(a => a.Answers)
                  .ThenInclude(ans => ans.Question)
                  .ThenInclude(q => q.Choices)
                  .FirstOrDefaultAsync(a => a.Id == request.AttemptId, cancellationToken);

            if (attempt == null)
                throw new Exception("Attempt not found.");

            if (attempt.Status != AttemptStatus.InProgress)
                throw new Exception("Attempt already submitted.");

            double totalScore = 0;

            foreach (var answer in attempt.Answers)
            {
                if (answer.Question.Type == QuestionType.MultipleChoice)
                {
                    var correctChoice = answer.Question.Choices.FirstOrDefault(c => c.IsCorrect);
                    if (correctChoice != null && answer.SelectedChoiceId == correctChoice.Id)
                    {
                        answer.AwardedScore = answer.Question.Score;
                        totalScore += answer.Question.Score;
                    }
                    else
                    {
                        answer.AwardedScore = 0;
                    }
                }
                else
                {
                    // سوال تشریحی: نمره بعداً توسط ادمین داده می‌شود
                    answer.AwardedScore = null;
                }
            }

            attempt.TotalScore = totalScore;
            attempt.Status = AttemptStatus.Submitted;
            attempt.SubmittedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            return totalScore;
        }
    }
}
