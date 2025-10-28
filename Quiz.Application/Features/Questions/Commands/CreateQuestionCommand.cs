using MediatR;
using Quiz.Application.DTOs;
using QuizService.Domain.Enums;

namespace Quiz.Application.Features.Questions.Commands
{
   
    public class CreateQuestionCommand : IRequest<Guid>
    {
        public Guid QuizId { get; set; }
        public string Text { get; set; } = string.Empty;
        public QuestionType Type { get; set; } = QuestionType.MultipleChoice;
        public double Score { get; set; }
        public int Order { get; set; }

        
        public List<CreateChoiceDto>? Choices { get; set; }

    }
}
