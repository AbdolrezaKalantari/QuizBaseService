using MediatR;
using Quiz.Application.Features.Questions.Commands;
using Quiz.Infrastructure.Persistence;
using QuizService.Domain.Entities;

namespace Quiz.Application.Features.Questions.Handlers
{
    
    public class CreateQuestionHandler : IRequestHandler<CreateQuestionCommand, Guid>
    {
        private readonly QuizDbContext _context;
        public CreateQuestionHandler(QuizDbContext context)
        {
            _context = context;
        }
        public async Task<Guid> Handle(CreateQuestionCommand request, CancellationToken cancellationToken)
        {
            var question = new Question
            {
                Id = Guid.NewGuid(),
                QuizId = request.QuizId,
                Text = request.Text,
                Type = request.Type,
                Score = request.Score,
                Order = request.Order
            };

            if (request.Type == QuizService.Domain.Enums.QuestionType.MultipleChoice && request.Choices != null)
            {
                foreach (var choiceDto in request.Choices)
                {
                    question.Choices.Add(new Choice
                    {
                        Id = Guid.NewGuid(),
                        Text = choiceDto.Text,
                        IsCorrect = choiceDto.IsCorrect
                    });
                }
            }
            var quiz = await _context.Quizzes.FindAsync(request.QuizId);
            if (quiz == null)
                throw new Exception("Quiz not found");
            _context.Questions.Add(question);
            await _context.SaveChangesAsync(cancellationToken);

            return question.Id;
        }
    }
}
