// LESSON 7: INDEXERS
//
// An indexer lets you use [ ] on your own object, like an array.
// It is written like a property, but its name is always "this"
// and it takes a parameter.

namespace Classes.Lesson07;

class Week
{
    private string[] _days = new string[7];

    public string this[int index]
    {
        get { return _days[index]; }
        set { _days[index] = value; }
    }

    // Overloaded: a second indexer with a different parameter type.
    // It finds the position of a day name (-1 if not found).
    public int this[string day] => Array.IndexOf(_days, day);
}

static class Demo
{
    public static void Run()
    {
        Week week = new Week();
        week[0] = "Sunday";          // runs "set"
        week[1] = "Monday";

        Console.WriteLine(week[0]);          // Sunday
        Console.WriteLine(week["Monday"]);   // 1
    }
}
