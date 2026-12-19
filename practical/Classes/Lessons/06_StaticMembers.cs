// LESSON 6: STATIC MEMBERS
//
// Normal member: each object has its own. Use it through an object.
// Static member: one copy, shared by the whole class. Use it through the class name.
//
// A static method has no object, so it cannot use normal fields directly.
// A static class holds only static members, and you cannot create objects from it.

namespace Classes.Lesson06;

class Student
{
    public static int Count;         // one, shared
    public string Name;              // one per object

    public Student(string name)
    {
        Name = name;
        Count++;
    }
}

static class Calculator
{
    public const double Pi = 3.14159;    // const: can never change

    public static int Add(int a, int b)
    {
        return a + b;
    }
}

static class Demo
{
    public static void Run()
    {
        Student a = new Student("Ram");
        Student b = new Student("Sita");

        Console.WriteLine($"{a.Name}, {b.Name}");    // Ram, Sita
        Console.WriteLine(Student.Count);            // 2
        Console.WriteLine(Calculator.Add(2, 3));     // 5
        Console.WriteLine(Calculator.Pi);            // 3.14159
    }
}
