// LESSON 10: ABSTRACT, INTERFACE, SEALED, PARTIAL
//
// abstract class  An unfinished base class. You cannot create objects from it.
//                 Derived classes must write its abstract methods.
// interface       A list of what a class promises to do.
//                 A class can implement many interfaces.
// sealed class    Nobody can inherit from it.
// partial class   One class split into several parts, usually in separate files.
//
// Abstract or interface?
//   Related classes that share code        -> abstract class
//   Unrelated classes that share an action -> interface

namespace Classes.Lesson10;

interface ISaveable
{
    void Save();                     // no body: only the promise
}

abstract class Shape
{
    public abstract double Area();   // no body: each shape must write its own

    public void Print()              // normal method: shared by all shapes
    {
        Console.WriteLine($"{GetType().Name} area = {Area():F2}");
    }
}

// Inherits one class and implements one interface. Sealed: the line ends here.
sealed class Circle : Shape, ISaveable
{
    private double _radius;
    public Circle(double radius) { _radius = radius; }

    public override double Area() { return Math.PI * _radius * _radius; }
    public void Save() { Console.WriteLine("Circle saved"); }
}

// Not a shape at all, but it can be saved too.
partial class Invoice : ISaveable
{
    public int Number = 101;
}

// The second part of Invoice. It would normally be in another file.
partial class Invoice
{
    public void Save() { Console.WriteLine($"Invoice {Number} saved"); }
}

static class Demo
{
    public static void Run()
    {
        // Shape s = new Shape();    // won't build: Shape is abstract
        Shape shape = new Circle(2);
        shape.Print();               // Circle area = 12.57

        ISaveable[] items = { new Circle(1), new Invoice() };
        foreach (ISaveable item in items)
            item.Save();             // Circle saved, then Invoice 101 saved
    }
}
