using MediatR;

namespace Quiz.Application.Features.Attempts.Commands
{    
    public class SaveAnswerCommand : IRequest
    {
        public Guid AttemptId { get; set; }
        public Guid QuestionId { get; set; }
        public Guid? SelectedChoiceId { get; set; }
        public string? TextAnswer { get; set; }
    }
}
