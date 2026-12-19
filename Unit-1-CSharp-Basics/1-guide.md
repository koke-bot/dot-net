# Unit 1: C# language preliminaries (8 hrs)

Expect one long question or part of one, plus one or two short ones. Programs on generics, custom exceptions and inheritance are the likeliest.

## Classes, constructors, properties, indexers

- **Constructor:** a special method with the class name and no return type, run when an object is created. Types: default, parameterized, copy, static, private.
- **Property:** a member with `get` and `set` accessors that controls access to a private field. It gives encapsulation.
- **Indexer:** lets an object be indexed like an array, using `this[...]`.

| Property | Indexer |
| --- | --- |
| Accessed by name: `obj.Name` | Accessed by index: `obj[0]` |
| Has its own name | Always named `this` |
| Takes no parameters | Takes at least one parameter |
| Can be static | Cannot be static |
| Cannot be overloaded | Can be overloaded |

```csharp
class Week
{
    private string[] d = new string[7];
    public string this[int i]          // indexer
    {
        get { return d[i]; }
        set { d[i] = value; }
    }
}
// Usage
var w = new Week();
w[0] = "Sunday";
Console.WriteLine(w[0]);               // Sunday
```

## Arrays and strings

- **Single:** `int[] a = {1, 2, 3};`
- **Rectangular:** `int[,] m = new int[2, 3];` every row has the same length.
- **Jagged:** `int[][] j = new int[2][];` each row can differ in length.
- **String:** immutable, so each change creates a new object. Use `StringBuilder` for many changes.

## Inheritance and polymorphism (2081 B10)

Inheritance lets a class reuse members of a base class. `base` calls the base constructor or a base method. Polymorphism means one interface with many forms.

- **Compile-time:** method and operator overloading.
- **Run-time:** method overriding with `virtual` and `override`.

```csharp
class Employee
{
    protected string Name;
    protected double Salary;
    public Employee(string n, double s) { Name = n; Salary = s; }
    public virtual double Pay() { return Salary; }
    public void Display()
    {
        Console.WriteLine($"{GetType().Name} {Name}: {Pay()}");
    }
}
class Engineer : Employee
{
    double bonus;
    public Engineer(string n, double s, double b) : base(n, s) { bonus = b; }
    public override double Pay() { return Salary + bonus; }
}
class Doctor : Employee
{
    int shifts; double rate;
    public Doctor(string n, double s, int sh, double r) : base(n, s)
    { shifts = sh; rate = r; }
    public override double Pay() { return base.Pay() + shifts * rate; }
}
// In Main
Employee[] staff = { new Engineer("Ram", 50000, 10000),
                     new Doctor("Sita", 60000, 5, 2000) };
foreach (var e in staff) e.Display();
// Engineer Ram: 60000
// Doctor Sita: 70000
```

## Method hiding vs overriding

| Hiding | Overriding |
| --- | --- |
| Uses `new` | Uses `virtual` in base, `override` in derived |
| Base method need not be virtual | Base method must be virtual, abstract or override |
| Chosen by the reference type | Chosen by the actual object type |
| Compile-time binding | Run-time binding |
| Signature must match, return type may differ | Signature and return type must match (C# 9 allows a more derived return type) |

```csharp
class Parent
{
    public void A() { Console.WriteLine("Parent A"); }
    public virtual void B() { Console.WriteLine("Parent B"); }
}
class Child : Parent
{
    public new void A() { Console.WriteLine("Child A"); }
    public override void B() { Console.WriteLine("Child B"); }
}
Parent q = new Child();
q.A();   // Parent A  (hidden)
q.B();   // Child B   (overridden)
```

## Abstract class, interface, sealed class (Model A1)

| Point | Abstract class | Interface | Sealed class |
| --- | --- | --- | --- |
| Purpose | Partial base for related classes | Contract for any class | Stops inheritance |
| Object creation | Not allowed | Not allowed | Allowed |
| Can be inherited | Yes | Implemented | No |
| Method bodies | Abstract and normal methods | Normally none (default bodies from C# 8) | All have bodies |
| Constructor and fields | Yes | No instance fields or constructors | Yes |
| Multiple inheritance | One base class only | Many interfaces | Not applicable |
| Use when | Classes share code | Unrelated classes share behaviour | Behaviour must not be changed |

```csharp
abstract class Shape
{
    public abstract double Area();           // no body
    public void Print() { Console.WriteLine($"Area = {Area():F2}"); }
}
sealed class Circle : Shape                  // cannot be inherited
{
    double r;
    public Circle(double r) { this.r = r; }
    public override double Area() { return Math.PI * r * r; }
}
Shape sh = new Circle(2);
sh.Print();                                  // Area = 12.57
```

## Partial class (2080 A3, 2082 B10)

A partial class splits one class across several files with the `partial` keyword. The compiler merges them into one class.

- Several developers can work on one class at once.
- Generated code stays separate from your own code.
- Large classes become easier to read.
- All parts need the same name, namespace and access modifier.

```csharp
// File1.cs
public partial class Student { public string Name = "Ram"; }
// File2.cs
public partial class Student { public void Show() { Console.WriteLine(Name); } }
```

## Struct vs enum (2078 A1)

| Struct | Enum |
| --- | --- |
| Groups related variables of different types | Set of named integer constants |
| Can have fields, methods, constructors | Only named constants |
| `struct Point { public int X, Y; }` | `enum Day { Sun, Mon, Tue }` |
| Values assigned at run time | Values fixed at compile time, starting from 0 |
| Use for small data such as a point | Use for fixed choices such as days |

Both are value types. A struct cannot inherit from a class, but it can implement interfaces.

## Delegates and events (2079 B12, 2080 A3)

- **Delegate:** a type-safe reference to a method. It can be passed as a parameter. A multicast delegate holds several methods, added with `+=`.
- **Event:** a notification sent by an object (publisher) to its subscribers when something happens.
- **Relation:** an event is built on a delegate. The delegate defines the signature of the handler, and the event restricts outsiders to `+=` and `-=`, so only the publisher can raise it.

```csharp
delegate void PriceHandler(int p);              // 1. delegate
class Stock                                     // publisher
{
    public event PriceHandler? PriceChanged;    // 2. event
    public void SetPrice(int p)
    {
        PriceChanged?.Invoke(p);                // 3. raise
    }
}
// Subscriber
var s = new Stock();
s.PriceChanged += p => Console.WriteLine($"New price: {p}");
s.SetPrice(500);                                // New price: 500
```

## Collections and generics (2079 A1, 2080 B10, 2081 A1)

Full tutorial: [7-collections-and-generics-deep-dive.md](7-collections-and-generics-deep-dive.md)

| Non-generic | Generic |
| --- | --- |
| `System.Collections` | `System.Collections.Generic` |
| Stores `object` | Stores one declared type `T` |
| Not type safe, errors at run time | Type safe, errors at compile time |
| Boxing and unboxing, slower | No boxing, faster |
| `ArrayList`, `Hashtable`, `Stack`, `Queue` | `List<T>`, `Dictionary<K,V>`, `Stack<T>`, `Queue<T>` |

For "collection vs generics": a collection is a class that stores a group of objects and grows as needed. Generics is a language feature that lets a class or method work with any type through a placeholder `T`. Generic collections combine both.

```csharp
class Box<T>
{
    private T item;                              // member variable
    public Box(T item) { this.item = item; }     // constructor
    public T Item                                // property
    {
        get { return item; }
        set { item = value; }
    }
    public void Show()                           // method
    {
        Console.WriteLine($"{typeof(T).Name}: {item}");
    }
}
var b = new Box<int>(10);
b.Show();                                        // Int32: 10

ArrayList a = new ArrayList() { 1, "two", 3.0 }; // mixed types
List<string> names = new List<string>() { "Ram", "Sita" };
names.Add("Hari");
foreach (string n in names) Console.WriteLine(n);
```

## Exceptions and custom exceptions (2078 A1, 2081 A1)

An exception is a run-time error that stops normal flow. Handling it prevents a crash, shows a useful message, releases resources and separates error code from logic. Keywords: `try`, `catch`, `finally`, `throw`.

```csharp
class InvalidSubjectException : Exception
{
    public InvalidSubjectException(string m) : base(m) { }
}
class Check
{
    public static void Subject(string n)
    {
        if (n != "C#")
            throw new InvalidSubjectException($"Invalid subject: {n}. Only C# is allowed.");
        Console.WriteLine("Valid subject");
    }
}
try { Check.Subject("Java"); }
catch (InvalidSubjectException ex) { Console.WriteLine("Error: " + ex.Message); }
finally { Console.WriteLine("Done"); }
// Error: Invalid subject: Java. Only C# is allowed.
// Done
```

## File I/O (Model B14)

The `System.IO` namespace has `File`, `FileStream`, `StreamReader` and `StreamWriter`.

```csharp
using (StreamWriter sw = new StreamWriter("a.txt")) { sw.WriteLine("Hello"); }
using (StreamReader sr = new StreamReader("a.txt")) { Console.WriteLine(sr.ReadToEnd()); }
```

## Lambda expressions (2079, 2080, 2082)

A lambda is a short anonymous function written with `=>`. It is used with delegates, events and LINQ.

| Expression lambda | Statement lambda |
| --- | --- |
| One expression on the right | A block in `{ }` |
| Result returned automatically | Needs `return` to give a value |
| `x => x * x` | `x => { int r = x * x; return r; }` |

```csharp
Func<int, int> square = x => x * x;
Func<int, int, int> max = (a, b) => { if (a > b) return a; return b; };
Console.WriteLine(square(5));   // 25
Console.WriteLine(max(3, 8));   // 8
```

## LINQ (2078 B12)

Full tutorial: [8-linq-deep-dive.md](8-linq-deep-dive.md)

LINQ (Language Integrated Query) queries collections, databases and XML using one C# syntax. Benefits: compile-time checking, less code, and the same syntax for every source.

```csharp
int[] n = { 5, 2, 8, 1, 10 };
// Query syntax
var q1 = from x in n where x % 2 == 0 orderby x select x;
// Method syntax
var q2 = n.Where(x => x % 2 == 0).OrderBy(x => x);
Console.WriteLine(string.Join(",", q1));   // 2,8,10
```

## Async and await (Model B5, 2082 A1)

`async` marks a method that can be paused. `await` waits for a task without blocking the thread. Return types are `Task`, `Task<T>` or `void` (event handlers only).

- The user interface stays responsive.
- A web server's thread is freed during I/O, so it serves more requests.
- Code reads like normal sequential code.
- Errors are handled with ordinary `try`/`catch`.

```csharp
class Program
{
    static async Task<string> ReadFileAsync(string path)
    {
        using StreamReader r = new StreamReader(path);
        return await r.ReadToEndAsync();
    }
    static async Task Main()
    {
        try
        {
            string text = await ReadFileAsync("data.txt");
            Console.WriteLine(text);
        }
        catch (FileNotFoundException) { Console.WriteLine("File not found"); }
    }
}
```

## Attributes (2078 B5, 2081 A1)

An attribute adds metadata to code, written in `[ ]`, and is read at run time through reflection. Examples: `[Obsolete]`, `[Serializable]`, `[Required]`.

| Positional parameter | Named parameter |
| --- | --- |
| Goes to the attribute's constructor | Sets a public property or field |
| Required | Optional |
| Order matters, comes first | Any order, comes after positional |
| `"Ram"` below | `Version = 1.2` below |

```csharp
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = false)]
class AuthorAttribute : Attribute
{
    public string Name { get; }              // positional
    public double Version { get; set; }      // named
    public AuthorAttribute(string name) { Name = name; }
}
[Author("Ram", Version = 1.2)]
class Report { }
```

- **Targets:** say where it may be used, such as `Class`, `Method`, `Property` or `All`.
- **Multiple attributes:** stack them, or write `[A, B]`. Set `AllowMultiple = true` to repeat the same one.


## Exception: 
 Responsible for abnormal termiantion of the program whenever run time error occurs. Also, contains a read-only Property to display an error message, declared as virtual method called Message. 
  - IndexOutOfBoundException, 
  - DivideByZeroException, 
  - OverFlowException, 
  - FormatException, 
