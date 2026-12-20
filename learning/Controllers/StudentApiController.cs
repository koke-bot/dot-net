using learning.Models;
using learning.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace learning.Controllers;

[ApiController]
[Route("api/students")]
public class StudentApiController : ControllerBase
{
    
     private IStudentService _studentService;
      public StudentApiController(IStudentService studentService)
    {
          _studentService = studentService;
    }

    [HttpGet]
    public IActionResult Index()
    {
          List<Student> students = _studentService.GetAll();

          return Ok(students);
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
          Student? student = _studentService.GetById(id);

          if(student == null)
        {
             return NotFound();
        }

        return Ok(student);
    }

}