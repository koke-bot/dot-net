// LESSON 1: CLASS AND OBJECT
//
// Class  = a blueprint. It says what data and actions something has.
// Object = a real thing made from the blueprint, with its own data.
//
// Field  = a variable that belongs to the object (its data).
// Method = a function that belongs to the object (its action).

namespace Classes.Lesson01;

class Student
{
    // Fields
    public string Name = "";
    public int Marks;            // starts at 0 if we don't set it

    // Method
    public bool HasPassed()
    {
        return Marks >= 40;
    }
}

static class Demo
{
    public static void Run()
    {
        // "new" creates an object.
        Student ram = new Student();
        ram.Name = "Ram";
        ram.Marks = 80;

        // Shorter way to do the same: an object initializer.
        Student sita = new Student { Name = "Sita", Marks = 30 };

        // One class, two objects, separate data.
        Console.WriteLine($"{ram.Name} passed: {ram.HasPassed()}");     // Ram passed: True
        Console.WriteLine($"{sita.Name} passed: {sita.HasPassed()}");   // Sita passed: False
    }
}
