# Unit 2 (Introduction to .NET): must-see short questions

Section B only (5 marks, about 13 minutes each). Full answers: [exam-answers/unit-2.md](../exam-answers/unit-2.md) · Long questions: [9-long-questions.md](../9-long-questions.md)

**Format of every answer:** 2-line definition → table or diagram → small code (only if needed) → 4–5 points.

---

## Must-see list

| # | Question | Asked as a short question | Times | Priority |
|---|---|---|---|---|
| 1 | .NET architecture and design principles | 2082 B5, 2078 B5 | 2 | 🔴 |
| 2 | .NET vs ASP.NET + how to test .NET Core apps | 2079 B8 | 1 | 🟠 |
| 3 | *Likely:* compilation and execution (MSIL, CLR, JIT) | model long (A3) | 0 short | 🟠 |
| 4 | *Likely:* .NET Framework vs .NET Core vs Mono | model long (A3) | 0 short | 🟠 |
| 5 | *Likely:* .NET CLI: build, run, test, publish | 2078 A2 long | 0 short | 🟠 |
| 6 | *Likely:* purpose of Web Forms | 2079 A1 long | 0 short | 🟢 |
| 7 | *Likely:* CTS vs CLS, managed code and GC | — | 0 | 🟢 |

---

## 1. .NET architecture and design principles 🔴 (asked twice, word for word)

> *.NET is a development platform in which code in any .NET language is compiled to an intermediate language (MSIL) and executed by a common runtime (CLR), using a shared type system and class library.*

```
┌──────────── C#  │  VB.NET  │  F# ───────────┐
│  Class library (BCL / FCL): ASP.NET, ADO.NET│
│  CTS + CLS (common types and rules)         │
│  CLR: JIT, GC, security, exceptions, threads│
└──────────── Operating system ───────────────┘
```

| Component | Role |
|---|---|
| **CLR** | runs the code: JIT compiling, garbage collection, type safety, exceptions, threads |
| **CTS** | common data types for every language (`int` = `System.Int32`) |
| **CLS** | rules a language follows so other languages can use its code |
| **BCL / FCL** | ready-made classes: collections, I/O, ASP.NET, ADO.NET |
| **Assembly** | unit of deployment: MSIL + metadata + manifest |

**Design principles:** language independence (CTS + CLS) · interoperability (native/COM calls) · portability (MSIL + a CLR per OS) · automatic memory management (GC) · type safety and security · simple deployment (side-by-side versions, no "DLL hell") · rich class library.

## 2. .NET vs ASP.NET + testing 🟠

| .NET | ASP.NET Core |
|---|---|
| complete development **platform** | **web framework** built on .NET |
| any app: console, desktop, mobile, cloud | web apps, Web APIs |
| CLR, BCL, compilers, SDK | adds HTTP, Kestrel, middleware, routing, MVC, Razor |
| `Microsoft.NET.Sdk` | `Microsoft.NET.Sdk.Web` |

Analogy: .NET is to ASP.NET Core what PHP is to Laravel.

**Testing:** unit tests in a separate project (xUnit), run with `dotnet test`.
```csharp
[Fact]
public void Add_2_and_3_returns_5()
{
    Calculator calc = new Calculator();      // Arrange
    int result = calc.Add(2, 3);             // Act
    Assert.Equal(5, result);                 // Assert
}
```
`dotnet new xunit -o MyApp.Tests` → `dotnet add reference` → `dotnet test`. `[Fact]` = one case, `[Theory]` + `[InlineData]` = many inputs.

## 3. *Likely:* compilation and execution 🟠

```
Source (.cs) ──C# compiler (dotnet build)──► MSIL + metadata (assembly .dll)
             ──CLR loads it, JIT compiles at run time──► native code ──► CPU
```
- **MSIL/CIL:** CPU-independent intermediate code, the same for every .NET language
- **JIT:** converts MSIL to native code method by method on the **first call**, then caches it (first call slower)
- **CLR:** loads assemblies, JIT, GC, exceptions, security
- C# is compiled **twice** (build time and run time); PHP ships source and is interpreted

## 4. *Likely:* .NET Framework vs .NET Core vs Mono 🟠

| | .NET Framework | .NET Core / .NET 5+ | Mono |
|---|---|---|---|
| Platforms | Windows only | Windows, Linux, macOS | Linux, macOS, Android, iOS |
| Source | mostly closed | open source | open source |
| Install | one system-wide version | side by side / self-contained | bundled with the app |
| Used for | Web Forms, WinForms, WPF | ASP.NET Core, cloud, Docker | Xamarin, Unity |
| Status | maintenance only | active, yearly releases | used inside .NET for mobile |

## 5. *Likely:* .NET CLI commands 🟠

> *The .NET CLI is the `dotnet` command-line tool to create, build, run, test and publish .NET apps (not to be confused with the Common Language Infrastructure).*

| Command | Does |
|---|---|
| `dotnet new mvc -o MyApp` | create a project from a template |
| `dotnet restore` | download NuGet packages |
| `dotnet build` | compile to MSIL (`bin/Debug/…/MyApp.dll`) |
| `dotnet run` | build + run (Kestrel starts) |
| `dotnet test` | run unit tests |
| `dotnet publish -c Release -o ./publish` | deployable folder |

## 6. *Likely:* purpose of Web Forms 🟢

> *ASP.NET Web Forms let developers build web pages like desktop forms: drag server controls and write event handlers (`Button_Click`) in code-behind.*

- Event-driven programming model
- Server controls (`<asp:TextBox>`) render HTML
- **ViewState** (hidden field) keeps values across **postbacks**, hiding HTTP's statelessness
- Rapid drag-and-drop development
- Drawbacks: heavy ViewState, little HTML control, hard to test, Windows only → replaced by MVC

## 7. *Likely:* CTS vs CLS, managed code 🟢

| CTS | CLS |
|---|---|
| all types .NET supports | subset every language must support |
| value types + reference types | e.g. no public `uint`, no names differing only by case |
| goal: one type system | goal: cross-language use |

- **Managed code:** run by the CLR (memory, types, exceptions managed); **unmanaged:** native C/C++ DLLs
- **GC:** frees objects nothing refers to; no manual `free`

---

## 60-second card

- Source → compiler → **MSIL** (assembly) → **CLR/JIT** → native code
- CLR = JIT + GC + type safety + exceptions + threads; CTS = types; CLS = cross-language rules; BCL = library
- Principles: language independence, interoperability, portability, GC, type safety, simple deployment
- .NET = platform; ASP.NET Core = web framework on it (PHP vs Laravel)
- Testing: xUnit, `[Fact]`/`[Theory]`, Arrange-Act-Assert, `dotnet test`
- Framework = Windows-only legacy; Core = cross-platform, open source; Mono = mobile/Unity
- CLI: `new`, `restore`, `build`, `run`, `test`, `publish`
