using MediatR;
using Microsoft.EntityFrameworkCore;
using Quiz.Application.DTOs;
using Quiz.Application.Features.Attempts.Queries;
using Quiz.Infrastructure.Persistence;

namespace Quiz.Application.Features.Attempts.Handlers
{   
    public class GetAttemptResultHandler : IRequestHandler<GetAttemptResultQuery, AttemptResultDto>
    {
        private readonly QuizDbContext _context;
        public GetAttemptResultHandler(QuizDbContext context)
        {
            _context = context;
        }
        public async Task<AttemptResultDto> Handle(GetAttemptResultQuery request, CancellationToken cancellationToken)
        {
            var attempt = await _context.QuizAttempts
                .Include(a => a.Quiz)
                .Include(a => a.Answers)
                    .ThenInclude(ans => ans.Question)
                .Include(a => a.Answers)
                    .ThenInclude(ans => ans.Question.Choices)
                .Include(a => a.Answers)
                // .ThenInclude(ans => ans.SelectedChoiceId)
                .FirstOrDefaultAsync(a => a.Id == request.AttemptId, cancellationToken);

            if (attempt == null)
                throw new Exception("Attempt not found.");

            var result = new AttemptResultDto
            {
                AttemptId = attempt.Id,
                QuizTitle = attempt.Quiz.Title,
                TotalScore = attempt.TotalScore,
                TimeSpentSeconds = attempt.TimeSpentSeconds,
                Status = attempt.Status.ToString(),
                Answers = attempt.Answers.Select(a => new AnswerResultDto
                {
                    QuestionText = a.Question.Text,
                    SelectedChoiceText = a.SelectedChoiceId.HasValue
                        ? a.Question.Choices.FirstOrDefault(c => c.Id == a.SelectedChoiceId)?.Text
                        : null,
                    TextAnswer = a.TextAnswer,
                    AwardedScore = a.AwardedScore
                }).ToList()
            };

            return result;

        }
    }
}
