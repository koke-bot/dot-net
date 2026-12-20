# Unit 2 (Introduction to .NET): exam answers only

No concepts here, only **what to write**. Every Unit 2 question from 2078–2082 plus the model paper, with the answer ready to reproduce. For explanations, see [Unit 2 notes](../../Unit-2-Intro-ASPNET/7-hands-on-notes.md).

**Priority:** 🔴 asked 3+ times · 🟠 asked twice · 🟢 asked once or only in the model paper.

---

## How to score from this unit

| Paper | Type | Question |
|---|---|---|
| 2082 B5 | Short | .NET architecture and design principles |
| 2078 B5 (part) | Short | .NET architecture and design principles |
| 2079 B8 | Short | .NET vs ASP.NET. How to test .NET Core applications |
| 2078 A2 (part) | Long | Procedure to build, run and deploy .NET Core apps (+ Unit 9) |
| 2079 A1 (part) | Long | Purpose of a web form |
| Model A3 (part) | Long | .NET vs .NET Core vs Mono. Compilation and execution with CLI, MSIL, CLR |

| Topic | Times | Priority |
|---|---|---|
| **.NET architecture + design principles** | 2 (78, 82) + model | 🟠 the same question twice, word for word |
| Build, run, test with the CLI | 1 + part of a long one | 🟢 |
| .NET vs ASP.NET + testing | 1 | 🟢 |
| Web Forms purpose | 1 | 🟢 |
| .NET Framework vs .NET Core vs Mono | model only | 🟢 |

**What to expect:** **architecture + design principles** is the most likely Unit 2 question (2 of the last 5 papers). A "build, run and deploy" part can appear inside a long question together with Unit 9.

**Learn in this order:** architecture + principles → CLI commands → .NET vs ASP.NET + testing → the rest.

---

## The past questions, with answers

### 2082 B5 and 2078 B5 (short, 5 marks): *.NET architecture and design principles.* 🟠

> *.NET is a development platform in which source code in any .NET language is compiled to an intermediate language (MSIL) and executed by a common runtime (CLR), using a shared type system and class library.*

**Compilation and execution (draw this):**
```
Source (C#, VB.NET, F#)
        │  language compiler (dotnet build)
        ▼
MSIL + metadata  =  assembly (.dll / .exe)       ← CPU-independent
        │  CLR loads it; the JIT compiler converts it at run time
        ▼
Native machine code  ──►  CPU
```

**Architecture (draw this):**
```
┌──────────── C#  │  VB.NET  │  F# ───────────┐
│  Class library (BCL / FCL): ASP.NET, ADO.NET│
│  CTS + CLS (common types and rules)         │
│  CLR: JIT, GC, security, exceptions, threads│
└──────────── Operating system ───────────────┘
```

| Component | Role |
|---|---|
| **CLR** (Common Language Runtime) | the execution engine: loads assemblies, **JIT**-compiles MSIL to native code, **garbage collection**, type safety, exception handling, threads, security |
| **MSIL / CIL** | CPU-independent intermediate code produced by every .NET compiler |
| **JIT** | converts MSIL to native code method by method on first call, then caches it |
| **CTS** (Common Type System) | defines all data types so they mean the same in every language (C# `int` = VB `Integer` = `System.Int32`); value vs reference types |
| **CLS** (Common Language Specification) | a subset of CTS rules every language must follow for cross-language use (e.g. no public `uint`, no names differing only by case) |
| **BCL / FCL** | ready-made classes: collections, I/O, networking (BCL), plus ASP.NET, ADO.NET, WinForms (FCL) |
| **Assembly** | the unit of deployment: MSIL + metadata + manifest (name, version, dependencies) |

**Design principles:**

| Principle | Delivered by |
|---|---|
| **Language independence** | every language compiles to the same MSIL; CTS + CLS |
| **Interoperability** | can call native DLLs and COM components |
| **Portability** (cross-platform) | MSIL + a CLR for each OS |
| **Automatic memory management** | garbage collector |
| **Type safety and security** | CLR verification, no raw pointers by default |
| **Simplified deployment** | self-describing assemblies, side-by-side versions (no "DLL hell") |
| **Rich class library** | BCL / FCL |

⚠️ **CLI** (Common Language **Infrastructure**) = the standard describing MSIL, CTS and the runtime. **.NET CLI** = the `dotnet` command. Write which one you mean.

---

### Model A3 (part): *.NET vs .NET Core vs Mono. Compilation and execution with CLI, MSIL and CLR.* 🟢

**Compilation and execution:** use the compilation diagram and the component table from 2082 B5 above. In one line:

> *The compiler converts source code into CPU-independent MSIL stored in an assembly; at run time the CLR's JIT compiler converts the MSIL into native code, method by method, and the CLR manages its execution (GC, security, exceptions). The CLI (Common Language Infrastructure) is the standard that defines MSIL, CTS and this runtime behaviour.*

**.NET Framework vs .NET Core vs Mono:**

| | .NET Framework | .NET Core / .NET 5+ | Mono |
|---|---|---|---|
| Platforms | Windows only | Windows, Linux, macOS | Linux, macOS, Android, iOS |
| Source | mostly closed | open source | open source |
| Install | one system-wide version | **side by side**, or self-contained | bundled with the app |
| Performance | good | highest | moderate |
| Used for | Web Forms, WinForms, WPF (legacy) | ASP.NET Core, cloud, microservices, Docker | Xamarin mobile apps, Unity games |
| Status | maintenance only (4.8.1 is the last) | active, a new release every year | runtime used inside .NET for mobile |

---

### 2079 B8 (short, 5 marks): *Differentiate .NET and ASP.NET. How can you test .NET Core applications?* 🟢

**(a) .NET vs ASP.NET**

| .NET | ASP.NET Core |
|---|---|
| a complete development **platform** | a **web framework** built on .NET |
| any app: console, desktop, mobile, cloud, games | web apps, Web APIs, real-time apps |
| provides CLR, BCL, compilers, SDK | adds HTTP, Kestrel, middleware, routing, MVC, Razor, Identity |
| project SDK: `Microsoft.NET.Sdk` | project SDK: `Microsoft.NET.Sdk.Web` |
| example: a console calculator | example: your Student website |

Analogy: .NET is to ASP.NET Core what **PHP is to Laravel**.

**(b) Testing .NET Core apps**

Unit tests live in a separate test project (xUnit, NUnit or MSTest) and run with the CLI:
```bash
dotnet new xunit -o MyApp.Tests
dotnet add MyApp.Tests reference MyApp
dotnet test
```
```csharp
public class CalculatorTests
{
    [Fact]
    public void Add_2_and_3_returns_5()
    {
        Calculator calc = new Calculator();   // Arrange
        int result = calc.Add(2, 3);          // Act
        Assert.Equal(5, result);              // Assert
    }

    [Theory]
    [InlineData(1, 1, 2)]
    [InlineData(4, 5, 9)]
    public void Add_works(int a, int b, int expected)
    {
        Assert.Equal(expected, new Calculator().Add(a, b));
    }
}
```
`[Fact]` = one test case; `[Theory]` + `[InlineData]` = the same test with many inputs. Pattern: **Arrange, Act, Assert**. `dotnet test` prints passed/failed counts.

---

### 2078 A2 (part): *Procedure to build, run and deploy .NET Core apps.* 🟢

This file covers **build and run** (the CLI). The **deploy** part (IIS, Linux + Nginx, Docker, Azure) is in [Unit 9: exam answers](unit-9.md), under "2081 B4, 2080 A3, 2078 B11, 2078 A2".

```bash
dotnet new mvc -o MyApp                  # create
cd MyApp
dotnet restore                           # download NuGet packages
dotnet build                             # compile to MSIL (bin/Debug/net10.0/MyApp.dll)
dotnet run                               # build + start Kestrel (http://localhost:5000)
dotnet test                              # run unit tests
dotnet publish -c Release -o ./publish   # deployable folder
```
Then host the publish folder on IIS, Linux + Nginx, Docker or Azure (see Unit 9).

```
code → dotnet build → dotnet test → dotnet publish → copy to server → IIS / Nginx+Kestrel / Docker / Azure → browse
```

---

### 2079 A1 (part): *Purpose of a web form.* 🟢

> *ASP.NET Web Forms (2002, .NET Framework) let developers build web pages the way they built desktop forms: drag server controls onto a page and write event handlers in code-behind.*

- **Event-driven:** `Button_Click` in C#, like WinForms.
- **Server controls:** `<asp:TextBox>`, `<asp:Button>` render HTML for you.
- **ViewState:** a hidden field that keeps control values across postbacks, hiding HTTP's statelessness.
- **Postback:** the form posts back to the same page.
- **Rapid development:** drag-and-drop in Visual Studio.
- **Drawbacks** (why MVC replaced it): heavy ViewState, little control over HTML, hard to unit-test, Windows/IIS only. Not available in ASP.NET Core.

---

## If they ask something new

- **CLR:** the run-time engine of .NET; it loads assemblies, JIT-compiles MSIL and provides GC, type safety, exception handling, threads and security.
- **JIT:** converts MSIL to native code at run time, method by method on first call, and caches it, which is why the first request to an app is slower.
- **GC (garbage collector):** finds objects nothing refers to any more and frees their memory automatically; no `free()` or `delete`.
- **Managed vs unmanaged code:** managed code runs under the CLR (all C#), which manages its memory and types; unmanaged code (C/C++ DLLs, Windows APIs) runs directly on the OS, and the CLR can call it through interop but can't manage it.
- **Assembly:** the unit of deployment and versioning (`.dll`/`.exe`) containing MSIL, metadata (descriptions of every type) and a manifest (name, version, dependencies).
- **.NET Standard:** a specification of APIs shared by several runtimes; a library targeting `netstandard2.0` works on .NET Framework, .NET Core and Mono.

---

## Last-minute card

- **Architecture:** source → compiler → **MSIL** (assembly) → **CLR/JIT** → native code; CTS, CLS, BCL, GC
- **Principles:** language independence, interoperability, portability, memory management, type safety, simple deployment
- **CLI ≠ .NET CLI:** the standard vs the `dotnet` command
- **Framework vs Core vs Mono:** Windows-only, legacy · cross-platform, open source, side by side · mobile and Unity
- **.NET vs ASP.NET:** platform vs web framework (PHP vs Laravel)
- **CLI flow:** `new` → `restore` → `build` → `run` → `test` → `publish`
- **Testing:** xUnit, `[Fact]`, `[Theory]`, Arrange-Act-Assert, `dotnet test`
- **Web Forms:** server controls, event handlers, ViewState, postback; replaced by MVC
