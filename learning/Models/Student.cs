using System.ComponentModel.DataAnnotations;
namespace learning.Models;

public class Student
{
     
     public int Id {get; set;}
     
     [Required]
     [StringLength(50, MinimumLength = 2)]
     public string Name{get; set;}= "";

     [Required]
     [Range(15, 20)]
     public int Age{get; set;}

}