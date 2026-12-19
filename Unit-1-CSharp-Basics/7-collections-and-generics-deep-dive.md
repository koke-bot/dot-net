# Collections and generics: deep dive

Read the parts in order. Each one uses the one before it.

**Marks:** ✅ must know · 👍 should know · 🙂 good to know · ⏭️ beyond the exam. Each section also starts with an **Exam:** line saying exactly what to learn from it.

0. [How much you need for the exam](#0-how-much-you-need-for-the-exam)
1. [The problem with arrays](#1-the-problem-with-arrays) ✅
2. [Non-generic collections](#2-non-generic-collections) ✅
3. [The problem with object: boxing and type safety](#3-the-problem-with-object-boxing-and-type-safety) ✅
4. [Generics: the idea](#4-generics-the-idea) ✅
5. [Generic collections](#5-generic-collections) ✅
6. [Writing your own generic class](#6-writing-your-own-generic-class) ✅
7. [Generic methods](#7-generic-methods) 👍
8. [Constraints: limiting T](#8-constraints-limiting-t) 👍
9. [Generic interfaces](#9-generic-interfaces) ⏭️
10. [How foreach works](#10-how-foreach-works) ⏭️
11. [Shorter syntax](#11-shorter-syntax) 🙂
12. [Common traps](#12-common-traps) 🙂
13. [Exam answers](#13-exam-answers) ✅
14. [Practice](#14-practice)

**Exam history:** 2079 A1 (program showing collections and generics), 2080 B10 (generic vs non-generic, generic class), 2081 A1 (collection vs generics).

**To run an example:** every block that starts with `// Program` is complete. Paste it into `Program.cs` of a console project (`dotnet new console`) and run `dotnet run`.

## 0. How much you need for the exam

Collections and generics is one of the **most frequently asked Unit 1 topics**: three papers in a row.

| Paper | What was asked | Answer in this guide |
|---|---|---|
| **2079 A1** (part of a long question) | Program showing collections and generics | Section 13, last program |
| **2080 B10** (short) | Generic vs non-generic collections; generic class with constructor, member variable, property and method | Section 3, section 6 (`Box<T>`), section 13 table |
| **2081 A1** (part of a long question) | Collection vs generics | Section 13 |
| Mock Q3 (5 marks) | Generic repository with constraints | Section 8 |

Every real question has asked the same few things. So, by priority:

| Priority | Topics | Sections |
|---|---|---|
| ✅ **Must know** | Why collections exist, the four non-generic collections (`ArrayList`, `Hashtable`, `Stack`, `Queue`), boxing/unboxing and type safety, definition of generics, `List<T>` and `Dictionary<TKey, TValue>`, writing `Box<T>` with constructor, field, property and method, the generic vs non-generic table, advantages of generics | 1–6, 13 |
| 👍 **Should know** | `Stack<T>`, `Queue<T>`, `Pair<TKey, TValue>`, generic methods (`Swap<T>`), the constraint table (`where T : class / struct / new()`) | 5, 6, 7, 8 |
| 🙂 **Good to know** | `HashSet<T>`, shorter syntax, common traps | 5, 11, 12 |
| ⏭️ **Beyond the exam** | `MyList<T>` (how `List<T>` grows), `IComparable<T>`, `IEnumerable<T>` and `yield return` | 6 (last part), 9, 10 |

**If you're short on time:** read sections 1–6 (skip `MyList<T>`) and 13, then write `Box<T>` and the 2079 A1 program by hand once. That covers every question asked so far.

## 1. The problem with arrays

> **Exam:** ✅ **Must know.** Use it to open any "why collections" answer.

An array has a **fixed size**. You choose it when you create the array, and it can never grow.

```csharp
string[] names = new string[3];
names[0] = "Ram";
names[1] = "Sita";
names[2] = "Hari";
names[3] = "Gita";   // ❌ IndexOutOfRangeException: there is no 4th slot
```

To add a fourth name you must create a bigger array and copy everything over by hand. Removing an item from the middle is just as painful.

What we want is a container that:
- **grows and shrinks** by itself
- has ready-made methods to **add, remove, search and sort**

That container is a **collection**.

> **Collection:** a class that stores a group of objects and grows or shrinks as needed.

## 2. Non-generic collections

> **Exam:** ✅ **Must know.** Know the four class names and two or three methods of each. You don't need to memorize the outputs.

The first collections in C# (.NET 1.0) live in the **`System.Collections`** namespace. They store everything as **`object`**, so they can hold any type.

### ArrayList: a growable array

```csharp
// Program
using System;
using System.Collections;

class Program
{
    static void Main()
    {
        ArrayList list = new ArrayList();

        list.Add("Ram");
        list.Add("Sita");
        list.Add("Hari");
        list.Add("Gita");          // no size limit

        list.Remove("Sita");       // remove by value
        list.RemoveAt(0);          // remove by index

        Console.WriteLine("Count: " + list.Count);

        for (int i = 0; i < list.Count; i++)
        {
            Console.WriteLine(list[i]);
        }
    }
}
```

Output:
```
Count: 2
Hari
Gita
```

### Hashtable: key and value pairs

A `Hashtable` stores pairs. You look up a **value** by its **key**, like a word and its meaning in a dictionary.

```csharp
// Program
using System;
using System.Collections;

class Program
{
    static void Main()
    {
        Hashtable marks = new Hashtable();

        marks.Add("Ram", 85);
        marks.Add("Sita", 92);
        marks["Hari"] = 78;               // another way to add

        Console.WriteLine("Sita: " + marks["Sita"]);

        foreach (DictionaryEntry entry in marks)
        {
            Console.WriteLine(entry.Key + " = " + entry.Value);
        }
    }
}
```

Output (a `Hashtable` does not keep insertion order, and the order can even change from one run to the next, so yours may differ):
```
Sita: 92
Ram = 85
Hari = 78
Sita = 92
```

### Stack: last in, first out (LIFO)

Like a pile of plates: the last plate you put on top is the first one you take off.

```csharp
// Program
using System;
using System.Collections;

class Program
{
    static void Main()
    {
        Stack plates = new Stack();

        plates.Push("Plate 1");
        plates.Push("Plate 2");
        plates.Push("Plate 3");

        Console.WriteLine("Top: " + plates.Peek());     // look, don't remove
        Console.WriteLine("Removed: " + plates.Pop());  // remove the top
        Console.WriteLine("Removed: " + plates.Pop());
        Console.WriteLine("Left: " + plates.Count);
    }
}
```

Output:
```
Top: Plate 3
Removed: Plate 3
Removed: Plate 2
Left: 1
```

### Queue: first in, first out (FIFO)

Like a line at a ticket counter: the first person in line is served first.

```csharp
// Program
using System;
using System.Collections;

class Program
{
    static void Main()
    {
        Queue line = new Queue();

        line.Enqueue("Ram");
        line.Enqueue("Sita");
        line.Enqueue("Hari");

        Console.WriteLine("Next: " + line.Peek());
        Console.WriteLine("Served: " + line.Dequeue());
        Console.WriteLine("Served: " + line.Dequeue());
        Console.WriteLine("Waiting: " + line.Count);
    }
}
```

Output:
```
Next: Ram
Served: Ram
Served: Sita
Waiting: 1
```

### Summary of non-generic collections

> **Exam:** ✅ **Must know.** This table is enough for a short answer.

| Class | Stores | Main methods |
|---|---|---|
| `ArrayList` | items by index | `Add`, `Remove`, `RemoveAt`, `Insert`, `Contains`, `Sort` |
| `Hashtable` | key/value pairs | `Add`, `Remove`, `ContainsKey`, `[key]` |
| `Stack` | LIFO | `Push`, `Pop`, `Peek` |
| `Queue` | FIFO | `Enqueue`, `Dequeue`, `Peek` |

They work. So what's wrong with them?

## 3. The problem with object: boxing and type safety

> **Exam:** ✅ **Must know.** This section *is* the generic vs non-generic answer (2080 B10).

Everything in a non-generic collection is stored as `object`. That causes two problems.

### Problem 1: no type safety

The compiler can't stop you from mixing types:

```csharp
// Program
using System;
using System.Collections;

class Program
{
    static void Main()
    {
        ArrayList marks = new ArrayList();
        marks.Add(85);
        marks.Add(92);
        marks.Add("seventy");      // ✅ compiles: a string is an object too

        int total = 0;
        foreach (object m in marks)
        {
            total = total + (int)m;   // 💥 crashes on "seventy"
        }
        Console.WriteLine(total);
    }
}
```

This **compiles fine** and then **crashes at run time** with `InvalidCastException: Unable to cast object of type 'System.String' to type 'System.Int32'`.

The mistake was made on the `Add` line, but you only find out later, while the program runs. Bugs found at run time are much worse than bugs the compiler catches.

Notice also the **cast** `(int)m`. You get an `object` back, so you must cast it every time you read an item.

### Problem 2: boxing and unboxing (slow)

Remember stack and heap:
- `int` is a **value type**. It lives on the **stack**.
- `object` is a **reference type**. It points to something on the **heap**.

To store an `int` as an `object`, .NET must copy the `int` into a new box on the heap. That is **boxing**. Getting it back out is **unboxing**.

```csharp
int a = 10;
object o = a;      // boxing: copy 10 into a new heap object
int b = (int)o;    // unboxing: copy the value back out of the box
```

```
   STACK               HEAP
 ┌────────┐        ┌──────────┐
 │ a = 10 │        │ box: 10  │ ← created by boxing
 │ o ─────┼──────► └──────────┘
 │ b = 10 │ ← copied out by unboxing
 └────────┘
```

Every `ArrayList.Add(85)` boxes, and every read with `(int)` unboxes. With thousands of items, that is thousands of extra heap objects for the Garbage Collector to clean up.

What we want is a collection that:
- accepts **only one type**, checked by the **compiler**
- stores that type **directly**, with no boxing
- gives back the right type, with **no casting**

That is what **generics** give us.

## 4. Generics: the idea

> **Exam:** ✅ **Must know.** The definition of generics comes from here.

> **Generics:** a feature that lets you write a class or method with a **placeholder type**, usually called `T`. The real type is filled in when you use it.

You've already seen one: `Action<T>` from delegates. `<T>` means "some type, decided later".

### Without generics: one class per type

```csharp
class IntBox
{
    private int item;
    public IntBox(int item) { this.item = item; }
    public int GetItem() { return item; }
}

class StringBox
{
    private string item;
    public StringBox(string item) { this.item = item; }
    public string GetItem() { return item; }
}
// and DoubleBox, StudentBox, ... the same code over and over
```

### With generics: one class for every type

```csharp
class Box<T>
{
    private T item;
    public Box(T item) { this.item = item; }
    public T GetItem() { return item; }
}
```

When you write `Box<int>`, the compiler treats `T` as `int` everywhere:

| You write | `T` becomes | Works like |
|---|---|---|
| `Box<int>` | `int` | `IntBox` |
| `Box<string>` | `string` | `StringBox` |
| `Box<Student>` | `Student` | a `StudentBox` |

```csharp
Box<int> b1 = new Box<int>(10);
int x = b1.GetItem();            // no cast needed

Box<string> b2 = new Box<string>("Ram");
string s = b2.GetItem();         // no cast needed

Box<int> b3 = new Box<int>("Ram");   // ❌ compile error: "Ram" is not an int
```

The last line fails **at compile time**, before the program ever runs. That is **type safety**.

## 5. Generic collections

> **Exam:** ✅ **Must know.** `List<T>` and `Dictionary<TKey, TValue>`. 👍 **Should know.** `Stack<T>` and `Queue<T>`, briefly. 🙂 **Good to know.** `HashSet<T>`.

.NET 2.0 added a generic version of each collection, in **`System.Collections.Generic`**.

| Non-generic (`System.Collections`) | Generic (`System.Collections.Generic`) |
|---|---|
| `ArrayList` | `List<T>` |
| `Hashtable` | `Dictionary<TKey, TValue>` |
| `Stack` | `Stack<T>` |
| `Queue` | `Queue<T>` |
| `SortedList` | `SortedList<TKey, TValue>` |
| (none) | `HashSet<T>`, `LinkedList<T>` |

### List&lt;T&gt;

```csharp
// Program
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<int> marks = new List<int>();

        marks.Add(85);
        marks.Add(92);
        marks.Add(78);
        // marks.Add("seventy");   ❌ compile error: cannot convert string to int

        marks.Insert(1, 60);           // insert at index 1
        marks.Remove(92);              // remove by value
        marks.Sort();                  // 60, 78, 85

        int total = 0;
        foreach (int m in marks)       // no cast needed
        {
            total = total + m;
        }

        Console.WriteLine("Count: " + marks.Count);
        Console.WriteLine("First: " + marks[0]);
        Console.WriteLine("Has 78? " + marks.Contains(78));
        Console.WriteLine("Total: " + total);
    }
}
```

Output:
```
Count: 3
First: 60
Has 78? True
Total: 223
```

Compare with section 3: the bad `Add` is now a **compile error**, and there is **no `(int)` cast** and **no boxing**.

### Dictionary&lt;TKey, TValue&gt;

```csharp
// Program
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Dictionary<string, int> marks = new Dictionary<string, int>();

        marks.Add("Ram", 85);
        marks.Add("Sita", 92);
        marks["Hari"] = 78;

        // marks.Add("Ram", 50);   💥 ArgumentException: key "Ram" already exists
        marks["Ram"] = 50;         // ✅ [key] = value overwrites instead

        if (marks.ContainsKey("Sita"))
        {
            Console.WriteLine("Sita: " + marks["Sita"]);
        }

        foreach (KeyValuePair<string, int> pair in marks)
        {
            Console.WriteLine(pair.Key + " = " + pair.Value);
        }

        marks.Remove("Hari");
        Console.WriteLine("Count: " + marks.Count);
    }
}
```

Output:
```
Sita: 92
Ram = 50
Sita = 92
Hari = 78
Count: 2
```

Keys must be **unique**. Values can repeat.

### Stack&lt;T&gt; and Queue&lt;T&gt;

They work exactly like the non-generic ones, but typed:

```csharp
// Program
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Stack<string> history = new Stack<string>();
        history.Push("home.html");
        history.Push("about.html");
        history.Push("contact.html");
        Console.WriteLine("Back to: " + history.Pop());   // contact.html leaves first

        Queue<string> printer = new Queue<string>();
        printer.Enqueue("report.pdf");
        printer.Enqueue("notes.docx");
        Console.WriteLine("Printing: " + printer.Dequeue()); // report.pdf goes first
    }
}
```

Output:
```
Back to: contact.html
Printing: report.pdf
```

### HashSet&lt;T&gt;: no duplicates

> **Exam:** 🙂 **Good to know.** Not asked so far.

```csharp
// Program
using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        HashSet<string> subjects = new HashSet<string>();

        Console.WriteLine(subjects.Add("C#"));     // True: added
        Console.WriteLine(subjects.Add("Java"));   // True: added
        Console.WriteLine(subjects.Add("C#"));     // False: already there

        Console.WriteLine("Count: " + subjects.Count);
    }
}
```

Output:
```
True
True
False
Count: 2
```

### Which collection to pick

> **Exam:** 👍 **Should know.**

| You need | Use |
|---|---|
| A list of items, accessed by position | `List<T>` |
| To look up a value by a key (roll no → student) | `Dictionary<TKey, TValue>` |
| Last in, first out (undo, back button) | `Stack<T>` |
| First in, first out (print jobs, ticket line) | `Queue<T>` |
| Unique items only | `HashSet<T>` |
| Key/value pairs kept sorted by key | `SortedList<TKey, TValue>` |

In new code, always use the **generic** versions. The non-generic ones are still there only for old code.

### A list of your own objects

> **Exam:** ✅ **Must know.** Most program questions look like this.

Collections are most useful with your own classes:

```csharp
// Program
using System;
using System.Collections.Generic;

class Student
{
    public int Roll { get; set; }
    public string Name { get; set; }
    public double Marks { get; set; }

    public Student(int roll, string name, double marks)
    {
        Roll = roll;
        Name = name;
        Marks = marks;
    }
}

class Program
{
    static void Main()
    {
        List<Student> students = new List<Student>();
        students.Add(new Student(1, "Ram", 85));
        students.Add(new Student(2, "Sita", 92));
        students.Add(new Student(3, "Hari", 38));

        Console.WriteLine("All students:");
        foreach (Student s in students)
        {
            Console.WriteLine(s.Roll + " " + s.Name + " " + s.Marks);
        }

        Console.WriteLine("Passed:");
        foreach (Student s in students)
        {
            if (s.Marks >= 40)
            {
                Console.WriteLine(s.Name);
            }
        }
    }
}
```

Output:
```
All students:
1 Ram 85
2 Sita 92
3 Hari 38
Passed:
Ram
Sita
```

## 6. Writing your own generic class

> **Exam:** ✅ **Must know.** `Box<T>` below is exactly what 2080 B10 asked for. Be able to write it from memory.

2080 B10 asked for exactly this: a generic class with a **constructor, member variable, property and method**.

```csharp
// Program
using System;

class Box<T>
{
    private T item;                         // member variable of type T

    public Box(T item)                      // constructor
    {
        this.item = item;
    }

    public T Item                           // property
    {
        get { return item; }
        set { item = value; }
    }

    public void Show()                      // method
    {
        Console.WriteLine("Type: " + typeof(T).Name + ", Value: " + item);
    }
}

class Program
{
    static void Main()
    {
        Box<int> intBox = new Box<int>(10);
        intBox.Show();

        Box<string> strBox = new Box<string>("Hello");
        strBox.Show();

        strBox.Item = "World";              // set through the property
        Console.WriteLine(strBox.Item);     // get through the property
    }
}
```

Output:
```
Type: Int32, Value: 10
Type: String, Value: Hello
World
```

`typeof(T)` gives you the real type that was filled in for `T`.

### More than one type parameter

> **Exam:** 👍 **Should know.** Short; it shows how `Dictionary<TKey, TValue>` is built.

```csharp
// Program
using System;

class Pair<TKey, TValue>
{
    private TKey key;
    private TValue value;

    public Pair(TKey key, TValue value)
    {
        this.key = key;
        this.value = value;
    }

    public void Show()
    {
        Console.WriteLine(key + " => " + value);
    }
}

class Program
{
    static void Main()
    {
        Pair<string, int> p1 = new Pair<string, int>("Ram", 85);
        Pair<int, bool> p2 = new Pair<int, bool>(101, true);
        p1.Show();
        p2.Show();
    }
}
```

Output:
```
Ram => 85
101 => True
```

This is how `Dictionary<TKey, TValue>` is built.

### A generic collection of your own

> **Exam:** ⏭️ **Beyond the exam.** Read it once to see how `List<T>` grows. Don't memorize it.

```csharp
// Program
using System;

class MyList<T>
{
    private T[] items = new T[2];   // starts small
    private int count = 0;

    public int Count
    {
        get { return count; }
    }

    public void Add(T item)
    {
        if (count == items.Length)          // full? grow it
        {
            T[] bigger = new T[items.Length * 2];
            for (int i = 0; i < count; i++)
            {
                bigger[i] = items[i];
            }
            items = bigger;
        }
        items[count] = item;
        count++;
    }

    public T this[int index]                // indexer: lets you write list[0]
    {
        get
        {
            if (index < 0 || index >= count)
            {
                throw new IndexOutOfRangeException();
            }
            return items[index];
        }
    }
}

class Program
{
    static void Main()
    {
        MyList<string> names = new MyList<string>();
        names.Add("Ram");
        names.Add("Sita");
        names.Add("Hari");                  // grows from 2 to 4 here

        for (int i = 0; i < names.Count; i++)
        {
            Console.WriteLine(names[i]);
        }
    }
}
```

Output:
```
Ram
Sita
Hari
```

This is roughly what `List<T>` does inside: an array that is replaced by a bigger one when it fills up. Now "collections grow as needed" is no longer magic.

## 7. Generic methods

> **Exam:** 👍 **Should know.** `Swap<T>` makes a good small example in a short answer.

A **method** can have its own type parameter, even inside a normal class.

```csharp
// Program
using System;

class Helper
{
    public static void Swap<T>(ref T a, ref T b)
    {
        T temp = a;
        a = b;
        b = temp;
    }

    public static void PrintAll<T>(T[] items)
    {
        foreach (T item in items)
        {
            Console.Write(item + " ");
        }
        Console.WriteLine();
    }
}

class Program
{
    static void Main()
    {
        int x = 1, y = 2;
        Helper.Swap<int>(ref x, ref y);
        Console.WriteLine("x = " + x + ", y = " + y);

        string a = "Ram", b = "Sita";
        Helper.Swap(ref a, ref b);              // <string> worked out by the compiler
        Console.WriteLine("a = " + a + ", b = " + b);

        Helper.PrintAll(new int[] { 1, 2, 3 });
        Helper.PrintAll(new string[] { "C#", "Java" });
    }
}
```

Output:
```
x = 2, y = 1
a = Sita, b = Ram
1 2 3 
C# Java 
```

In `Helper.Swap(ref a, ref b)` we left out `<string>`. The compiler sees that `a` and `b` are strings and fills it in. This is called **type inference**.

## 8. Constraints: limiting T

> **Exam:** 👍 **Should know.** Only asked in the mock question (Q3) so far. Learn the constraint table; treat the repository program as practice.

Sometimes `T` can't be just any type. Say you want a method that returns the larger of two values:

```csharp
public static T Max<T>(T a, T b)
{
    if (a > b) return a;   // ❌ compile error: not every type supports >
    return b;
}
```

The compiler refuses, because `T` could be `Student`, and you can't compare two students with `>`. A **constraint** promises the compiler something about `T`, using `where`:

```csharp
// Program
using System;

class Helper
{
    // T must implement IComparable<T>, so it has a CompareTo method
    public static T Max<T>(T a, T b) where T : IComparable<T>
    {
        if (a.CompareTo(b) > 0)
        {
            return a;
        }
        return b;
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine(Helper.Max(10, 20));
        Console.WriteLine(Helper.Max("Apple", "Mango"));
        Console.WriteLine(Helper.Max(3.5, 1.2));
    }
}
```

Output:
```
20
Mango
3.5
```

`a.CompareTo(b)` returns a positive number if `a` is bigger, `0` if equal, and a negative number if smaller. `int`, `string` and `double` all implement `IComparable<T>`, so they are allowed.

### The constraints you can use

| Constraint | Meaning |
|---|---|
| `where T : class` | `T` must be a reference type |
| `where T : struct` | `T` must be a value type |
| `where T : new()` | `T` must have a public parameterless constructor |
| `where T : Student` | `T` must be `Student` or a class derived from it |
| `where T : IComparable<T>` | `T` must implement that interface |

You can combine them: `where T : class, IEntity, new()`. When combining, `new()` must come last.

### Example: a constrained repository

```csharp
// Program
using System;
using System.Collections.Generic;

interface IEntity
{
    int Id { get; set; }
}

class Student : IEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

class Repository<T> where T : class, IEntity, new()
{
    private List<T> items = new List<T>();

    public void Add(T item)
    {
        foreach (T existing in items)
        {
            if (existing.Id == item.Id)          // allowed because T : IEntity
            {
                Console.WriteLine("Id " + item.Id + " already exists.");
                return;
            }
        }
        items.Add(item);
    }

    public T CreateBlank()
    {
        return new T();                          // allowed because T : new()
    }

    public int Count
    {
        get { return items.Count; }
    }
}

class Program
{
    static void Main()
    {
        Repository<Student> repo = new Repository<Student>();
        repo.Add(new Student { Id = 1, Name = "Ram" });
        repo.Add(new Student { Id = 2, Name = "Sita" });
        repo.Add(new Student { Id = 1, Name = "Hari" });

        Student blank = repo.CreateBlank();
        Console.WriteLine("Count: " + repo.Count);
        Console.WriteLine("Blank Id: " + blank.Id);
    }
}
```

Output:
```
Id 1 already exists.
Count: 2
Blank Id: 0
```

Without `where T : IEntity`, the line `existing.Id` would not compile, because the compiler wouldn't know that `T` has an `Id`.

## 9. Generic interfaces

> **Exam:** ⏭️ **Beyond the exam.** Not asked. Read it only if you want `Sort()` to work on your own classes.

Interfaces can be generic too. .NET uses them everywhere:

| Interface | What it promises |
|---|---|
| `IEnumerable<T>` | You can loop over it with `foreach` |
| `ICollection<T>` | Plus `Add`, `Remove`, `Count` |
| `IList<T>` | Plus access by index `[i]` |
| `IDictionary<TKey, TValue>` | Key/value access |
| `IComparable<T>` | It can be compared, so it can be sorted |

`List<T>` implements `IList<T>`, `ICollection<T>` and `IEnumerable<T>`.

### Making your own class sortable

`List<T>.Sort()` needs to know how to compare two items. For `int` and `string` it already knows. For your own class, implement `IComparable<T>`:

```csharp
// Program
using System;
using System.Collections.Generic;

class Student : IComparable<Student>
{
    public string Name { get; set; }
    public double Marks { get; set; }

    public Student(string name, double marks)
    {
        Name = name;
        Marks = marks;
    }

    public int CompareTo(Student? other)
    {
        if (other == null) return 1;
        return Marks.CompareTo(other.Marks);    // sort by marks
    }
}

class Program
{
    static void Main()
    {
        List<Student> students = new List<Student>();
        students.Add(new Student("Ram", 85));
        students.Add(new Student("Sita", 92));
        students.Add(new Student("Hari", 70));

        students.Sort();                         // uses CompareTo

        foreach (Student s in students)
        {
            Console.WriteLine(s.Name + " " + s.Marks);
        }
    }
}
```

Output:
```
Hari 70
Ram 85
Sita 92
```

## 10. How foreach works

> **Exam:** ⏭️ **Beyond the exam.** Not asked. It helps you understand LINQ.

`foreach` works on anything that implements `IEnumerable<T>`. Under the hood it asks the collection for an **enumerator**, an object that walks through the items one by one.

```csharp
foreach (string name in names)
{
    Console.WriteLine(name);
}
```

The compiler turns that into roughly:

```csharp
IEnumerator<string> e = names.GetEnumerator();
while (e.MoveNext())                 // move to the next item; false when finished
{
    string name = e.Current;         // the current item
    Console.WriteLine(name);
}
```

### Making MyList&lt;T&gt; work with foreach

Implement `IEnumerable<T>` and use `yield return`, which hands back items one at a time:

```csharp
// Program
using System;
using System.Collections;
using System.Collections.Generic;

class MyList<T> : IEnumerable<T>
{
    private List<T> items = new List<T>();

    public void Add(T item)
    {
        items.Add(item);
    }

    public IEnumerator<T> GetEnumerator()
    {
        for (int i = 0; i < items.Count; i++)
        {
            yield return items[i];
        }
    }

    IEnumerator IEnumerable.GetEnumerator()     // old non-generic version, required too
    {
        return GetEnumerator();
    }
}

class Program
{
    static void Main()
    {
        MyList<string> names = new MyList<string>();
        names.Add("Ram");
        names.Add("Sita");

        foreach (string n in names)
        {
            Console.WriteLine(n);
        }
    }
}
```

Output:
```
Ram
Sita
```

This is also why **LINQ** works on every collection: LINQ's `Where`, `Select` and `OrderBy` are written for `IEnumerable<T>`.

## 11. Shorter syntax

> **Exam:** 🙂 **Good to know.** Helps you read other people's code. In the exam the long form is fine.

Once the long form is clear, here are the shortcuts you will see in real code. They mean exactly the same thing.

| Long form | Short form | What changed |
|---|---|---|
| `List<int> a = new List<int>();` | `var a = new List<int>();` | `var`: the compiler works out the type |
| `List<int> a = new List<int>();` | `List<int> a = new();` | target-typed `new`: type already on the left |
| `a.Add(1); a.Add(2); a.Add(3);` | `new List<int> { 1, 2, 3 }` | collection initializer |
| `d.Add("Ram", 85); d.Add("Sita", 92);` | `new Dictionary<string, int> { ["Ram"] = 85, ["Sita"] = 92 }` | dictionary initializer |
| `foreach (KeyValuePair<string, int> p in d)` | `foreach (var p in d)` | `var` in loops |
| `foreach` + `if (s.Marks >= 40)` | `students.Where(s => s.Marks >= 40)` | LINQ with a lambda |
| `Helper.Swap<int>(ref x, ref y)` | `Helper.Swap(ref x, ref y)` | type inference |

The Student example from section 5, written short:

```csharp
var students = new List<Student>
{
    new Student(1, "Ram", 85),
    new Student(2, "Sita", 92),
    new Student(3, "Hari", 38)
};

foreach (var s in students.Where(s => s.Marks >= 40))
{
    Console.WriteLine(s.Name);
}
```

`Where` needs `using System.Linq;` (with `ImplicitUsings` enabled in your project file, it is already included).

The IDE messages like "'new' expression can be simplified" are only suggesting these short forms. They are not errors.

## 12. Common traps

> **Exam:** 🙂 **Good to know.** Saves time in labs. Not asked in the exam.

### Changing a list while looping over it

```csharp
foreach (int m in marks)
{
    if (m < 40) marks.Remove(m);   // 💥 InvalidOperationException: Collection was modified
}
```

`foreach` doesn't allow the collection to change under it. Loop **backwards with `for`** instead, or use `marks.RemoveAll(m => m < 40);`.

```csharp
for (int i = marks.Count - 1; i >= 0; i--)
{
    if (marks[i] < 40) marks.RemoveAt(i);
}
```

### Reading a missing dictionary key

```csharp
int x = marks["Gita"];   // 💥 KeyNotFoundException
```

Check first, or use `TryGetValue`:

```csharp
int x;
if (marks.TryGetValue("Gita", out x))
{
    Console.WriteLine(x);
}
else
{
    Console.WriteLine("Not found");
}
```

### Adding a duplicate dictionary key

`marks.Add("Ram", 50)` throws if `"Ram"` is already a key. `marks["Ram"] = 50` adds or overwrites without throwing.

### Index out of range

`list[list.Count]` is one past the end. The last item is `list[list.Count - 1]`.

### Count vs Length vs Capacity

- Arrays use `.Length`.
- Collections use `.Count`.
- `List<T>.Capacity` is the size of the hidden array inside (see `MyList<T>` in section 6). `Count` is how many items you actually added. Capacity is always ≥ Count.

## 13. Exam answers

> **Exam:** ✅ **Must know.** Learn these by heart.

### Collection vs generics (2081 A1)

- **Collection:** a class that stores a group of objects and grows or shrinks as needed, with methods to add, remove, search and sort. Examples: `ArrayList`, `Hashtable`, `Stack`, `Queue`.
- **Generics:** a language feature that lets a class, interface or method work with any type through a placeholder `T`, which is filled in when it is used. It gives type safety and code reuse without boxing.
- **Generic collections** combine both: `List<T>`, `Dictionary<TKey, TValue>`, `Stack<T>`, `Queue<T>`.

### Generic vs non-generic collections (2080 B10)

| Non-generic | Generic |
|---|---|
| Namespace `System.Collections` | Namespace `System.Collections.Generic` |
| Stores items as `object` | Stores one declared type `T` |
| Not type safe: wrong types fail at run time | Type safe: wrong types fail at compile time |
| Needs casting when reading | No casting |
| Boxing/unboxing for value types: slower | No boxing: faster |
| `ArrayList`, `Hashtable`, `Stack`, `Queue` | `List<T>`, `Dictionary<TKey,TValue>`, `Stack<T>`, `Queue<T>` |

### Advantages of generics

1. **Type safety:** errors are caught by the compiler.
2. **Performance:** no boxing or unboxing for value types.
3. **Code reuse:** one class or method works for every type.
4. **No casting:** items come back as the right type.

### Program showing collections and generics (2079 A1)

Write the generic `Box<T>` class from section 6, then a `Main` that uses a `List<string>` and a `Dictionary<string, int>`:

```csharp
// Program
using System;
using System.Collections;
using System.Collections.Generic;

class Box<T>
{
    private T item;

    public Box(T item)
    {
        this.item = item;
    }

    public T Item
    {
        get { return item; }
        set { item = value; }
    }

    public void Show()
    {
        Console.WriteLine(typeof(T).Name + ": " + item);
    }
}

class Program
{
    static void Main()
    {
        // 1. Non-generic collection: stores object, needs a cast
        ArrayList a = new ArrayList();
        a.Add(10);
        a.Add("Ram");
        int first = (int)a[0]!;
        Console.WriteLine("ArrayList first: " + first);

        // 2. Generic collection: List<T>
        List<string> names = new List<string>();
        names.Add("Ram");
        names.Add("Sita");
        foreach (string n in names)
        {
            Console.WriteLine("Name: " + n);
        }

        // 3. Generic collection: Dictionary<TKey, TValue>
        Dictionary<string, int> marks = new Dictionary<string, int>();
        marks.Add("Ram", 85);
        marks.Add("Sita", 92);
        foreach (KeyValuePair<string, int> p in marks)
        {
            Console.WriteLine(p.Key + " = " + p.Value);
        }

        // 4. Our own generic class
        Box<int> b1 = new Box<int>(100);
        Box<string> b2 = new Box<string>("Hello");
        b1.Show();
        b2.Show();
    }
}
```

Output:
```
ArrayList first: 10
Name: Ram
Name: Sita
Ram = 85
Sita = 92
Int32: 100
String: Hello
```

The `!` after `a[0]` only silences a nullable warning in projects with `<Nullable>enable</Nullable>`. In an exam you can leave it out.

## 14. Practice

> **Exam:** Exercises 1, 3 and 7 are closest to exam questions. The rest are extra.

Try these before checking the answers in your head against the sections above.

1. **Phone book:** use a `Dictionary<string, string>` to store names and phone numbers. Add three people, update one number, remove one person, then print everyone. Use `TryGetValue` to look up a name that doesn't exist. (Section 5, 12)
2. **Undo:** use a `Stack<string>` to store typed words. Type four words, then "undo" twice and print what's left. (Section 5)
3. **Generic `Pair<T1, T2>`:** with a constructor, two properties and a `Swap()` method that returns a `Pair<T2, T1>`. (Section 6)
4. **Generic `FindMin<T>`:** a method that takes a `List<T>` and returns the smallest item. Add the right constraint. (Section 8)
5. **Sort students by name:** change `CompareTo` in section 9 so it sorts by `Name` instead of `Marks`. (Section 9)
6. **Remove failures:** given `List<int> marks = {85, 30, 92, 25, 60}`, remove every mark below 40. Do it once with a backwards `for` loop and once with `RemoveAll`. (Section 12)
7. **Constrained repository** (Mock Q3): extend the `Repository<T>` in section 8 with an indexer `this[int id]` that returns the item with that `Id`, and a `Find(Func<T, bool> filter)` method that returns a `List<T>` of matching items.
