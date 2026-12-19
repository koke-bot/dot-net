// LESSON 5: PROPERTIES
//
// A property looks like a field from outside, but runs code inside.
//   get  runs when someone reads it
//   set  runs when someone assigns to it; "value" is what they assigned

namespace Classes.Lesson05;

class Student
{
    // 1. Full property: use it when you need a check.
    private int _marks;              // the field stores the data
    public int Marks                 // the property guards it
    {
        get { return _marks; }
        set
        {
            if (value < 0 || value > 100)
                throw new ArgumentException("Marks must be 0 to 100.");
            _marks = value;
        }
    }

    // 2. Auto-property: no check needed, so C# creates the hidden field itself.
    public string Name { get; set; } = "";

    // 3. Outside code can read it, but only this class can change it.
    public int Attempts { get; private set; }

    // 4. Can be set only while the object is being created.
    public int RollNo { get; init; }

    // 5. Calculated each time it is read. Nothing is stored.
    public bool HasPassed => Marks >= 40;

    public void TakeExam(int marks)
    {
        Marks = marks;
        Attempts++;
    }
}

static class Demo
{
    public static void Run()
    {
        Student s = new Student { Name = "Ram", RollNo = 7 };
        s.TakeExam(80);

        Console.WriteLine($"{s.RollNo} {s.Name} {s.Marks} {s.Attempts} {s.HasPassed}");
        // 7 Ram 80 1 True

        try
        {
            s.Marks = -50;           // runs "set", which rejects it
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);   // Marks must be 0 to 100.
        }
        Console.WriteLine(s.Marks);          // 80: still correct
    }
}
