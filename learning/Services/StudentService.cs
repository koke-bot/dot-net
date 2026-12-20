using learning.Models;

namespace learning.Services; 

public class StudentService : IStudentService
{
    
      private  List<Student> students = new List<Student>()
      { new Student{Id =1, Name="Ram", Age=19}};

      private  int Counter = 1;

      public List<Student> GetAll()
    {
          return students;
    }

    public Student? GetById(int id)
    {
         return students.Find(s => s.Id == id);
    }

   public void Add(Student student)
    {
          student.Id = ++Counter;
          students.Add(student);
    }

    public void Remove(Student student)
    {
         students.Remove(student);
    }


}