using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Quiz.Application.Features.Attempts.Commands;
using Quiz.Application.Features.Attempts.Queries;
using System.Security.Claims;

namespace Quiz.WebAPI.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "user")]
    public class AttemptsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public AttemptsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("start")]
        public async Task<IActionResult> Start([FromBody] StartAttemptCommand command)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            command.UserId = userId;

            var attemptId = await _mediator.Send(command);
            return Ok(new { AttemptId = attemptId });
        }

        [HttpPost("answer")]
        public async Task<IActionResult> SaveAnswer([FromBody] SaveAnswerCommand command)
        {
            await _mediator.Send(command);
            return Ok(new { Message = "Answer saved." });
        }

        [HttpPost("submit")]
        public async Task<IActionResult> Submit([FromBody] SubmitAttemptCommand command)
        {
            var score = await _mediator.Send(command);
            return Ok(new { TotalScore = score });
        }

        [HttpGet("{attemptId}/result")]
        public async Task<IActionResult> GetResult(Guid attemptId)
        {
            var result = await _mediator.Send(new GetAttemptResultQuery { AttemptId = attemptId });
            return Ok(result);
        }

    }
}
