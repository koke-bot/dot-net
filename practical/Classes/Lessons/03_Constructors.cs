// LESSON 3: CONSTRUCTORS
//
// A constructor runs automatically when an object is created.
// Its job: make sure the object starts with correct data.
//
// Rules: same name as the class, and NO return type (not even void).
// If you write no constructor, C# gives you an empty one.
// Once you write any constructor, that free one is gone.

namespace Classes.Lesson03;

class Student
{
    public string Name;
    public int Marks;

    // Default constructor: takes nothing.
    // ": this(...)" calls the constructor below, so we don't repeat code.
    public Student() : this("Unknown", 0)
    {
    }

    // Parameterized constructor: takes values.
    public Student(string name, int marks)
    {
        Name = name;
        Marks = marks;
    }

    // Copy constructor: builds a new object from an existing one.
    public Student(Student other) : this(other.Name, other.Marks)
    {
    }
}

class College
{
    public static string Title;

    // Static constructor: runs once, automatically, before the class is first used.
    static College()
    {
        Title = "My College";
        Console.WriteLine("Static constructor ran");
    }
}

class Settings
{
    public static readonly Settings Instance = new Settings();

    // Private constructor: code outside this class cannot write "new Settings()".
    // Here it guarantees there is only one Settings object.
    private Settings()
    {
    }
}

static class Demo
{
    public static void Run()
    {
        Student s1 = new Student();
        Student s2 = new Student("Ram", 80);
        Student s3 = new Student(s2);
        s3.Name = "Sita";        // s3 is a separate object, so s2 is unchanged

        Console.WriteLine($"{s1.Name} {s1.Marks}");   // Unknown 0
        Console.WriteLine($"{s2.Name} {s2.Marks}");   // Ram 80
        Console.WriteLine($"{s3.Name} {s3.Marks}");   // Sita 80

        Console.WriteLine(College.Title);             // Static constructor ran
        Console.WriteLine(College.Title);             // My College (twice, constructor ran once)

        Console.WriteLine(ReferenceEquals(Settings.Instance, Settings.Instance));   // True
    }
}
