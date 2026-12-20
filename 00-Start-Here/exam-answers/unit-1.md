# Unit 1 (C# language preliminaries): exam answers only

No concepts here, only **what to write**. Every Unit 1 question from 2078–2082 plus the model paper, with the answer ready to reproduce. For explanations, see [Unit 1 notes](../../Unit-1-CSharp-Basics/9-hands-on-notes.md).

**Priority:** 🔴 asked 3+ times · 🟠 asked twice · 🟢 asked once or only in the model paper.

---

## How to score from this unit

- **Long slot A1 is almost always C#.** It was Unit 1 in 2078, 2079 (part), 2081 and 2082; in 2080 C# moved to A3. Expect **one long C# question** made of 2–3 parts.
- **Most-asked topics:** collections vs generics 🔴 (79, 80, 81), lambda 🔴 (79, 80, 82), custom exception 🟠 (78, 81), attributes 🟠 (78, 81), delegates and events 🟠 (79, 80), partial/sealed 🟠 (80, 82).
- **Likely next:** async/await again (2082), polymorphism / abstract vs interface (model paper), generics (every 1–2 years).
- **Marks come from:** a definition sentence, a **comparison table** (5+ rows), a **small program**, and the output.
- **Your traps from tonight:** `new` (hiding) is not `override`; struct copies the value; enum is int-only; indexer is `this[...]`; `finally` is for closing, not rollback; events allow only `+=` / `-=` outside.

---

## The past questions, with answers

### 2082 A1 (long, 10 marks): *Define lambda expression. Expression vs statement lambda. Program to read a file asynchronously. Benefits of async/await.* 🔴

**(a) Lambda (2 marks)**
> *A lambda expression is an anonymous function written with the `=>` operator. It is used to create delegates inline and to write conditions in LINQ.*

**(b) Expression vs statement lambda (3 marks)**

| Expression lambda | Statement lambda |
|---|---|
| a single expression after `=>` | a block `{ }` of statements |
| result returned automatically | needs `return` to give a value |
| short, used in LINQ | used when several lines are needed |
| `x => x * x` | `x => { int r = x * x; return r; }` |

```csharp
Func<int, int> square = x => x * x;                       // expression lambda
Func<int, int, int> max = (a, b) =>                       // statement lambda
{
    if (a > b) return a;
    return b;
};
Console.WriteLine(square(5));     // 25
Console.WriteLine(max(3, 8));     // 8
```

**(c) Read a file asynchronously (3 marks)**

```csharp
using System;
using System.IO;
using System.Threading.Tasks;

class Program
{
    static async Task<string> ReadFileAsync(string path)
    {
        string text = await File.ReadAllTextAsync(path);     // the thread is free while the disk reads
        return text;
    }

    static async Task Main()
    {
        try
        {
            string content = await ReadFileAsync("data.txt");
            Console.WriteLine(content);
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("File not found");
        }
    }
}
```

- `async` marks a method that contains `await`; it returns `Task` or `Task<T>`.
- `await` pauses the method until the I/O finishes **without blocking the thread**.

**(d) Benefits of async/await (2 marks)**
1. **Responsive UI:** the screen doesn't freeze during long I/O
2. **Scalability in web apps:** server threads are freed during DB/file/network waits, so more requests are served
3. **Readable code:** reads like normal sequential code (no callbacks)
4. **Normal error handling** with `try`/`catch`
5. **Better use of resources:** threads aren't wasted waiting

---

### 2081 A1 (long, 10 marks): *Collection vs generics. Named and positional attribute parameters. Custom exception when the subject is not "C#".*

**(a) Collection vs generics (4 marks)** 🔴

> *Non-generic collections (`ArrayList`, `Hashtable`) store everything as `object`. Generic collections (`List<T>`, `Dictionary<TKey, TValue>`) store a specific type `T`, chosen when the collection is created.*

| Non-generic (`ArrayList`) | Generic (`List<T>`) |
|---|---|
| stores `object` | stores exactly `T` |
| **not type-safe:** errors at run time (`InvalidCastException`) | **type-safe:** errors at compile time |
| **boxing/unboxing** for value types: slow | no boxing: fast |
| casting needed when reading | no casting |
| `System.Collections` | `System.Collections.Generic` |

```csharp
ArrayList list = new ArrayList();
list.Add(10);
list.Add("ten");                       // compiles: everything is object
int a = (int)list[1];                  // run-time error: InvalidCastException

List<int> nums = new List<int>();
nums.Add(10);
// nums.Add("ten");                    // compile-time error
int b = nums[0];                       // no cast
```

**(b) Named and positional parameters (3 marks)** 🟠

> *An attribute is a declarative tag in `[ ]` that attaches metadata to code (class, method, property), read by the compiler or at run time through reflection.*

| Positional parameter | Named parameter |
|---|---|
| passed to the attribute's **constructor** | sets a **public property** |
| **required** | **optional** |
| comes **first**, order matters | comes **after**, written `Name = value` |

```csharp
[StringLength(50, MinimumLength = 2)]
//            50 → positional     MinimumLength = 2 → named
```

**(c) Custom exception (3 marks)** 🟠

```csharp
public class InvalidSubjectException : Exception
{
    public InvalidSubjectException(string message) : base(message)
    {
    }
}

class Program
{
    static void CheckSubject(string subject)
    {
        if (subject != "C#")
        {
            throw new InvalidSubjectException("Subject must be C#, but was " + subject);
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
            Console.WriteLine(ex.Message);     // Subject must be C#, but was Java
        }
        finally
        {
            Console.WriteLine("Check completed");
        }
    }
}
```
Key points: inherit from `Exception`; pass the message to `: base(message)`; raise with `throw`; catch by its own type.

---

### 2080 A3 (part, about 5 marks): *Need for partial and sealed classes. How delegates relate to events.* 🟠

**Partial class**
> *A partial class is one class split across several files with the `partial` keyword; the compiler joins the parts into one class.*

```csharp
public partial class Student { public string Name = ""; }            // Student.Data.cs
public partial class Student { public void Show() { Console.WriteLine(Name); } }   // Student.Methods.cs
```
**Need:** generated code (designer, EF scaffolding) and your code in separate files, so regenerating doesn't overwrite yours; teamwork on one class; organising large classes.
**Rules:** every part has `partial`; same name, namespace and assembly.

**Sealed class**
> *A sealed class cannot be inherited.*

```csharp
public sealed class Admin { }
// public class SuperAdmin : Admin { }      // compile error
```
**Need:** security (nobody can override its behaviour), a finished design, a small speed gain. `string` is sealed. PHP equivalent: `final`.

**Delegates and events:** see 2079 B12 below. One-line link:
> *An event is built on a delegate: the delegate defines the handler's signature, and `event` restricts outside code to `+=` and `-=`, so only the declaring class can raise it.*

---

### 2079 A1 (part): *Program showing collections and generics.* 🔴

Write the table from 2081 A1 (a), plus a generic class:

```csharp
public class Box<T>
{
    private T _value;
    public Box(T value) { _value = value; }
    public T GetValue() { return _value; }
}

Box<int> b1 = new Box<int>(10);
Box<string> b2 = new Box<string>("Ram");
Console.WriteLine(b1.GetValue() + " " + b2.GetValue());     // 10 Ram

List<string> names = new List<string>();
names.Add("Ram");
Dictionary<int, string> map = new Dictionary<int, string>();
map.Add(1, "Ram");
foreach (KeyValuePair<int, string> pair in map)
{
    Console.WriteLine(pair.Key + " " + pair.Value);
}
```

---

### 2078 A1 (long, 10 marks): *Struct vs enum. Why exceptions are handled. Example with a custom exception.*

**(a) Struct vs enum (4 marks)** 🟢

| Struct | Enum |
|---|---|
| groups **related data**: fields, properties, methods, constructors | a set of **named integer constants** |
| **value type:** assignment copies the whole value | value type, based on `int` |
| no inheritance (can implement interfaces) | members start at **0** by default |
| `struct Point { public int X; public int Y; }` | `enum Day { Sun, Mon, Tue }` |
| use for small data: Point, Color | use for fixed choices: Day, Status |

```csharp
Point p = new Point();
p.X = 1;
Point q = p;          // copies the value
q.X = 99;
Console.WriteLine(p.X);           // 1: p is unchanged

Day d = Day.Mon;
Console.WriteLine((int)d);        // 1
```
⚠️ C# enums hold **integers only**. `enum Status { In = "CHECKED IN" }` is a compile error (unlike PHP's string-backed enums).

**(b) Why handle exceptions (3 marks)**
> *An exception is an error that occurs at run time and stops normal execution.*

1. Prevents the program from **crashing**
2. Shows a **friendly message** instead of a stack trace
3. **Releases resources** in `finally` (close files and DB connections)
4. **Separates** error-handling code from normal logic
5. Lets you **log** the error and recover or retry

`finally` runs **always**: on success, on a caught exception, on an uncaught one, even after `return`. Put **cleanup** there (`con.Close()`); a rollback goes in `catch` (only on failure).

**(c) Custom exception (3 marks):** same as 2081 A1 (c), e.g. `InsufficientBalanceException` thrown when `amount > balance`.

---

### Model A1 (long): *Abstract class vs interface vs sealed class, when to use each, with a program.* 🟢

| | Abstract class | Interface | Sealed class |
|---|---|---|---|
| Create with `new` | ❌ | ❌ | ✅ |
| Contains | code + abstract methods | method signatures (contract) | full code |
| Inherit how many | **one** | **many** | none (can't be a base) |
| Relationship | "is-a" | "can-do" | final |
| Use when | related classes share code | unrelated classes share a capability | stop inheritance |

```csharp
public interface IPayable
{
    double Pay();
}

public abstract class Employee : IPayable
{
    public string Name = "";
    public void ShowName() { Console.WriteLine(Name); }   // shared code
    public abstract double Pay();                         // each child must write it
}

public sealed class Doctor : Employee
{
    public override double Pay() { return 100000; }
}

Employee e = new Doctor();
Console.WriteLine(e.Pay());       // 100000
```

---

### 2081 B10 (short, 5 marks): *EMPLOYEE superclass with ENGINEER and DOCTOR subclasses.* 🟢

```csharp
public class Employee
{
    public string Name = "";
    public Employee(string name) { Name = name; }
    public virtual double Salary() { return 30000; }
    public void Show() { Console.WriteLine(Name + ": " + Salary()); }
}

public class Engineer : Employee
{
    public Engineer(string name) : base(name) { }
    public override double Salary() { return 80000; }
}

public class Doctor : Employee
{
    public Doctor(string name) : base(name) { }
    public override double Salary() { return 100000; }
}

List<Employee> staff = new List<Employee>();
staff.Add(new Engineer("Ram"));
staff.Add(new Doctor("Sita"));
foreach (Employee e in staff)
{
    e.Show();            // Ram: 80000 / Sita: 100000
}
```
`: base(name)` calls the parent constructor (PHP `parent::__construct`). `virtual` + `override` make each object's own `Salary()` run.

---

### 2081 B12 (short note): *Polymorphism.* 🟢

> *Polymorphism means one name with many forms: the same method call behaves differently depending on the object.*

| Compile-time (static) | Run-time (dynamic) |
|---|---|
| **method overloading:** same name, different parameters | **method overriding:** `virtual` + `override` |
| decided by the compiler | decided by the **object type** at run time |
| `Add(int a, int b)` / `Add(double a, double b)` | `Employee e = new Doctor(); e.Salary();` → Doctor's |

---

### Model B14 (short note): *Method hiding vs overriding; file I/O.* 🟢

| Method hiding | Method overriding |
|---|---|
| child uses **`new`** | parent **`virtual`** + child **`override`** |
| the **variable (reference) type** decides | the **object type** decides |
| compile time | run time |
| no polymorphism | polymorphism |

```csharp
public class Animal { public virtual string Sound() { return "..."; } }
public class Dog : Animal { public override string Sound() { return "Woof"; } }
public class Cat : Animal { public new string Sound() { return "Meow"; } }

Animal a = new Dog();  Console.WriteLine(a.Sound());   // Woof  (override)
Animal b = new Cat();  Console.WriteLine(b.Sound());   // ...   (new hides: Animal's runs)
Cat c = new Cat();     Console.WriteLine(c.Sound());   // Meow
```

**File I/O:** `System.IO` has `File`, `FileStream`, `StreamReader`, `StreamWriter`.
```csharp
using (StreamWriter sw = new StreamWriter("a.txt")) { sw.WriteLine("Hello"); }
using (StreamReader sr = new StreamReader("a.txt")) { Console.WriteLine(sr.ReadToEnd()); }
```

---

### 2082 B10 (part): *Use of partial class.* 🟠
Same as 2080 A3 (partial class part): definition, 3 needs, rules, the two-file code.

---

### 2080 B10 (short, 5 marks): *Generic vs non-generic collections. Generic class with constructor, member variable, property and method.* 🔴

Write the table from 2081 A1 (a), then:

```csharp
public class Box<T>
{
    private T _value;                                   // member variable

    public Box(T value)                                 // constructor
    {
        _value = value;
    }

    public T Value                                      // property
    {
        get { return _value; }
        set { _value = value; }
    }

    public void Show()                                  // method
    {
        Console.WriteLine(typeof(T).Name + ": " + _value);
    }
}

Box<int> b = new Box<int>(5);
b.Show();                    // Int32: 5
```

---

### 2080 B12, 2079 B12 (short note): *Lambda expression.* 🔴
Definition + the table + the two lines of code from 2082 A1 (a)(b), plus the LINQ use:
```csharp
List<int> evens = numbers.Where(n => n % 2 == 0).ToList();
```
Built-in delegates: `Func<…>` (returns a value), `Action<…>` (returns nothing), `Predicate<T>` (returns bool).

---

### 2079 B12 (short note): *Delegates and events.* 🟠

> *A **delegate** is a type-safe reference to a method with a matching signature (return type + parameters). An **event** is a delegate marked with `event`: outside code can only subscribe (`+=`) and unsubscribe (`-=`); only the declaring class can raise it (publisher–subscriber).*

```csharp
public delegate void Notify(string message);

public class Shop                                      // publisher
{
    public event Notify? OnSale;
    public void Sell()
    {
        if (OnSale != null)
        {
            OnSale.Invoke("Item sold");                // only Shop can raise it
        }
    }
}

Shop shop = new Shop();
shop.OnSale += msg => Console.WriteLine(msg);          // subscriber
shop.Sell();                                           // Item sold
```

| Delegate | Event |
|---|---|
| reference to method(s) | a delegate with access rules |
| outside code can `=`, `+=`, invoke | outside code can only `+=` / `-=` |
| anyone can invoke | only the owner class raises it |

**Multicast:** one delegate holding several methods with `+=`; calling it runs them all in order.

---

### 2078 B5 (part): *Named and positional attribute parameters.* 🟠
Same as 2081 A1 (b): definition, table, `[StringLength(50, MinimumLength = 2)]`.

---

### 2078 B12 (short note): *LINQ.* 🟢

> *LINQ (Language Integrated Query) lets you query collections, databases and XML with one C# syntax. Queries are deferred: they run when looped over or when `ToList()`/`Count()` is called.*

```csharp
int[] n = { 5, 2, 8, 1, 10 };
IEnumerable<int> q1 = from x in n where x % 2 == 0 orderby x select x;    // query syntax
IEnumerable<int> q2 = n.Where(x => x % 2 == 0).OrderBy(x => x);           // method syntax
// both give 2, 8, 10
```
Benefits: compile-time checking, less code, one syntax for every source, IntelliSense.

---

### Model B4 (short): *Indexers vs properties.* 🟢

| Property | Indexer |
|---|---|
| accessed by name: `obj.Name` | accessed by index: `obj[0]` |
| has its own name | always named **`this`** |
| no parameters | one or more parameters in `[ ]` |
| can be static | instance only |
| can't be overloaded | can be overloaded (`this[int]`, `this[string]`) |

```csharp
class Classroom
{
    private string[] students = new string[5];
    public string this[int index]                  // indexer: square brackets
    {
        get { return students[index]; }
        set { students[index] = value; }
    }
}
Classroom room = new Classroom();
room[0] = "Ram";
Console.WriteLine(room[0]);                       // Ram
```

---

### Model B5 (short): *async/await pattern and why it matters in web apps.* 🟢
Definition + the `ReadFileAsync` code + the benefits list from 2082 A1 (c)(d). Stress the web point:
> *A web server has a limited thread pool. With `await`, a thread waiting for the database is returned to the pool and serves other requests, so the same server handles many more users.*

---

## If they ask something new

- **Value vs reference types:** value types (`int`, `struct`, `enum`) hold the data and are copied; reference types (`class`, `string`, arrays) hold a reference, so copies share one object.
- **Boxing / unboxing:** value type → `object` (boxing, heap allocation); `object` → value type (unboxing, cast). This is why generics are faster.
- **Constructor types:** default, parameterised, copy, static (runs once per class), private (prevents `new`, e.g. a singleton).
- **Property:** `get`/`set` around a private field (encapsulation). Auto-property: `public string Name { get; set; }`.
- **`ref` vs `out`:** `ref` = must be set before the call; `out` = must be set inside the method.
- **Static class:** only static members, no objects (`Math`).
- **Arrays vs collections:** arrays are fixed size; `List<T>` grows.
- **String vs StringBuilder:** `string` is immutable (each change makes a new string); `StringBuilder` changes in place, so it's faster in loops.

---

## Last-minute card

- **Lambda:** `x => x * x` (expression) vs `x => { …; return …; }` (statement)
- **Async:** `async Task<string>` + `await File.ReadAllTextAsync(path)`; frees the thread, so it's responsive and scalable
- **Generics:** type-safe (compile-time errors), no boxing, no casts; `Box<T>` with field, constructor, property, method
- **Custom exception:** `class X : Exception { public X(string m) : base(m) { } }` + `throw` + `catch (X ex)`
- **finally:** always runs → close/cleanup (rollback goes in `catch`)
- **Attributes:** positional = constructor, required, first; named = property, optional, `Name = value`
- **Delegate:** method reference; **event:** only `+=` / `-=` outside, only the owner raises it
- **Partial:** one class, many files, same name/namespace/assembly. **Sealed:** no inheritance (`final`)
- **Override vs hide:** `virtual`+`override` → object type decides; `new` → variable type decides (Cat prints "...")
- **Struct:** value type, copied on assignment. **Enum:** named **int** constants from 0
- **Indexer:** `public string this[int i] { get; set; }`
- **Abstract** (one, shared code) · **Interface** (many, contract) · **Sealed** (none)
