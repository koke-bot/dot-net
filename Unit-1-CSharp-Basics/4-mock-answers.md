# Unit 1: mock answers

Try [3-mock-questions.md](3-mock-questions.md) first.

## Q1. Predict the output (5 marks)

```text
A ctor
B.Show 5 0
B ctor
B.Show 5 9
A.Hi
B.Hi
```

- Field initializers of `B` run before the base constructor, so `x` is already 5. `y` is set in B's constructor, so it is still 0.
- `Show()` is virtual, so even inside A's constructor the B version runs.
- `Hi()` is hidden with `new`, so the reference type decides. `o` is type `A`, so `A.Hi` runs. After the cast, `B.Hi` runs.

**Lesson:** avoid calling virtual methods in a constructor.

---

## Q2. Predict the output: closures and deferred execution (5 marks)

```text
3 3 3 
3 2
```

- A lambda captures the *variable* `i`, not its value. All three lambdas run after the loop, when `i` is 3.
- `q` is deferred, so it runs at `Count()` and sees the added 10. `ToList()` ran immediately, so it has only 5 and 8.
- **Fix:** copy the variable inside the loop: `int c = i; actions.Add(() => Console.Write(c + " "));`

---

## Q3. Constrained generic repository (5 marks)

```csharp
var repo = new Repository<Student>();
repo.Add(new Student { Id = 1, Name = "Ram" });
repo.Add(new Student { Id = 2, Name = "Sita" });
Console.WriteLine(repo[2]!.Name);
foreach (var s in repo.Filter(x => x.Name.StartsWith("R"))) Console.WriteLine(s.Name);
try { repo.Add(new Student { Id = 1 }); }
catch (ArgumentException ex) { Console.WriteLine(ex.Message); }

interface IEntity { int Id { get; set; } }
class Student : IEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}
class Repository<T> where T : class, IEntity, new()
{
    private readonly Dictionary<int, T> items = new();
    public void Add(T item)
    {
        if (items.ContainsKey(item.Id))
            throw new ArgumentException($"Id {item.Id} already exists");
        items[item.Id] = item;
    }
    public T? this[int id] => items.TryGetValue(id, out var v) ? v : null;
    public IEnumerable<T> Filter(Func<T, bool> test) => items.Values.Where(test);
}
```

```text
Sita
Ram
Id 1 already exists
```

`where T : class, IEntity, new()` means a reference type, implementing `IEntity`, with a parameterless constructor. The constraint is what lets the code use `item.Id`. `new()` must come last.

---

## Q4. Trace the exception flow (5 marks)

```text
try 0
catch
finally
-1
try 5
finally
2
```

`finally` runs even when `try` or `catch` has a `return`. The return value is calculated first, then `finally` runs, then the method returns.

| `throw;` | `throw ex;` |
| --- | --- |
| Rethrows the same exception | Throws it again from this line |
| Keeps the original stack trace | Resets the stack trace |
| Preferred for debugging | Hides where the error began |

---

## Q5. LINQ on objects (5 marks)

```csharp
var emps = new List<Emp>
{
    new("Ram", "IT", 50000), new("Sita", "IT", 70000),
    new("Hari", "HR", 40000), new("Gita", "HR", 44000),
    new("Shyam", "Law", 90000)
};
var result = emps.GroupBy(e => e.Dept)
    .Where(g => g.Count() > 1)
    .Select(g => new
    {
        Dept = g.Key,
        Count = g.Count(),
        Avg = g.Average(e => e.Salary),
        Top = g.OrderByDescending(e => e.Salary).First().Name
    })
    .OrderByDescending(x => x.Avg);

foreach (var r in result)
    Console.WriteLine($"{r.Dept} {r.Count} {r.Avg} {r.Top}");

record Emp(string Name, string Dept, int Salary);
```

```text
IT 2 60000 Sita
HR 2 42000 Gita
```

`GroupBy` makes one group per department, `Where` after it filters groups (like SQL `HAVING`), and `Select` builds an anonymous object.

---

## Q6. Custom attribute read by reflection (5 marks)

```csharp
using System.Reflection;

Validator.Check(new Student { Age = 12 });
Validator.Check(new Student { Age = 20 });

[AttributeUsage(AttributeTargets.Property)]
class Range2Attribute : Attribute
{
    public int Min { get; }
    public int Max { get; }
    public string Message { get; set; } = "Invalid value";
    public Range2Attribute(int min, int max) { Min = min; Max = max; }
}
class Student
{
    [Range2(16, 60, Message = "Age must be 16 to 60")]
    public int Age { get; set; }
}
static class Validator
{
    public static void Check(object o)
    {
        foreach (PropertyInfo p in o.GetType().GetProperties())
        {
            var a = p.GetCustomAttribute<Range2Attribute>();
            if (a == null) continue;
            int v = (int)p.GetValue(o)!;
            Console.WriteLine(v < a.Min || v > a.Max ? a.Message : $"{p.Name} OK");
        }
    }
}
```

```text
Age must be 16 to 60
Age OK
```

`16, 60` are positional (constructor). `Message` is named (property). ASP.NET Core data annotations such as `[Range]` work in the same way.

---

## Q7. Bank account with event and custom exception (10 marks)

```csharp
var acc = new BankAccount(5000);
acc.LowBalance += (sender, e) => Console.WriteLine($"SMS: low balance {e.Balance}");
acc.LowBalance += (sender, e) => Console.WriteLine("Email sent");
try
{
    acc.Withdraw(2000);
    acc.Withdraw(2500);
    acc.Withdraw(800);
}
catch (InsufficientFundsException ex)
{
    Console.WriteLine($"{ex.Message}, short by {ex.Shortage}");
}

class InsufficientFundsException : Exception
{
    public decimal Shortage { get; }
    public InsufficientFundsException(decimal s) : base("Insufficient funds") { Shortage = s; }
}
class BalanceEventArgs : EventArgs
{
    public decimal Balance { get; }
    public BalanceEventArgs(decimal b) { Balance = b; }
}
class BankAccount
{
    public decimal Balance { get; private set; }
    public event EventHandler<BalanceEventArgs>? LowBalance;
    public BankAccount(decimal b) { Balance = b; }

    public void Withdraw(decimal amount)
    {
        if (amount > Balance)
            throw new InsufficientFundsException(amount - Balance);
        Balance -= amount;
        Console.WriteLine($"Withdrew {amount}, left {Balance}");
        if (Balance < 1000)
            LowBalance?.Invoke(this, new BalanceEventArgs(Balance));
    }
}
```

```text
Withdrew 2000, left 3000
Withdrew 2500, left 500
SMS: low balance 500
Email sent
Insufficient funds, short by 300
```

**Why an event and not a public delegate**

- Outside code can only use `+=` and `-=`.
- Outside code cannot raise it, so only the account can announce a low balance.
- Outside code cannot assign `=` and wipe out other subscribers.

**Marking guide:** exception class 2, event args and event 3, withdraw logic 2, main and output 2, explanation 1.

---

## Q8. Sequential vs concurrent async (10 marks)

**(a)**

| One by one | `Task.WhenAll` |
| --- | --- |
| Second starts after first ends | Both start at once |
| Total time = sum | Total time ≈ the longest |
| Use when the second needs the first's result | Use when tasks are independent |

**(b)**

```csharp
await File.WriteAllTextAsync("a.txt", "Hello");
await File.WriteAllTextAsync("b.txt", "World!");
Console.WriteLine(await TotalAsync("a.txt", "b.txt"));
Console.WriteLine(await TotalAsync("a.txt", "missing.txt"));

static async Task<int> TotalAsync(string f1, string f2)
{
    try
    {
        Task<string> t1 = File.ReadAllTextAsync(f1);   // started
        Task<string> t2 = File.ReadAllTextAsync(f2);   // started
        string[] r = await Task.WhenAll(t1, t2);
        return r[0].Length + r[1].Length;
    }
    catch (FileNotFoundException)
    {
        Console.WriteLine("A file is missing");
        return -1;
    }
}
```

```text
11
A file is missing
-1
```

**(c)** `.Result` blocks the current thread until the task ends. In a web app this wastes pool threads and lowers the number of requests served. In UI apps and classic ASP.NET it can also deadlock, because the continuation waits for the blocked thread. ASP.NET Core has no such synchronization context, but blocking still causes thread starvation. Use `await` all the way.
