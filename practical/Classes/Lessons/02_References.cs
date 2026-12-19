// LESSON 2: A VARIABLE HOLDS A REFERENCE, NOT THE OBJECT
//
// The object lives in an area of memory called the heap.
// The variable only holds a reference: directions to find that object.
// So "b = a" copies the directions. It does NOT create a second object.

namespace Classes.Lesson02;

class Student
{
    public string Name = "";
}

static class Demo
{
    public static void Run()
    {
        Student a = new Student { Name = "Ram" };
        Student b = a;           // both now refer to the SAME object

        b.Name = "Sita";
        Console.WriteLine(a.Name);                    // Sita
        Console.WriteLine(ReferenceEquals(a, b));     // True

        // Compare with int, which is a value type: the value itself is copied.
        int x = 10;
        int y = x;
        y = 99;
        Console.WriteLine(x);                         // 10

        // null means "refers to no object".
        // The ? says this variable is allowed to be null.
        Student? nobody = null;
        // "?." reads Name only if there is an object. "??" gives a fallback.
        Console.WriteLine(nobody?.Name ?? "no student");   // no student
    }
}
