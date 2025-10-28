using MediatR;

namespace Quiz.Application.Features.Attempts.Commands
{
    
    public class SubmitAttemptCommand : IRequest<double>
    {
        public Guid AttemptId { get; set; }
    }
}
