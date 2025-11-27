using LangTutor.Api.Contracts;
using LangTutor.Data.Persistence.Entities;
using LangTutor.Data.Persistence.Repositories;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace LangTutor.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class HomeworkController : ControllerBase
    {
        private readonly IHomeworkRepository _homeworkRepository;

        public HomeworkController(IHomeworkRepository homeworkRepository)
        {
            _homeworkRepository = homeworkRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var homeworks = await _homeworkRepository.GetAllAsync();
            return Ok(homeworks);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var homework = await _homeworkRepository.GetByIdAsync(id);
            if (homework == null)
            {
                return NotFound();
            }
            return Ok(homework);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateHomeworkDto createHomeworkDto)
        {
            var homework = new Homework
            {
                Id = Guid.NewGuid(),
                Title = createHomeworkDto.Title,
                Description = createHomeworkDto.Description,
                DueDate = createHomeworkDto.DueDate
            };
            await _homeworkRepository.AddAsync(homework);
            return CreatedAtAction(nameof(GetById), new { id = homework.Id }, homework);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, UpdateHomeworkDto updateHomeworkDto)
        {
            if (id != updateHomeworkDto.Id)
            {
                return BadRequest();
            }

            var homework = await _homeworkRepository.GetByIdAsync(id);
            if (homework == null)
            {
                return NotFound();
            }

            homework.Title = updateHomeworkDto.Title;
            homework.Description = updateHomeworkDto.Description;
            homework.DueDate = updateHomeworkDto.DueDate;

            await _homeworkRepository.UpdateAsync(homework);

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var homework = await _homeworkRepository.GetByIdAsync(id);
            if (homework == null)
            {
                return NotFound();
            }

            await _homeworkRepository.DeleteAsync(id);

            return NoContent();
        }
    }
}
