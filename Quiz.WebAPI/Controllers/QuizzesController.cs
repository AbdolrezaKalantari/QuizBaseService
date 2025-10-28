using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Quiz.Application.Features.Quizzes.Commands;

namespace Quiz.WebAPI.Controllers
{

    [Route("api/[controller]")]
    [ApiController]
    public class QuizzesController : ControllerBase
    {
        private readonly IMediator _mediator;

        public QuizzesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] CreateQuizCommand command)
        {
            var quizId = await _mediator.Send(command);
            return Ok(new { QuizId = quizId });
        }
    }
}
