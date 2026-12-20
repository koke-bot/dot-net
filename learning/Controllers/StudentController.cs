using Microsoft.AspNetCore.Mvc;
using learning.Models;
using Microsoft.AspNetCore.Components;
using learning.Services;
namespace learning.Controllers;

public class StudentController : Controller
{
     private IStudentService StudentService; 

    public StudentController(IStudentService studentService)
    {
         StudentService = studentService;
    }

    [HttpGet]
     public IActionResult Index()
    {
        
         return View(StudentService.GetAll());

    }

     [HttpGet]
    public IActionResult Details(int id)
    {
        Student? student = StudentService.GetById(id);

        if(student == null)
        {
             return NotFound();
        }

        return View(student);
    }

   [HttpGet]
   public IActionResult Create()
    {
         return View();
    }


    [HttpPost]
    public IActionResult Create(Student student)
    {
        if (!ModelState.IsValid)
        {
             return View(student);
        }

        StudentService.Add(student);
        return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
         Student? student = StudentService.GetById(id);
         if(student == null)
        {
             return Content("Student with id doesn't exist.");
        }
        
        return View(student);
    }

    [HttpPost]
    public IActionResult Edit(Student student)
    {

        if (!ModelState.IsValid)
        {
             return View(student);
        }
        
         Student? edit =  StudentService.GetById(student.Id);
         if(edit == null)
        {
             return Content("Student Not Found");
        }

        edit.Name = student.Name; 
        edit.Age = student.Age;

       return RedirectToAction("Index");

    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        Student? student = StudentService.GetById(id);
          if(student == null)
        {
            return Content("Student Not Found");
        }

        StudentService.Remove(student);
        return RedirectToAction("Index");

    }

}