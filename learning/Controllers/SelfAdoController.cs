using System.ComponentModel.Design;
using learning.Models;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;

namespace learning.Controllers;

public class SelfAdoController:Controller
{
    
    private MySqlConnection _connection; 
    private string _configuration;
    public SelfAdoController()
    {
        _configuration = "Server=localhost;Database=learning_db;User=root;Password=P@$$word";
        _connection = new MySqlConnection(_configuration);
    }

    public IActionResult Index()
    {
          _connection.Open();

          string query = "Select * From Students";

          MySqlCommand cmd = new MySqlCommand(query, _connection);

          MySqlDataReader reader = cmd.ExecuteReader();

        List<String> students = new List<String>();
        while (reader.Read())
        {
             string name = reader.GetString("Name");
             students.Add(name);
        }

        _connection.Close();


        return Ok(students);
    }

    public IActionResult GetById(int id)
    {
        _connection.Open();

        string query = "Select * FROM Students Where id = @id";
        
        MySqlCommand cmd = new MySqlCommand(query, _connection);

        cmd.Parameters.AddWithValue("@id", id);

        MySqlDataReader reader = cmd.ExecuteReader();

        var data ="";

        while (reader.Read())
        {
             data += reader["Name"];
        }

        _connection.Close();

        return Ok(data);

    }


    public IActionResult CreateStudent(string name, int age)
    {
        _connection.Open();

        string query = "INSERT INTO Students (name,age) VALUES (@name, @age)";

        MySqlCommand cmd = new MySqlCommand(query, _connection);
        cmd.Parameters.AddWithValue("@name", name);
        cmd.Parameters.AddWithValue("@age", age);

        int rowsAffected = cmd.ExecuteNonQuery();
        _connection.Close();

        return Ok(rowsAffected);

    }


    public IActionResult Count()
    {
        
         _connection.Open();
         string query = "Select COUNT(*) AS total_students FROM Students";

         MySqlCommand cmd = new MySqlCommand(query,_connection);

        var count = cmd.ExecuteScalar();

        _connection.Close();

        return Ok(count);

    }


}