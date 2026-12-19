# Unit 2: hands-on notes (remaining topics, to be discussed)

Unit 2 hasn't been done hands-on yet, so every topic below is marked ⏳. Each one has the concepts (with code that was actually built and run on .NET 10), the Laravel/PHP comparison, the line to write in the exam, and questions: quick checks, the past questions in exam form, and harder ones. The short theory is in [1-guide.md](1-guide.md); the original mock paper is in [3-mock-questions.md](3-mock-questions.md).

The examples use a small solution called **College**, built for these notes. It has three projects: `College.Core` (a class library with `Student` and `ResultService`), `College.App` (a console app that uses it) and `College.Tests` (xUnit tests). It's the same `Student` idea as your `learning` app, without the web part, so the focus stays on .NET itself.

**Marks:** ✅ must know · 👍 should know · 🙂 good to know · ⏭️ beyond the exam.

## Contents

1. [.NET architecture: CLR, MSIL, JIT, CTS, CLS, BCL, assemblies](#1-net-architecture-) ✅
2. [Design principles of .NET](#2-design-principles-of-net-) 👍
3. [.NET Framework vs .NET Core vs Mono](#3-net-framework-vs-net-core-vs-mono-) ✅
4. [.NET vs ASP.NET](#4-net-vs-aspnet-) ✅
5. [The ASP.NET family: Web Forms, MVC, Web API, Razor Pages, Blazor, Core](#5-the-aspnet-family-) ✅
6. [.NET CLI: create, build, run, test, publish](#6-net-cli-create-build-run-test-publish-) ✅
7. [Past questions, year by year](#7-past-questions-year-by-year)

---

## 1. .NET architecture ⏳

> **Exam:** ✅ 2082 B5, 2078 B5 (architecture and design principles), and the compilation half of Model A3. Learn the diagram, the compilation flow, and one line each for CLR, CLI, MSIL, JIT, CTS, CLS, BCL/FCL, GC and assemblies.

### Concepts

#### The big picture: compiled twice

C# is compiled **twice**: once by you (at build time) into **MSIL**, and once by the **CLR** (at run time) into native machine code.

![C# is compiled twice: to MSIL, then to native code (.NET compilation and execution)](dotnet-compilation.png)

**Step by step, for `College.Core`:**

| Step | Who does it | Input → output | When |
|---|---|---|---|
| 1 | C# compiler (Roslyn), run by `dotnet build` | `Student.cs` → `College.Core.dll` (MSIL + metadata + manifest) | build time |
| 2 | CLR loader | finds and loads `College.Core.dll` and the assemblies it needs | app start |
| 3 | JIT compiler | MSIL of `Grade()` → native x64 code | the **first** time `Grade()` is called |
| 4 | CPU | runs the native code; later calls reuse it | every call |
| 5 | CLR services (GC, exceptions, security) | watch over the running code | the whole time |

**Analogy:** MSIL is a recipe written in a universal language. Each country (Windows, Linux, macOS) has its own cook (the CLR) who translates each step into local cooking just before doing it.

**Laravel/PHP comparison:** PHP is compiled to **opcodes** on each request by the Zend Engine (OPcache keeps them), and PHP 8 has an optional JIT. The difference: .NET does the first compile **ahead of time** into a file you ship (the DLL), and PHP ships the **source**.

**Exam line:** *The C# compiler converts source code into CPU-independent MSIL stored in an assembly; at run time the CLR's JIT compiler converts the MSIL into native code, method by method, and the CLR manages its execution.*

#### MSIL / CIL: what's really inside the DLL

**MSIL** (Microsoft Intermediate Language), also called **CIL** (Common Intermediate Language) or just IL, is a CPU-independent instruction set. This is the method from `College.Core`:

```csharp
public class ResultService
{
    public string Grade(int marks)
    {
        if (marks < 0 || marks > 60)
        {
            throw new ArgumentOutOfRangeException(nameof(marks));
        }
        if (marks >= 24)
        {
            return "Pass";
        }
        return "Fail";
    }
}
```

and the real IL inside `College.Core.dll` (viewed with the `ilspycmd` tool, trimmed):

```
.method public hidebysig instance string Grade (int32 marks) cil managed
{
    IL_0000: ldarg.1            // push marks
    IL_0001: ldc.i4.0           // push 0
    IL_0002: blt.s IL_0009      // if marks < 0, jump to the throw
    IL_0004: ldarg.1
    IL_0005: ldc.i4.s 60
    IL_0007: ble.s IL_0014      // if marks <= 60, jump to the pass/fail check
    IL_0009: ldstr "marks"
    IL_000e: newobj instance void [System.Runtime]System.ArgumentOutOfRangeException::.ctor(string)
    IL_0013: throw
    IL_0014: ldarg.1
    IL_0015: ldc.i4.s 24
    IL_0017: blt.s IL_001f      // if marks < 24, jump to "Fail"
    IL_0019: ldstr "Pass"
    IL_001e: ret
    IL_001f: ldstr "Fail"
    IL_0024: ret
}
```

What to notice:
- `int` became **`int32`**: the CTS type (`System.Int32`), not a C# keyword.
- `cil managed`: this is **managed code**, run under the CLR.
- It's a stack machine (`ldarg` = load argument, `ldc` = load constant), not x64 or ARM instructions. That's why the same DLL runs on any CPU.

**Exam line:** *MSIL is the CPU-independent intermediate code produced by every .NET language compiler; it is stored in assemblies with metadata and converted to native code by the JIT compiler.*

#### CLR (Common Language Runtime)

The **CLR** is the execution engine: the "virtual machine" of .NET. Its jobs:

| Job | What it means |
|---|---|
| Class loading | loads assemblies and types when needed |
| JIT compilation | MSIL → native code |
| Memory management / GC | allocates objects, frees unused ones automatically |
| Type safety and verification | code can't treat an `int` as a pointer, can't read outside an array |
| Exception handling | one exception system for every language |
| Thread management | threads, thread pool (used by `async`/`await`) |
| Security | type safety and verification (Code Access Security existed only in .NET Framework) |
| Interop | calls native DLLs and COM |

**Laravel/PHP comparison:** the CLR plays the role of the Zend Engine + PHP-FPM process, but it stays running for the whole life of the app (that's why singletons and statics survive between requests, as you saw in Unit 4).

**Exam line:** *The CLR is the run-time environment of .NET that loads assemblies, JIT-compiles MSIL to native code, and provides garbage collection, type safety, exception handling, threading and security.*

#### CLI vs CLR vs .NET CLI (the classic mix-up)

| Term | What it is | Example |
|---|---|---|
| **CLI** (Common Language **Infrastructure**) | an open **standard** (ECMA-335) describing IL, metadata, CTS and how a runtime must behave | the specification document |
| **CLR** | Microsoft's **implementation** of that standard | runs your `College.App.dll` |
| Mono | another implementation of the same standard | Unity games, older Xamarin apps |
| **.NET CLI** (Command-Line **Interface**) | the `dotnet` **command** | `dotnet build` (section 6) |

#### JIT compiler

**JIT (Just-In-Time)** compiles a method's MSIL into native code **the first time it's called**, then caches the native code in memory for the rest of the run.

Measured on this machine (Release build, three runs):

```csharp
Calculator calc = new Calculator();
int[] marks = { 45, 50, 38 };

Stopwatch w1 = Stopwatch.StartNew();
calc.Total(marks);
w1.Stop();
Console.WriteLine("1st call: " + w1.Elapsed.TotalMicroseconds + " µs (JIT compiles Total first)");

Stopwatch w2 = Stopwatch.StartNew();
calc.Total(marks);
w2.Stop();
Console.WriteLine("2nd call: " + w2.Elapsed.TotalMicroseconds + " µs (native code reused)");
```

```
1st call: 79.8 µs (JIT compiles Total first)
2nd call: 0.4 µs (native code reused)
1st call: 88.3 µs (JIT compiles Total first)
2nd call: 0.6 µs (native code reused)
1st call: 96.2 µs (JIT compiles Total first)
2nd call: 0.2 µs (native code reused)
```

The exact numbers change every run; the pattern (first call ~100× slower) doesn't. That's also why the **first request** to a web app is slow.

| JIT | AOT (ahead-of-time) 🙂 |
|---|---|
| at run time | at publish time (`PublishAot`, ReadyToRun) |
| ships MSIL, one DLL for all platforms | ships native code, one build per platform |
| slower start, can optimise for the actual CPU | fast start, limited reflection |

**Exam line:** *The JIT compiler converts MSIL to native code at run time, method by method on first call, and caches it so later calls run at native speed.*

#### Managed code, unmanaged code and garbage collection

- **Managed code:** code run by the CLR (all your C#). The CLR manages its memory, types and exceptions.
- **Unmanaged code:** code that runs directly on the OS (C/C++ DLLs, Windows APIs). The CLR can call it (interop) but can't manage its memory.
- **Garbage collector (GC):** finds objects that nothing refers to any more and frees their memory. You never `delete` or `free`.

The GC sorts objects into **generations**. Run on this machine:

```csharp
class Student
{
    public string Name = "";
}

class Program
{
    static void Main()
    {
        Student ram = new Student();
        ram.Name = "Ram";
        Console.WriteLine("New object, generation " + GC.GetGeneration(ram));

        GC.Collect();
        Console.WriteLine("Survived one collection, generation " + GC.GetGeneration(ram));

        GC.Collect();
        Console.WriteLine("Survived two collections, generation " + GC.GetGeneration(ram));

        Console.WriteLine("Max generation: " + GC.MaxGeneration);
    }
}
```

```
New object, generation 0
Survived one collection, generation 1
Survived two collections, generation 2
Max generation: 2
```

| Generation | Holds | Collected |
|---|---|---|
| 0 | new objects | most often (most objects die young) |
| 1 | survived one collection | buffer between 0 and 2 |
| 2 | long-lived objects (caches, singletons) | rarely |

**The GC frees memory, not files or connections.** For those (unmanaged resources) use `using`, which calls `Dispose()`:

```csharp
using (StreamReader reader = new StreamReader("marks.txt"))
{
    string text = reader.ReadToEnd();
}   // reader.Dispose() runs here: the file is closed now, not "some time later"
```
<!-- not run: needs a marks.txt file; same pattern as the tested Unit 2 mock answer Q4 -->

**Laravel/PHP comparison:** PHP frees everything at the end of each request, so leaks rarely matter. A .NET web app runs for weeks, so the GC (and `Dispose`) matter much more.

**Exam line:** *Managed code runs under the CLR, which allocates memory and frees unreachable objects automatically through a generational garbage collector (generations 0, 1, 2).*

#### CTS (Common Type System)

The **CTS** defines every type that .NET supports and how types behave, so all languages share the same types. Run on this machine:

```csharp
int age = 20;
Int32 sameAge = 20;
string name = "Ram";
decimal fee = 1500.50m;

Console.WriteLine("int     -> " + age.GetType().FullName);
Console.WriteLine("Int32   -> " + sameAge.GetType().FullName);
Console.WriteLine("string  -> " + name.GetType().FullName);
Console.WriteLine("decimal -> " + fee.GetType().FullName);
Console.WriteLine("int is a value type? " + typeof(int).IsValueType);
Console.WriteLine("string is a value type? " + typeof(string).IsValueType);
```

```
int     -> System.Int32
Int32   -> System.Int32
string  -> System.String
decimal -> System.Decimal
int is a value type? True
string is a value type? False
```

`int` (C#) and `Integer` (VB.NET) are both just names for **`System.Int32`**. The CTS splits types into two kinds:

| Value types | Reference types |
|---|---|
| `int`, `double`, `decimal`, `bool`, `char`, `struct`, `enum` | `class`, `string`, arrays, interfaces, delegates |
| the variable holds the value itself | the variable holds a reference to an object on the heap |
| copying copies the value | copying copies the reference (both point to one object) |

**Exam line:** *The CTS defines all data types and their rules (value and reference types) so that a type defined in one .NET language means exactly the same in every other, e.g. C# `int` and VB `Integer` are both `System.Int32`.*

#### CLS (Common Language Specification)

The **CLS** is a **subset** of the CTS: the rules that every .NET language must support. If a library's **public** parts follow the CLS, any .NET language can use it. Built on this machine:

```csharp
using System;

[assembly: CLSCompliant(true)]

public class Account
{
    public uint Balance;   // uint is a CTS type, but not every language has unsigned types
    public int total;
    public int Total;      // differs from 'total' only by case: VB.NET ignores case
}
```

```
Program.cs(21,17): warning CS3003: Type of 'Account.Balance' is not CLS-compliant
Program.cs(23,16): warning CS3005: Identifier 'Account.Total' differing only in case is not CLS-compliant
```

They're **warnings**, not errors: C# itself is fine with it; it's other languages that would struggle.

| CTS | CLS |
|---|---|
| all types .NET supports | the subset every language must support |
| `uint`, `sbyte` are valid | `uint`, `sbyte` aren't in public APIs |
| goal: one type system | goal: cross-language use |

**Exam line:** *The CLS is a subset of CTS rules (e.g. no public unsigned types, no names differing only by case) that a library must follow so it can be used from any .NET language.*

#### BCL / FCL (class libraries)

- **BCL (Base Class Library):** the core classes every app gets: `System` (`Console`, `String`, `Math`, `DateTime`), `System.Collections.Generic` (`List<T>`), `System.IO` (`File`), `System.Linq`, `System.Net.Http` (`HttpClient`), `System.Threading.Tasks`.
- **FCL (Framework Class Library):** the BCL **plus** the bigger frameworks on top: ASP.NET, ADO.NET, Entity Framework, WinForms, WPF.

**Laravel/PHP comparison:** the BCL is like PHP's built-in functions and SPL; the FCL adds what you'd get from Laravel's components and Composer packages. Extra libraries in .NET come from **NuGet** (the Composer/Packagist of .NET).

**Exam line:** *The BCL is the core library of reusable classes (collections, I/O, strings, networking) available to every .NET language; the FCL extends it with ASP.NET, ADO.NET, WinForms, WPF and other frameworks.*

#### Assemblies, metadata and the manifest

An **assembly** is the unit of deployment and versioning: a `.dll` (library) or an executable. It contains:

1. **MSIL** code,
2. **metadata**: a description of every type, method and parameter in it,
3. the **manifest**: the assembly's name, version, culture and the list of assemblies it depends on,
4. optional resources (images, strings).

Read back with reflection, using only the metadata (no source code):

```csharp
using System.Reflection;
using College.Core;

Assembly asm = typeof(ResultService).Assembly;
Console.WriteLine("Assembly: " + asm.GetName().Name + ", version " + asm.GetName().Version);
Console.WriteLine("Types inside:");
foreach (Type t in asm.GetTypes())
{
    Console.WriteLine("  " + t.FullName);
}
Console.WriteLine("It depends on:");
foreach (AssemblyName dep in asm.GetReferencedAssemblies())
{
    Console.WriteLine("  " + dep.Name + " " + dep.Version);
}
```

```
Assembly: College.Core, version 1.0.0.0
Types inside:
  College.Core.Student
  College.Core.ResultService
It depends on:
  System.Runtime 10.0.0.0
```

And the files `dotnet publish` produced for `College.App`, checked with the Linux `file` command:

```
College.App.dll: PE32 executable (console) Intel 80386 Mono/.Net assembly, for MS Windows
College.App:     ELF 64-bit LSB pie executable, x86-64, ... for GNU/Linux
```

The `.dll` is the **assembly** (MSIL, the same on every OS; the "PE32 / for MS Windows" label is just the container format). `College.App` (no extension) is a small native **launcher** (the apphost) made for this OS.

Because the metadata describes everything, .NET needs no registry entries and no header files: copy the folder and it runs ("XCOPY deployment"), and two versions can sit side by side.

**Exam line:** *An assembly is the compiled unit of deployment and versioning (.dll/.exe) containing MSIL, metadata describing its types, a manifest (name, version, dependencies) and resources.*

#### Shorter syntax

The examples above use the long form. What you'll also see:

| Long form | Shorter | Notes |
|---|---|---|
| `class Program { static void Main() { ... } }` | top-level statements: just the lines inside `Main` | what `dotnet new console` generates; the compiler writes the `Main` for you |
| `Calculator calc = new Calculator();` | `var calc = new Calculator();` or `Calculator calc = new();` | the type is still fixed at compile time |
| `using (StreamReader r = ...) { ... }` | `using StreamReader r = ...;` | disposed at the end of the enclosing block |

### Questions on this topic

**Quick checks**

1. What exactly does `dotnet build` produce from `Student.cs`, and is it native code?
   <details><summary>Answer</summary>An assembly (`College.Core.dll`) containing MSIL, metadata and a manifest. It's not native code; the JIT turns it into native code at run time.</details>
2. In the IL above, why does `int` appear as `int32`?
   <details><summary>Answer</summary>The IL uses CTS types. C# `int` is only an alias for `System.Int32`.</details>
3. CLI vs CLR vs .NET CLI in one line each.
   <details><summary>Answer</summary>CLI: the ECMA-335 standard. CLR: Microsoft's runtime that implements it. .NET CLI: the `dotnet` command-line tool.</details>
4. Why was the first call to `Total` about 100 times slower than the second?
   <details><summary>Answer</summary>The first call included JIT compiling `Total` from MSIL to native code; the second reused the cached native code.</details>
5. An object survives two garbage collections. Which generation is it in, and is it collected more or less often now?
   <details><summary>Answer</summary>Generation 2, collected least often (it's assumed to be long-lived).</details>
6. Is `uint` a CTS type? Is it CLS-compliant?
   <details><summary>Answer</summary>Yes, it's in the CTS (`System.UInt32`). No, it isn't CLS-compliant, because not all .NET languages support unsigned types.</details>
7. BCL vs FCL in one line.
   <details><summary>Answer</summary>BCL = core classes (`System`, collections, I/O, LINQ). FCL = BCL plus large frameworks (ASP.NET, ADO.NET, WinForms, WPF).</details>
8. Name the four things inside an assembly.
   <details><summary>Answer</summary>MSIL code, metadata (types and members), manifest (name, version, dependencies), resources.</details>

**Exam-style**

- **2082 B5 / 2078 B5:** Explain the architecture of .NET and its design principles. (5 marks)
  <details><summary>Model answer</summary>

  **.NET** is a free, open-source, cross-platform developer platform for building web, desktop, mobile, cloud and console applications in languages such as C#, F# and VB.NET.

  **Diagram** (draw it): `C#/VB/F# source` → language compiler → **assembly (MSIL + metadata)** → **CLR**: class loader → **JIT** → native code → OS/CPU; the **BCL/FCL** sits beside the CLR and is used by the program; ASP.NET, ADO.NET, WinForms etc. sit on top.

  **Components:**
  - **CLR:** runtime engine; loads assemblies, JIT-compiles, garbage collection, type safety, exceptions, threads, security.
  - **MSIL/CIL:** CPU-independent intermediate code produced by every .NET compiler.
  - **JIT compiler:** converts MSIL to native code method by method at first call.
  - **CTS:** common set of types (`int` = `System.Int32` in every language); value and reference types.
  - **CLS:** subset of rules all languages support, for cross-language use.
  - **BCL/FCL:** reusable class libraries (collections, I/O, networking, ASP.NET, ADO.NET).
  - **Assemblies:** unit of deployment containing IL, metadata and a manifest.

  **Design principles:** interoperability (COM/native code), language independence (CTS/CLS), portability (MSIL runs on any CLR), simplified deployment (self-describing assemblies, side-by-side versions), security (type safety, verification), automatic memory management (GC). (Details: section 2.)
  </details>

**Hard**

- **H1.** The same framework-dependent `College.App.dll` is copied from a Windows laptop to a Linux server. `dotnet College.App.dll` works, but double-clicking `College.App.exe` from the Windows publish folder does nothing on Linux. Explain both using what's in each file.
  <details><summary>Answer</summary>The `.dll` is an assembly: MSIL + metadata, which is CPU- and OS-independent. Linux's CLR (started by `dotnet`) loads it and the JIT compiles the IL for x64 Linux. The `.exe` is a small native **apphost** launcher compiled for Windows (PE native code), so Linux can't run it. On Linux, `dotnet publish` creates its own launcher with no extension (an ELF file, as the `file` output above shows). It would also fail if the Linux server didn't have the matching runtime installed, or if the code used Windows-only APIs.</details>
- **H2.** A VB.NET team uses your C# library, which has `public int total;` and `public int Total;` and `public uint Balance;`. Your build has no errors. What problems will they have, how could you have known, and how do you fix it?
  <details><summary>Answer</summary>VB.NET is case-insensitive, so `total` and `Total` are the same name to it: the member is ambiguous. `uint` may not be usable naturally in every .NET language. Marking the assembly `[assembly: CLSCompliant(true)]` makes the C# compiler warn (CS3005 for the case clash, CS3003 for `uint`), as shown above. Fix: give public members names that differ by more than case, and expose `int`/`long` instead of unsigned types in public APIs (unsigned can stay private).</details>

---

## 2. Design principles of .NET ⏳

> **Exam:** 👍 asked together with the architecture in 2082 B5 and 2078 B5 (model answer in section 1). Learn six principles, each with **which part of the architecture delivers it**: that link is what makes the answer 5/5 instead of a list.

### Concepts

| Principle | What it means | Delivered by | Concrete example |
|---|---|---|---|
| **Interoperability** | .NET code can use existing non-.NET code | P/Invoke, COM interop in the CLR | calling a C library or an old COM component |
| **Language independence** | many languages, one platform; they can use each other's code | CTS + CLS + MSIL | a C# library used from VB.NET or F# |
| **Portability** (platform independence) | build once, run on any OS/CPU with a runtime | MSIL + a CLR per platform | `College.App.dll` runs on Windows and Linux |
| **Simplified deployment** | no registry, no "DLL hell"; versions sit side by side | self-describing assemblies (metadata + manifest) | .NET 8 and .NET 10 runtimes installed together (section 3) |
| **Security / type safety** | code can't corrupt memory or misuse types | IL verification, type-safe CLR, no raw pointers by default | reading past an array's end throws `IndexOutOfRangeException` instead of reading random memory |
| **Automatic memory management** | no manual `free` | garbage collector | the generation 0 → 1 → 2 output in section 1 |

Two more you can add for a 10-mark answer: **base class library** (common functionality for every language, consistent object-oriented programming model) and **performance** (JIT optimises for the real CPU; tiered compilation).

**"DLL hell"** (the problem simplified deployment solves): in old Windows, installing app B could overwrite a shared DLL that app A needed, breaking A. .NET assemblies carry their own version and each app gets its own copy (or a side-by-side shared runtime).

**Laravel/PHP comparison:** PHP has portability (the same `.php` runs anywhere PHP is installed) and automatic memory, but not language independence: there's one language. Composer's `vendor/` per project is the PHP answer to "DLL hell".

**Exam line:** *.NET was designed for interoperability, language independence (CTS/CLS), portability (MSIL + CLR), simple side-by-side deployment (self-describing assemblies), security through type safety, and automatic memory management (GC).*

### Questions on this topic

**Quick checks**

1. Which two architecture pieces make language independence possible?
   <details><summary>Answer</summary>CTS (shared types) and CLS (shared rules), with every language compiling to the same MSIL.</details>
2. What is "DLL hell", and which .NET feature fixes it?
   <details><summary>Answer</summary>One app's install overwriting a shared DLL another app needs. Fixed by versioned, self-describing assemblies and side-by-side deployment.</details>
3. Which principle does `GC` deliver, and which does P/Invoke deliver?
   <details><summary>Answer</summary>GC: automatic memory management. P/Invoke: interoperability.</details>
4. How is portability different from language independence?
   <details><summary>Answer</summary>Portability = the same compiled code runs on different OSes/CPUs. Language independence = code written in different languages works together.</details>

**Hard**

- **H1.** "Because .NET is portable, any .NET program runs on Linux." Give three counter-examples and say which design principle each one runs into.
  <details><summary>Answer</summary>(1) A WinForms or WPF app: those libraries are Windows-only, so portability stops at the library level. (2) A program that P/Invokes a Windows DLL (`user32.dll`): interoperability ties it to that OS. (3) A program with hard-coded `C:\data\marks.txt` paths or wrong-case file names: Linux paths and case-sensitive file systems break it. (Also: an app built self-contained for `win-x64` carries a Windows runtime.) Portability means the **IL and the runtime** are portable; the APIs and native code you call must be too.</details>

---

## 3. .NET Framework vs .NET Core vs Mono ⏳

> **Exam:** ✅ Model A3 (part). Not in a real paper yet, but a natural 5-mark comparison. Learn the 6-row table, the one-line history, and what "side by side" means.

### Concepts

#### One-line history

| Year | Event |
|---|---|
| 2002 | **.NET Framework 1.0**: Windows only |
| 2004 | **Mono** 1.0: open-source, cross-platform implementation (later Xamarin, Unity) |
| 2016 | **.NET Core 1.0**: rewritten, open source, cross-platform |
| 2019 | .NET Framework **4.8**: last major version (only fixes since, 4.8.1) |
| 2020 | **.NET 5**: "Core" dropped from the name; one .NET going forward |
| 2023 / 2025 | .NET 8 (LTS) / **.NET 10 (LTS)**: what you use now |

Even-numbered versions are **LTS** (long-term support, 3 years); odd-numbered ones are **STS** (standard-term support, shorter).

#### The comparison

| Point | .NET Framework | .NET Core / .NET 5+ | Mono |
|---|---|---|---|
| Platforms | Windows only | Windows, Linux, macOS | Linux, macOS, Android, iOS, consoles |
| Source | mostly closed (reference source viewable) | open source (MIT) | open source |
| Install | one system-wide version, in-place updates | **side by side**, or self-contained with the app | bundled with the app |
| Performance | good | highest | moderate |
| App types | Web Forms, WinForms, WPF, WCF | ASP.NET Core, console, cloud, microservices, Docker; WinForms/WPF on Windows; mobile via MAUI | Xamarin mobile apps, Unity games |
| Status | maintenance only | active, new release every year | runtime now used inside .NET for Android/iOS |

**Side by side, seen on this machine** (`dotnet --list-runtimes`):

```
Microsoft.AspNetCore.App 10.0.16 [.../shared/Microsoft.AspNetCore.App]
Microsoft.NETCore.App 8.0.34 [.../shared/Microsoft.NETCore.App]
Microsoft.NETCore.App 10.0.16 [.../shared/Microsoft.NETCore.App]
```

Two runtimes installed together. An app built for `net8.0` printed `Running on .NET 8.0.34`; the same code built for `net9.0` refused to start:

```
You must install or update .NET to run this application.
Framework: 'Microsoft.NETCore.App', version '9.0.0' (x64)
```

By default an app uses the **newest patch of its own major version** and never jumps to a different major (9 → 10) by itself. On .NET Framework, installing 4.8 replaced 4.7 for every app on the machine.

#### .NET Standard 🙂

A **specification** (not a runtime) of APIs that several runtimes share. A library targeting `netstandard2.0` works on .NET Framework 4.6.1+, .NET Core / .NET 5+ and Mono: useful when moving old code. For new code, target `net10.0`.

**Laravel/PHP comparison:** like PHP 5 (old, one version per server) vs PHP 8 (modern), except .NET can run several versions side by side on one server without Docker.

**Exam line:** *.NET Framework is the original Windows-only implementation (now in maintenance), .NET Core (.NET 5+) is its open-source, cross-platform, high-performance successor with side-by-side installs, and Mono is an open-source cross-platform implementation used for Xamarin mobile apps and Unity.*

### Questions on this topic

**Quick checks**

1. Why was it called ".NET 5" and not ".NET Core 4"?
   <details><summary>Answer</summary>To mark one unified .NET replacing both Framework and Core, and to avoid confusion with .NET Framework 4.x.</details>
2. What does "side by side" mean? Give the example from this machine.
   <details><summary>Answer</summary>Several runtime versions installed together, each app using its own. Here .NET 8.0.34 and 10.0.16 are both installed.</details>
3. Where is Mono still used?
   <details><summary>Answer</summary>Unity games, older Xamarin apps, and as the runtime inside .NET for Android/iOS (MAUI).</details>
4. A library must be used by a .NET Framework 4.8 app and a .NET 10 app. What should it target?
   <details><summary>Answer</summary>.NET Standard 2.0.</details>

**Exam-style**

- **Model A3 (part):** Differentiate .NET Framework, .NET Core and Mono. Explain how a .NET program is compiled and executed using the CLI, MSIL and CLR. (about 6–7 marks of a 10-mark question)
  <details><summary>Model answer</summary>

  **(a) Comparison:** the 6-row table above (platforms, source, install, performance, app types, status), with one line on each: Framework = Windows-only original, maintenance mode since 4.8; Core/.NET 5+ = cross-platform, open source, fastest, current; Mono = open-source cross-platform runtime for mobile and Unity.

  **(b) Compilation and execution:**
  1. The programmer writes C# (or VB/F#).
  2. `dotnet build` runs the language compiler, which produces an **assembly** (.dll) containing **MSIL**, metadata and a manifest. MSIL follows the **CLI** standard (ECMA-335), so it's CPU- and OS-independent.
  3. `dotnet run` (or `dotnet App.dll`) starts the **CLR**, the runtime that implements the CLI. Its class loader loads the assembly and its dependencies (BCL, NuGet packages), using the metadata.
  4. When a method is called for the first time, the **JIT compiler** converts its MSIL into native machine code and caches it.
  5. The CPU runs the native code. Throughout, the CLR provides garbage collection, type checking, exception handling and thread management.

  Diagram: source → compiler → MSIL + metadata → CLR (loader → JIT) → native code → CPU.

  Note: the **CLI** here is the Common Language Infrastructure (the standard), not the `dotnet` command-line tool.
  </details>

**Hard**

- **H1.** Your college server has only the .NET 8 runtime. A classmate sends `Results.dll` built for `net10.0`. (a) What happens when you run it? (b) Give two ways to make it run without installing anything system-wide. (c) Would it have worked if the server had .NET 10 and the app targeted `net8.0`?
  <details><summary>Answer</summary>(a) It fails with "You must install or update .NET to run this application", naming the missing 10.0 framework (the same message as the `net9.0` test above). (b) Ask for a **self-contained** publish (`-r linux-x64 --self-contained true`, which carries the runtime), or retarget the project to `net8.0` and rebuild. (Installing .NET 10 into a user folder also works.) (c) Not by default: the default policy only rolls forward to a newer minor/patch of the **same major** version. You'd need `DOTNET_ROLL_FORWARD=Major` (or `<RollForward>Major</RollForward>`), or install .NET 8.</details>

---

## 4. .NET vs ASP.NET ⏳

> **Exam:** ✅ 2079 B8 (with "how to test .NET Core applications"). Learn the table, an analogy, and one concrete proof (the two runtimes and two SDKs).

### Concepts

**.NET** is the **platform**: runtime (CLR), base libraries, languages, SDK and tools. **ASP.NET (Core)** is **one framework built on it**, for web apps and web APIs.

| .NET | ASP.NET Core |
|---|---|
| a complete development platform | a web framework on top of .NET |
| any kind of app: console, desktop, mobile, cloud, games, IoT | web apps, web APIs, real-time apps |
| provides CLR, BCL, compilers, SDK | adds HTTP, Kestrel, middleware, routing, MVC, Razor, DI for web, Identity |
| runtime: `Microsoft.NETCore.App` | runtime: `Microsoft.AspNetCore.App` (needs the .NET runtime underneath) |
| project SDK: `Microsoft.NET.Sdk` | project SDK: `Microsoft.NET.Sdk.Web` |
| example: `College.App` console program | example: your `learning` Student website |

**Proof from the files built for these notes:**

```xml
<!-- College.App.csproj (console) -->
<Project Sdk="Microsoft.NET.Sdk">

<!-- College.Web.csproj (dotnet new mvc) and your learning.csproj -->
<Project Sdk="Microsoft.NET.Sdk.Web">
```

and `dotnet --list-runtimes` shows them as two separate runtimes: `Microsoft.NETCore.App 10.0.16` and `Microsoft.AspNetCore.App 10.0.16`. Every ASP.NET Core app is a .NET app; not every .NET app is an ASP.NET app.

**Analogy / Laravel comparison:** .NET is to ASP.NET Core what **PHP** is to **Laravel**. PHP alone can run a CLI script; Laravel adds routing, controllers, Blade, middleware and the service container.

**Exam line:** *.NET is the general-purpose development platform (runtime, libraries, languages, tools) for all kinds of applications; ASP.NET Core is the web framework built on .NET that adds HTTP handling, routing, MVC, Razor and Web API.*

### Questions on this topic

**Quick checks**

1. Can you build a desktop app with ASP.NET? Can you build a website without .NET?
   <details><summary>Answer</summary>No: ASP.NET is only for web. No: ASP.NET Core needs the .NET runtime (though a website could of course be built in another stack).</details>
2. Which line in a `.csproj` tells you it's a web project?
   <details><summary>Answer</summary>`<Project Sdk="Microsoft.NET.Sdk.Web">`.</details>
3. A server has only `Microsoft.NETCore.App` installed. Will your `learning` app run there (framework-dependent)?
   <details><summary>Answer</summary>No: it also needs the `Microsoft.AspNetCore.App` runtime.</details>

**Exam-style**

- **2079 B8:** Differentiate .NET and ASP.NET. How can you test .NET Core applications? (5 marks)
  <details><summary>Model answer</summary>

  **Difference:** the 6-row table above (platform vs web framework; any app vs web apps/APIs; CLR+BCL vs HTTP/routing/MVC/Razor; examples).

  **Testing:** .NET Core apps are tested with **unit tests** in a separate test project using xUnit (or NUnit/MSTest), run with the .NET CLI:

  ```bash
  dotnet new xunit -n College.Tests
  dotnet add College.Tests reference College.Core
  dotnet test
  ```

  Each test follows **Arrange, Act, Assert**:

  ```csharp
  public class ResultServiceTests
  {
      [Fact]
      public void Grade_45_ReturnsPass()
      {
          ResultService service = new ResultService();   // Arrange
          string result = service.Grade(45);             // Act
          Assert.Equal("Pass", result);                  // Assert
      }
  }
  ```

  `[Fact]` = one test case; `[Theory]` with `[InlineData(...)]` = the same test with many inputs. `dotnet test` builds, runs all tests and prints `Passed!/Failed!` with counts. Controllers can be tested the same way by creating them with a fake service (DI makes this easy); whole web apps can be tested with integration tests. (Full output: section 6.)
  </details>

**Hard**

- **H1.** A classmate says: "ASP.NET Core is just .NET with a web server added." Give two things that are right about this and two that are missing.
  <details><summary>Answer</summary>Right: it runs on the same CLR/BCL, and it does include a web server (Kestrel). Missing: (1) the request **pipeline** (middleware) and **routing/endpoints**; (2) the **application model**: MVC controllers, Razor views/tag helpers, model binding and validation, Web API formatting, plus web-specific services like authentication/Identity and configuration of hosting environments. It's a full framework, the way Laravel is more than "PHP with Apache".</details>

---

## 5. The ASP.NET family ⏳

> **Exam:** ✅ 2079 A1 (part: "purpose of a web form"). Also needed for "MVC vs Web Forms" (Unit 3 notes, section 12). Learn one line per member and the purpose of Web Forms in 4–5 points.

### Concepts

| Member | Year | Idea | Runs on | `dotnet new` |
|---|---|---|---|---|
| **Web Forms** | 2002 | event-driven pages (`.aspx`) with server controls, like desktop programming | .NET Framework, Windows/IIS | (none) |
| **ASP.NET MVC** | 2009 | Model-View-Controller, full control of HTML | .NET Framework | (none; Core version below) |
| **Web API** | 2012 | HTTP services returning JSON/XML | .NET Framework | (none; Core version below) |
| **ASP.NET Core** | 2016 | cross-platform rewrite; MVC and Web API unified | .NET Core / .NET 5+ | `web` (empty) |
| ↳ Core MVC | | controllers + Razor views | | `mvc` |
| ↳ Core Web API | | controllers returning JSON | | `webapi` |
| ↳ **Razor Pages** | 2017 | page-focused: each `.cshtml` page has its own handler (`OnGet`, `OnPost`) | | `webapp` |
| ↳ **Blazor** 👍 | 2018–20 | interactive UI written in C# instead of JavaScript | | `blazor` |
| ↳ **SignalR** 🙂 | | real-time push (chat, live scores) over WebSockets | | (a library) |

The templates on this machine (`dotnet new list`, trimmed):

```
Template Name                                 Short Name   Tags
ASP.NET Core Empty                            web          Web/Empty
ASP.NET Core Web API                          webapi       Web/Web API/API/Service
ASP.NET Core Web App (Model-View-Controller)  mvc          Web/MVC
Class Library                                 classlib     Common/Library
Console App                                   console      Common/Console
xUnit Test Project                            xunit        Test/xUnit/Desktop/Web
```

There's no Web Forms template: Web Forms doesn't exist in ASP.NET Core.

#### Web Forms: purpose and how it looked

The **purpose of Web Forms** was to let Windows desktop (VB6/WinForms) developers build web pages **the same way they built desktop forms**: drag controls onto a page, double-click a button, write `Button_Click`. The framework hid HTTP's statelessness.

```aspx
<%-- Student.aspx (the page) --%>
<%@ Page Language="C#" CodeBehind="Student.aspx.cs" Inherits="College.StudentPage" %>
<form runat="server">
    Name: <asp:TextBox ID="txtName" runat="server" />
    <asp:Button ID="btnSave" runat="server" Text="Save" OnClick="btnSave_Click" />
    <asp:Label ID="lblMessage" runat="server" />
</form>
```

```csharp
// Student.aspx.cs (code-behind)
public partial class StudentPage : System.Web.UI.Page
{
    protected void btnSave_Click(object sender, EventArgs e)
    {
        lblMessage.Text = "Saved " + txtName.Text;
    }
}
```
<!-- not run: Web Forms needs .NET Framework (System.Web) on Windows/IIS; it cannot be built with the .NET 10 SDK -->

**What happens step by step** when Save is clicked:
1. The browser POSTs the form back to **the same page** (a **postback**), including a hidden `__VIEWSTATE` field holding the controls' previous state.
2. The server re-creates the page and its controls, restores them from ViewState, and fills `txtName.Text` from the post.
3. It sees which button was clicked and calls `btnSave_Click` (an **event**, like a desktop app).
4. It renders all controls back to HTML, with a new ViewState.

| Purpose / feature | Point to write |
|---|---|
| Rapid development (RAD) | drag-and-drop designer in Visual Studio |
| Event-driven model | `Button_Click`, `Page_Load`, like WinForms |
| Server controls | `GridView`, `TextBox`, validators that generate HTML |
| Automatic state | ViewState keeps values across postbacks |
| Code-behind | markup (`.aspx`) separated from logic (`.aspx.cs`) |
| Downsides | heavy ViewState, little HTML control, hard to unit test, Windows only, not in .NET Core |

**Laravel/PHP comparison:** there's no real PHP equivalent; the nearest is Livewire (components with server-side state and events). Laravel's normal style is MVC, like ASP.NET MVC.

**Exam line:** *The purpose of ASP.NET Web Forms is rapid, event-driven web development: pages are built from server controls whose events (like `Button_Click`) are handled in code-behind, with ViewState preserving state across postbacks, so web programming feels like desktop programming.*

### Questions on this topic

**Quick checks**

1. What is a postback?
   <details><summary>Answer</summary>A Web Forms page posting its form back to itself, so the server can restore control state and run the event handler.</details>
2. What is ViewState, and what's its cost?
   <details><summary>Answer</summary>A hidden field holding the encoded state of the page's controls. It makes every request and response bigger.</details>
3. Razor Pages vs MVC in one line.
   <details><summary>Answer</summary>Razor Pages organise code by page (`Pages/Students.cshtml` + `OnGet`/`OnPost`); MVC organises it by controller and action with separate views.</details>
4. Which family member would you choose for a JSON backend for a mobile app?
   <details><summary>Answer</summary>ASP.NET Core Web API (`dotnet new webapi`).</details>
5. Can your old Web Forms project be opened and run on .NET 10?
   <details><summary>Answer</summary>No. Web Forms depends on `System.Web`, which isn't in .NET Core/.NET 5+. The UI must be rewritten (MVC, Razor Pages or Blazor).</details>

**Exam-style**

- **2079 A1 (part):** What is the purpose of a web form? (about 4–5 marks of a 10-mark question; the rest is collections and generics, Unit 1)
  <details><summary>Model answer</summary>

  **ASP.NET Web Forms** is a part of ASP.NET (on .NET Framework) for building dynamic web pages using an **event-driven model** and **server controls**.

  **Purpose:**
  1. **Rapid application development:** drag-and-drop controls in a visual designer, so pages are built quickly.
  2. **Desktop-like programming:** developers handle events like `Button_Click` and `Page_Load` instead of reading raw HTTP requests.
  3. **Automatic state management:** ViewState keeps control values across postbacks, hiding HTTP's statelessness.
  4. **Rich server controls:** `GridView`, `Calendar`, validation controls render the HTML and JavaScript for you.
  5. **Separation of markup and code:** `.aspx` for the UI, code-behind `.aspx.cs` for the logic.

  **Example:** the `Student.aspx` + `btnSave_Click` code above, with the 4-step postback flow.

  **Limitations (for full marks):** large ViewState, less control over HTML, hard to unit test, Windows/IIS only; replaced by ASP.NET Core MVC, Razor Pages and Blazor.
  </details>

**Hard**

- **H1.** In the Web Forms page above, the user types "Ram" and clicks Save, then clicks Save again **without** retyping. What does the label show the second time, and why would the same flow in your `learning` MVC app behave differently if you forgot `value="@Model.Name"`?
  <details><summary>Answer</summary>"Saved Ram" both times: the TextBox posts its current value each time, and ViewState plus the posted data restore the controls, so the page "remembers" without you writing anything. In MVC nothing is restored automatically: the view is re-rendered from whatever model you pass. If the input doesn't get its value from the model (`asp-for` or `value="@Model.Name"`), the box comes back empty after a `return View(student)`. MVC makes you handle state explicitly; Web Forms did it for you (at the cost of ViewState).</details>

---

## 6. .NET CLI: create, build, run, test, publish ⏳

> **Exam:** ✅ 2078 A2 (part: build, run and deploy) and 2079 B8 (testing; answered in section 4). Deployment steps are also asked in 2080 A3 and 2081 B4, which belong to Unit 9. Learn the commands **in order**, one line each, plus a 5-line xUnit test and the two publish types.

### Concepts

#### What the .NET CLI is

The **.NET CLI** is the cross-platform command-line tool, `dotnet`, that comes with the **.NET SDK**. It creates, restores, builds, runs, tests, packs and publishes projects. Visual Studio runs the same commands underneath.

- **SDK** = CLI + compilers + templates + runtime: for developers. Here: `dotnet --version` → `10.0.405`.
- **Runtime** = only what's needed to run apps: for servers.

| Laravel / PHP | .NET CLI |
|---|---|
| `composer create-project laravel/laravel app` | `dotnet new mvc -n App` |
| `composer require vendor/package` | `dotnet add package Name` |
| `composer install` | `dotnet restore` |
| (nothing: PHP isn't compiled) | `dotnet build` |
| `php artisan serve` | `dotnet run` |
| `php artisan test` / `phpunit` | `dotnet test` |
| copy files + `composer install --no-dev` | `dotnet publish -c Release` |

#### The whole flow, actually run

**1. Create** a solution, three projects, and link them:

```bash
dotnet new sln -n College                 # solution file (College.slnx in .NET 10)
dotnet new classlib -n College.Core       # library: Student, ResultService
dotnet new console -n College.App         # program that uses the library
dotnet new xunit -n College.Tests         # test project
dotnet sln add College.Core College.App College.Tests
dotnet add College.App reference College.Core
dotnet add College.Tests reference College.Core
```

```
The template "Solution File" was created successfully.
Project `College.Core/College.Core.csproj` added to the solution.
Project `College.App/College.App.csproj` added to the solution.
Project `College.Tests/College.Tests.csproj` added to the solution.
Reference `..\College.Core\College.Core.csproj` added to the project.
Reference `..\College.Core\College.Core.csproj` added to the project.
```

A project reference is written into the `.csproj`:

```xml
<ItemGroup>
  <ProjectReference Include="..\College.Core\College.Core.csproj" />
</ItemGroup>
```

A NuGet package is added the same way (the Composer `require`):

```
$ dotnet add College.App package Humanizer.Core
info : PackageReference for package 'Humanizer.Core' version '3.0.10' added to file '.../College.App.csproj'.
```

**2. Restore** downloads NuGet packages (also done automatically by `build`, `run`, `test`, `publish`):

```
$ dotnet restore
  Restored .../College.App/College.App.csproj (in 122 ms).
  Restored .../College.Tests/College.Tests.csproj (in 196 ms).
```

**3. Build** compiles every project to MSIL:

```
$ dotnet build
  College.Core -> .../College.Core/bin/Debug/net10.0/College.Core.dll
  College.App -> .../College.App/bin/Debug/net10.0/College.App.dll
  College.Tests -> .../College.Tests/bin/Debug/net10.0/College.Tests.dll

Build succeeded.
    0 Warning(s)
    0 Error(s)
```

Output goes to `bin/Debug/net10.0/` (`-c Release` → `bin/Release/...`); `obj/` holds intermediate files.

**4. Run** builds if needed, then starts the app:

```csharp
// College.App/Program.cs
using College.Core;

namespace College.App;

class Program
{
    static void Main(string[] args)
    {
        ResultService service = new ResultService();
        Student ram = new Student();
        ram.Id = 1;
        ram.Name = "Ram";
        ram.Marks = 45;
        Console.WriteLine(ram.Name + ": " + service.Grade(ram.Marks));
    }
}
```

```
$ dotnet run --project College.App
Ram: Pass
```

For a web app, `dotnet run` starts Kestrel on the URL in `Properties/launchSettings.json`. 🙂 `dotnet watch run` rebuilds/hot-reloads when you save a file.

**5. Test** with xUnit:

```csharp
using College.Core;

namespace College.Tests;

public class ResultServiceTests
{
    [Fact]
    public void Grade_45_ReturnsPass()
    {
        ResultService service = new ResultService();   // Arrange
        string result = service.Grade(45);             // Act
        Assert.Equal("Pass", result);                  // Assert
    }

    [Theory]
    [InlineData(0, "Fail")]
    [InlineData(23, "Fail")]
    [InlineData(24, "Pass")]
    [InlineData(60, "Pass")]
    public void Grade_Boundaries(int marks, string expected)
    {
        ResultService service = new ResultService();
        Assert.Equal(expected, service.Grade(marks));
    }

    [Fact]
    public void Grade_61_Throws()
    {
        ResultService service = new ResultService();
        Assert.Throws<ArgumentOutOfRangeException>(() => service.Grade(61));
    }
}
```

```
$ dotnet test
Passed!  - Failed:     0, Passed:     6, Skipped:     0, Total:     6, Duration: 13 ms - College.Tests.dll (net10.0)
```

Six, not three: each `[InlineData]` row counts as its own test. And when one expectation is wrong (24 changed to `"Fail"` on purpose):

```
  Failed College.Tests.ResultServiceTests.Grade_Boundaries(marks: 24, expected: "Fail") [< 1 ms]
  Error Message:
   Assert.Equal() Failure: Strings differ
Expected: "Fail"
Actual:   "Pass"

Failed!  - Failed:     1, Passed:     5, Skipped:     0, Total:     6, Duration: 20 ms - College.Tests.dll (net10.0)
```

| xUnit | Meaning | PHPUnit equivalent |
|---|---|---|
| `[Fact]` | one test, no inputs | a `test...()` method |
| `[Theory]` + `[InlineData(...)]` | same test, many inputs | `@dataProvider` |
| `Assert.Equal(expected, actual)` | values equal | `assertEquals` |
| `Assert.Throws<T>(...)` | throws that exception | `expectException` |

**6. Publish** produces the folder you deploy. Both types, run on this machine:

```
$ dotnet publish College.App -c Release -o out-fd
$ ls out-fd
College.App  College.App.deps.json  College.App.dll  College.App.pdb
College.App.runtimeconfig.json  College.Core.dll  College.Core.pdb
$ du -sh out-fd
132K    out-fd
$ dotnet out-fd/College.App.dll
Ram: Pass

$ dotnet publish College.App -c Release -r linux-x64 --self-contained true -o out-sc
$ ls out-sc | wc -l
194
$ du -sh out-sc
80M     out-sc
$ ./out-sc/College.App
Ram: Pass
```

| | Framework-dependent | Self-contained |
|---|---|---|
| Command | `dotnet publish -c Release` | `dotnet publish -c Release -r linux-x64 --self-contained true` |
| Size here | **132 KB**, 7 files | **80 MB**, 194 files |
| Server needs | the matching .NET runtime | nothing (runtime is inside) |
| Runs on | any OS with the runtime | only the target (`linux-x64`) |
| Updates | runtime patched by the server admin | you re-publish to patch |

`College.App.runtimeconfig.json` is how a framework-dependent app says which runtime it needs:

```json
{
  "runtimeOptions": {
    "tfm": "net10.0",
    "framework": { "name": "Microsoft.NETCore.App", "version": "10.0.0" }
  }
}
```

**7. Deploy** (outline; full steps in Unit 9): copy the publish folder to the server → install the runtime (framework-dependent only) → run it as a service (systemd on Linux, IIS with the ASP.NET Core Module on Windows) → put a reverse proxy (Nginx/IIS) in front of Kestrel → set `ASPNETCORE_ENVIRONMENT=Production` and the connection strings.

#### Shorter syntax

| Long form | Shorter |
|---|---|
| `class Program { static void Main(string[] args) { ... } }` | top-level statements (the `dotnet new console` default) |
| `ResultService service = new ResultService();` | `var service = new ResultService();` |
| `--configuration Release` / `--output out` | `-c Release` / `-o out` |
| `dotnet build` then `dotnet run` | `dotnet run` (builds first) |

**Exam line:** *The .NET CLI (`dotnet`) is the cross-platform command-line tool in the .NET SDK used to create (`new`), restore, build, run, test and publish .NET applications.*

### Questions on this topic

**Quick checks**

1. What does `dotnet run` do that `dotnet build` doesn't?
   <details><summary>Answer</summary>It also starts the app (building first if needed).</details>
2. Do you need to run `dotnet restore` before `dotnet build`?
   <details><summary>Answer</summary>Not usually: `build`, `run`, `test` and `publish` restore automatically. `restore` on its own is useful in CI or offline preparation.</details>
3. Why did `dotnet test` report 6 tests when the class has 3 methods?
   <details><summary>Answer</summary>The `[Theory]` has 4 `[InlineData]` rows, each counted as a separate test: 1 + 4 + 1 = 6.</details>
4. What does Arrange, Act, Assert mean?
   <details><summary>Answer</summary>Set up objects and inputs; call the method under test; check the result.</details>
5. Why is the self-contained publish 80 MB instead of 132 KB?
   <details><summary>Answer</summary>It includes the whole .NET runtime and base libraries for `linux-x64`.</details>
6. Which file tells the host which runtime a framework-dependent app needs?
   <details><summary>Answer</summary>`<App>.runtimeconfig.json`.</details>

**Exam-style**

- **2078 A2 (part):** Explain the procedure to build, run and deploy a .NET Core application. (about 5 marks of a 10-mark question)
  <details><summary>Model answer</summary>

  A .NET Core application is built, run and deployed with the **.NET CLI** (`dotnet`), part of the .NET SDK.

  1. **Check the SDK:** `dotnet --version`.
  2. **Create:** `dotnet new mvc -n College` (or `console`, `webapi`), then `cd College`.
  3. **Add packages:** `dotnet add package <Name>` (NuGet).
  4. **Restore:** `dotnet restore` downloads the packages listed in the `.csproj`.
  5. **Build:** `dotnet build` compiles the C# code into MSIL in `bin/Debug/net10.0/College.dll`; errors are reported here.
  6. **Run:** `dotnet run` builds and starts the app; a web app starts Kestrel and listens on a URL such as `http://localhost:5119`.
  7. **Test:** `dotnet new xunit -n College.Tests`, add a reference, `dotnet test`.
  8. **Publish:** `dotnet publish -c Release -o ./publish` (framework-dependent, small, needs the runtime on the server) or `dotnet publish -c Release -r linux-x64 --self-contained true` (includes the runtime).
  9. **Deploy:** copy the publish folder to the server; install the ASP.NET Core runtime if framework-dependent; run it with `dotnet College.dll` as a service (systemd/IIS); put Nginx or IIS in front as a reverse proxy; set `ASPNETCORE_ENVIRONMENT=Production`.

  Draw the flow: `new → restore → build → run/test → publish → copy to server → run behind a reverse proxy`.
  </details>

**Hard**

- **H1.** Spot the problems. A student runs these on the server and the site doesn't start:
  ```bash
  dotnet publish -o out          # on a laptop
  # copies out/ to a Linux server that has no .NET installed
  ./out/College.Web.exe
  ```
  <details><summary>Answer</summary>(1) No `-c Release`: it published a **Debug** build (slower, includes debug settings). (2) It's **framework-dependent**, and the server has no .NET runtime, so it can't run at all; either install the ASP.NET Core runtime or publish **self-contained** with `-r linux-x64 --self-contained true`. (3) `.exe` is the Windows launcher; on Linux run `dotnet College.Web.dll` (framework-dependent) or `./College.Web` (the Linux launcher from a `linux-x64` publish).</details>
- **H2.** Write xUnit tests for a `FeeService.Discount(int marks)` that returns 50 for marks 55–60, 25 for 45–54, and 0 below 45. Which inputs must be tested, and why those?
  <details><summary>Answer</summary>

  ```csharp
  public class FeeServiceTests
  {
      [Theory]
      [InlineData(60, 50)]
      [InlineData(55, 50)]
      [InlineData(54, 25)]
      [InlineData(45, 25)]
      [InlineData(44, 0)]
      [InlineData(0, 0)]
      public void Discount_ByMarks(int marks, int expected)
      {
          FeeService service = new FeeService();    // Arrange
          int actual = service.Discount(marks);     // Act
          Assert.Equal(expected, actual);           // Assert
      }
  }
  ```
  <!-- not run: FeeService is left for the reader to write; same pattern as the tested ResultServiceTests -->
  Test **both sides of every boundary** (54/55, 44/45) plus the extremes (0, 60): off-by-one mistakes such as `>` instead of `>=` happen exactly there. A middle value alone (50) would pass even with those bugs.
  </details>

---

## 7. Past questions, year by year

Full answers: [1-guide.md](1-guide.md). The last column says where it's covered **in this file**.

| Year | Q | Type | Question | Here |
|---|---|---|---|---|
| **2082** | B5 | Short | .NET architecture and design principles. | §1 (with §2) |
| **2079** | A1 (part) | Long | Purpose of a web form. | §5 |
| 2079 | B8 | Short | .NET vs ASP.NET. How to test .NET Core applications. | §4 (testing details §6) |
| **2078** | A2 (part) | Long | Procedure to build, run and deploy .NET Core apps. | §6 |
| 2078 | B5 (part) | Short | .NET architecture and design principles. | §1 (with §2) |
| **Model** | A3 (part) | Long | .NET vs .NET Core vs Mono. Compilation and execution with CLI, MSIL and CLR. | §3 (with §1) |

Related, but owned by Unit 9: **2080 A3 (part)** and **2081 B4**, "steps to deploy a .NET Core application" (outline in §6, step 7).

**Most repeated:** .NET architecture + design principles (2078, 2082, and the model's compilation part) → build/run/test/deploy with the CLI (2078, 2079, plus the Unit 9 deployment questions in 2080 and 2081).
