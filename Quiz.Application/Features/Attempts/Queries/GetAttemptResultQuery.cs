using MediatR;
using Quiz.Application.DTOs;

namespace Quiz.Application.Features.Attempts.Queries
{
    public class GetAttemptResultQuery : IRequest<AttemptResultDto>
    {
        public Guid AttemptId { get; set; }
    }
}
