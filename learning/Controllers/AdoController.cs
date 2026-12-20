using Microsoft.AspNetCore.Mvc; 
using MySql.Data.MySqlClient;

namespace learning.Controllers; 

public class AdoController : Controller
{
     
     private string _connectionString;

     private MySqlConnection _connection;

        public AdoController(IConfiguration configuration)
    {
         _connectionString = configuration.GetConnectionString("Default");
         _connection = new MySqlConnection(_connectionString);  
    }

    public IActionResult Index()
    {
          _connection.Open();   
         string message = $"Connection state: {_connection.State}";

         _connection.Close();


         return Content(message);
    }

    public IActionResult ListStudents()
    {
            _connection.Open();
    
            string query = "SELECT * FROM Students";
    
            MySqlCommand command = new MySqlCommand(query, _connection);
    
            MySqlDataReader reader = command.ExecuteReader();
    
            List<string> students = new List<string>();
    
            while(reader.Read())
            {
                 string studentName = reader.GetString("name");
                 students.Add(studentName);
            }
    
             _connection.Close();
    
             return Json(students); 
        
    }

    public IActionResult Find(int id)
    {
        _connection.Open();

        string query = "SELECT * From Students WHERE id = @id";
        MySqlCommand command = new MySqlCommand(query, _connection);
        command.Parameters.AddWithValue("@id", id);

        MySqlDataReader reader = command.ExecuteReader();

        string output = "";

        while (reader.Read())
        {
              output += reader["Name"] + " (" + reader["Age"] + ")\n";
        }

        reader.Close();
        _connection.Close();

        return Content(output);

    }
}   