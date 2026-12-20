using learning.Models;
namespace learning.Services;


public interface IStudentService
{
    
    public List<Student> GetAll();

    public Student? GetById(int id);

    public void Remove(Student student);

   public void Add(Student student);

}