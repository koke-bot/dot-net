// LESSON 8: INHERITANCE
//
// A derived class gets the members of a base class and adds its own.
// Use it when "is a" is true: an Engineer IS AN Employee.
//
//   ":"      means "inherits from"
//   "base"   means the base class part of this object
//
// A class can inherit from only ONE class.

namespace Classes.Lesson08;

class Employee
{
    public string Name { get; }
    protected double Salary;         // derived classes can use it, others cannot

    public Employee(string name, double salary)
    {
        Name = name;
        Salary = salary;
        Console.WriteLine("1. Employee constructor");
    }
}

class Engineer : Employee
{
    private double _bonus;

    // ": base(...)" passes values to the Employee constructor, which runs first.
    public Engineer(string name, double salary, double bonus) : base(name, salary)
    {
        _bonus = bonus;
        Console.WriteLine("2. Engineer constructor");
    }

    public double TotalPay()
    {
        return Salary + _bonus;
    }
}

static class Demo
{
    public static void Run()
    {
        Engineer e = new Engineer("Ram", 50000, 10000);
        // 1. Employee constructor
        // 2. Engineer constructor

        Console.WriteLine($"{e.Name}: {e.TotalPay()}");   // Ram: 60000
    }
}
