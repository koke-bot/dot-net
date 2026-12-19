# Unit 1: hands-on notes (what we learned)

A summary of the C# topics we went through together (tutorials 6–8 in this folder, the mock quizzes, and the attribute ideas that came back in Unit 4). Long form first, shortcuts after. Full theory: [1-guide.md](1-guide.md), [6-delegates-and-events-deep-dive.md](6-delegates-and-events-deep-dive.md), [7-collections-and-generics-deep-dive.md](7-collections-and-generics-deep-dive.md), [8-linq-deep-dive.md](8-linq-deep-dive.md).

**Marks:** ✅ must know · 👍 should know · 🙂 good to know · ⏭️ beyond the exam.

## Contents

0. [Progress](#0-progress)
1. [Delegates and events](#1-delegates-and-events) ✅
2. [Collections and generics](#2-collections-and-generics) ✅
3. [LINQ and lambdas](#3-linq-and-lambdas) ✅
4. [Exceptions and custom exceptions](#4-exceptions-and-custom-exceptions) ✅
5. [Attributes](#5-attributes) ✅
6. [Past questions, year by year](#6-past-questions-year-by-year)
7. [Hard mock questions (with answers)](#7-hard-mock-questions)

**Part 2: Remaining topics (to be discussed)**

8. [Classes, constructors, properties, indexers](#8-classes-constructors-properties-indexers-) 👍
9. [Arrays and strings](#9-arrays-and-strings-) 🙂
10. [Inheritance and polymorphism](#10-inheritance-and-polymorphism-) ✅
11. [Method hiding vs overriding](#11-method-hiding-vs-overriding-) 👍
12. [Abstract class vs interface vs sealed class](#12-abstract-class-vs-interface-vs-sealed-class-) ✅
13. [Partial class (and the need for sealed)](#13-partial-class-and-the-need-for-sealed-) ✅
14. [Struct vs enum](#14-struct-vs-enum-) 👍
15. [Lambda expressions in full](#15-lambda-expressions-in-full-) ✅
16. [Async and await](#16-async-and-await-) ✅
17. [File I/O](#17-file-io-) 🙂

---

## 0. Progress

| Topic | Status |
|---|---|
| Delegates and events | ✅ tutorial |
| Collections and generics | ✅ tutorial + mock passed (`Box<T>`) |
| LINQ | ✅ tutorial, ⏳ not mocked yet |
| Custom exceptions | ✅ mock passed |
| Attributes | ✅ mock passed + used in ASP.NET (`[HttpPost]`, `[Required]`, `[Range]`, `[FromServices]`) |
| Classes, constructors, properties, indexers | ⏳ to discuss: [§8](#8-classes-constructors-properties-indexers-) |
| Arrays and strings | ⏳ to discuss: [§9](#9-arrays-and-strings-) |
| Inheritance and polymorphism | ⏳ to discuss: [§10](#10-inheritance-and-polymorphism-) |
| Method hiding vs overriding | ⏳ to discuss: [§11](#11-method-hiding-vs-overriding-) |
| Abstract class vs interface vs sealed | ⏳ to discuss: [§12](#12-abstract-class-vs-interface-vs-sealed-class-) |
| Partial and sealed classes | ⏳ to discuss: [§13](#13-partial-class-and-the-need-for-sealed-) |
| Struct vs enum | ⏳ to discuss: [§14](#14-struct-vs-enum-) |
| Lambda in full (expression vs statement, `Func`/`Action`, closures) | ⏳ to discuss: [§15](#15-lambda-expressions-in-full-) |
| Async/await (async file read, web apps) | ⏳ to discuss: [§16](#16-async-and-await-) |
| File I/O | ⏳ to discuss: [§17](#17-file-io-) |

---

## 1. Delegates and events

> **Exam:** ✅ 2079 B12, 2080 A3 ("how delegates relate to events").

**Delegate:** a type that holds a **reference to a method** with a matching signature, so a method can be stored, passed around and called later. (PHP: a `callable` / `Closure`.)

### Long form first

```csharp
public delegate void Notify(string message);       // 1. declare the delegate type

public class Program
{
    static void SendEmail(string message)           // 2. a method with the same signature
    {
        Console.WriteLine("Email: " + message);
    }

    static void SendSms(string message)
    {
        Console.WriteLine("SMS: " + message);
    }

    static void Main()
    {
        Notify notify = new Notify(SendEmail);      // 3. delegate instance points to a method
        notify += SendSms;                          //    multicast: add a second method
        notify.Invoke("Fee paid");                  // 4. call: runs SendEmail, then SendSms
    }
}
```

### Events: a delegate with restrictions

```csharp
public class FeeAccount
{
    public event Notify? Paid;                      // event based on the Notify delegate

    public void Pay(int amount)
    {
        Console.WriteLine("Paid " + amount);
        if (Paid != null)                           // nobody subscribed → null
        {
            Paid.Invoke("Payment of " + amount);    // only the owner class can raise it
        }
    }
}

// outside the class
FeeAccount account = new FeeAccount();
account.Paid += SendEmail;                          // subscribe (only += and -= allowed outside)
account.Pay(5000);
```

**How delegates relate to events (2080 A3):** an event is **built on** a delegate type. The delegate defines the method signature; the event wraps it so outside code can only **subscribe/unsubscribe** (`+=`, `-=`). It can't **invoke** it or **overwrite** it with `=`. That's the publisher/subscriber pattern.

### Shorter syntax (after the long form)

| Long | Short |
|---|---|
| `new Notify(SendEmail)` | `SendEmail` |
| `if (Paid != null) Paid.Invoke(x);` | `Paid?.Invoke(x);` |
| custom `delegate void Notify(string)` | built-in `Action<string>` (no return) / `Func<int, int>` (returns) |
| a named method | a lambda: `account.Paid += msg => Console.WriteLine(msg);` |

---

## 2. Collections and generics

> **Exam:** ✅ 2079 A1, 2080 B10, 2081 A1.

### Non-generic vs generic

| | Non-generic (`System.Collections`) | Generic (`System.Collections.Generic`) |
|---|---|---|
| Examples | `ArrayList`, `Hashtable`, `Stack`, `Queue` | `List<T>`, `Dictionary<TKey, TValue>`, `Stack<T>`, `Queue<T>` |
| Stores | `object` | the exact type `T` |
| Type safety | ❌ `list.Add("x")` into a list of numbers compiles | ✅ compile error |
| Casting | needed: `(int)list[0]` | not needed |
| Performance | boxing/unboxing for value types | no boxing |

```csharp
ArrayList old = new ArrayList();
old.Add(10);
old.Add("ten");                 // allowed: everything is object
int a = (int)old[0];            // cast needed; (int)old[1] crashes at runtime

List<int> marks = new List<int>();
marks.Add(10);
// marks.Add("ten");            // compile error
int b = marks[0];               // no cast
```

### `foreach` shapes (the mock trap)

```csharp
List<string> names = new List<string>() { "Ram", "Sita" };
foreach (string name in names)
{
    Console.WriteLine(name);
}

Dictionary<string, int> ages = new Dictionary<string, int>();
ages.Add("Ram", 19);
ages["Sita"] = 20;
foreach (KeyValuePair<string, int> pair in ages)     // each item is a key/value pair
{
    Console.WriteLine(pair.Key + " is " + pair.Value);
}
```

### A generic class (2080 B10: constructor, member variable, property, method)

```csharp
public class Box<T>
{
    private T item;                                  // member variable

    public Box(T item)                               // constructor
    {
        this.item = item;
    }

    public T Item                                    // property
    {
        get { return item; }
        set { item = value; }
    }

    public void Show()                               // method
    {
        Console.WriteLine("Box of " + typeof(T).Name + ": " + item);
    }
}

Box<int> intBox = new Box<int>(42);
intBox.Show();                                       // Box of Int32: 42
Box<string> strBox = new Box<string>("Hello");
strBox.Show();                                       // Box of String: Hello
```

**`typeof(T)` vs `x.GetType()`:** `typeof(T)` takes a **type name** and is resolved at compile time. `x.GetType()` is called on an **object** and gives its **runtime** type. For `object o = "hi";`, `typeof(object)` is `Object`, but `o.GetType()` is `String`.

**How to build it in the exam:** write it for `int` first, then replace every `int` with `T` and add `<T>` after the class name.

---

## 3. LINQ and lambdas

> **Exam:** ✅ 2078 B12 (LINQ); lambda: 2079 B12, 2080 B12, 2082 A1.

**LINQ (Language Integrated Query):** a uniform way to query collections, databases (EF Core), XML and more, using C# syntax.

```csharp
List<Student> students = new List<Student>()
{
    new Student { Id = 1, Name = "Ram",  Age = 19 },
    new Student { Id = 2, Name = "Sita", Age = 17 },
    new Student { Id = 3, Name = "Hari", Age = 20 },
};

// Query syntax
IEnumerable<string> q1 = from s in students
                         where s.Age >= 18
                         orderby s.Name
                         select s.Name;

// Method syntax (the same query)
IEnumerable<string> q2 = students
    .Where(s => s.Age >= 18)
    .OrderBy(s => s.Name)
    .Select(s => s.Name);                 // Hari, Ram
```

You used LINQ in the Unit 4 app: `students.FirstOrDefault(s => s.Id == id)`.

| Method | Does | Example |
|---|---|---|
| `Where` | filter | `.Where(s => s.Age > 18)` |
| `Select` | transform | `.Select(s => s.Name)` |
| `OrderBy` / `OrderByDescending` | sort | `.OrderBy(s => s.Age)` |
| `FirstOrDefault` | first match or `null` | `.FirstOrDefault(s => s.Id == 21)` |
| `Count`, `Sum`, `Max`, `Average` | aggregate | `.Max(s => s.Id)` |
| `GroupBy` | group | `.GroupBy(s => s.Age)` |

**Deferred execution:** a LINQ query doesn't run when it's written, only when it's enumerated (`foreach`, `.ToList()`, `.Count()`).

### Lambdas

A **lambda** is an anonymous function written `parameters => body`.

```csharp
Func<int, int> square = x => x * x;                       // expression lambda: one expression, its value is returned
Func<int, int, int> add = (a, b) =>                       // statement lambda: a block with { } and return
{
    int sum = a + b;
    return sum;
};
```

---

## 4. Exceptions and custom exceptions

> **Exam:** ✅ 2078 A1, 2081 A1.

**Why handle exceptions:** to stop the program from crashing, show a friendly message instead of a stack trace, release resources (files, connections) in `finally`, log the error, separate error-handling code from normal logic, and recover or retry where possible.

### Custom exception (2081 A1: subject must be "C#")

```csharp
public class InvalidSubjectException : Exception
{
    public InvalidSubjectException(string message) : base(message)   // pass the message to Exception
    {
    }
}

public class Program
{
    static void CheckSubject(string subject)
    {
        if (subject != "C#")
        {
            throw new InvalidSubjectException("Subject must be C#, but got " + subject);
        }
        Console.WriteLine("Valid subject");
    }

    static void Main()
    {
        try
        {
            CheckSubject("Java");
        }
        catch (InvalidSubjectException ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
        finally
        {
            Console.WriteLine("Check finished");
        }
    }
}
```

Rules: inherit from `Exception`, end the name with `Exception`, and pass the message to `base(message)`.

---

## 5. Attributes

> **Exam:** ✅ 2078 B5, 2081 A1 (named and positional parameters).

**Attribute:** declarative **metadata** attached to code (classes, methods, properties). It does nothing by itself; something reads it:

| Reader | When | Example |
|---|---|---|
| Compiler | compile time | `[Obsolete("Use NewMethod")]` → warning |
| Your own code | runtime, reflection | a custom attribute + `GetCustomAttributes()` |
| A framework | runtime, reflection | ASP.NET: `[HttpPost]`, `[Required]`, `[Range]`, `[Authorize]`, `[FromServices]` |

### Custom attribute with positional and named parameters

```csharp
[AttributeUsage(AttributeTargets.Class)]
public class AuthorAttribute : Attribute
{
    public string Name { get; }                        // set by the constructor → positional
    public int Version { get; set; }                   // public settable property → named

    public AuthorAttribute(string name)
    {
        Name = name;
    }
}

[Author("Ram", Version = 2)]                           // "Ram" = positional, Version = 2 = named
public class Report { }

// reading it with reflection
AuthorAttribute? a = (AuthorAttribute?)Attribute.GetCustomAttribute(typeof(Report), typeof(AuthorAttribute));
if (a != null)
{
    Console.WriteLine(a.Name + " v" + a.Version);      // Ram v2
}
```

| | Positional | Named |
|---|---|---|
| Comes from | constructor parameters | public fields/properties with a setter |
| Required? | yes, in order | optional, any order |
| Syntax | `[Author("Ram")]` | `[Author("Ram", Version = 2)]` |

**ASP.NET example of both:** `[Range(15, 20, ErrorMessage = "Age must be 15–20")]`: `15, 20` are positional, `ErrorMessage` is named.

---

## 6. Past questions, year by year

| Year | Q | Type | Question | Here |
|---|---|---|---|---|
| **2082** | A1 | Long | Lambda; expression vs statement lambda; read a file asynchronously; benefits of async/await. | §15, §16 (full answer in §16) |
| 2082 | B10 (part) | Short | Use of partial class. | §13 |
| **2081** | A1 | Long | Collection vs generics. Named and positional attribute parameters. Custom exception when the subject isn't "C#". | §2, §5, §4 |
| 2081 | B10 | Short | EMPLOYEE superclass with ENGINEER and DOCTOR subclasses. | §10 |
| 2081 | B12 (part) | Note | Polymorphism. | §10 |
| **2080** | A3 (part) | Long | Need for partial and sealed classes. How delegates relate to events. | §1, §13 (sealed: also §12) |
| 2080 | B10 | Short | Generic vs non-generic collections. Generic class with constructor, member variable, property, method. | §2 |
| 2080 | B12 | Note | Lambda expression. | §3, §15 |
| **2079** | A1 (part) | Long | Program showing collections and generics. | §2 |
| 2079 | B12 | Note | Lambda expression; delegates and events. | §1, §15 |
| **2078** | A1 | Long | Struct vs enum. Why exceptions are handled. Custom exception example. | §4, §14 (full answer in §14) |
| 2078 | B5 (part) | Short | Named and positional attribute parameters. | §5 |
| 2078 | B12 | Note | LINQ. | §3 |
| **Model** | A1 | Long | Abstract class vs interface vs sealed class, with a program. | §12 |
| Model | B4 | Short | Indexers vs properties. | §8 |
| Model | B5 | Short | async/await and why it matters in web apps. | §16 |
| Model | B14 | Note | File I/O; method hiding vs overriding. | §17, §11 (full answer in §17) |

**Most repeated:** collections/generics (3 years) → lambda (3 years) → attributes, exceptions, delegates/events (2 each).

---

## 7. Hard mock questions

### Q1. Delegates vs events (5 marks)

Given `public event Notify? Paid;` in `FeeAccount`, which of these lines **outside** the class compile? Explain why the event is designed that way.
(a) `account.Paid += SendEmail;` (b) `account.Paid = SendEmail;` (c) `account.Paid.Invoke("hi");` (d) `account.Paid -= SendEmail;`

<details><summary>Answer</summary>

(a) ✅ and (d) ✅. (b) ❌ and (c) ❌: outside the declaring class, an event only allows `+=` and `-=`. This stops one subscriber from wiping out the others with `=`, and stops outside code from raising the event (faking a payment). With a plain public delegate field, all four would compile.
</details>

### Q2. Generic class (5 marks)

Write a generic class `Pair<TFirst, TSecond>` with a constructor, two private fields, two properties and a method `Swap()` that returns a `Pair<TSecond, TFirst>`. Show it used with `int` and `string`.

<details><summary>Answer</summary>

```csharp
public class Pair<TFirst, TSecond>
{
    private TFirst first;
    private TSecond second;

    public Pair(TFirst first, TSecond second)
    {
        this.first = first;
        this.second = second;
    }

    public TFirst First { get { return first; } }
    public TSecond Second { get { return second; } }

    public Pair<TSecond, TFirst> Swap()
    {
        return new Pair<TSecond, TFirst>(second, first);
    }
}

Pair<int, string> p = new Pair<int, string>(21, "Ram");
Pair<string, int> s = p.Swap();
Console.WriteLine(s.First + " " + s.Second);    // Ram 21
```
</details>

### Q3. Output prediction (5 marks)

```csharp
object o = 5;
List<object> items = new List<object>() { 1, "two", 3.0 };
Console.WriteLine(typeof(object).Name);
Console.WriteLine(o.GetType().Name);
foreach (object item in items) Console.Write(item.GetType().Name + " ");
```

<details><summary>Answer</summary>

```
Object
Int32
Int32 String Double
```
`typeof(object)` names the declared type. `GetType()` returns the runtime type of the actual value (the boxed `int` is still `Int32`).
</details>

### Q4. LINQ (5 marks)

Using the `students` list from §3, write **both** query syntax and method syntax for "names of students aged 18 or more, oldest first". Then explain what is printed and why:

```csharp
IEnumerable<Student> adults = students.Where(s => s.Age >= 18);
students.Add(new Student { Id = 4, Name = "Gita", Age = 22 });
Console.WriteLine(adults.Count());
```

<details><summary>Answer</summary>

```csharp
var q1 = from s in students where s.Age >= 18 orderby s.Age descending select s.Name;
var q2 = students.Where(s => s.Age >= 18).OrderByDescending(s => s.Age).Select(s => s.Name);
```
It prints **3** (Ram, Hari, Gita). LINQ uses **deferred execution**: the `Where` runs only when `Count()` enumerates it, after Gita was added. With `.ToList()` on the first line, it would print 2.
</details>

### Q5. Custom exception with a rule (5 marks)

Write `InvalidAgeException`. A method `Register(string name, int age)` throws it when age is below 15 or above 20, with the name and age in the message. Catch it in `Main` and show `finally`. Give three reasons exceptions are handled.

<details><summary>Answer</summary>

```csharp
public class InvalidAgeException : Exception
{
    public InvalidAgeException(string message) : base(message) { }
}

static void Register(string name, int age)
{
    if (age < 15 || age > 20)
    {
        throw new InvalidAgeException(name + " has invalid age " + age);
    }
    Console.WriteLine(name + " registered");
}

try { Register("Hari", 25); }
catch (InvalidAgeException ex) { Console.WriteLine("Error: " + ex.Message); }
finally { Console.WriteLine("Done"); }
```
Reasons: prevent crashes, give a user-friendly message, release resources in `finally`, log errors, keep error handling separate from normal logic.
</details>

### Q6. Attributes (5 marks)

In `[Range(15, 20, ErrorMessage = "Age must be 15–20")]`, identify the positional and named parameters. Then write a custom attribute used as `[Marks("C#", Total = 100)]` (subject required, total optional), and say who reads `[Range]` and when.

<details><summary>Answer</summary>

`15` and `20` are positional (constructor parameters, required, in order). `ErrorMessage` is named (a settable property, optional).

```csharp
[AttributeUsage(AttributeTargets.Property)]
public class MarksAttribute : Attribute
{
    public string Subject { get; }
    public int Total { get; set; } = 100;
    public MarksAttribute(string subject) { Subject = subject; }
}
// usage: [Marks("C#", Total = 100)]
```
`[Range]` is read by **ASP.NET Core** at runtime, using reflection, during model binding/validation. Failures are recorded in `ModelState`; the action decides what to do with `ModelState.IsValid`.
</details>

---

# Part 2: Remaining topics (to be discussed)

Same layout for every topic: **Concepts** (long form first, then shortcuts) → **Questions on this topic** (quick checks, the past questions as exam answers, hard ones). Every code block here was compiled and run on .NET 10 unless it says otherwise; the outputs shown are the real ones.

---

## 8. Classes, constructors, properties, indexers ⏳

> **Exam:** 👍. Model B4 (indexers vs properties). Not asked in a real paper yet, but every other program uses these pieces. Learn: the 5 constructor types, a full property with validation, an indexer, and the property vs indexer table.

### Concepts

#### 8.1 Class, object, field

A **class** is a blueprint; an **object** is one thing built from it with `new`. A **field** is a variable inside the class.

Same as PHP, with three differences:

| PHP / Laravel | C# |
|---|---|
| `$this->name` | `this.name` (or just `name`) |
| `public function __construct(...)` | a method with the **class name** and **no return type** |
| fields can hold anything | every field has a **declared type** |

#### 8.2 Constructors: five types

A **constructor** is a special method with the same name as the class and no return type. It runs automatically when an object is created and sets the starting values.

```csharp
public class Student
{
    // Fields (private data)
    private int age;
    public static int Count;              // static: one copy shared by ALL Student objects
    public static string College;

    // 1. Static constructor: runs once, before the class is first used
    static Student()
    {
        College = "NCC";
        Console.WriteLine("static constructor ran");
    }

    // 2. Default constructor (no parameters)
    public Student()
    {
        Name = "Unknown";
        age = 15;
        Count++;
    }

    // 3. Parameterized constructor
    public Student(string name, int age)
    {
        Name = name;
        Age = age;                         // goes through the property's set (validation)
        Count++;
    }

    // 4. Copy constructor: builds a new object from an existing one
    public Student(Student other)
    {
        Name = other.Name;
        age = other.age;
        Count++;
    }

    public int Id { get; set; }
    public string Name { get; set; }

    public int Age
    {
        get { return age; }
        set
        {
            if (value < 15 || value > 20)
            {
                throw new ArgumentException("Age must be 15-20");
            }
            age = value;
        }
    }

    public bool IsAdult
    {
        get { return age >= 18; }
    }
}
```

```csharp
Console.WriteLine("Main started");
Student a = new Student();
Student b = new Student("Ram", 19);
Student c = new Student(b);
c.Name = "Ram (copy)";
Console.WriteLine(a.Name + " " + a.Age);
Console.WriteLine(b.Name + " " + b.Age + " adult? " + b.IsAdult);
Console.WriteLine(c.Name + " " + c.Age);
Console.WriteLine("Count = " + Student.Count + ", College = " + Student.College);
```

```
Main started
static constructor ran          ← runs once, just before the first Student is made
Unknown 15
Ram 19 adult? True
Ram (copy) 19
Count = 3, College = NCC        ← Count is static: all three objects added to the same copy
```

**5. Private constructor:** nobody outside the class can call `new`. The class hands out its own single object. This is the hand-made version of what `AddSingleton` did for your `StudentService` in Unit 4.

```csharp
public class AppSettings
{
    private static AppSettings? instance;
    public string Theme { get; set; } = "Light";

    private AppSettings() { }                // new AppSettings() outside → compile error

    public static AppSettings GetInstance()
    {
        if (instance == null)
        {
            instance = new AppSettings();
        }
        return instance;
    }
}

AppSettings s1 = AppSettings.GetInstance();
AppSettings s2 = AppSettings.GetInstance();
s1.Theme = "Dark";
Console.WriteLine(s2.Theme + " " + (s1 == s2));   // Dark True  (same object)
```

| Type | Parameters | Runs | Use |
|---|---|---|---|
| Default | none | every `new X()` | safe starting values |
| Parameterized | yes | every `new X(...)` | set values at creation |
| Copy | one object of the same class | every `new X(other)` | clone an object |
| Static | none, no access modifier | **once**, before first use of the class | set static fields |
| Private | any | only from inside the class | singleton, classes with only static members |

**Constructor chaining** 👍: `: this(...)` calls another constructor of the **same** class; `: base(...)` calls the **parent's** constructor (§10).

```csharp
public Student() : this("Unknown", 15) { }      // reuse the parameterized constructor
```

**Laravel link:** `parent::__construct($x)` = `: base(x)`. PHP has no constructor overloading (one `__construct` per class); C# can have many constructors with different parameters.

**Exam line:** *A constructor is a special method with the same name as the class and no return type, called automatically when an object is created, used to initialize its fields.*

#### 8.3 Properties

A **property** looks like a field from outside (`s.Age = 19`) but runs code inside (`get` / `set`). It gives **encapsulation**: the field stays private, and the property controls reading and writing.

- `get` runs when you **read**: `int x = s.Age;`
- `set` runs when you **write**: `s.Age = 19;`. The new value arrives in the hidden keyword **`value`**.

Trace for `b.Age = 25;`:

```
1. set runs with value = 25
2. 25 > 20 → throw ArgumentException("Age must be 15-20")
3. the field age is never changed: it stays 19
```

| Kind | Code | Meaning |
|---|---|---|
| Full property | `get { return age; } set { ... age = value; }` | with a backing field and logic |
| Auto-property | `public int Id { get; set; }` | compiler makes the hidden field |
| Read-only | `get` only (`IsAdult` above) | can be read, not set |
| Write-only 🙂 | `set` only | rare |
| Private set | `public int Id { get; private set; }` | anyone reads, only the class writes |

**Laravel link:** Eloquent accessors/mutators (`getNameAttribute`, `Attribute::make(get:, set:)`) are the same idea; in C# it's built into the language.

**Exam line:** *A property is a class member with get and set accessors that provides controlled access to a private field.*

#### 8.4 Indexers

An **indexer** lets an object be used **like an array**: `room[0]`, `room["Sita"]`. It is written like a property, but its name is always `this` and it takes a parameter.

```csharp
public class Classroom
{
    private List<Student> students = new List<Student>();

    public void Add(Student s)
    {
        students.Add(s);
    }

    // Indexer 1: by position (get and set)
    public Student this[int index]
    {
        get { return students[index]; }
        set { students[index] = value; }
    }

    // Indexer 2: by name (overloaded, read-only)
    public Student? this[string name]
    {
        get
        {
            foreach (Student s in students)
            {
                if (s.Name == name)
                {
                    return s;
                }
            }
            return null;
        }
    }
}

Classroom room = new Classroom();
room.Add(new Student("Ram", 19));
room.Add(new Student("Sita", 17));
Console.WriteLine(room[1].Name);          // Sita        (get of this[int])
room[0] = new Student("Hari", 20);        //             (set of this[int])
Console.WriteLine(room[0].Name);          // Hari
Student? found = room["Sita"];            //             (this[string])
if (found != null)
{
    Console.WriteLine("Found " + found.Name + ", age " + found.Age);   // Found Sita, age 17
}
Console.WriteLine(room["Gita"] == null);  // True
```

You have already used indexers: `list[0]` on a `List<T>` and `ages["Sita"]` on a `Dictionary` are indexers written by Microsoft.

**Laravel link:** PHP's `ArrayAccess` interface (`offsetGet`, `offsetSet`) does the same; Laravel `Collection` implements it, which is why `$collection[0]` works.

#### 8.5 Property vs indexer (Model B4)

| Point | Property | Indexer |
|---|---|---|
| Accessed by | name: `s.Age` | index: `room[0]` |
| Name | its own name | always `this` |
| Parameters | none | at least one |
| Overloading | not possible | possible (`this[int]`, `this[string]`) |
| Static | can be static | always instance |
| `get` / `set` | `get` has no parameters; `set` has `value` | both also receive the index parameter(s) |
| Purpose | one value of the object | treat the object as a collection |

### Shorter syntax

| Long | Short |
|---|---|
| `private int id; public int Id { get { return id; } set { id = value; } }` | `public int Id { get; set; }` |
| `public bool IsAdult { get { return age >= 18; } }` | `public bool IsAdult => age >= 18;` |
| `Student s = new Student(); s.Name = "Ram"; s.Age = 19;` | `Student s = new Student { Name = "Ram", Age = 19 };` (object initializer, used in your `StudentService`) |
| `Student s = new Student();` | `Student s = new();` or `var s = new Student();` |
| set only in the constructor | `public int Id { get; init; }` 🙂 (can be set in an initializer, then never again) |

### Questions on this topic

**Quick checks**

1. When does a static constructor run, and how many times?
   <details><summary>Answer</summary>Once per program, automatically, just before the class is first used (first object created or first static member accessed). It has no access modifier and no parameters.</details>
2. What is `value` inside a `set` accessor?
   <details><summary>Answer</summary>A hidden parameter holding the value being assigned. In <code>s.Age = 25;</code>, <code>value</code> is 25.</details>
3. Why would you make a constructor private?
   <details><summary>Answer</summary>To stop outside code from creating objects with <code>new</code>: for a singleton (the class creates its one object itself) or a class with only static members.</details>
4. Can an indexer be static? Can it be overloaded?
   <details><summary>Answer</summary>Not static (it always works on an object). Yes, overloaded by parameter type or count, e.g. <code>this[int]</code> and <code>this[string]</code>.</details>
5. `Student s = new Student { Name = "Ram" };` Which constructor runs?
   <details><summary>Answer</summary>The parameterless one first; then the <code>Name</code> property's <code>set</code> runs. An object initializer is shorthand for "construct, then set properties".</details>

**Exam-style**

- **Model B4 (5 marks):** Differentiate between indexers and properties with an example.
  <details><summary>Model answer</summary>

  A **property** is a named member with `get`/`set` accessors that gives controlled access to a private field. An **indexer** is a member named `this[...]` that lets an object be indexed like an array.

  | Property | Indexer |
  |---|---|
  | Accessed by name: `obj.Name` | Accessed by index: `obj[0]` |
  | Has its own name | Always named `this` |
  | Takes no parameters | Takes one or more parameters |
  | Can be static | Cannot be static |
  | Cannot be overloaded | Can be overloaded |
  | `get` has no parameters | `get`/`set` also receive the index |

  ```csharp
  public class Week
  {
      private string[] days = new string[7];
      private string title = "";

      public string Title                     // property
      {
          get { return title; }
          set { title = value; }
      }

      public string this[int i]               // indexer
      {
          get { return days[i]; }
          set { days[i] = value; }
      }
  }

  Week w = new Week();
  w.Title = "Week 1";          // property
  w[0] = "Sunday";             // indexer
  Console.WriteLine(w.Title + ": " + w[0]);   // Week 1: Sunday
  ```
  </details>

**Hard**

- **H8.1 Output prediction.**

  ```csharp
  public class Counter
  {
      public static int Total;
      public int Mine;
      static Counter() { Console.WriteLine("static ctor"); Total = 100; }
      public Counter() { Console.WriteLine("instance ctor"); Total++; Mine++; }
  }
  // Main
  Console.WriteLine("start");
  Counter x = new Counter();
  Counter y = new Counter();
  Console.WriteLine(x.Mine + " " + y.Mine + " " + Counter.Total);
  ```
  <details><summary>Answer</summary>

  ```
  start
  static ctor
  instance ctor
  instance ctor
  1 1 102
  ```
  The static constructor runs once, before the first object, and sets `Total = 100`. Each object has its own `Mine` (0 → 1). Both objects add to the one shared `Total` (100 → 102). Same idea as the Unit 4 talk: static = one shared copy, instance = one per object.
  </details>

- **H8.2 Spot the bug.** This compiles. What happens at `b.Age = 5;`?

  ```csharp
  public class Bad
  {
      private int age;
      public int Age
      {
          get { return age; }
          set { Age = value; }
      }
  }
  ```
  <details><summary>Answer</summary>The program crashes with <b>Stack overflow</b>. <code>set</code> assigns to the property <code>Age</code>, which calls <code>set</code> again, forever. It must be <code>age = value;</code> (the field, lower case). The compiler only warns that <code>age</code> is never assigned.</details>

---

## 9. Arrays and strings ⏳

> **Exam:** 🙂. Not asked yet, but in the syllabus. Learn: the three array kinds (single, rectangular, jagged) with one example each, and why strings are immutable (string vs `StringBuilder`).

### Concepts

#### 9.1 Arrays are not PHP arrays

| PHP array | C# array |
|---|---|
| grows and shrinks | **fixed size**, set at creation |
| any mix of types | **one type** (`int[]` holds only ints) |
| list and map in one | only numbered from 0; for a map use `Dictionary<K,V>` |
| `count($a)` | `a.Length` |

For a list that grows, use `List<T>` (§2). Arrays are for a fixed number of items.

#### 9.2 Single-dimensional array

```csharp
int[] marks = new int[3];          // 3 slots, all start as 0
marks[0] = 70;
marks[1] = 85;
marks[2] = 60;
int[] ages = { 19, 17, 20 };       // declare and fill in one line

for (int i = 0; i < marks.Length; i++)
{
    Console.Write(marks[i] + " ");                 // 70 85 60
}
Array.Sort(ages);
Console.WriteLine(string.Join(",", ages));         // 17,19,20
```

`marks[3]` would throw `IndexOutOfRangeException` at run time.

#### 9.3 Rectangular (multi-dimensional) array

A grid: every row has the **same** number of columns. One pair of brackets with a comma: `[,]`.

```csharp
int[,] table = new int[2, 3]
{
    { 1, 2, 3 },
    { 4, 5, 6 }
};
Console.WriteLine(table[1, 2]);                      // 6
Console.WriteLine(table.Length + " " + table.Rank);  // 6 2   (total items, number of dimensions)
for (int r = 0; r < table.GetLength(0); r++)         // GetLength(0) = rows
{
    for (int c = 0; c < table.GetLength(1); c++)     // GetLength(1) = columns
    {
        Console.Write(table[r, c] + " ");
    }
    Console.WriteLine();
}
// 1 2 3
// 4 5 6
```

#### 9.4 Jagged array

An **array of arrays**: each row is its own array and can have a **different** length. Two pairs of brackets: `[][]`.

```csharp
int[][] jagged = new int[3][];          // 3 rows, row sizes not decided yet
jagged[0] = new int[] { 1 };
jagged[1] = new int[] { 2, 3 };
jagged[2] = new int[] { 4, 5, 6 };
for (int r = 0; r < jagged.Length; r++)
{
    Console.WriteLine("Row " + r + " has " + jagged[r].Length + ": " + string.Join(" ", jagged[r]));
}
Console.WriteLine(jagged[2][1]);        // 5
```

```
Row 0 has 1: 1
Row 1 has 2: 2 3
Row 2 has 3: 4 5 6
5
```

| Point | Rectangular `int[,]` | Jagged `int[][]` |
|---|---|---|
| Shape | grid, all rows equal | rows of different lengths |
| Memory | one block | one array per row + an outer array |
| Access | `a[1, 2]` | `a[1][2]` |
| Length | `Length` = all items; `GetLength(d)` per dimension | `a.Length` = rows; `a[r].Length` = that row |
| Example use | a marks table (students × subjects) | each student has a different number of subjects |

#### 9.5 `params` 🙂

```csharp
static int Sum(params int[] numbers)      // any number of ints, received as an array
{
    int total = 0;
    foreach (int n in numbers)
    {
        total += n;
    }
    return total;
}
Console.WriteLine(Sum(1, 2, 3) + " " + Sum());    // 6 0
```

PHP equivalent: `function sum(int ...$numbers)`.

#### 9.6 Strings

`string` (alias of `System.String`) is a **reference type** but behaves like a value: it is **immutable**. Every "change" makes a **new** string; the old one is untouched.

```csharp
string s = "hello";
s.ToUpper();                 // makes "HELLO" and throws it away
Console.WriteLine(s);        // hello
s = s.ToUpper();             // keep the new string
Console.WriteLine(s);        // HELLO
```

Common methods (all return a **new** string or a value):

```csharp
string clean = "  Ram Bahadur  ".Trim();
Console.WriteLine("[" + clean + "] " + clean.Length);   // [Ram Bahadur] 11
Console.WriteLine(clean.ToUpper());                     // RAM BAHADUR
Console.WriteLine(clean.Substring(4));                  // Bahadur
Console.WriteLine(clean.IndexOf("Bahadur"));            // 4
Console.WriteLine(clean.Replace("Ram", "Hari"));        // Hari Bahadur
Console.WriteLine(clean.Contains("Ram"));               // True
string[] parts = "Ram,Sita,Hari".Split(',');
Console.WriteLine(parts.Length + " " + parts[1]);       // 3 Sita
```

| PHP | C# |
|---|---|
| `strlen($s)` | `s.Length` |
| `strtoupper($s)` | `s.ToUpper()` |
| `trim($s)` | `s.Trim()` |
| `explode(',', $s)` | `s.Split(',')` |
| `implode(',', $a)` | `string.Join(",", a)` |
| `str_replace('a', 'b', $s)` | `s.Replace("a", "b")` |
| `"Name: $name"` | `$"Name: {name}"` |
| `.` to join | `+` to join |

`==` on strings compares the **text**, not the reference (unlike other classes).

#### 9.7 String vs StringBuilder

Building a string in a loop with `+` creates a new string every time. `StringBuilder` (in `System.Text`) keeps **one** growing buffer.

```csharp
StringBuilder sb = new StringBuilder();
for (int i = 1; i <= 3; i++)
{
    sb.Append("Student ");
    sb.Append(i);
    sb.Append("; ");
}
Console.WriteLine(sb.ToString());       // Student 1; Student 2; Student 3;
```

| Point | `string` | `StringBuilder` |
|---|---|---|
| Mutable? | no, immutable | yes |
| Each change | new object | same object, changed in place |
| Namespace | `System` | `System.Text` |
| Use for | a few joins, fixed text | many changes, e.g. in a loop |

**Exam line:** *A string is immutable: any operation that changes it returns a new string object. StringBuilder is a mutable alternative for repeated modifications.*

### Shorter syntax

| Long | Short |
|---|---|
| `"Name: " + name + ", Age: " + age` | `$"Name: {name}, Age: {age}"` |
| `string.Format("Name: {0}", name)` | `$"Name: {name}"` |
| `"C:\\data\\students.txt"` | `@"C:\data\students.txt"` (verbatim: `\` is not an escape) |
| `int[] a = new int[] { 1, 2 };` | `int[] a = { 1, 2 };` or `int[] a = [1, 2];` 🙂 (C# 12) |

### Questions on this topic

**Quick checks**

1. What is the size of `new int[5]` and what is inside it?
   <details><summary>Answer</summary>5 slots, fixed; each starts as 0 (the default of <code>int</code>).</details>
2. `int[,] a = new int[3, 4];` What are `a.Length`, `a.Rank`, `a.GetLength(1)`?
   <details><summary>Answer</summary>12, 2, 4.</details>
3. Why is a jagged array called "an array of arrays"?
   <details><summary>Answer</summary>Its outer array holds references to separate inner arrays, and each inner array can have its own length.</details>
4. What does "string is immutable" mean?
   <details><summary>Answer</summary>A string object can't be changed after creation. Methods like <code>ToUpper</code> or <code>Replace</code> return a new string; the original stays the same.</details>

**Exam-style** (not asked yet; the likely shape)

- **Likely short (5 marks):** Differentiate rectangular and jagged arrays with an example. Why is `StringBuilder` preferred over `string` when text is changed many times?
  <details><summary>Model answer</summary>

  A **rectangular array** (`int[,]`) is a grid where every row has the same number of columns, stored as one block and accessed as `a[r, c]`. A **jagged array** (`int[][]`) is an array of arrays; each row is a separate array that can have a different length, accessed as `a[r][c]`.

  ```csharp
  int[,] rect = { { 1, 2, 3 }, { 4, 5, 6 } };          // 2 × 3
  int[][] jag = new int[2][];
  jag[0] = new int[] { 1 };
  jag[1] = new int[] { 2, 3, 4 };
  Console.WriteLine(rect[1, 2] + " " + jag[1][2]);       // 6 4
  ```

  A `string` is immutable, so `s = s + x` inside a loop creates a new string each time (more memory, more copying). `StringBuilder` keeps one mutable buffer and `Append` changes it in place; call `ToString()` once at the end.
  </details>

**Hard**

- **H9.1 Output prediction.**

  ```csharp
  int[][] j = new int[2][];
  j[0] = new int[] { 1, 2, 3 };
  j[1] = j[0];
  j[1][0] = 99;
  string s = "abc";
  string t = s;
  t = t.Replace("a", "z");
  Console.WriteLine(j[0][0] + " " + j.Length + " " + j[1].Length);
  Console.WriteLine(s + " " + t);
  ```
  <details><summary>Answer</summary>

  ```
  99 2 3
  abc zbc
  ```
  `j[1] = j[0]` copies the **reference**: both rows are the same inner array, so changing `j[1][0]` also changes `j[0][0]`. Strings are immutable: `Replace` makes a new string for `t`; `s` still points to `"abc"`.
  </details>

---

## 10. Inheritance and polymorphism ⏳

> **Exam:** ✅. 2081 B10 (EMPLOYEE, ENGINEER, DOCTOR program), 2081 B12 (polymorphism short note). Learn: `: base(...)`, `virtual`/`override`, the two kinds of polymorphism, and the Employee program from a blank page.

### Concepts

#### 10.1 Inheritance

**Inheritance** lets a new class (child, derived) reuse and extend the members of an existing class (parent, base). Written with `:`.

| PHP / Laravel | C# |
|---|---|
| `class Engineer extends Employee` | `class Engineer : Employee` |
| `parent::__construct($id, $name)` | `: base(id, name)` after the constructor header |
| `parent::calculate()` | `base.CalculateSalary()` |
| `protected` | `protected` (same) |
| every method can be overridden | a method can be overridden **only if** the parent marks it `virtual` |
| `final` | `sealed` (§12) |

The last-but-one row is the big difference. In PHP every method is overridable by default; in C# it is the opposite.

**Types of inheritance in C#:**

| Type | Shape | Allowed? |
|---|---|---|
| Single | A → B | ✅ |
| Multilevel | A → B → C | ✅ |
| Hierarchical | A → B, A → C (Employee → Engineer, Doctor) | ✅ |
| Multiple (classes) | B and C → D | ❌ only one base class; use **interfaces** (§12) |

#### 10.2 Constructors and `base`

A child object contains the parent's part, so the **parent constructor runs first**. If the parent has no parameterless constructor, the child **must** call one with `: base(...)`.

```
new Engineer(1, "Ram", 50000, "Software", 10000)
 1. jump to : base(1, "Ram", 50000)  → Employee constructor body runs  → "Employee constructor"
 2. back in Engineer, its body runs                                  → "Engineer constructor"
```

#### 10.3 Polymorphism

**Polymorphism** = "many forms": one name, different behaviour depending on the situation.

| Point | Compile-time (static) | Run-time (dynamic) |
|---|---|---|
| How | method **overloading**, operator overloading | method **overriding** (`virtual` + `override`) |
| Same name with | different parameter lists, same class | same signature, parent and child classes |
| Decided by | the compiler, from the argument types | the CLR, from the **actual object** |
| Also called | early binding | late binding |
| Example | `Add(int, int)` and `Add(double, double)` | `Employee e = new Doctor(); e.CalculateSalary();` runs Doctor's version |

**Overloading** (compile time):

```csharp
public class Calculator
{
    public int Add(int a, int b) { return a + b; }
    public double Add(double a, double b) { return a + b; }
    public int Add(int a, int b, int c) { return a + b + c; }
}

Calculator calc = new Calculator();
Console.WriteLine(calc.Add(2, 3));        // 5
Console.WriteLine(calc.Add(2.5, 3.5));    // 6
Console.WriteLine(calc.Add(1, 2, 3));     // 6
```

A different **return type alone** is not overloading (compile error). PHP has no method overloading at all.

**Operator overloading** 🙂:

```csharp
public class Marks
{
    public int Value;
    public Marks(int value) { Value = value; }
    public static Marks operator +(Marks x, Marks y)
    {
        return new Marks(x.Value + y.Value);
    }
}
Marks total = new Marks(40) + new Marks(35);
Console.WriteLine(total.Value);           // 75
```

**Overriding** (run time) is in the full program below.

#### 10.4 The Employee program (2081 B10)

```csharp
public class Employee
{
    protected int id;
    protected string name;
    protected double basicSalary;

    public Employee(int id, string name, double basicSalary)
    {
        this.id = id;
        this.name = name;
        this.basicSalary = basicSalary;
        Console.WriteLine("Employee constructor");
    }

    public virtual double CalculateSalary()        // virtual: children MAY override
    {
        return basicSalary;
    }

    public virtual void Display()
    {
        Console.WriteLine("ID: " + id + ", Name: " + name);
        Console.WriteLine("Salary: " + CalculateSalary());
    }
}

public class Engineer : Employee
{
    private string specialization;
    private double projectAllowance;

    public Engineer(int id, string name, double basicSalary, string specialization, double projectAllowance)
        : base(id, name, basicSalary)               // parent sets id, name, salary
    {
        this.specialization = specialization;
        this.projectAllowance = projectAllowance;
        Console.WriteLine("Engineer constructor");
    }

    public override double CalculateSalary()
    {
        return basicSalary + projectAllowance;
    }

    public override void Display()
    {
        Console.WriteLine("--- Engineer ---");
        base.Display();                             // reuse the parent's printing
        Console.WriteLine("Specialization: " + specialization);
    }
}

public class Doctor : Employee
{
    private string department;
    private int nightShifts;

    public Doctor(int id, string name, double basicSalary, string department, int nightShifts)
        : base(id, name, basicSalary)
    {
        this.department = department;
        this.nightShifts = nightShifts;
        Console.WriteLine("Doctor constructor");
    }

    public override double CalculateSalary()
    {
        return base.CalculateSalary() + nightShifts * 2000;
    }

    public override void Display()
    {
        Console.WriteLine("--- Doctor ---");
        base.Display();
        Console.WriteLine("Department: " + department);
    }
}

public class Program
{
    static void Main()
    {
        Employee[] staff = new Employee[2];             // parent-type array
        staff[0] = new Engineer(1, "Ram", 50000, "Software", 10000);
        staff[1] = new Doctor(2, "Sita", 60000, "Cardiology", 5);
        foreach (Employee e in staff)
        {
            e.Display();                                // each object runs its own version
        }
    }
}
```

```
Employee constructor
Engineer constructor
Employee constructor
Doctor constructor
--- Engineer ---
ID: 1, Name: Ram
Salary: 60000
Specialization: Software
--- Doctor ---
ID: 2, Name: Sita
Salary: 70000
Department: Cardiology
```

**Trace of `e.Display()` when `e` is the Doctor:**

```
1. e's declared type is Employee, but Display is virtual → look at the real object: Doctor
2. Doctor.Display prints "--- Doctor ---", then calls base.Display (Employee's)
3. Employee.Display calls CalculateSalary() → virtual again → Doctor.CalculateSalary
4. Doctor.CalculateSalary = base (60000) + 5 × 2000 = 70000
```

#### 10.5 Checking the real type: `is` and `as` 👍

```csharp
Employee x = staff[0];
if (x is Engineer)
{
    Engineer eng = (Engineer)x;                      // cast down to reach Engineer members
    Console.WriteLine("x is an Engineer, salary " + eng.CalculateSalary());
}
Doctor? d = x as Doctor;                             // as: null instead of an exception
Console.WriteLine(d == null);                        // True
```

PHP: `$x instanceof Engineer`.

**Exam line:** *Inheritance is the mechanism by which a derived class acquires the members of a base class. Polymorphism is the ability of one method call to behave differently depending on the object; it is achieved at compile time by overloading and at run time by overriding.*

### Shorter syntax

| Long | Short |
|---|---|
| `if (x is Engineer) { Engineer eng = (Engineer)x; ... }` | `if (x is Engineer eng) { ... }` |
| `public override double CalculateSalary() { return basicSalary + projectAllowance; }` | `public override double CalculateSalary() => basicSalary + projectAllowance;` |
| `Employee[] staff = new Employee[2]; staff[0] = ...;` | `Employee[] staff = { new Engineer(...), new Doctor(...) };` |

### Questions on this topic

**Quick checks**

1. Which constructor body runs first, parent or child?
   <details><summary>Answer</summary>The parent's. The child's <code>: base(...)</code> is executed before the child's body.</details>
2. What does `base.Display()` do inside `Doctor.Display()`?
   <details><summary>Answer</summary>Calls the parent's (Employee's) version of the method, so the child can add to it instead of rewriting it.</details>
3. Is `int Add(int a, int b)` and `double Add(int a, int b)` valid overloading?
   <details><summary>Answer</summary>No. Overloads must differ in parameters; a different return type alone is a compile error.</details>
4. Why does C# not allow `class D : B, C` with two classes?
   <details><summary>Answer</summary>Multiple class inheritance is not supported (it avoids the diamond problem). A class can implement many interfaces instead.</details>

**Exam-style**

- **2081 B10 (5 marks):** Create a superclass EMPLOYEE and two subclasses ENGINEER and DOCTOR. Store the common data in the superclass and specific data in each subclass, and display the details. *(Wording shortened; the exact data members may differ in the paper. Keep the shape: common fields in the base, `: base(...)`, overridden method, parent-type array.)*
  <details><summary>Model answer</summary>

  Write the program in §10.4. In the answer, label: (1) `Employee` holds the common fields `id`, `name`, `basicSalary` as `protected`; (2) each subclass calls `: base(id, name, basicSalary)`; (3) `CalculateSalary()` and `Display()` are `virtual` in the base and `override` in the subclasses; (4) `Main` stores both in an `Employee[]` and calls `Display()`, which shows run-time polymorphism. Write the output under the program.

  If the question asks for input from the user, replace the fixed values with:

  ```csharp
  Console.Write("Name: ");
  string name = Console.ReadLine() ?? "";
  Console.Write("Salary: ");
  double salary = double.Parse(Console.ReadLine() ?? "0");
  ```
  </details>

- **2081 B12 (short note, ~2.5–5 marks):** Polymorphism.
  <details><summary>Model answer</summary>

  **Polymorphism** means "many forms": the same method name behaves differently depending on its parameters or on the object that calls it. It lets code be written against a base type and work with any derived type.

  1. **Compile-time polymorphism** (static, early binding): **method overloading**, the same method name with different parameter lists in one class, and **operator overloading**. The compiler picks the method from the argument types.
  2. **Run-time polymorphism** (dynamic, late binding): **method overriding**. The base method is `virtual`, the derived method is `override`; the CLR picks the method from the actual object type.

  ```csharp
  class Shape { public virtual double Area() { return 0; } }
  class Square : Shape
  {
      double s;
      public Square(double s) { this.s = s; }
      public override double Area() { return s * s; }
  }
  Shape sh = new Square(4);
  Console.WriteLine(sh.Area());   // 16 (Square's version, chosen at run time)
  ```

  Advantages: code reuse, extensibility (add a new subclass without changing calling code), cleaner code (one name for one idea).
  </details>

**Hard**

- **H10.1 Spot the bugs.** Find three compile errors.

  ```csharp
  public class Employee
  {
      private string name;
      public Employee(string name) { this.name = name; }
      public double Pay() { return 1000; }
  }
  public class Doctor : Employee
  {
      public Doctor(string name) { }
      public override double Pay() { return 2000 + name.Length; }
  }
  ```
  <details><summary>Answer</summary>

  1. `Doctor(string name)` does not call `: base(name)`. Employee has no parameterless constructor, so this is an error. Fix: `public Doctor(string name) : base(name) { }`.
  2. `override` on `Pay`, but `Employee.Pay` is not `virtual` (error CS0506). Fix: `public virtual double Pay()`.
  3. `name` is `private` in Employee, so Doctor cannot see it. Fix: make it `protected`.
  </details>

---

## 11. Method hiding vs overriding ⏳

> **Exam:** 👍. Model B14 (short note; answered in §17 together with file I/O). Learn: `new` vs `override`, and the rule "hiding follows the **reference** type, overriding follows the **object** type". Output questions on this are common in mocks.

### Concepts

#### 11.1 The two ways a child can "replace" a parent method

```csharp
public class Person
{
    public void Greet()                       // NOT virtual
    {
        Console.WriteLine("Person.Greet");
    }

    public virtual void Introduce()           // virtual
    {
        Console.WriteLine("Person.Introduce");
    }
}

public class Student : Person
{
    public new void Greet()                   // HIDING: a brand-new method with the same name
    {
        Console.WriteLine("Student.Greet");
    }

    public override void Introduce()          // OVERRIDING: replaces the parent's version
    {
        Console.WriteLine("Student.Introduce");
    }
}

Student s = new Student();
Person p = s;                  // the SAME object, seen through a Person reference

s.Greet();                     // Student.Greet
p.Greet();                     // Person.Greet       ← hiding: reference type decides
s.Introduce();                 // Student.Introduce
p.Introduce();                 // Student.Introduce  ← overriding: object type decides
```

**How to remember it (analogy):** the object is a person wearing a uniform. With **overriding**, the person *is* changed: whoever asks, the Student answers. With **hiding**, the Student just has a second name tag; if you look at them through a "Person" window you see the old tag.

**What happens at `p.Greet()`:**

```
1. compiler sees p is declared as Person
2. Greet is not virtual → the call is fixed at compile time to Person.Greet
3. the real object (Student) is never asked
```

**What happens at `p.Introduce()`:**

```
1. compiler sees Introduce is virtual → "decide at run time"
2. at run time the CLR checks the real object: Student
3. Student has override → Student.Introduce runs
```

#### 11.2 Rules

- Without `new`, hiding still happens, but the compiler warns: *CS0108: 'Student.Greet()' hides inherited member 'Person.Greet()'. Use the new keyword if hiding was intended.* `new` just says "I mean it".
- `override` on a method that isn't `virtual`, `abstract` or `override` is an **error** (CS0506).
- `base.Method()` calls the parent's version in both cases.

#### 11.3 Hiding vs overriding table

| Point | Hiding (`new`) | Overriding (`override`) |
|---|---|---|
| Keyword in child | `new` (optional, removes the warning) | `override` (required) |
| Parent method | any method | must be `virtual`, `abstract` or `override` |
| Which method runs | decided by the **reference type** | decided by the **actual object type** |
| Binding | compile time (early) | run time (late) |
| Parent's version through a parent reference | still reachable | replaced |
| Polymorphism | no | yes (run-time polymorphism) |
| Typical use | a child method that happens to clash with a parent name | customise behaviour for each subclass |

**Laravel link:** PHP has no hiding. Every PHP method behaves like `virtual` + `override`: the object type always decides.

**Exam line:** *Method overriding redefines a virtual base method in a derived class with `override`, and the version is chosen at run time by the object's type. Method hiding defines a new method with the same name using `new`; the version is chosen at compile time by the reference type.*

### Questions on this topic

**Quick checks**

1. `Person p = new Student(); p.Greet();` where `Greet` is hidden with `new`. Which runs?
   <details><summary>Answer</summary><code>Person.Greet</code>. Hiding follows the reference type.</details>
2. What happens if you leave out `new` when hiding?
   <details><summary>Answer</summary>It still compiles and still hides; the compiler gives warning CS0108.</details>
3. Can you override a method that is not `virtual`?
   <details><summary>Answer</summary>No: error CS0506. The parent must mark it <code>virtual</code>, <code>abstract</code> or <code>override</code>.</details>

**Exam-style**

- **Model B14 (part):** Method hiding vs overriding. → model answer in **§17** (the same short note also asks for file I/O).

**Hard**

- **H11.1 Output prediction (three levels).**

  ```csharp
  class A { public virtual void M() { Console.WriteLine("A.M"); }
            public virtual void N() { Console.WriteLine("A.N"); } }
  class B : A { public override void M() { Console.WriteLine("B.M"); }
                public new virtual void N() { Console.WriteLine("B.N"); } }
  class C : B { public override void M() { Console.WriteLine("C.M"); }
                public override void N() { Console.WriteLine("C.N"); } }

  A a = new C();
  B b = new C();
  a.M();
  a.N();
  b.N();
  ((A)b).N();
  ```
  <details><summary>Answer</summary>

  ```
  C.M
  A.N
  C.N
  A.N
  ```
  - `M` is one override chain A → B → C, so any reference reaches `C.M`.
  - `B.N` uses `new virtual`: it **starts a new chain**. `C.N` overrides **B's** `N`, not A's.
  - Through an `A` reference, `N` belongs to the A chain, which nobody overrode → `A.N`.
  - Through a `B` reference, `N` belongs to the B chain → overridden by C → `C.N`.
  </details>

---

## 12. Abstract class vs interface vs sealed class ⏳

> **Exam:** ✅. Model A1 (long: the 3-way comparison, when to use each, with a program). The sealed part of 2080 A3 is answered in §13 together with partial. Learn: the 7-row table, and one program that uses all three.

### Concepts

#### 12.1 Abstract class

An **abstract class** is a class marked `abstract` that **cannot be instantiated**. It is a *partly built* base class: it can hold fields, constructors and normal methods (shared code), plus **abstract methods** (no body) that every child **must** override.

```csharp
public abstract class Person
{
    protected string name;

    public Person(string name)                // abstract classes CAN have constructors
    {
        this.name = name;
    }

    public abstract string Role();            // no body: each child MUST override

    public void Welcome()                     // normal method: shared by all children
    {
        Console.WriteLine("Welcome, " + name + " (" + Role() + ")");
    }
}

// Person p = new Person("x");   // error CS0144: Cannot create an instance of the abstract type or interface 'Person'
```

Analogy: a **form template** with some boxes already filled in and some boxes marked "you must fill this".

#### 12.2 Interface

An **interface** is a **contract**: a list of members a class promises to provide. It says *what*, not *how*. A class can implement **many** interfaces.

```csharp
public interface IPrintable
{
    void Print();                             // no body, no access modifier (public by default)
}

public interface IGradable
{
    string Grade();
}
```

- No instance fields, no constructors.
- Members are public by default.
- 🙂 Since C# 8 an interface may contain a **default method body**, but in the exam treat interfaces as "methods without bodies".
- You used one in Unit 4's next step: `IStudentService` with `AddSingleton<IStudentService, StudentService>()`.

#### 12.3 Sealed class

A **sealed class** **cannot be inherited**. It is a finished, final class. You can still create objects from it.

```csharp
public sealed class Topper : Student { ... }
// public class SuperTopper : Topper { }   // error CS0509: cannot derive from sealed type 'Topper'
```

`string` is a sealed class in .NET. A **method** can be sealed too: `public sealed override void Save()` means "this is the last override" (see §13's program).

#### 12.4 One program with all three

```csharp
public class Student : Person, IPrintable, IGradable     // one base class + many interfaces
{
    protected int marks;

    public Student(string name, int marks) : base(name)
    {
        this.marks = marks;
    }

    public override string Role()                         // fills the abstract method
    {
        return "Student";
    }

    public void Print()                                   // fulfils IPrintable
    {
        Console.WriteLine(name + " scored " + marks);
    }

    public virtual string Grade()                         // fulfils IGradable
    {
        if (marks >= 80) { return "A"; }
        if (marks >= 60) { return "B"; }
        return "C";
    }
}

public sealed class Topper : Student                      // end of the line
{
    public Topper(string name, int marks) : base(name, marks) { }

    public override string Grade()
    {
        return "A+";
    }
}

public class Program
{
    static void Main()
    {
        Person p = new Student("Ram", 72);                // abstract type as a reference: OK
        p.Welcome();

        IPrintable[] items = { new Student("Sita", 85), new Topper("Hari", 98) };
        foreach (IPrintable item in items)
        {
            item.Print();
        }

        IGradable g = new Topper("Gita", 99);
        Console.WriteLine(g.Grade());
    }
}
```

```
Welcome, Ram (Student)
Sita scored 85
Hari scored 98
A+
```

(`Person`, `IPrintable` and `IGradable` are the ones from 12.1 and 12.2.)

#### 12.5 The comparison

| Point | Abstract class | Interface | Sealed class |
|---|---|---|---|
| Keyword | `abstract class` | `interface` | `sealed class` |
| Purpose | partial base for **related** classes | contract for **any** classes | stop inheritance |
| Create objects with `new`? | ❌ | ❌ | ✅ |
| Can be inherited? | ✅ (must be, to be useful) | implemented by classes | ❌ |
| Method bodies | abstract (no body) and normal methods | normally none (default bodies since C# 8) | all methods have bodies |
| Fields and constructors | ✅ | ❌ (no instance fields, no constructors) | ✅ |
| Access modifiers on members | any | public by default | any |
| How many per class | one base class only | many | not applicable |
| Use when | classes share code and an "is-a" relation (Student is a Person) | unrelated classes share a capability ("can print") | the class must not be changed or extended (security, design) |

**Laravel link:** PHP has the same three: `abstract class`, `interface` (Laravel's contracts in `Illuminate\Contracts`), and `final class` = `sealed`.

**Exam lines:**
- *An abstract class is a class that cannot be instantiated and may contain abstract methods that derived classes must implement.*
- *An interface is a contract that declares members which implementing classes must define; a class can implement several interfaces.*
- *A sealed class is a class that cannot be inherited.*

### Questions on this topic

**Quick checks**

1. Can an abstract class have a constructor if you can't create it?
   <details><summary>Answer</summary>Yes. It runs when a child object is created (via the child's <code>: base(...)</code>), to set the shared fields.</details>
2. Can you create an object of a sealed class?
   <details><summary>Answer</summary>Yes. Sealed only stops inheritance, not instantiation.</details>
3. A class has `abstract void Pay();` but the class isn't marked `abstract`. What happens?
   <details><summary>Answer</summary>Compile error: a class with an abstract member must itself be abstract.</details>
4. Can a class inherit two abstract classes? Two interfaces?
   <details><summary>Answer</summary>Only one class (abstract or not). Any number of interfaces.</details>

**Exam-style**

- **Model A1 (10 marks):** Differentiate abstract class, interface and sealed class. When would you use each? Write a program that demonstrates all three.
  <details><summary>Model answer</summary>

  1. Write the three definitions (the exam lines above).
  2. Draw the comparison table from 12.5 (at least 7 rows).
  3. **When to use:**
     - **Abstract class:** several related classes share fields and code, but each must supply some behaviour itself (e.g. `Person` with `Welcome()` shared and `Role()` different).
     - **Interface:** unrelated classes need the same capability, or a class needs several "types" (multiple inheritance of type), or you want loose coupling (ASP.NET Core DI: `IStudentService`).
     - **Sealed class:** the class is complete and must not be extended, to protect its behaviour or for security (e.g. `string`), or a small performance gain.
  4. Write the program from 12.4 (with `Person`, `IPrintable`, `IGradable`, `Student`, `Topper`) and its output. Mark with comments where each rule shows: `new Person(...)` is not allowed; `Student` implements two interfaces; deriving from `Topper` gives a compile error.
  </details>

**Hard**

- **H12.1 Design.** A payroll system has `Engineer` and `Doctor` (both employees with a name and salary) and a `Printer` class that can print any of them and also print invoices (which are not employees). Choose abstract class / interface / sealed for each type and justify in one line each.
  <details><summary>Answer</summary>

  - `Employee`: **abstract class**. Engineer and Doctor are related, share `name`, `salary` and display code, and each must define `CalculateSalary()`.
  - `IPrintable`: **interface**. Employees and invoices are unrelated but both "can be printed"; `Printer.Print(IPrintable item)` then accepts both.
  - `Engineer`, `Doctor`: normal classes deriving from `Employee` and implementing `IPrintable`. Mark them **sealed** only if no further specialisation (like `SeniorDoctor`) should ever exist.
  - `Invoice`: a class implementing `IPrintable`; it must not inherit `Employee` (an invoice is not an employee).
  </details>

---

## 13. Partial class (and the need for sealed) ⏳

> **Exam:** ✅. 2082 B10 (use of partial class), 2080 A3 (need for partial and sealed classes; the delegates part is in §1). Learn: 4 uses of partial, 4 rules, a two-file example, and 3 reasons for sealed.

### Concepts

#### 13.1 Partial class

A **partial class** is one class whose code is **split across several files**, each part marked `partial`. At compile time the compiler **merges** the parts into one class. At run time there is only one class.

```csharp
// File 1: Student.Data.cs  (data part, e.g. generated by a tool)
public partial class Student
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Age { get; set; }

    partial void OnNameChanged();          // partial method: declared here
}
```

```csharp
// File 2: Student.Logic.cs  (your hand-written part)
public partial class Student
{
    public void Rename(string newName)
    {
        Name = newName;                     // Name comes from the OTHER file
        OnNameChanged();
    }

    public void Show()
    {
        Console.WriteLine(Id + ": " + Name + " (" + Age + ")");
    }

    partial void OnNameChanged()           // implemented here
    {
        Console.WriteLine("Name changed to " + Name);
    }
}
```

```csharp
// Program.cs
Student s = new Student();
s.Id = 1;
s.Name = "Ram";
s.Age = 19;
s.Show();
s.Rename("Hari");
s.Show();
```

```
1: Ram (19)
Name changed to Hari
1: Hari (19)
```

**What the compiler does:**

```
Student.Data.cs  ─┐
                  ├─► one class Student { Id, Name, Age, Rename, Show, OnNameChanged }
Student.Logic.cs ─┘
```

**Uses (why it's needed):**

1. **Generated code stays separate from your code.** A tool writes one part and can regenerate it without wiping your changes. Examples: the Windows Forms designer (`Form1.Designer.cs`), EF Core scaffolding (`dotnet ef dbcontext scaffold` makes `partial` entity and context classes).
2. **Teamwork:** several developers can work on the same class in different files.
3. **Large classes** can be split by concern (data, validation, logic) and are easier to read.
4. **Source generators** 🙂: features like `[GeneratedRegex]` need a `partial` class so the compiler can add the other half.

**Rules:**

- Every part uses the `partial` keyword and the **same class name**.
- All parts must be in the **same namespace** and the **same assembly** (project).
- Access modifiers must not conflict (all `public`, or one says `public` and the others say nothing).
- If any part is `abstract` or `sealed`, or names a base class, it applies to the whole class.

**Partial method** 🙂: declared in one part, optionally implemented in another. If a `void` partial method with no access modifier is never implemented, the compiler removes the calls. Generated code uses this to offer "hooks" you can fill in.

**Laravel link:** PHP has no partial classes. The closest idea is a **trait** (`use HasFactory;`), but a trait is reusable across classes; a partial class is **one** class in many files.

**Exam line:** *A partial class is a class whose definition is split into two or more files using the `partial` keyword; the compiler combines all parts into a single class.*

#### 13.2 Need for sealed classes and sealed methods

A sealed class (§12.3) cannot be inherited. **Why it's needed:**

1. **Protect behaviour:** no subclass can change how the class works (e.g. a security or payment class).
2. **Design intent:** says clearly "this class is complete; don't extend it".
3. **Security of core types:** `string` is sealed so nobody can make a fake string with changed behaviour.
4. **Performance** 🙂: calls on a sealed type need no virtual look-up, so the JIT can optimise them.

A **sealed method** stops further overriding down the chain:

```csharp
public class Base
{
    public virtual void Save() { Console.WriteLine("Base.Save"); }
}
public class Middle : Base
{
    public sealed override void Save() { Console.WriteLine("Middle.Save"); }   // the last override
}
public class Last : Middle
{
    // public override void Save() { }   // error CS0239: cannot override inherited member 'Middle.Save()' because it is sealed
}

Base b = new Last();
b.Save();                                 // Middle.Save
```

`sealed` on a method is only allowed together with `override`.

| | Partial | Sealed |
|---|---|---|
| Solves | one class too big / partly generated | a class or method must not be extended |
| Effect | many files → one class | blocks `: ThatClass` / blocks `override` |
| Keyword placed on | every part | the class, or an `override` method |

### Questions on this topic

**Quick checks**

1. After compiling, how many classes exist for a class written in 3 partial files?
   <details><summary>Answer</summary>One. The parts are merged at compile time.</details>
2. Can two parts of a partial class be in different projects?
   <details><summary>Answer</summary>No. All parts must be in the same assembly and namespace.</details>
3. Can you put `sealed` on a method that is not an override?
   <details><summary>Answer</summary>No. <code>sealed</code> on a method is only valid as <code>sealed override</code>; it stops further overriding.</details>

**Exam-style**

- **2082 B10 (part, ~2.5 marks):** What is the use of a partial class?
  <details><summary>Model answer</summary>

  A partial class lets one class be defined in several files using the `partial` keyword; the compiler merges them into one class. Uses: (1) keep tool-generated code (Windows Forms designer, EF Core scaffolding) separate from hand-written code so regeneration doesn't overwrite it; (2) several developers can work on one class at once; (3) split a large class into readable files. All parts need the same name, namespace and assembly.

  ```csharp
  // File1.cs
  public partial class Student { public string Name = "Ram"; }
  // File2.cs
  public partial class Student { public void Show() { Console.WriteLine(Name); } }
  ```
  </details>

- **2080 A3 (part, ~5 marks):** Why do we need partial and sealed classes? *(The "how delegates relate to events" part: §1.)*
  <details><summary>Model answer</summary>

  **Partial class:** a class split into several files with `partial`, merged by the compiler.
  Needed because: generated code (designer, EF Core scaffold) stays separate from your own code; teams can work on one class in parallel; large classes are easier to manage. Give the two-file `Student` example from 13.1.

  **Sealed class:** a class marked `sealed` that cannot be inherited.
  Needed because: it protects a finished class from being changed through inheritance; it states the design ("final"); core types like `string` are sealed for safety; the runtime can optimise calls. A `sealed override` method stops further overriding.

  ```csharp
  public sealed class PaymentGateway
  {
      public void Pay(double amount) { Console.WriteLine("Paid " + amount); }
  }
  // class FakeGateway : PaymentGateway { }   // compile error: cannot derive from sealed type
  ```
  </details>

**Hard**

- **H13.1 True or false, with a reason.** (a) A partial class can have one part `public` and another `internal`. (b) If one part says `sealed`, the whole class is sealed. (c) A partial class is a way to get multiple inheritance.
  <details><summary>Answer</summary>

  (a) False: conflicting access modifiers are an error. (b) True: modifiers like `sealed`/`abstract` on any part apply to the whole class. (c) False: all parts form **one** class with at most one base class; partial only splits source files.
  </details>

---

## 14. Struct vs enum ⏳

> **Exam:** 👍. 2078 A1 (struct vs enum, plus exceptions). Learn: the struct vs enum table, one example of each, and the value-type copy behaviour (it's also the base of "struct vs class").

### Concepts

#### 14.1 Value types vs reference types (needed first)

| | Value type | Reference type |
|---|---|---|
| Examples | `int`, `double`, `bool`, **struct**, **enum** | **class**, `string`, arrays, interfaces, delegates |
| Variable holds | the data itself | an address pointing to the data |
| `a = b` copies | the **data** (two independent copies) | the **address** (both point to one object) |
| Can be `null` | no (unless `int?`) | yes |

PHP comparison: PHP arrays behave like value types (copied on assignment); PHP objects behave like reference types.

#### 14.2 Struct

A **struct** is a **value type** that groups related data (and can have methods and constructors). Use it for small, simple data like a point, a colour or a date.

```csharp
public struct Point
{
    public int X;
    public int Y;

    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }

    public void Show()
    {
        Console.WriteLine("(" + X + ", " + Y + ")");
    }
}

public class PointClass               // the same thing as a class, for comparison
{
    public int X;
    public int Y;
}
```

```csharp
Point p1 = new Point(1, 2);
Point p2 = p1;            // copies the VALUES
p2.X = 100;
p1.Show();                // (1, 2)    ← p1 unchanged
p2.Show();                // (100, 2)

PointClass c1 = new PointClass();
c1.X = 1;
PointClass c2 = c1;       // copies the REFERENCE
c2.X = 100;
Console.WriteLine(c1.X);  // 100       ← same object

Point empty = new Point();
empty.Show();             // (0, 0)    ← every field gets its default
```

**Where the value goes:** `p2 = p1` is like photocopying a form: writing on the copy doesn't change the original. `c2 = c1` is like giving someone the same Google Doc link: both edit one document.

**Struct rules:**

- Cannot inherit from another struct or class (and nothing can inherit from a struct); it **can implement interfaces**.
- No `virtual`, `abstract` or `protected` members (no inheritance).
- `new Point()` always exists and sets all fields to defaults. 🙂 Older books say a struct cannot declare its own parameterless constructor; that has been allowed since C# 10.

#### 14.3 Struct vs class 👍 (a likely angle)

| Point | Struct | Class |
|---|---|---|
| Type | value type | reference type |
| Assignment | copies the data | copies the reference |
| Inheritance | none (only interfaces) | single inheritance + interfaces |
| `null` | not allowed | allowed |
| Default | all fields zero/default | `null` |
| Use for | small, short-lived data (Point, Money) | larger objects with identity and behaviour (Student, Employee) |

#### 14.4 Enum

An **enum** (enumeration) is a **value type** that is a set of **named integer constants**. Use it for a fixed list of choices, so you write `Day.Monday` instead of a magic number like `1`.

```csharp
public enum Day
{
    Sunday,      // 0
    Monday,      // 1
    Tuesday      // 2
}

public enum Grade
{
    Fail = 0,
    Pass = 40,
    Distinction = 80
}

public enum Status
{
    Active = 1,
    Graduated,   // 2  (continues from the previous value)
    Dropped      // 3
}
```

```csharp
Day today = Day.Monday;
Console.WriteLine(today);                     // Monday   (prints the NAME)
Console.WriteLine((int)today);                // 1        (cast to get the number)
Day d = (Day)2;
Console.WriteLine(d);                         // Tuesday
Console.WriteLine((int)Grade.Distinction);    // 80
Console.WriteLine(Status.Dropped + " = " + (int)Status.Dropped);   // Dropped = 3

Day parsed = (Day)Enum.Parse(typeof(Day), "Sunday");
Console.WriteLine(parsed == Day.Sunday);      // True

foreach (string n in Enum.GetNames(typeof(Day)))
{
    Console.Write(n + " ");                   // Sunday Monday Tuesday
}

switch (today)
{
    case Day.Sunday:
        Console.WriteLine("Holiday");
        break;
    default:
        Console.WriteLine("Class day");       // Class day
        break;
}
```

- Values start at **0** and go up by 1, unless you assign them.
- The underlying type is `int` by default (can be changed: `enum Small : byte { ... }`).
- 🙂 Trap: `(Day)7` is allowed and prints `7`; C# doesn't check that the number is one of the names.

**Laravel link:** PHP 8.1 enums: `enum Status: int { case Active = 1; }` is a backed enum, like a C# enum. `Status::Active->value` ≈ `(int)Status.Active`. PHP has no struct.

#### 14.5 Struct vs enum (2078 A1)

| Point | Struct | Enum |
|---|---|---|
| Keyword | `struct` | `enum` |
| What it is | a group of related variables of **different types** | a set of **named integer constants** |
| Members | fields, properties, methods, constructors | only named constants |
| Values | set and changed at run time | fixed at compile time |
| Default numbering | not applicable | 0, 1, 2, ... |
| Interfaces | can implement | cannot |
| Example | `struct Point { public int X, Y; }` | `enum Day { Sunday, Monday }` |
| Use for | small data objects | fixed choices (days, status, roles) |
| Common | both are **value types**, stored directly, cannot be inherited |

**Exam lines:**
- *A struct is a user-defined value type that groups related data and methods.*
- *An enum is a value type that defines a set of named integral constants.*

### Shorter syntax

| Long | Short |
|---|---|
| `Enum.Parse(typeof(Day), "Sunday")` with a cast | `Enum.Parse<Day>("Sunday")` |
| `public struct Point { public int X; public int Y; public Point(int x, int y) {...} }` | `public record struct Point(int X, int Y);` 🙂 |

### Questions on this topic

**Quick checks**

1. After `Point b = a; b.X = 5;`, does `a.X` change? What if `Point` were a class?
   <details><summary>Answer</summary>Struct: no, <code>b</code> is a separate copy. Class: yes, both variables point to the same object.</details>
2. `enum Level { Low = 5, Medium, High }`. What is `(int)Level.High`?
   <details><summary>Answer</summary>7. Unassigned members continue from the previous value: 5, 6, 7.</details>
3. Can a struct inherit from a class? Can it implement an interface?
   <details><summary>Answer</summary>No; yes.</details>
4. Why use an enum instead of plain numbers?
   <details><summary>Answer</summary>Readable names, type safety (a <code>Day</code> parameter won't accept a <code>Grade</code> without a cast), and one place to change the list.</details>

**Exam-style**

- **2078 A1 (10 marks):** Differentiate struct and enum. Why do we need to handle exceptions? Give an example with a custom exception.
  <details><summary>Model answer</summary>

  **Part 1: struct vs enum (≈4 marks).** Write the two exam lines, the 14.5 table (at least 6 rows), and a short example of each:

  ```csharp
  struct Point
  {
      public int X, Y;
      public Point(int x, int y) { X = x; Y = y; }
  }
  enum Day { Sunday, Monday, Tuesday }

  Point p = new Point(3, 4);
  Day d = Day.Monday;
  Console.WriteLine(p.X + "," + p.Y + " " + d + "=" + (int)d);   // 3,4 Monday=1
  ```

  **Part 2: why handle exceptions (≈2 marks).** An exception is a run-time error that stops the normal flow. We handle it to: prevent the program from crashing, show a meaningful message instead of a stack trace, release resources (files, connections) in `finally`, log the error, and keep error-handling code separate from normal logic.

  **Part 3: custom exception (≈4 marks).** A class that inherits `Exception` and passes the message to `base(message)`; thrown with `throw`, caught with `try`/`catch`. Use the program from §4 (`InvalidSubjectException`) or §7 Q5 (`InvalidAgeException`) with its output.
  </details>

**Hard**

- **H14.1 Spot the error and predict the output.**

  ```csharp
  static void Move(Point p) { p.X = 50; }

  Point p = new Point(1, 1);
  Move(p);
  Console.WriteLine(p.X);
  List<Point> pts = new List<Point>();
  pts.Add(p);
  pts[0].X = 9;
  ```
  <details><summary>Answer</summary>

  The last line does **not compile**: *CS1612: Cannot modify the return value of 'List&lt;Point&gt;.this[int]' because it is not a variable*. The indexer returns a **copy** of the struct, so changing it would be lost; the compiler blocks it. Fix: `Point t = pts[0]; t.X = 9; pts[0] = t;`.

  Without that line, it prints `1`: `Move` gets a copy of `p`, so the caller's `p` is unchanged. With a class it would print `50`.
  </details>

---

## 15. Lambda expressions in full ⏳

> **Exam:** ✅. 2079 B12 and 2080 B12 (short note), 2082 A1 (define, expression vs statement lambda; the full 2082 A1 answer is in §16). Asked **3 years**. §3 showed the two forms; this section adds where lambdas come from, `Func`/`Action`/`Predicate`, closures and where you meet them in ASP.NET.

### Concepts

#### 15.1 From named method to lambda (the four steps)

A **lambda expression** is an **anonymous function** (a method with no name) written as `parameters => body`, that can be stored in a delegate. `=>` is read "goes to".

The same "square a number" written four ways, oldest to newest:

```csharp
public delegate int Operation(int x);

static int Square(int x)                                   // a named method
{
    return x * x;
}

Operation op1 = new Operation(Square);                     // 1. named method (C# 1)
Operation op2 = delegate (int x) { return x * x; };        // 2. anonymous method (C# 2)
Operation op3 = (int x) => { return x * x; };              // 3. statement lambda (C# 3)
Operation op4 = x => x * x;                                // 4. expression lambda
Console.WriteLine(op1(5) + " " + op2(5) + " " + op3(5) + " " + op4(5));   // 25 25 25 25
```

What changed at each step: drop the method name → drop `delegate` and add `=>` → drop the types (the compiler takes them from `Operation`) → drop `{ return ...; }`.

#### 15.2 Expression lambda vs statement lambda

| Point | Expression lambda | Statement lambda |
|---|---|---|
| Body | a single expression | a block `{ }` of one or more statements |
| `return` | not written; the expression's value is returned | must write `return` (if it returns a value) |
| Braces | none | required |
| Example | `x => x * x` | `x => { int r = x * x; return r; }` |
| Use for | short calculations, LINQ conditions | logic with `if`, loops, local variables |
| 🙂 extra | can become an **expression tree** (EF Core turns `Where(s => s.Age > 18)` into SQL) | cannot |

```csharp
Func<int, string> result = marks =>
{
    if (marks >= 40)
    {
        return "Pass";
    }
    return "Fail";
};
Console.WriteLine(result(35));            // Fail
```

#### 15.3 Parameter forms

| Parameters | Lambda |
|---|---|
| none | `() => "no parameters"` |
| one | `x => x * 2` (brackets optional) |
| two or more | `(a, b) => a + b` |
| with explicit types | `(int a, int b) => a + b` |

#### 15.4 Built-in delegate types: `Func`, `Action`, `Predicate`

You rarely declare your own delegate; .NET has generic ones.

| Type | Takes | Returns | Example |
|---|---|---|---|
| `Func<T1, ..., TResult>` | 0–16 inputs | the **last** type parameter | `Func<int, int, int> add = (a, b) => a + b;` |
| `Action<T1, ...>` | 0–16 inputs | nothing (`void`) | `Action<string> greet = name => Console.WriteLine("Hi " + name);` |
| `Predicate<T>` | one input | `bool` | `Predicate<int> isAdult = age => age >= 18;` |

```csharp
Func<int, int, int> add = (a, b) => a + b;
Action<string> greet = name => Console.WriteLine("Hi " + name);
Predicate<int> isAdult = age => age >= 18;
Func<string> now = () => "no parameters";
Console.WriteLine(add(2, 3));       // 5
greet("Ram");                       // Hi Ram
Console.WriteLine(isAdult(17));     // False
Console.WriteLine(now());           // no parameters
```

**Reading `Func<int, string>`:** "takes an `int`, gives back a `string`". The last type is always the return type.

#### 15.5 Closures (capturing variables)

A lambda can use variables from the method around it. It **captures the variable itself, not a copy of its value**, and keeps it alive.

```csharp
static Func<int> MakeCounter()
{
    int count = 0;                    // a local variable
    Func<int> next = () =>
    {
        count++;                      // the lambda CAPTURES count
        return count;
    };
    return next;                      // count lives on inside the lambda
}

Func<int> counterA = MakeCounter();
Func<int> counterB = MakeCounter();
Console.WriteLine(counterA() + " " + counterA() + " " + counterA() + " " + counterB());   // 1 2 3 1
```

Each call of `MakeCounter` makes a **new** `count`, so `counterB` starts again from 1.

Because the variable (not the value) is captured, a later change is seen:

```csharp
int factor = 10;
Func<int, int> times = x => x * factor;
factor = 20;
Console.WriteLine(times(2));      // 40, not 20
```

**Laravel link:** PHP closures copy values unless you write `use (&$count)`; arrow functions `fn($x) => $x * $factor` capture by value. C# lambdas always capture **by reference** (the variable itself).

#### 15.6 Where you meet lambdas

```csharp
List<Student> students = new List<Student>()
{
    new Student { Id = 1, Name = "Ram", Age = 19 },
    new Student { Id = 2, Name = "Sita", Age = 17 },
    new Student { Id = 3, Name = "Hari", Age = 20 }
};

Student? s = students.Find(st => st.Id == 2);      // your StudentService.GetById
if (s != null)
{
    Console.WriteLine(s.Name);                     // Sita
}
int removed = students.RemoveAll(st => st.Age < 18);
Console.WriteLine(removed + " removed, " + students.Count + " left");   // 1 removed, 2 left
students.ForEach(st => Console.Write(st.Name + " "));                  // Ram Hari
Console.WriteLine(string.Join(",", students.Where(st => st.Age > 19).Select(st => st.Name)));   // Hari

EventHandler? saved = null;
saved += (sender, e) => Console.WriteLine("Saved!");                   // event handler
saved?.Invoke(null, EventArgs.Empty);                                   // Saved!
```

| Place | Example |
|---|---|
| `List<T>` methods | `Find`, `FindAll`, `RemoveAll`, `Exists`, `ForEach` |
| LINQ | `Where(s => s.Age > 18)`, `OrderBy(s => s.Name)` |
| Events | `button.Click += (sender, e) => { ... };` |
| ASP.NET Core minimal API | `app.MapGet("/hello", () => "Hello");` |
| ASP.NET Core options | `builder.Services.AddDbContext<AppDb>(options => options.UseSqlServer(...));` |
| Tasks | `Task.Run(() => DoWork());` |

**Exam line:** *A lambda expression is an anonymous function written with the `=>` operator, which can be assigned to a delegate or expression tree type and is commonly used with LINQ, events and callbacks.*

### Questions on this topic

**Quick checks**

1. Convert `static bool IsPass(int m) { return m >= 40; }` into an expression lambda stored in the right built-in delegate.
   <details><summary>Answer</summary><code>Func&lt;int, bool&gt; isPass = m =&gt; m &gt;= 40;</code> or <code>Predicate&lt;int&gt; isPass = m =&gt; m &gt;= 40;</code></details>
2. In `Func<string, int, bool>`, what are the inputs and the output?
   <details><summary>Answer</summary>Inputs: <code>string</code>, <code>int</code>. Output: <code>bool</code> (the last one).</details>
3. Which delegate type fits a lambda that prints a message and returns nothing?
   <details><summary>Answer</summary><code>Action&lt;string&gt;</code>.</details>
4. Does a lambda capture the value of an outside variable or the variable itself?
   <details><summary>Answer</summary>The variable itself, so later changes are seen and the lambda can change it.</details>

**Exam-style**

- **2079 B12 / 2080 B12 (short note, ~2.5–5 marks):** Lambda expression.
  <details><summary>Model answer</summary>

  A **lambda expression** is an anonymous function written with the lambda operator `=>` (read "goes to"): input parameters on the left, the body on the right. It can be assigned to a delegate (`Func`, `Action`, `Predicate`, or a custom delegate) and is widely used with LINQ, events and callbacks.

  **Syntax:** `(parameters) => expression` or `(parameters) => { statements; }`

  **Types:**
  1. **Expression lambda:** one expression, its value is returned automatically: `Func<int, int> square = x => x * x;`
  2. **Statement lambda:** a block with braces and an explicit `return`:
     ```csharp
     Func<int, int, int> max = (a, b) =>
     {
         if (a > b) { return a; }
         return b;
     };
     ```

  **Example with LINQ:**
  ```csharp
  List<int> marks = new List<int>() { 35, 72, 90, 40 };
  List<int> passed = marks.Where(m => m >= 40).ToList();   // 72, 90, 40
  ```

  **Advantages:** less code than a named method, defined where it is used, can capture outer variables (closures), and makes LINQ readable.
  </details>

- **2082 A1 (part):** Define lambda expression; expression vs statement lambda. → full answer (with the async part) in **§16**.

**Hard**

- **H15.1 Output prediction.**

  ```csharp
  int total = 0;
  Action<int> add = n => total += n;
  Func<int, int> twice = n => { add(n); add(n); return total; };
  add(5);
  Console.WriteLine(twice(3));
  Console.WriteLine(total);
  ```
  <details><summary>Answer</summary>

  ```
  11
  11
  ```
  `add(5)` → total 5. `twice(3)` calls `add(3)` twice → 8, 11, and returns 11. Both lambdas share the same captured `total`, so it's 11 afterwards too.
  </details>

- **H15.2 Pick the delegate.** Give a type for each, or say why it doesn't compile: (a) `var f = x => x * 2;` (b) `? g = () => Console.WriteLine("hi");` (c) `? h = (string s) => s.Length > 3;`
  <details><summary>Answer</summary>

  (a) Doesn't compile: `x` has no type, so the compiler can't infer a delegate. Write `Func<int, int> f = x => x * 2;` (or `var f = (int x) => x * 2;` 🙂 since C# 10). (b) `Action`. (c) `Func<string, bool>` or `Predicate<string>`.
  </details>

---

## 16. Async and await ⏳

> **Exam:** ✅. 2082 A1 (read a file asynchronously, benefits of async/await; the full answer with the lambda part is here), Model B5 (async/await pattern and why it matters in web apps). Learn: what `Task`, `async` and `await` each do, the async file-read program with `try`/`catch`, 4 benefits, and the web-server thread story.

### Concepts

#### 16.1 The problem: waiting

Reading a file, calling a database or an API is **I/O**: the CPU sends a request and then **waits** for the disk or network.

**Analogy (restaurant):**
- **Synchronous waiter:** takes your order, stands at the kitchen door until the food is ready, then serves the next table. Everyone else waits.
- **Asynchronous waiter:** gives the order to the kitchen, serves other tables, and comes back when the kitchen rings the bell.

The waiter is a **thread**. `await` is "give the order to the kitchen and go serve others".

**PHP/Laravel link:** in PHP-FPM each request has its own worker process; when it calls the database, that worker **sits blocked** until the result returns. Many slow requests → all workers busy → new visitors wait. ASP.NET Core with `async` **gives the thread back** during the wait, so a few threads can serve many requests.

#### 16.2 The three pieces

| Piece | What it is |
|---|---|
| `Task` | an object representing work that will finish later (like a PHP promise / an order ticket). `Task` = no result, `Task<T>` = a result of type `T` later |
| `async` | a modifier on a method: "this method contains `await`". It makes the method return a `Task` |
| `await` | "wait for this task **without blocking the thread**; continue from here when it's done, and give me its result" |

Rules:
- An `async` method returns `Task`, `Task<T>`, or `void` (**only** for event handlers).
- `await` can only be used inside an `async` method.
- Name async methods with the `Async` suffix: `ReadFileAsync`.
- An `async` method runs **synchronously until its first `await`** on unfinished work.

#### 16.3 Reading a file asynchronously (2082 A1)

```csharp
public class Program
{
    // 1. Read the whole file
    static async Task<string> ReadFileAsync(string path)
    {
        using (StreamReader reader = new StreamReader(path))
        {
            string content = await reader.ReadToEndAsync();
            return content;                         // a string, wrapped in Task<string> automatically
        }
    }

    // 2. Read line by line
    static async Task<int> CountLinesAsync(string path)
    {
        int count = 0;
        using (StreamReader reader = new StreamReader(path))
        {
            string? line = await reader.ReadLineAsync();
            while (line != null)
            {
                count++;
                Console.WriteLine("Line " + count + ": " + line);
                line = await reader.ReadLineAsync();
            }
        }
        return count;
    }

    static async Task Main()                         // Main can be async too
    {
        await File.WriteAllTextAsync("students.txt", "1,Ram,19\n2,Sita,17\n3,Hari,20\n");

        try
        {
            string text = await ReadFileAsync("students.txt");
            Console.WriteLine("Read " + text.Length + " characters");
            int lines = await CountLinesAsync("students.txt");
            Console.WriteLine("Total lines: " + lines);
            string missing = await ReadFileAsync("nofile.txt");
        }
        catch (FileNotFoundException ex)
        {
            Console.WriteLine("Error: file not found: " + ex.FileName);
        }
    }
}
```

```
Read 29 characters
Line 1: 1,Ram,19
Line 2: 2,Sita,17
Line 3: 3,Hari,20
Total lines: 3
Error: file not found: <full path>/nofile.txt
```

**Step by step for `string text = await ReadFileAsync("students.txt");`:**

```
1. Main calls ReadFileAsync → it opens the file and calls ReadToEndAsync (disk read starts)
2. the read isn't finished → ReadFileAsync returns an unfinished Task<string> to Main
3. Main hits await on that task → Main pauses too; the THREAD is free for other work
4. disk finishes → ReadFileAsync continues after its await, returns content
5. the Task<string> completes → Main continues; text gets the string (not the Task)
```

The `try`/`catch` works normally: the exception from the missing file is thrown at the `await`.

#### 16.4 Order of execution (trace)

```csharp
static async Task PrintLaterAsync()
{
    Console.WriteLine("B");
    await Task.Delay(300);         // a 300 ms "wait" that doesn't block
    Console.WriteLine("D");
}

Console.WriteLine("A");
Task t = PrintLaterAsync();        // runs until its first await, then returns
Console.WriteLine("C");
await t;
Console.WriteLine("E");
// A B C D E
```

`B` prints before `C` because the async method runs synchronously up to its first `await`.

#### 16.5 One after another vs at the same time 👍

```csharp
static async Task<string> MakeTeaAsync()
{
    Console.WriteLine("Tea: start boiling");
    await Task.Delay(1000);
    Console.WriteLine("Tea: ready");
    return "tea";
}
static async Task<string> MakeToastAsync()
{
    Console.WriteLine("Toast: start");
    await Task.Delay(500);
    Console.WriteLine("Toast: ready");
    return "toast";
}

// one after another: about 1.5 s
string a = await MakeTeaAsync();
string b = await MakeToastAsync();

// both at once: about 1 s (the longest one)
Task<string> teaTask = MakeTeaAsync();       // start both first
Task<string> toastTask = MakeToastAsync();
string[] both = await Task.WhenAll(teaTask, toastTask);
Console.WriteLine(string.Join(" + ", both)); // tea + toast
```

Measured on our run: ≈1.5 s for the first, ≈1 s for `WhenAll`; the `WhenAll` version printed `Tea: start boiling`, `Toast: start`, `Toast: ready`, `Tea: ready` (both started before either finished).

#### 16.6 In ASP.NET Core (Model B5)

```csharp
public class ReportController : Controller
{
    // Synchronous: the thread is blocked while the disk works
    public IActionResult ExportSync()
    {
        string text = System.IO.File.ReadAllText("students.csv");
        return Content(text);
    }

    // Asynchronous: the thread goes back to the pool while the disk works
    public async Task<IActionResult> Export()
    {
        if (!System.IO.File.Exists("students.csv"))
        {
            return NotFound();
        }
        string text = await System.IO.File.ReadAllTextAsync("students.csv");
        return Content(text);
    }
}
```

Note `System.IO.File`: inside a controller, plain `File` means the controller's `File(...)` result method (error CS0119).

With EF Core (Unit 5) you'll write `await _db.Students.ToListAsync()` the same way. <!-- not run: needs a database; shown for shape only -->

**Why it matters in web apps:**

```
Server has a pool of, say, 4 threads. 100 requests arrive, each waits 200 ms on the database.
Sync:  each thread is stuck 200 ms per request → only 4 requests in progress at a time.
Async: during the 200 ms the thread returns to the pool → it starts other requests;
       when the DB answers, any free thread continues the request.
```

#### 16.7 Benefits of async/await

1. **Responsiveness:** a desktop/mobile UI doesn't freeze while it loads data.
2. **Scalability:** a web server's threads aren't blocked during I/O, so it serves more requests with the same hardware.
3. **Readable code:** looks like normal top-to-bottom code, no callbacks.
4. **Normal error handling:** exceptions come out at `await`, so `try`/`catch`/`finally` work as usual.
5. **Concurrency made easy:** start several tasks and `await Task.WhenAll(...)`.
6. **Efficient resources:** fewer threads needed, less memory.

#### 16.8 Mistakes to avoid 👍

| Mistake | Why it's bad | Do instead |
|---|---|---|
| `task.Result` or `task.Wait()` | blocks the thread (the very thing async avoids); can deadlock in some UI apps | `await task` |
| `async void` method (not an event handler) | the caller can't await it or catch its exceptions | `async Task` |
| calling `SaveAsync();` without `await` | the work may not finish before you continue; exceptions are lost; compiler warns (CS4014) | `await SaveAsync();` |
| `async` for CPU-heavy maths | async helps with **waiting**, not with calculating | normal code (or `Task.Run` for a UI app) |

**Exam line:** *`async` marks a method that contains `await` and returns a `Task`; `await` suspends the method until the awaited task completes, without blocking the thread, and then resumes it with the result.*

### Shorter syntax

| Long | Short |
|---|---|
| `using (StreamReader r = new StreamReader(p)) { return await r.ReadToEndAsync(); }` | `return await File.ReadAllTextAsync(p);` |
| `using (StreamReader r = new StreamReader(p)) { ... }` | `using StreamReader r = new StreamReader(p);` (disposed at the end of the method) |
| `Task<string> t = ReadFileAsync(p); string s = await t;` | `string s = await ReadFileAsync(p);` |

### Questions on this topic

**Quick checks**

1. What does an `async Task<int>` method actually `return` in its body: an `int` or a `Task<int>`?
   <details><summary>Answer</summary>An <code>int</code>. The compiler wraps it in the <code>Task&lt;int&gt;</code> the caller receives.</details>
2. Does `await` block the thread?
   <details><summary>Answer</summary>No. It pauses the method, frees the thread, and resumes the method when the task finishes.</details>
3. When is `async void` acceptable?
   <details><summary>Answer</summary>Only for event handlers (e.g. a button click), because their delegate type requires <code>void</code>.</details>
4. Why does async make a web server handle more requests but not make one request faster?
   <details><summary>Answer</summary>The request still waits the same time for the disk/database; what changes is that the thread is free to work on other requests during that wait.</details>

**Exam-style**

- **2082 A1 (10 marks):** Define lambda expression. Differentiate expression lambda and statement lambda. Write a program to read a file asynchronously. What are the benefits of async/await?
  <details><summary>Model answer</summary>

  **(a) Lambda expression (≈2 marks).** An anonymous function written with `=>`, parameters on the left and body on the right, assignable to a delegate such as `Func`/`Action`. Example: `Func<int, int> square = x => x * x;` Used with LINQ, events and callbacks.

  **(b) Expression vs statement lambda (≈2 marks).** Use the table in §15.2 (body, `return`, braces, example, use) with one example each:
  ```csharp
  Func<int, int> square = x => x * x;                          // expression lambda
  Func<int, int, int> max = (a, b) => { if (a > b) { return a; } return b; };   // statement lambda
  ```

  **(c) Program (≈4 marks).** Write the `ReadFileAsync` + `async Task Main` program from §16.3 (the line-by-line method is optional). Point out: `async` on the method, return type `Task<string>`, `await reader.ReadToEndAsync()`, `using` to close the file, `try`/`catch (FileNotFoundException)`. Give the output.

  **(d) Benefits (≈2 marks).** Any four from §16.7: responsiveness, scalability (threads freed during I/O), readable sequential code, normal `try`/`catch`, easy concurrency with `Task.WhenAll`, fewer threads.
  </details>

- **Model B5 (5 marks):** Explain the async/await pattern. Why is it important in web applications?
  <details><summary>Model answer</summary>

  **Pattern:** a method is marked `async` and returns `Task` or `Task<T>`. Inside, long I/O operations are called with their `...Async` versions and `await`ed. At an `await` on unfinished work, the method is suspended and the thread is returned to the caller/thread pool; when the work completes, the method resumes after the `await` with the result.

  ```csharp
  public async Task<IActionResult> Export()
  {
      string text = await System.IO.File.ReadAllTextAsync("students.csv");
      return Content(text);
  }
  ```

  **Importance in web apps:**
  1. ASP.NET Core serves requests with a limited **thread pool**. A synchronous action holds its thread while waiting for the database, file or API.
  2. With `await`, the thread goes back to the pool during the wait and serves other requests → **more requests with the same threads (scalability)**.
  3. Under heavy load, sync code can use up all threads (thread-pool starvation) and requests queue; async avoids this.
  4. Several independent calls can run concurrently with `Task.WhenAll`, so one request finishes sooner.
  5. Code stays readable and errors are handled with `try`/`catch`.
  </details>

**Hard**

- **H16.1 Spot the problems.**

  ```csharp
  private async void SaveStudent(Student s)
  {
      await System.IO.File.AppendAllTextAsync("students.csv", s.Name + "\n");
  }

  public IActionResult Create(Student s)
  {
      SaveStudent(s);
      string all = System.IO.File.ReadAllTextAsync("students.csv").Result;
      return Content(all);
  }
  ```
  <details><summary>Answer</summary>

  1. `async void`: the caller can't await it, so `Create` continues before the line is written, and any exception is lost (it can crash the process). Make it `async Task SaveStudentAsync(...)`.
  2. `SaveStudent(s);` isn't awaited, so the file may be read before the new line is in it.
  3. `.Result` blocks the request thread, which throws away the benefit of async.

  Fixed:
  ```csharp
  private async Task SaveStudentAsync(Student s)
  {
      await System.IO.File.AppendAllTextAsync("students.csv", s.Name + "\n");
  }

  public async Task<IActionResult> Create(Student s)
  {
      await SaveStudentAsync(s);
      string all = await System.IO.File.ReadAllTextAsync("students.csv");
      return Content(all);
  }
  ```
  </details>

- **H16.2 Output and time.** What is printed, and about how long does it take?

  ```csharp
  static async Task<int> WaitAsync(int ms)
  {
      await Task.Delay(ms);
      Console.WriteLine("done " + ms);
      return ms;
  }
  Task<int> a = WaitAsync(300);
  Task<int> b = WaitAsync(100);
  int[] r = await Task.WhenAll(a, b);
  Console.WriteLine(r[0] + r[1]);
  ```
  <details><summary>Answer</summary>

  ```
  done 100
  done 300
  400
  ```
  About **300 ms**: both tasks start before anything is awaited, so they wait at the same time. `done 100` prints first because it finishes first. `WhenAll` returns the results **in the order the tasks were passed** (`a`, `b`), so `r[0] = 300`, `r[1] = 100`, sum 400.
  </details>

---

## 17. File I/O ⏳

> **Exam:** 🙂. Model B14 (short note on file I/O, together with method hiding vs overriding). Learn: the `File` one-liners, `StreamWriter`/`StreamReader` with `using`, and a 10-line write-then-read program.

### Concepts

#### 17.1 `System.IO` at a glance

| Class | Use | PHP equivalent |
|---|---|---|
| `File` (static) | one-line read/write/append/delete/exists | `file_get_contents`, `file_put_contents`, `file_exists`, `unlink` |
| `StreamWriter` | write text step by step | `fopen(..., 'w')` + `fwrite` |
| `StreamReader` | read text step by step (line by line) | `fopen(..., 'r')` + `fgets` |
| `FileStream` 🙂 | read/write raw **bytes** | `fopen(..., 'wb')` |
| `Directory` | create/list/delete folders | `mkdir`, `scandir` |
| `Path` | join and split paths safely | `pathinfo`, `DIRECTORY_SEPARATOR` |

**Stream** = a flow of data between the program and a file (or network), read or written in order, like water through a pipe.

#### 17.2 `File`: the one-liners

```csharp
File.WriteAllText("note.txt", "Hello\n");          // create or overwrite
File.AppendAllText("note.txt", "World\n");         // add to the end
string all = File.ReadAllText("note.txt");         // whole file as one string
Console.Write(all);                                // Hello
                                                   // World
string[] lines = File.ReadAllLines("note.txt");    // one string per line
Console.WriteLine(lines.Length + " lines, exists: " + File.Exists("note.txt"));   // 2 lines, exists: True
```

#### 17.3 `StreamWriter` / `StreamReader` with `using`

A file is an **unmanaged resource**: it must be **closed**. `using` calls `Dispose()` (which closes the file) at the closing brace, **even if an exception happens**. It's a short form of `try { ... } finally { writer.Dispose(); }`.

Saving and loading the Student list (this is how your Unit 4 app could keep students **after a restart**, which the singleton can't):

```csharp
public class StudentFileStore
{
    private string path;

    public StudentFileStore(string path)
    {
        this.path = path;
    }

    public void Save(List<Student> students)
    {
        using (StreamWriter writer = new StreamWriter(path))     // creates or overwrites
        {
            foreach (Student s in students)
            {
                writer.WriteLine(s.Id + "," + s.Name + "," + s.Age);
            }
        }                                                         // file closed here
    }

    public List<Student> Load()
    {
        List<Student> result = new List<Student>();
        if (!File.Exists(path))
        {
            return result;
        }
        using (StreamReader reader = new StreamReader(path))
        {
            string? line;
            while ((line = reader.ReadLine()) != null)            // null = end of file
            {
                string[] parts = line.Split(',');
                Student s = new Student();
                s.Id = int.Parse(parts[0]);
                s.Name = parts[1];
                s.Age = int.Parse(parts[2]);
                result.Add(s);
            }
        }
        return result;
    }
}

StudentFileStore store = new StudentFileStore("students.csv");
List<Student> list = new List<Student>()
{
    new Student { Id = 1, Name = "Ram", Age = 19 },
    new Student { Id = 2, Name = "Sita", Age = 17 }
};
store.Save(list);
foreach (Student s in store.Load())
{
    Console.WriteLine(s.Id + " " + s.Name + " " + s.Age);
}
// 1 Ram 19
// 2 Sita 17
```

**`while ((line = reader.ReadLine()) != null)` step by step:** read one line into `line` → compare it with `null` → if not null, run the body → repeat. At the end of the file `ReadLine()` returns `null` and the loop stops.

**Append instead of overwrite:** `new StreamWriter("log.txt", true)`: the second argument `true` means append.

#### 17.4 `FileStream`, `Directory`, `Path` 🙂

```csharp
using (FileStream fs = new FileStream("bytes.bin", FileMode.Create, FileAccess.Write))
{
    byte[] data = { 65, 66, 67 };
    fs.Write(data, 0, data.Length);
}
Console.WriteLine(File.ReadAllText("bytes.bin"));          // ABC  (65, 66, 67 are A, B, C)

string folder = Path.Combine("data", "2082");              // data/2082 on Linux, data\2082 on Windows
Directory.CreateDirectory(folder);
Console.WriteLine(Path.Combine(folder, "students.csv"));   // data/2082/students.csv
Console.WriteLine(Path.GetExtension("students.csv"));      // .csv
```

#### 17.5 Errors

| Exception | When |
|---|---|
| `FileNotFoundException` | reading a file that doesn't exist |
| `DirectoryNotFoundException` | the folder in the path doesn't exist |
| `UnauthorizedAccessException` | no permission |
| `IOException` | general I/O problem (parent of the first two), e.g. file locked |

```csharp
try
{
    string x = File.ReadAllText("missing.txt");
}
catch (FileNotFoundException)
{
    Console.WriteLine("missing.txt not found");
}
```

Async versions exist for all of these (`ReadAllTextAsync`, `ReadLineAsync`, `WriteLineAsync`): see §16.

**Exam line:** *File I/O in .NET is done with the System.IO namespace: the static `File` class for simple whole-file operations, and `StreamReader`/`StreamWriter` (or `FileStream` for bytes) for reading and writing data as a stream.*

### Shorter syntax

| Long | Short |
|---|---|
| `using (StreamWriter w = new StreamWriter(p)) { ... }` | `using StreamWriter w = new StreamWriter(p);` (closed at the end of the method) |
| a `StreamReader` loop to get all lines | `string[] lines = File.ReadAllLines(p);` |
| `foreach` + `writer.WriteLine(...)` | `File.WriteAllLines(p, list.Select(s => s.Id + "," + s.Name + "," + s.Age));` |

### Questions on this topic

**Quick checks**

1. What's the difference between `File.WriteAllText` and `File.AppendAllText`?
   <details><summary>Answer</summary><code>WriteAllText</code> creates or overwrites the file; <code>AppendAllText</code> adds to the end (creating it if needed).</details>
2. Why wrap a `StreamWriter` in `using`?
   <details><summary>Answer</summary>So <code>Dispose()</code> runs at the end of the block (even on an exception), which flushes the data and closes the file. Without it, data may not be written and the file stays locked.</details>
3. What does `ReadLine()` return at the end of the file?
   <details><summary>Answer</summary><code>null</code>.</details>

**Exam-style**

- **Model B14 (short note, 5 marks):** (a) File I/O. (b) Method hiding vs method overriding.
  <details><summary>Model answer</summary>

  **(a) File I/O.** File input/output means reading data from and writing data to files on disk. .NET provides it in `System.IO`:
  - `File`: static methods for whole-file work: `WriteAllText`, `AppendAllText`, `ReadAllText`, `ReadAllLines`, `Exists`, `Delete`.
  - `StreamWriter` / `StreamReader`: write and read text through a stream, line by line.
  - `FileStream`: read and write bytes; `Directory` and `Path` for folders and paths.
  Files must be closed after use: wrap the stream in `using`. Handle `FileNotFoundException`/`IOException` with `try`/`catch`.

  ```csharp
  using (StreamWriter sw = new StreamWriter("a.txt"))
  {
      sw.WriteLine("Hello");
  }
  using (StreamReader sr = new StreamReader("a.txt"))
  {
      Console.WriteLine(sr.ReadToEnd());      // Hello
  }
  ```

  **(b) Method hiding vs overriding.** Overriding: base method `virtual`, derived method `override`; the version is chosen at **run time** by the **object** type. Hiding: derived method marked `new`; the version is chosen at **compile time** by the **reference** type. Give the table from §11.3 (4–5 rows) and the `Person`/`Student` example from §11.1 with its output (`Person.Greet` vs `Student.Introduce` through a `Person` reference).
  </details>

**Hard**

- **H17.1 Spot the bug.** The file is empty after this runs. Why?

  ```csharp
  StreamWriter w = new StreamWriter("log.txt");
  w.WriteLine("Student added");
  // program ends here
  ```
  <details><summary>Answer</summary><code>StreamWriter</code> buffers text in memory and writes it to disk on <code>Flush()</code> / <code>Dispose()</code>. Without <code>using</code> (or <code>w.Close()</code>), the buffer may never be written. Fix: <code>using (StreamWriter w = new StreamWriter("log.txt")) { w.WriteLine("Student added"); }</code>.</details>
