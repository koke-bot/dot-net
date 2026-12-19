# Unit 1: hard mock questions

8 questions, 50 marks, suggested time 150 minutes. These are original questions, harder than the usual paper. Write each answer by hand, then check [4-mock-answers.md](4-mock-answers.md).

## Q1. Predict the output (5 marks)

Write the output and explain each line.

```csharp
A o = new B();
o.Show();
o.Hi();
((B)o).Hi();

class A
{
    public A() { Console.WriteLine("A ctor"); Show(); }
    public virtual void Show() { Console.WriteLine("A.Show"); }
    public void Hi() { Console.WriteLine("A.Hi"); }
}
class B : A
{
    int x = 5, y;
    public B() { y = 9; Console.WriteLine("B ctor"); }
    public override void Show() { Console.WriteLine($"B.Show {x} {y}"); }
    public new void Hi() { Console.WriteLine("B.Hi"); }
}
```

---

## Q2. Predict the output: closures and deferred execution (5 marks)

```csharp
var actions = new List<Action>();
for (int i = 0; i < 3; i++) actions.Add(() => Console.Write(i + " "));
foreach (var a in actions) a();
Console.WriteLine();

var list = new List<int> { 1, 5, 8 };
var q = list.Where(n => n > 4);
var fixedList = list.Where(n => n > 4).ToList();
list.Add(10);
Console.WriteLine(q.Count() + " " + fixedList.Count);
```
How would you make the first line print `0 1 2`?

---

## Q3. Constrained generic repository (5 marks)

Write a generic class `Repository<T>` that accepts only classes implementing `IEntity` (with an `Id`) and having a parameterless constructor. Support add (reject a duplicate ID), an indexer by ID, and a filter that takes a lambda.

---

## Q4. Trace the exception flow (5 marks)

```csharp
Console.WriteLine(Test(0));
Console.WriteLine(Test(5));

static int Test(int n)
{
    try
    {
        Console.WriteLine("try " + n);
        int r = 10 / n;
        return r;
    }
    catch (DivideByZeroException)
    {
        Console.WriteLine("catch");
        return -1;
    }
    finally
    {
        Console.WriteLine("finally");
    }
}
```
Also explain the difference between `throw;` and `throw ex;`.

---

## Q5. LINQ on objects (5 marks)

Given employees with name, department and salary, write LINQ to show, for each department with more than one employee, the headcount, average salary and highest-paid person, sorted by average salary descending.

---

## Q6. Custom attribute read by reflection (5 marks)

Create an attribute `Range2` with positional minimum and maximum and a named `Message`. Write a validator that checks any object's properties using reflection.

---

## Q7. Bank account with event and custom exception (10 marks)

Design a `BankAccount` class. Withdrawing more than the balance throws `InsufficientFundsException` carrying the shortage. Any balance below 1000 after a withdrawal raises a `LowBalance` event that passes the balance to subscribers. Use the standard event pattern. Explain why an event is used instead of a public delegate.

---

## Q8. Sequential vs concurrent async (10 marks)

(a) What is the difference between awaiting two tasks one by one and using `Task.WhenAll`? (b) Write a program that reads two files concurrently and reports the total length, handling a missing file. (c) Why can `.Result` be harmful?
