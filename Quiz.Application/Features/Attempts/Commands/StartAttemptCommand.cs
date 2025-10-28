using MediatR;

namespace Quiz.Application.Features.Attempts.Commands
{
    public class StartAttemptCommand : IRequest<Guid>
    {
        public Guid QuizId { get; set; }
        public Guid UserId { get; set; }
    }
}
