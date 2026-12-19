# Unit 2: Introduction to ASP.NET (3 hrs)

Prepare one full answer on .NET architecture and one on the .NET CLI commands. Between them they cover most questions from this unit.

## .NET architecture (2078 B5, 2082 B5, Model A3)

.NET is a platform for building desktop, web, mobile and cloud applications in several languages.

![C# is compiled twice: to MSIL, then to native code (.NET compilation and execution)](dotnet-compilation.png)

Draw this diagram in any architecture answer, then explain the parts:

- **CLR (Common Language Runtime):** runs the program. It handles JIT compilation, memory, garbage collection, exceptions, threads and security.
- **CLI (Common Language Infrastructure):** the open specification that the CLR implements. It is different from the .NET CLI command tool.
- **MSIL / CIL:** CPU-independent intermediate code produced by the compiler.
- **JIT compiler:** converts MSIL into native code at run time, method by method.
- **CTS (Common Type System):** defines data types, so `int` in C# and `Integer` in VB are both `System.Int32`.
- **CLS (Common Language Specification):** rules that let .NET languages work together.
- **Class library (BCL/FCL):** ready classes for I/O, collections, data and web.

## Design principles

- **Interoperability:** works with existing code such as COM and native libraries.
- **Language independence:** through CTS and CLS.
- **Portability:** MSIL runs wherever a CLR exists.
- **Simplified deployment:** assemblies carry their own metadata.
- **Security:** type safety and verification.
- **Memory management:** automatic garbage collection.

## .NET Framework vs .NET Core vs Mono

| Point | .NET Framework | .NET Core / .NET | Mono |
| --- | --- | --- | --- |
| Platform | Windows only | Windows, Linux, macOS | Cross-platform, including mobile |
| Source | Mostly closed | Open source | Open source |
| Performance | Good | High | Moderate |
| Deployment | Installed system-wide | Side by side or self-contained | With the app |
| Main use | Older Windows and Web Forms apps | Modern web, cloud, microservices | Xamarin, Unity |
| Status | 4.8.x is the last line | Active; .NET 5 onward dropped "Core" | Merged into .NET for mobile |

## .NET vs ASP.NET (2079 B8)

| .NET | ASP.NET |
| --- | --- |
| Complete development platform | Web framework built on .NET |
| Desktop, web, mobile, cloud, games | Web apps and Web APIs |
| Has the CLR and base class library | Adds HTTP, routing, MVC, Razor |
| Example: console app | Example: college website |

## ASP.NET family

- **Web Forms (2079 A1):** event-driven pages (`.aspx`) built from server controls. Its purpose is fast form-based development that feels like desktop programming. It uses ViewState and runs on Windows only.
- **ASP.NET MVC:** separates model, view and controller, with full control over HTML.
- **Web API:** builds HTTP services that return JSON or XML.
- **ASP.NET Core:** a cross-platform redesign that unifies MVC and Web API.

## .NET CLI: build, run, test, deploy (2078 A2, 2079 B8, 2080 A3, 2081 B4)

```bash
dotnet --version                  # check the SDK
dotnet new mvc -n MyApp           # create a project
cd MyApp
dotnet restore                    # download NuGet packages
dotnet build                      # compile to MSIL
dotnet run                        # build and run
dotnet new xunit -n MyApp.Tests   # create a test project
dotnet test                       # run tests
dotnet publish -c Release -o out  # files ready to deploy
```

A unit test follows Arrange, Act, Assert:

```csharp
public class CalcTests
{
    [Fact]
    public void Add_TwoNumbers_ReturnsSum()
    {
        var calc = new Calculator();      // Arrange
        int result = calc.Add(2, 3);      // Act
        Assert.Equal(5, result);          // Assert
    }
}
```

Two deployment types:

| Framework-dependent | Self-contained |
| --- | --- |
| Needs .NET runtime on the server | Runtime is packed with the app |
| Small size | Large size |
| `dotnet publish -c Release` | `dotnet publish -c Release -r linux-x64 --self-contained true` |

Full server steps are in Unit 9.
