# LINQ: deep dive

Read the parts in order. Each one uses the one before it.

**Marks:** ✅ must know · 👍 should know · 🙂 good to know · ⏭️ beyond the exam. Each section also starts with an **Exam:** line saying exactly what to learn from it.

0. [How much you need for the exam](#0-how-much-you-need-for-the-exam)
1. [The problem](#1-the-problem) ✅
2. [What LINQ is](#2-what-linq-is) ✅
3. [Query syntax: from, where, orderby, select](#3-query-syntax-from-where-orderby-select) ✅
4. [LINQ on a list of objects](#4-linq-on-a-list-of-objects) ✅
5. [Method syntax: how it really works](#5-method-syntax-how-it-really-works) ✅
6. [The operators you need](#6-the-operators-you-need) ✅
7. [Grouping](#7-grouping) 👍
8. [Joining](#8-joining) 🙂
9. [Deferred and immediate execution](#9-deferred-and-immediate-execution) 👍
10. [LINQ to SQL and EF Core](#10-linq-to-sql-and-ef-core) 👍
11. [LINQ to XML](#11-linq-to-xml) 🙂
12. [Common traps](#12-common-traps) 🙂
13. [Exam answers](#13-exam-answers) ✅
14. [Practice](#14-practice)

**Before this, read:** [delegates and events](6-delegates-and-events-deep-dive.md) (sections 5–6, `Func` and lambdas) and [collections and generics](7-collections-and-generics-deep-dive.md) (`List<T>`, `IEnumerable<T>`). LINQ is built from those pieces.

**To run an example:** every block that starts with `// Program` is complete. Paste it into `Program.cs` of a console project (`dotnet new console`) and run `dotnet run`.

## 0. How much you need for the exam

LINQ shows up in three places in this course:

| Where | What was asked | What you need |
|---|---|---|
| Unit 1, **2078 B12** | Short note on LINQ | Definition, types, query vs method syntax, advantages, one small example |
| Unit 1, **mock Q5** (5 marks) | Program on a list of objects: group, count, average, sort | `where`, `orderby`, `select`, `group by`, `Count`, `Average`, `Max` |
| Unit 5, **every EF Core program** | Read, filter and save database rows | `Where`, `OrderBy`, `Select`, `FirstOrDefault`, `ToList` on `db.Students` |

So, by priority:

| Priority | Topics | Sections |
|---|---|---|
| ✅ **Must know** | Definition and types of LINQ, query syntax (`from where orderby select`), method syntax with lambdas, `Where`, `Select`, `OrderBy`, `OrderByDescending`, `Count`, `Sum`, `Average`, `Max`, `Min`, `First`/`FirstOrDefault`, `ToList`, advantages of LINQ | 2–6, 13 |
| 👍 **Should know** | `group by` / `GroupBy`, deferred execution, LINQ to SQL vs ADO.NET, anonymous types with `select new { }` | 4, 7, 9, 10 |
| 🙂 **Good to know** | `join`, `Any`/`All`, `Take`/`Skip`, `Distinct`, LINQ to XML | 6, 8, 11 |
| ⏭️ **Beyond the exam** | Writing your own LINQ operators, `IQueryable` internals, expression trees, PLINQ | — |

If you're short on time, read sections 2–6 and 13, and write the two programs in section 13 by hand once.

## 1. The problem

> **Exam:** ✅ **Must know.** It gives you the "why" for the short note.

You have marks and want the passing ones, sorted. Without LINQ, you write a loop, an `if`, a new list and a sort:

```csharp
int[] marks = { 85, 38, 92, 55, 25, 74 };

List<int> passed = new List<int>();
foreach (int m in marks)
{
    if (m >= 40)
    {
        passed.Add(m);
    }
}
passed.Sort();
```

That's eight lines to say one thing: "give me the marks that are 40 or more, sorted".

Now the data comes from a database instead. With ADO.NET you'd write a SQL **string**:

```csharp
string sql = "SELECT Marks FROM Students WHERE Marks >= 40 ORDER BY Marks";
```

The compiler can't check a string. A typo like `WHER` is only found when the program runs. And XML has yet another way of querying.

**Three data sources, three different ways to query them, and no compile-time checking.**

## 2. What LINQ is

> **Exam:** ✅ **Must know.** Definition, types and namespace: the core of the short note.

> **LINQ (Language Integrated Query)** is a set of C# features for querying data from any source (arrays, collections, databases, XML) using **one syntax** written in C# itself and **checked by the compiler**.

The example from section 1 with LINQ:

```csharp
IEnumerable<int> passed = from m in marks
                          where m >= 40
                          orderby m
                          select m;
```

It reads almost like SQL, but it is C#. If you misspell `where`, the **compiler** tells you straight away.

### Types of LINQ

| Type | Queries | Example source |
|---|---|---|
| **LINQ to Objects** | arrays and collections in memory | `int[]`, `List<Student>` |
| **LINQ to SQL / LINQ to Entities** | relational databases (SQL Server etc.) | `db.Students` in Entity Framework |
| **LINQ to XML** | XML documents | `XElement`, `XDocument` |
| **LINQ to DataSet** | ADO.NET `DataSet` / `DataTable` | `table.AsEnumerable()` |

The query looks the same for all of them. Only the source changes.

### Namespace

LINQ lives in **`System.Linq`**. Add `using System.Linq;` at the top. (In projects with `<ImplicitUsings>enable</ImplicitUsings>`, like yours, it's already included.)

## 3. Query syntax: from, where, orderby, select

> **Exam:** ✅ **Must know.**

Query syntax looks like SQL, but the order is different: **`from` comes first and `select` comes last**.

```
from <variable> in <source>
[where <condition>]
[orderby <key> [descending]]
select <result>
```

| Clause | Meaning | SQL equivalent |
|---|---|---|
| `from m in marks` | take each item of `marks` and call it `m` | `FROM` |
| `where m >= 40` | keep only items where the condition is true | `WHERE` |
| `orderby m` | sort ascending (`descending` for the reverse) | `ORDER BY` |
| `select m` | what to give back for each item | `SELECT` |

Why is `from` first? So the compiler already knows what `m` is when it reaches `where` and `select`, and the IDE can suggest `m.` members as you type. In SQL, `SELECT` comes first and the editor can't know which table you mean yet.

```csharp
// Program
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        int[] marks = { 85, 38, 92, 55, 25, 74 };

        // 1. everything
        IEnumerable<int> all = from m in marks select m;
        Console.WriteLine("All:        " + string.Join(", ", all));

        // 2. filter
        IEnumerable<int> passed = from m in marks
                                  where m >= 40
                                  select m;
        Console.WriteLine("Passed:     " + string.Join(", ", passed));

        // 3. filter and sort
        IEnumerable<int> sorted = from m in marks
                                  where m >= 40
                                  orderby m
                                  select m;
        Console.WriteLine("Sorted:     " + string.Join(", ", sorted));

        // 4. sort descending
        IEnumerable<int> desc = from m in marks
                                where m >= 40
                                orderby m descending
                                select m;
        Console.WriteLine("Descending: " + string.Join(", ", desc));

        // 5. select something new for each item
        IEnumerable<string> grades = from m in marks
                                     select m + " -> " + (m >= 40 ? "Pass" : "Fail");
        foreach (string g in grades)
        {
            Console.WriteLine(g);
        }
    }
}
```

Output:
```
All:        85, 38, 92, 55, 25, 74
Passed:     85, 92, 55, 74
Sorted:     55, 74, 85, 92
Descending: 92, 85, 74, 55
85 -> Pass
38 -> Fail
92 -> Pass
55 -> Pass
25 -> Fail
74 -> Pass
```

`string.Join(", ", x)` just joins all the items with commas so they print on one line.

### What does a query return?

`IEnumerable<int>`: "something you can loop over that gives `int`s" (from the [collections guide](7-collections-and-generics-deep-dive.md#10-how-foreach-works)). Most code writes `var` instead, which is the same type, just shorter:

```csharp
var passed = from m in marks where m >= 40 select m;   // var = IEnumerable<int>
```

## 4. LINQ on a list of objects

> **Exam:** ✅ **Must know.** Program questions use a list of objects like this.

Real queries run on objects, like students from a database. This `Student` class is used in the rest of the guide:

```csharp
class Student
{
    public int Roll { get; set; }
    public string Name { get; set; }
    public string Faculty { get; set; }
    public double Marks { get; set; }

    public Student(int roll, string name, string faculty, double marks)
    {
        Roll = roll;
        Name = name;
        Faculty = faculty;
        Marks = marks;
    }
}
```

```csharp
// Program
using System;
using System.Collections.Generic;
using System.Linq;

class Student
{
    public int Roll { get; set; }
    public string Name { get; set; }
    public string Faculty { get; set; }
    public double Marks { get; set; }

    public Student(int roll, string name, string faculty, double marks)
    {
        Roll = roll;
        Name = name;
        Faculty = faculty;
        Marks = marks;
    }
}

class Program
{
    static void Main()
    {
        List<Student> students = new List<Student>();
        students.Add(new Student(1, "Ram", "BCA", 85));
        students.Add(new Student(2, "Sita", "CSIT", 92));
        students.Add(new Student(3, "Hari", "BCA", 38));
        students.Add(new Student(4, "Gita", "CSIT", 74));
        students.Add(new Student(5, "Shyam", "BIT", 55));

        // 1. whole objects: CSIT students, best first
        IEnumerable<Student> csit = from s in students
                                    where s.Faculty == "CSIT"
                                    orderby s.Marks descending
                                    select s;
        Console.WriteLine("CSIT students:");
        foreach (Student s in csit)
        {
            Console.WriteLine("  " + s.Name + " " + s.Marks);
        }

        // 2. one property: names of students who passed
        IEnumerable<string> names = from s in students
                                    where s.Marks >= 40
                                    orderby s.Name
                                    select s.Name;
        Console.WriteLine("Passed: " + string.Join(", ", names));

        // 3. two conditions
        IEnumerable<Student> bcaPassed = from s in students
                                         where s.Faculty == "BCA" && s.Marks >= 40
                                         select s;
        Console.WriteLine("BCA passed: " + bcaPassed.Count());

        // 4. a new shape: an anonymous type
        var report = from s in students
                     select new { s.Name, Result = s.Marks >= 40 ? "Pass" : "Fail" };
        Console.WriteLine("Report:");
        foreach (var r in report)
        {
            Console.WriteLine("  " + r.Name + ": " + r.Result);
        }
    }
}
```

Output:
```
CSIT students:
  Sita 92
  Gita 74
Passed: Gita, Ram, Shyam, Sita
BCA passed: 1
Report:
  Ram: Pass
  Sita: Pass
  Hari: Fail
  Gita: Pass
  Shyam: Pass
```

### Anonymous types: why `var` is needed there

> **Exam:** 👍 **Should know.** Needed for `select new { ... }` in mock Q5.

`select new { s.Name, Result = ... }` creates an object of a class **with no name**. The compiler makes that class for you, with two properties, `Name` and `Result`.

Because the class has no name, you **can't write its type**. That's the one place where `var` is required, not just a shortcut. Everywhere else in this guide, `var` is optional.

Use an anonymous type when you want only a few fields, or a mix of fields and calculated values, without writing a whole new class. It is just like `SELECT Name, ... AS Result` in SQL.

## 5. Method syntax: how it really works

> **Exam:** ✅ **Must know.** Step 1 and the query vs method syntax table at the end. Steps 2 and 3 are for understanding.

There's a second way to write every query:

```csharp
// Query syntax
IEnumerable<int> q1 = from m in marks where m >= 40 orderby m select m;

// Method syntax: the same query
IEnumerable<int> q2 = marks.Where(m => m >= 40).OrderBy(m => m);
```

The compiler **turns query syntax into method syntax**. So method syntax is what really runs. To understand it, take apart `marks.Where(m => m >= 40)`.

### Step 1: `Where` takes a delegate

`Where` needs to know *which* items to keep. You give it that rule as a **method**: one that takes an `int` and returns `bool`. That's a delegate, `Func<int, bool>`:

```csharp
// Program
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    // A normal method: is this mark a pass?
    static bool IsPass(int m)
    {
        return m >= 40;
    }

    static void Main()
    {
        int[] marks = { 85, 38, 92, 55, 25, 74 };

        // 1. long form: a named method in a Func delegate
        Func<int, bool> rule = new Func<int, bool>(IsPass);
        IEnumerable<int> a = marks.Where(rule);

        // 2. pass the method name directly
        IEnumerable<int> b = marks.Where(IsPass);

        // 3. a lambda instead of a named method
        IEnumerable<int> c = marks.Where(m => m >= 40);

        Console.WriteLine(string.Join(", ", a));
        Console.WriteLine(string.Join(", ", b));
        Console.WriteLine(string.Join(", ", c));
    }
}
```

Output:
```
85, 92, 55, 74
85, 92, 55, 74
85, 92, 55, 74
```

All three are the same. `m => m >= 40` is just an unnamed `IsPass`, as in the [lambdas section](6-delegates-and-events-deep-dive.md#6-lambdas) of the delegates guide.

### Step 2: `Where` is an extension method

> **Exam:** ⏭️ **Beyond the exam.** You won't be asked to write this. It explains why `using System.Linq` is needed.

`int[]` has no method called `Where`. So how does `marks.Where(...)` work? `Where` is an **extension method** that .NET defines on `IEnumerable<T>`, roughly like this:

```csharp
public static class Enumerable
{
    public static IEnumerable<T> Where<T>(this IEnumerable<T> source, Func<T, bool> rule)
    {
        foreach (T item in source)
        {
            if (rule(item))
            {
                yield return item;
            }
        }
    }
}
```

Every piece is something you already know:

| Piece | From |
|---|---|
| `<T>`: works for any type | generics |
| `this IEnumerable<T> source`: callable as `marks.Where(...)` | extension methods |
| `Func<T, bool> rule`: you pass in the rule | delegates |
| `foreach` + `if` + `yield return`: the same loop from section 1 | collections |

So LINQ is not magic. **It is the loop from section 1, written once by Microsoft, with the condition passed in as a lambda.**

### Writing it yourself

> **Exam:** ⏭️ **Beyond the exam.** Proof that LINQ is just a loop. Not asked.

To prove it, here is our own `MyWhere`. It behaves exactly like `Where`:

```csharp
// Program
using System;
using System.Collections.Generic;

static class MyLinq
{
    public static IEnumerable<T> MyWhere<T>(this IEnumerable<T> source, Func<T, bool> rule)
    {
        foreach (T item in source)
        {
            if (rule(item))
            {
                yield return item;
            }
        }
    }
}

class Program
{
    static void Main()
    {
        int[] marks = { 85, 38, 92, 55, 25, 74 };
        IEnumerable<int> passed = marks.MyWhere(m => m >= 40);
        Console.WriteLine(string.Join(", ", passed));

        string[] names = { "Ram", "Sita", "Shyam" };
        IEnumerable<string> sNames = names.MyWhere(n => n.StartsWith("S"));
        Console.WriteLine(string.Join(", ", sNames));
    }
}
```

Output:
```
85, 92, 55, 74
Sita, Shyam
```

### Query syntax vs method syntax

> **Exam:** ✅ **Must know.** A likely short-answer comparison.

| Query syntax | Method syntax |
|---|---|
| `from s in students where s.Marks >= 40 select s.Name` | `students.Where(s => s.Marks >= 40).Select(s => s.Name)` |
| Looks like SQL | Looks like normal method calls with lambdas |
| Easier to read for `join` and `group` | Shorter for simple queries |
| Compiler converts it to method syntax | What actually runs |
| Only some operators (`where`, `select`, `orderby`, `group`, `join`) | **All** operators (`Count`, `Sum`, `First`, `Take`, ...) |

You can mix them: `(from s in students where s.Marks >= 40 select s).Count()`.

In Unit 5 (EF Core) code you'll mostly see **method syntax**: `db.Students.Where(s => s.Marks >= 40).ToList()`.

## 6. The operators you need

> **Exam:** ✅ **Must know.** `Where`, `Select`, `OrderBy`, `OrderByDescending`, `Count`, `Sum`, `Average`, `Max`, `Min`, `First`, `FirstOrDefault`, `ToList`. 🙂 **Good to know.** `ThenBy`, `Any`, `All`, `Take`, `Skip`, `Distinct`.

All examples use the five students from section 4.

```csharp
// Program
using System;
using System.Collections.Generic;
using System.Linq;

class Student
{
    public int Roll { get; set; }
    public string Name { get; set; }
    public string Faculty { get; set; }
    public double Marks { get; set; }

    public Student(int roll, string name, string faculty, double marks)
    {
        Roll = roll;
        Name = name;
        Faculty = faculty;
        Marks = marks;
    }
}

class Program
{
    static void Main()
    {
        List<Student> students = new List<Student>();
        students.Add(new Student(1, "Ram", "BCA", 85));
        students.Add(new Student(2, "Sita", "CSIT", 92));
        students.Add(new Student(3, "Hari", "BCA", 38));
        students.Add(new Student(4, "Gita", "CSIT", 74));
        students.Add(new Student(5, "Shyam", "BIT", 55));

        // --- Filtering ---
        List<Student> passed = students.Where(s => s.Marks >= 40).ToList();
        Console.WriteLine("Where:   " + passed.Count + " passed");

        // --- Projection ---
        List<string> names = students.Select(s => s.Name).ToList();
        Console.WriteLine("Select:  " + string.Join(", ", names));

        // --- Sorting ---
        IEnumerable<Student> byMarks = students.OrderByDescending(s => s.Marks);
        Console.WriteLine("OrderByDescending: " + string.Join(", ", byMarks.Select(s => s.Name)));

        IEnumerable<Student> byFacultyThenName = students.OrderBy(s => s.Faculty).ThenBy(s => s.Name);
        Console.WriteLine("OrderBy + ThenBy:  " + string.Join(", ", byFacultyThenName.Select(s => s.Faculty + "-" + s.Name)));

        // --- Aggregation: return one value ---
        Console.WriteLine("Count:   " + students.Count());
        Console.WriteLine("Count(BCA): " + students.Count(s => s.Faculty == "BCA"));
        Console.WriteLine("Sum:     " + students.Sum(s => s.Marks));
        Console.WriteLine("Average: " + students.Average(s => s.Marks));
        Console.WriteLine("Max:     " + students.Max(s => s.Marks));
        Console.WriteLine("Min:     " + students.Min(s => s.Marks));

        // --- Element: return one item ---
        Student first = students.First(s => s.Faculty == "CSIT");
        Console.WriteLine("First CSIT: " + first.Name);

        Student? none = students.FirstOrDefault(s => s.Faculty == "BBA");
        Console.WriteLine("FirstOrDefault BBA: " + (none == null ? "null" : none.Name));

        Student topper = students.OrderByDescending(s => s.Marks).First();
        Console.WriteLine("Topper:  " + topper.Name);

        // --- Quantifiers: return true/false ---
        Console.WriteLine("Any failed?  " + students.Any(s => s.Marks < 40));
        Console.WriteLine("All above 30? " + students.All(s => s.Marks > 30));

        // --- Partitioning ---
        IEnumerable<string> top2 = students.OrderByDescending(s => s.Marks).Take(2).Select(s => s.Name);
        Console.WriteLine("Take(2): " + string.Join(", ", top2));
        IEnumerable<string> page2 = students.Skip(2).Take(2).Select(s => s.Name);
        Console.WriteLine("Skip(2).Take(2): " + string.Join(", ", page2));

        // --- Set ---
        IEnumerable<string> faculties = students.Select(s => s.Faculty).Distinct();
        Console.WriteLine("Distinct: " + string.Join(", ", faculties));
    }
}
```

Output:
```
Where:   4 passed
Select:  Ram, Sita, Hari, Gita, Shyam
OrderByDescending: Sita, Ram, Gita, Shyam, Hari
OrderBy + ThenBy:  BCA-Hari, BCA-Ram, BIT-Shyam, CSIT-Gita, CSIT-Sita
Count:   5
Count(BCA): 2
Sum:     344
Average: 68.8
Max:     92
Min:     38
First CSIT: Sita
FirstOrDefault BBA: null
Topper:  Sita
Any failed?  True
All above 30? True
Take(2): Sita, Ram
Skip(2).Take(2): Hari, Gita
Distinct: BCA, CSIT, BIT
```

### Operator table

| Group | Operator | Returns | SQL equivalent |
|---|---|---|---|
| Filtering | `Where(s => ...)` | items that match | `WHERE` |
| Projection | `Select(s => ...)` | a new value for each item | `SELECT` columns |
| Sorting | `OrderBy`, `OrderByDescending` | sorted items | `ORDER BY ... ASC/DESC` |
| | `ThenBy`, `ThenByDescending` | second sort key | `ORDER BY a, b` |
| Aggregation | `Count`, `Sum`, `Average`, `Max`, `Min` | one number | `COUNT`, `SUM`, `AVG`, `MAX`, `MIN` |
| Element | `First`, `FirstOrDefault` | one item | `SELECT TOP 1` |
| | `Single`, `SingleOrDefault` | exactly one item, error if more | |
| Quantifier | `Any`, `All`, `Contains` | `true`/`false` | `EXISTS` |
| Partitioning | `Take(n)`, `Skip(n)` | first n / all but first n | `TOP`, `OFFSET` |
| Set | `Distinct` | without duplicates | `DISTINCT` |
| Grouping | `GroupBy` | groups (section 7) | `GROUP BY` |
| Joining | `Join` | combined items (section 8) | `JOIN` |
| Conversion | `ToList`, `ToArray`, `ToDictionary` | a real collection, runs the query now | |

### First vs FirstOrDefault vs Single

> **Exam:** 👍 **Should know.** Unit 5 programs use `FirstOrDefault` all the time.

| | Nothing matches | Several match |
|---|---|---|
| `First` | 💥 throws `InvalidOperationException` | returns the first |
| `FirstOrDefault` | returns `null` (or `0` for numbers) | returns the first |
| `Single` | 💥 throws | 💥 throws |
| `SingleOrDefault` | returns `null` | 💥 throws |

Use `FirstOrDefault` when the item might not exist, for example looking up a student by roll number, and check for `null`. You'll see `db.Students.FirstOrDefault(s => s.Id == id)` in every Unit 5 program.

## 7. Grouping

> **Exam:** 👍 **Should know.** Needed for mock Q5.

Grouping puts items that share a key into buckets, like `GROUP BY` in SQL. Here: students per faculty.

```csharp
// Program
using System;
using System.Collections.Generic;
using System.Linq;

class Student
{
    public int Roll { get; set; }
    public string Name { get; set; }
    public string Faculty { get; set; }
    public double Marks { get; set; }

    public Student(int roll, string name, string faculty, double marks)
    {
        Roll = roll;
        Name = name;
        Faculty = faculty;
        Marks = marks;
    }
}

class Program
{
    static void Main()
    {
        List<Student> students = new List<Student>();
        students.Add(new Student(1, "Ram", "BCA", 85));
        students.Add(new Student(2, "Sita", "CSIT", 92));
        students.Add(new Student(3, "Hari", "BCA", 38));
        students.Add(new Student(4, "Gita", "CSIT", 74));
        students.Add(new Student(5, "Shyam", "BIT", 55));

        // 1. Query syntax
        IEnumerable<IGrouping<string, Student>> groups = from s in students
                                                         group s by s.Faculty;

        foreach (IGrouping<string, Student> g in groups)
        {
            Console.WriteLine(g.Key + " (" + g.Count() + " students)");
            foreach (Student s in g)
            {
                Console.WriteLine("  " + s.Name);
            }
        }

        // 2. Method syntax, with a summary per group
        var summary = students
            .GroupBy(s => s.Faculty)
            .Select(g => new
            {
                Faculty = g.Key,
                Count = g.Count(),
                Average = g.Average(s => s.Marks),
                Top = g.OrderByDescending(s => s.Marks).First().Name
            })
            .OrderByDescending(x => x.Average);

        Console.WriteLine("Faculty  Count  Average  Top");
        foreach (var x in summary)
        {
            Console.WriteLine(x.Faculty + "  " + x.Count + "  " + x.Average + "  " + x.Top);
        }
    }
}
```

Output:
```
BCA (2 students)
  Ram
  Hari
CSIT (2 students)
  Sita
  Gita
BIT (1 students)
  Shyam
Faculty  Count  Average  Top
CSIT  2  83  Sita
BCA  2  61.5  Ram
BIT  1  55  Shyam
```

### How to read a group

A group, `IGrouping<string, Student>`, is two things at once:
- **`g.Key`**: what the items have in common (`"BCA"`)
- **the items themselves**: you can `foreach` over `g`, or call `g.Count()`, `g.Average(...)`, `g.Max(...)` on it

To filter groups (SQL `HAVING`), put a `Where` **after** `GroupBy`:

```csharp
students.GroupBy(s => s.Faculty).Where(g => g.Count() > 1)   // only faculties with 2+ students
```

This is the pattern of **mock Q5**; see the answer in section 13.

## 8. Joining

> **Exam:** 🙂 **Good to know.** Not asked so far.

`join` combines two collections on a matching key, like SQL `JOIN`. Here, faculty codes are matched with their full names:

```csharp
// Program
using System;
using System.Collections.Generic;
using System.Linq;

class Student
{
    public string Name { get; set; }
    public string Faculty { get; set; }

    public Student(string name, string faculty)
    {
        Name = name;
        Faculty = faculty;
    }
}

class FacultyInfo
{
    public string Code { get; set; }
    public string FullName { get; set; }

    public FacultyInfo(string code, string fullName)
    {
        Code = code;
        FullName = fullName;
    }
}

class Program
{
    static void Main()
    {
        List<Student> students = new List<Student>();
        students.Add(new Student("Ram", "BCA"));
        students.Add(new Student("Sita", "CSIT"));
        students.Add(new Student("Shyam", "BIT"));

        List<FacultyInfo> faculties = new List<FacultyInfo>();
        faculties.Add(new FacultyInfo("BCA", "Bachelor in Computer Application"));
        faculties.Add(new FacultyInfo("CSIT", "BSc Computer Science and IT"));

        var result = from s in students
                     join f in faculties on s.Faculty equals f.Code
                     select new { s.Name, f.FullName };

        foreach (var r in result)
        {
            Console.WriteLine(r.Name + " studies " + r.FullName);
        }
    }
}
```

Output:
```
Ram studies Bachelor in Computer Application
Sita studies BSc Computer Science and IT
```

Notes:
- The keyword is **`equals`**, not `==`.
- Shyam doesn't appear because there's no `BIT` row in `faculties`. This is an **inner join**: only matching pairs are kept.
- In EF Core you rarely write `join` yourself. Related tables are loaded through navigation properties with `Include`.

## 9. Deferred and immediate execution

> **Exam:** 👍 **Should know.** A likely short-answer comparison, and it's in your quick revision sheet.

A LINQ query **doesn't run when you write it**. It runs when you **use the results**: loop over them, or call `ToList()`, `Count()`, `First()`, and so on.

```csharp
// Program
using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        List<int> marks = new List<int>();
        marks.Add(85);
        marks.Add(38);

        // Deferred: this only DESCRIBES the query
        IEnumerable<int> passedLater = marks.Where(m => m >= 40);

        // Immediate: ToList() runs the query NOW and stores the results
        List<int> passedNow = marks.Where(m => m >= 40).ToList();

        marks.Add(92);   // change the source afterwards

        Console.WriteLine("Deferred:  " + string.Join(", ", passedLater));
        Console.WriteLine("Immediate: " + string.Join(", ", passedNow));
    }
}
```

Output:
```
Deferred:  85, 92
Immediate: 85
```

- `passedLater` ran only at the `Console.WriteLine`, so it saw 92, which was added later.
- `passedNow` ran at `ToList()`, before 92 existed.

| Deferred execution | Immediate execution |
|---|---|
| Query runs when results are used | Query runs straight away |
| Operators: `Where`, `Select`, `OrderBy`, `GroupBy`, `Take`... | Operators: `ToList`, `ToArray`, `Count`, `Sum`, `Average`, `First`... |
| Sees the latest data | Stores a snapshot |
| Runs **again** every time you loop | Runs once |

**Why it matters for databases:** with EF Core, every loop over a deferred query **sends a new SQL query** to the database. Call `ToList()` once if you'll use the results several times.

## 10. LINQ to SQL and EF Core

> **Exam:** 👍 **Should know.** The LINQ vs ADO.NET table. You'll use the CRUD code in Unit 5 anyway.

LINQ to SQL (and its successor, **LINQ to Entities** in Entity Framework) lets you query a database table as if it were a `List<T>`. You write C#, and it **generates the SQL for you**.

```csharp
// EF Core (Unit 5): db.Students is a table in the database
List<Student> csit = db.Students
                       .Where(s => s.Faculty == "CSIT")
                       .OrderByDescending(s => s.Marks)
                       .ToList();
```

The provider turns that into SQL and sends it to SQL Server:

```sql
SELECT * FROM Students WHERE Faculty = 'CSIT' ORDER BY Marks DESC
```

The query is **exactly the same** LINQ you used on a `List<Student>` in section 6. Only the source changed. That's the whole point of LINQ.

### CRUD, not just reading

Your class notes point out that LINQ to SQL can also change data. In EF Core:

```csharp
// Create
db.Students.Add(new Student { Name = "Gita", Faculty = "CSIT", Marks = 74 });

// Read
Student? s = db.Students.FirstOrDefault(x => x.Roll == 1);

// Update
if (s != null) { s.Marks = 90; }

// Delete
db.Students.RemoveRange(db.Students.Where(x => x.Marks < 40));

db.SaveChanges();   // sends INSERT, UPDATE and DELETE to the database
```

### LINQ vs ADO.NET (plain SQL strings)

| ADO.NET | LINQ (LINQ to SQL / EF Core) |
|---|---|
| You write SQL as a **string** | You write C#; SQL is generated |
| SQL errors found **at run time** by the database server | Errors found **at compile time** by the C# compiler |
| Not type safe: columns come back as `object` | Type safe: you get `Student` objects |
| Must open connections and read rows yourself | Connection and mapping handled for you |
| Risk of SQL injection if strings are joined | Values become parameters, safe by default |
| Faster, full control | Less code, slightly slower |

That "runtime vs compile-time checking" line is the key point from your class notes.

### IEnumerable vs IQueryable (one line)

> **Exam:** ⏭️ **Beyond the exam.**

On a database, the query is an `IQueryable<T>`, not `IEnumerable<T>`. The difference: `IQueryable` turns your lambdas into **SQL that runs on the database server**, while `IEnumerable` runs them **in your program's memory**. You only need this if asked; the LINQ you write looks the same.

## 11. LINQ to XML

> **Exam:** 🙂 **Good to know.** One line in the short note is enough.

The same idea applied to XML. `XElement` (in `System.Xml.Linq`) loads an XML document, and `Elements("...")` gives you a sequence you can query.

```csharp
// Program
using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

class Program
{
    static void Main()
    {
        string xml = @"
<students>
  <student><name>Ram</name><marks>85</marks></student>
  <student><name>Hari</name><marks>38</marks></student>
  <student><name>Sita</name><marks>92</marks></student>
</students>";

        XElement root = XElement.Parse(xml);   // XElement.Load("file.xml") for a file

        IEnumerable<string> passed = from s in root.Elements("student")
                                     where (int)s.Element("marks")! >= 40
                                     orderby (string)s.Element("name")!
                                     select (string)s.Element("name")!;

        foreach (string name in passed)
        {
            Console.WriteLine(name);
        }
    }
}
```

Output:
```
Ram
Sita
```

`(int)s.Element("marks")` reads the element's text as an `int`. The `!` only silences a nullable warning; leave it out in the exam. You won't need more LINQ to XML than this.

## 12. Common traps

> **Exam:** 🙂 **Good to know.** Saves time in labs. Not asked in the exam.

### Writing select first, like SQL

```csharp
var q = select m from m in marks;   // ❌ compile error
var q = from m in marks select m;   // ✅ from first, select last
```

### Using == in a join

```csharp
join f in faculties on s.Faculty == f.Code       // ❌
join f in faculties on s.Faculty equals f.Code   // ✅
```

### First on an empty result

```csharp
Student s = students.First(x => x.Roll == 99);   // 💥 InvalidOperationException: Sequence contains no matching element
```

Use `FirstOrDefault` and check for `null`.

### Expecting the query to have run already

A query without `ToList()` is only a description. If the source changes before you loop, the results change too (section 9). And if you loop twice over a database query, it hits the database twice.

### Average on an empty sequence

`new List<int>().Average()` throws `InvalidOperationException`. Check with `Any()` first.

### Forgetting `using System.Linq;`

Without it, `marks.Where(...)` gives "'int[]' does not contain a definition for 'Where'". That's because `Where` is an extension method (section 5): it only exists when its namespace is imported.

### Array syntax from C or Java

```csharp
int arr[] = { 1, 2, 3 };   // ❌ C/Java syntax, does not compile in C#
int[] arr = { 1, 2, 3 };   // ✅
```

## 13. Exam answers

> **Exam:** ✅ **Must know.** Learn these by heart.

### Short note: LINQ (2078 B12)

**LINQ (Language Integrated Query)** is a feature of C# and .NET (introduced in .NET 3.5 / C# 3.0) that lets you query data from different sources (arrays, collections, databases, XML) with one uniform syntax written directly in C#. It lives in the `System.Linq` namespace.

**Types:**
1. **LINQ to Objects:** queries in-memory arrays and collections.
2. **LINQ to SQL / Entities:** queries relational databases; the query is translated to SQL.
3. **LINQ to XML:** queries and edits XML documents.
4. **LINQ to DataSet:** queries ADO.NET DataSets.

**Two syntaxes:**
- **Query syntax:** SQL-like: `from s in students where s.Marks >= 40 select s.Name`
- **Method syntax:** extension methods with lambdas: `students.Where(s => s.Marks >= 40).Select(s => s.Name)`

The compiler converts query syntax into method syntax.

**Advantages:**
1. **One syntax** for every data source.
2. **Compile-time checking**: errors are found by the compiler, not at run time.
3. **Type safety and IntelliSense**: results are typed objects.
4. **Less code**: no manual loops, `if`s and temporary lists.
5. **Readable**: the query says *what* you want, not *how* to loop.
6. **Safe from SQL injection** with databases, because values become parameters.

**Disadvantages:** slightly slower than hand-written loops or SQL, and complex queries can generate inefficient SQL.

**Example:**

```csharp
int[] marks = { 85, 38, 92, 55 };
var passed = from m in marks
             where m >= 40
             orderby m descending
             select m;
foreach (int m in passed)
{
    Console.WriteLine(m);   // 92 85 55
}
```

### Program: group, count, average, top (mock Q5)

> Given employees with name, department and salary, show for each department with more than one employee the headcount, average salary and highest-paid person, sorted by average salary descending.

```csharp
// Program
using System;
using System.Collections.Generic;
using System.Linq;

class Employee
{
    public string Name { get; set; }
    public string Dept { get; set; }
    public double Salary { get; set; }

    public Employee(string name, string dept, double salary)
    {
        Name = name;
        Dept = dept;
        Salary = salary;
    }
}

class Program
{
    static void Main()
    {
        List<Employee> emps = new List<Employee>();
        emps.Add(new Employee("Ram", "IT", 50000));
        emps.Add(new Employee("Sita", "IT", 70000));
        emps.Add(new Employee("Hari", "HR", 40000));
        emps.Add(new Employee("Gita", "HR", 44000));
        emps.Add(new Employee("Shyam", "Law", 90000));

        var result = from e in emps
                     group e by e.Dept into g
                     where g.Count() > 1
                     let avg = g.Average(x => x.Salary)
                     orderby avg descending
                     select new
                     {
                         Dept = g.Key,
                         Count = g.Count(),
                         Average = avg,
                         Top = g.OrderByDescending(x => x.Salary).First().Name
                     };

        foreach (var r in result)
        {
            Console.WriteLine(r.Dept + "  " + r.Count + "  " + r.Average + "  " + r.Top);
        }
    }
}
```

Output:
```
IT  2  60000  Sita
HR  2  42000  Gita
```

How it works:
- `group e by e.Dept into g`: one group per department, named `g` so we can keep querying it.
- `where g.Count() > 1`: filters **groups** (like SQL `HAVING`), so Law is dropped.
- `let avg = ...`: stores a value so we don't calculate it twice.
- `select new { ... }`: an anonymous type with the four columns.

The same in method syntax (what your mock answer file uses):

```csharp
var result = emps.GroupBy(e => e.Dept)
                 .Where(g => g.Count() > 1)
                 .Select(g => new
                 {
                     Dept = g.Key,
                     Count = g.Count(),
                     Average = g.Average(x => x.Salary),
                     Top = g.OrderByDescending(x => x.Salary).First().Name
                 })
                 .OrderByDescending(x => x.Average);
```

### Query syntax vs method syntax (short answer)

Use the table at the end of [section 5](#query-syntax-vs-method-syntax).

### Deferred vs immediate execution (short answer)

Use the table in [section 9](#9-deferred-and-immediate-execution).

## 14. Practice

> **Exam:** Exercises 1, 3, 4 and 7 are closest to exam questions. The rest are extra.

1. **Even numbers:** from `int[] n = { 5, 2, 8, 1, 10, 7 }`, get the even numbers in descending order. Write it in both query and method syntax. (Sections 3, 5)
2. **Names:** from `string[] names = { "Ram", "Sita", "Shyam", "Hari", "Sabin" }`, get names starting with "S", sorted, in upper case. (Hint: `Select(n => n.ToUpper())`.) (Sections 3, 6)
3. **Books:** make a `Book` class (Title, Author, Price, Year). Using LINQ, print: books under Rs. 500; the most expensive book; the average price; the number of books after 2020; titles sorted by year then title. (Section 6)
4. **Grouping:** group the books by author and print each author with their book count and total price. Show only authors with 2 or more books. (Section 7)
5. **Deferred:** predict the output, then run it:
   ```csharp
   List<int> a = new List<int> { 1, 2, 3 };
   var q = a.Select(x => x * 10);
   a.Add(4);
   Console.WriteLine(string.Join(",", q));
   ```
   (Section 9)
6. **Your own operator:** write `MySelect<T, TResult>(this IEnumerable<T> source, Func<T, TResult> map)` like `MyWhere` in section 5, and use it to double every number in an array. (Section 5)
7. **Short note:** close this file and write the LINQ short note from memory in 10 minutes. Then compare it with section 13.
