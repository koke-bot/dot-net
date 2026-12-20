# Unit 1 (C# language preliminaries): must-see short questions

Section B only (5 marks, about 13 minutes each). Full answers: [exam-answers/unit-1.md](../exam-answers/unit-1.md) · Long questions: [9-long-questions.md](../9-long-questions.md)

**Format of every answer:** 2-line definition → table or diagram → small code (only if needed) → 4–5 points.

---

## Must-see list

| # | Question | Asked as a short question | Times | Priority |
|---|---|---|---|---|
| 1 | Lambda expression (expression vs statement) | 2080 B12, 2079 B12 | 2 (+ 2082 A1 long) | 🔴 |
| 2 | Generic vs non-generic collections + a generic class | 2080 B10 | 1 (+ 2 long) | 🔴 |
| 3 | Delegates and events | 2079 B12 | 1 (+ 2080 A3 long) | 🟠 |
| 4 | Partial class | 2082 B10 | 1 (+ 2080 A3 long) | 🟠 |
| 5 | Named vs positional attribute parameters | 2078 B5 | 1 (+ 2081 A1 long) | 🟠 |
| 6 | Polymorphism / inheritance (EMPLOYEE → ENGINEER, DOCTOR) | 2081 B10, 2081 B12 | 2 | 🟠 |
| 7 | Method hiding vs overriding | Model B14 | model | 🟢 |
| 8 | LINQ | 2078 B12 | 1 | 🟢 |
| 9 | Indexer vs property | Model B4 | model | 🟢 |
| 10 | async/await and why it matters in web apps | Model B5 | model (+ 2082 A1 long) | 🟢 |
| 11 | *Likely:* custom exception / why handle exceptions | asked only as long (2081, 2078) | 0 short | 🟠 |
| 12 | *Likely:* struct vs enum | asked only as long (2078) | 0 short | 🟢 |
| 13 | *Likely:* abstract class vs interface | model long only | 0 short | 🟢 |

---

## 1. Lambda expression 🔴

> *A lambda expression is an anonymous function written with the `=>` operator. It is used to create delegates and to write LINQ conditions inline.*

| Expression lambda | Statement lambda |
|---|---|
| one expression, implicit return | `{ }` block, explicit `return` |
| `x => x * x` | `(a, b) => { int s = a + b; return s; }` |

```csharp
Func<int, int> square = x => x * x;                          // expression lambda
Func<int, int, int> add = (a, b) => { int s = a + b; return s; };   // statement lambda
Action<string> greet = name => Console.WriteLine("Hi " + name);     // no return value
List<int> evens = numbers.Where(n => n % 2 == 0).ToList();          // used in LINQ
```
- `Func<…>` returns a value (last type parameter); `Action<…>` returns nothing; `Predicate<T>` returns bool
- Shorter than writing a named method; can capture outer variables
- Main uses: LINQ, event handlers, callbacks

## 2. Generic vs non-generic collections + generic class 🔴

> *Generics let classes and methods work with any type while staying type-safe; the type is given as a parameter `<T>`.*

| Non-generic (`ArrayList`) | Generic (`List<T>`) |
|---|---|
| stores `object` | stores exactly `T` |
| type errors at **run time** (`InvalidCastException`) | type errors at **compile time** |
| **boxing/unboxing** for value types (slow) | no boxing (fast) |
| casting needed | no casting |
| `System.Collections` | `System.Collections.Generic` |

```csharp
public class Box<T>
{
    private T _item;                                   // member variable
    public Box(T item) { _item = item; }               // constructor
    public T Item { get { return _item; } }            // property
    public void Show() { Console.WriteLine(_item); }   // method
}
Box<int> b = new Box<int>(5);   b.Show();              // 5
```

## 3. Delegates and events 🟠

> *A delegate is a type-safe reference to a method with a matching signature (return type + parameters). An event is a delegate declared with the `event` keyword: outside code can only subscribe (`+=`) or unsubscribe (`-=`), and only the owning class can raise it.*

| Delegate | Event |
|---|---|
| outside code can `=`, `+=`, `-=`, invoke | outside code can **only `+=` / `-=`** |
| anyone can call it | only the declaring class raises it |
| callback | publisher–subscriber |

```csharp
public delegate void Notify(string msg);
public class Shop
{
    public event Notify? OnSale;
    public void Sell() { if (OnSale != null) OnSale.Invoke("Sold!"); }   // only Shop raises it
}
shop.OnSale += msg => Console.WriteLine(msg);                           // subscribe
```
- Multicast: `+=` adds several methods to one delegate
- Built-in delegate types: `Action`, `Func`, `EventHandler`

## 4. Partial class 🟠

> *A partial class is one class split across several files with the `partial` keyword; the compiler joins all parts into one class.*

```csharp
public partial class Student { public string Name = ""; }          // Student.Data.cs
public partial class Student { public void Show() { } }            // Student.Methods.cs
```
**Why:** (1) generated code (designer, EF scaffolding) and your code in separate files, so regenerating doesn't overwrite yours; (2) teamwork on one class; (3) organising a large class.
**Rules:** every part says `partial`; same name, same **namespace**, same **assembly**; same access modifier.

## 5. Named vs positional attribute parameters 🟠

> *An attribute is metadata attached in `[ ]` to a class, method or property, read by the compiler or at run time through reflection (e.g. `[Required]`, `[HttpPost]`, `[Obsolete]`).*

`[StringLength(50, MinimumLength = 2)]`

| Positional (`50`) | Named (`MinimumLength = 2`) |
|---|---|
| constructor parameter | public property / field |
| required | optional |
| comes **first**, order matters | comes **after**, written `Name = value` |

## 6. Polymorphism / inheritance (Employee example) 🟠

> *Polymorphism means one reference type, many object forms: the method that runs depends on the actual object at run time.*

```csharp
public class Employee { public virtual double Salary() { return 30000; } }
public class Engineer : Employee { public override double Salary() { return 80000; } }
public class Doctor : Employee { public override double Salary() { return 100000; } }

Employee e = new Doctor();
Console.WriteLine(e.Salary());          // 100000: the OBJECT type decides
```
- **Compile-time** polymorphism = overloading (same name, different parameters)
- **Run-time** polymorphism = overriding (`virtual` in parent + `override` in child)
- **C# vs PHP:** methods are **not virtual by default**; without `virtual`/`override` the **variable** type decides (prints 30000)
- `base.Salary()` calls the parent version

## 7. Method hiding vs overriding 🟢

| Hiding (`new`) | Overriding (`virtual` + `override`) |
|---|---|
| decided by the **reference (variable)** type | decided by the **object** type |
| compile time | run time |
| breaks polymorphism | is polymorphism |

**Trap:** `Animal b = new Cat();` where Cat uses `new string Sound()` → `b.Sound()` runs **Animal's** version, not Cat's.

## 8. LINQ 🟢

> *LINQ (Language Integrated Query) lets you query collections, databases (EF Core) and XML with one C# syntax.*

```csharp
var q1 = from s in students where s.Age > 18 select s.Name;          // query syntax
var q2 = students.Where(s => s.Age > 18).Select(s => s.Name);         // method syntax
```
- Common operators: `Where`, `Select`, `OrderBy`, `First`, `Count`, `Sum`, `GroupBy`
- **Deferred execution:** runs only when you loop over it or call `ToList()` / `Count()`
- Type-safe, checked by the compiler, readable

## 9. Indexer vs property 🟢

```csharp
private string[] students = new string[5];
public string this[int index]                    // indexer: always named "this", [ ] parameters
{
    get { return students[index]; }
    set { students[index] = value; }
}
room[0] = "Ram";                                 // used like an array
```

| Property | Indexer |
|---|---|
| has its own name (`obj.Name`) | always `this`, used as `obj[0]` |
| no parameters | one or more parameters in `[ ]` |
| can be static | instance only |
| can't be overloaded | can be overloaded (`this[int]`, `this[string]`) |

Examples you've used: `list[0]`, `dict["key"]`, `reader["Name"]`, `Request.Cookies["theme"]`.

## 10. async/await in web apps 🟢

> *`async` marks a method that contains `await`; `await` pauses the method until an I/O task finishes **without blocking the thread**.*

```csharp
public async Task<IActionResult> Index()
{
    List<Student> list = await _db.Students.ToListAsync();   // thread freed during the DB call
    return View(list);
}
```
- The freed thread serves **other requests** → better scalability
- Use it for I/O: database, files, HTTP calls
- Return `Task` / `Task<T>`; name methods `…Async`
- Reads like normal sequential code

## 11. *Likely:* custom exception / why handle exceptions 🟠

```csharp
public class InvalidSubjectException : Exception
{
    public InvalidSubjectException(string message) : base(message) { }
}
try { throw new InvalidSubjectException("Only C# allowed"); }
catch (InvalidSubjectException ex) { Console.WriteLine(ex.Message); }
finally { Console.WriteLine("Done"); }       // always runs: close files/connections
```
**Why handle exceptions:** avoid crashes; friendly message instead of a stack trace; release resources in `finally` (close, not rollback; rollback belongs in `catch`); separate error code from normal code; logging.

## 12. *Likely:* struct vs enum 🟢

| Struct | Enum |
|---|---|
| groups related data (fields, methods, constructor) | named **integer** constants (no strings, unlike PHP backed enums) |
| value type: `q = p` copies the data | value type, first member = 0 |
| `struct Point { public int X; public int Y; }` | `enum Day { Sun, Mon, Tue }` → `(int)Day.Mon` = 1 |

## 13. *Likely:* abstract class vs interface 🟢

| Abstract class | Interface |
|---|---|
| shared code + abstract methods | contract only (signatures) |
| inherit **one** | implement **many** |
| "is-a" (Doctor is an Employee) | "can-do" (can be paid) |
| can have fields, constructors | no instance fields |

`sealed` = can't be inherited (PHP `final`).

---

## 60-second card

- Lambda: `x => x * x` (expression) vs `{ … return …; }` (statement); used in LINQ
- Generics: type safety at compile time + no boxing; `Box<T>` with field, constructor, property, method
- Event = delegate + only `+=` / `-=` from outside; only the owner raises it
- Partial: same name, namespace, assembly; every part says `partial`
- Attribute: positional = constructor, first, required; named = property, after, optional
- `virtual` + `override` → object type decides; `new` → variable type decides (hiding)
- Indexer = `this[int i]`; enum = ints from 0; struct copies values; `finally` = cleanup
