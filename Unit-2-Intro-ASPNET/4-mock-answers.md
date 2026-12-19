# Unit 2: mock answers

Try [3-mock-questions.md](3-mock-questions.md) first.

## Q1. One DLL, two operating systems (5 marks)

- The C# compiler produces **MSIL**, which is independent of CPU and OS. A C++ compiler produces native code for one platform.
- Each OS has its own **CLR**. Its **JIT** compiles the same MSIL into native code for that machine.
- The DLL's metadata tells the CLR its types and references, so no registry entry is needed.

**It fails on Linux when:**

- the needed .NET runtime version is not installed,
- it uses Windows-only APIs (WPF, WinForms, Registry),
- it calls a native Windows DLL through P/Invoke,
- it was published self-contained for `win-x64`,
- it hard-codes paths such as `C:\data` or ignores case-sensitive file names.

---

## Q2. CLR, CLI, CTS, CLS, .NET CLI (5 marks)

| Term | What it is | Example |
| --- | --- | --- |
| CLI | Open standard (ECMA-335) for running code | The specification document |
| CLR | Microsoft's implementation of the CLI | Runs your app |
| CTS | Defines all types | `int` = `System.Int32` |
| CLS | Subset of rules every language supports | No public `uint` |
| .NET CLI | Command-line tool | `dotnet build` |

```csharp
[assembly: CLSCompliant(true)]

public class Account
{
    public uint Balance;       // in the CTS, but not CLS-compliant
    public int balance;        // differs only by case: not CLS-compliant
}
```

`uint` is a valid CTS type, but some .NET languages do not support unsigned types. Two public names that differ only by case cannot be told apart in VB.NET, which ignores case. The compiler gives warnings, not errors.

---

## Q3. JIT vs AOT (5 marks)

| JIT | AOT |
| --- | --- |
| Compiles at run time | Compiles at publish time |
| Ships MSIL | Ships native code |
| Slower start | Fast start |
| Same file runs on many platforms | One build per platform |
| Can optimize using run-time data | No run-time optimization |
| Full reflection support | Reflection is limited |

The first request is slower because its methods have not been compiled yet. The JIT compiles each method on first call, and the app also loads assemblies and builds its services. Later calls reuse the native code in memory. ReadyToRun publishing or a warm-up request reduces the delay.

---

## Q4. Garbage collection scenario (5 marks)

- The garbage collector frees **managed memory** only, and it runs when memory is needed, not at once.
- A file handle is an **unmanaged resource** from the OS. Until the object is finalized, the handle stays open, so handles run out or the file stays locked.
- The fix is to release it yourself with `IDisposable` through `using`.

```csharp
public class Reader
{
    public string Read(string path)
    {
        using FileStream fs = new FileStream(path, FileMode.Open);
        using StreamReader sr = new StreamReader(fs);
        return sr.ReadToEnd();
    }   // Dispose() is called here, even if an exception occurs
}
```

**Generations:** 0 holds new objects, 1 is a buffer, 2 holds long-lived objects. Generation 0 is collected most often, because most objects die young.

---

## Q5. Unit test with many cases (5 marks)

```csharp
public class Exam
{
    public string Grade(int marks)
    {
        if (marks < 0 || marks > 60)
            throw new ArgumentOutOfRangeException(nameof(marks));
        return marks >= 24 ? "Pass" : "Fail";
    }
}

public class ExamTests
{
    [Theory]
    [InlineData(0, "Fail")]
    [InlineData(23, "Fail")]
    [InlineData(24, "Pass")]
    [InlineData(60, "Pass")]
    public void Grade_ValidMarks_ReturnsResult(int marks, string expected)
    {
        var exam = new Exam();                // Arrange
        string actual = exam.Grade(marks);    // Act
        Assert.Equal(expected, actual);       // Assert
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(61)]
    public void Grade_InvalidMarks_Throws(int marks)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Exam().Grade(marks));
    }
}
```

Run with `dotnet test`. Good tests check each boundary and both sides of it.

---

## Q6. Choosing a platform (10 marks)

**(a)**

| Need | .NET Framework | .NET (Core) | Mono |
| --- | --- | --- | --- |
| Linux hosting | No | Yes | Yes, but not the modern choice |
| Performance | Moderate | High | Moderate |
| Mobile app | No | Yes, through .NET MAUI | Yes, the older Xamarin way |
| Microservices, Docker | Weak | Strong | Weak |
| New features | No | Yes | Limited |

**Choice:** .NET (Core).

**(b)** No. Web Forms depends on `System.Web`, ViewState and IIS, which .NET Core does not have. The UI must be rewritten in MVC, Razor Pages or Blazor. Business classes can often be reused.

**(c) Plan**

1. Add tests around current business rules.
2. Move business and data code into class libraries, targeting .NET Standard 2.0 so that both systems can use them.
3. Build a Web API in ASP.NET Core for the web and mobile clients.
4. Replace pages one at a time, with a reverse proxy sending each URL to the old or new system.
5. Move to Linux, then switch off the old system.

**(d)**

```bash
dotnet new sln -n Bank
dotnet new mvc -n Bank.Web
dotnet new xunit -n Bank.Tests
dotnet sln add Bank.Web Bank.Tests
dotnet add Bank.Tests reference Bank.Web
dotnet test
dotnet publish Bank.Web -c Release -r linux-x64 --self-contained true -o out
```

`--self-contained true` packs the runtime, so the server does not need .NET installed.

**Marking guide:** (a) 3, (b) 2, (c) 3, (d) 2.
