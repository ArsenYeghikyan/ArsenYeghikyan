using LangTutor.Api.Contracts;
using LangTutor.Api.Features.Homework;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace LangTutor.Api.Controllers
{
    [ApiController]
    [Route("api/homework")]
    public class HomeworksController : ControllerBase
    {
        private readonly IMediator _mediator;

        public HomeworksController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> CreateHomework(CreateHomeworkDto createHomeworkDto)
        {
            var command = new CreateHomework.Command
            {
                TeacherId = createHomeworkDto.TeacherId,
                AssignedStudentId = createHomeworkDto.AssignedStudentId,
                Title = createHomeworkDto.Title,
                DueUtc = createHomeworkDto.DueUtc
            };
            await _mediator.Send(command);
            return Ok();
        }
    }
}
