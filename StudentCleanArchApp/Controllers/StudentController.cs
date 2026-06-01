using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using StudentCleanArchApp.Application.Commands;
using StudentCleanArchApp.Application.Queries;
using StudentCleanArchApp.core.Entities;
using StudentCleanArchApp.Models;

namespace StudentCleanArchApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController(ISender sender) : ControllerBase
    {
        [HttpPost("")]
        public async Task<IActionResult> AddStudent([FromBody] StudentRequest student)
        {
            var result = await sender.Send(new AddStudentCommand(student.ToEntity()));
            return CreatedAtAction(nameof(GetStudentById), new { id = result.studentId }, result);
        }

        [HttpGet("student")]
        public async Task<IActionResult> GetStudent()
        {
            var result = await sender.Send(new GetAllStudentQuery());
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetStudentById(int id)
        {
            var result = await sender.Send(new GetStudentByIdQuery(id));
            return result is null ? NotFound() : Ok(result);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateStudent(int id, [FromBody] StudentRequest student)
        {
            var result = await sender.Send(new UpdateStudentCommand(id, student.ToEntity()));
            return result is null ? NotFound() : Ok(result);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var deleted = await sender.Send(new DeleteStudentCommand(id));
            return deleted ? NoContent() : NotFound();
        }
    }
}
