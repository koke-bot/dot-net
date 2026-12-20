# Units 2 and 9: exam focus (questions, analysis, model answers)

Only what the papers ask, written the way you'd write it in the exam. For the long explanations and tested output, see [Unit 2 notes](../Unit-2-Intro-ASPNET/7-hands-on-notes.md) and [Unit 9 notes](../Unit-9-Hosting-Deployment/7-hands-on-notes.md).

**Priority:** 🔴 asked 3+ times · 🟠 asked twice · 🟢 asked once or only in the model paper.

---

## Part 1: what has been asked

### Unit 2: Introduction to .NET

| Paper | Type | Question | Topic |
|---|---|---|---|
| 2082 B5 | Short | .NET architecture and design principles | A |
| 2078 B5 (part) | Short | .NET architecture and design principles | A |
| 2079 B8 | Short | .NET vs ASP.NET. How to test .NET Core applications | C, D |
| 2078 A2 (part) | Long | Procedure to build, run and deploy .NET Core apps | D (+ Unit 9) |
| 2079 A1 (part) | Long | Purpose of a web form | E |
| Model A3 (part) | Long | .NET vs .NET Core vs Mono. Compilation and execution with CLI, MSIL, CLR | A, B |

### Unit 9: Hosting and deployment

| Paper | Type | Question | Topic |
|---|---|---|---|
| 2081 B4 | Short | Procedure to deploy a .NET Core application | F |
| 2080 A3 (part) | Long | Steps to deploy a .NET Core application | F |
| 2078 B11 | Short | Process to deploy a core application | F |
| 2078 A2 (part) | Long | Procedure to build, run and deploy .NET Core apps | F (+ Unit 2) |
| 2082 B11 | Short | Core differences between a VM and a Docker container | H |
| 2079 B12 | Short note | Containerization using Docker | G |
| 2078 B4 (part) | Short | Docker and containerization | G |
| 2079 A3 (part) | Long | Two hosting models for a core application | I |
| 2079 B5 (part) | Short | Two ASP.NET hosting models | I |
| 2081 B8 (part) | Short | Kestrel web server | J |
| Model A3 (part) | Long | Hosting with IIS, Nginx, Kestrel and Docker | J, G |
| Model B13 | Short | ASP.NET Core Module and IIS | K |
| Model B14 | Short note | Publishing to Azure | L |

### Analysis

| Topic | Times | Priority | Note |
|---|---|---|---|
| **F. Deployment steps** | **4** (78 ×2, 80, 81) | 🔴 | the most-asked topic in either unit |
| **G + H. Docker / VM vs container** | **3** (78, 79, 82) | 🔴 | 2082 asked VM vs container for the first time |
| **A. .NET architecture + design principles** | **2** (78, 82) + model | 🟠 | the same question twice, word for word |
| **I. Hosting models** (in-process / out-of-process) | **2** (79 ×2) | 🟠 | also part of a long question |
| **J. Kestrel** | 1 + model | 🟠 | often paired with hosting models |
| C. .NET vs ASP.NET + D. testing | 1 | 🟢 | |
| E. Web Forms purpose | 1 | 🟢 | |
| B. Framework vs Core vs Mono | model only | 🟢 | |
| K. ANCM, L. Azure | model only | 🟢 | one paragraph each |

**What to expect in 2083:**
- **Almost certain:** one Unit 9 short question from **deployment steps**, **Docker**, or **VM vs container**. One of these has appeared every year except 2080, and 2080 put deployment inside a long question.
- **Likely:** **.NET architecture + design principles** (2 of the last 5 papers), or **hosting models + Kestrel**.
- **Possible long-question part:** "build, run and deploy" (Units 2 + 9 together, as in 2078 A2).
- **Learn in this order:** F → G/H → A → I/J → C/D → the rest.

---

## Part 2: model answers

### F. Deployment steps 🔴 (2081 B4, 2080 A3, 2078 B11, 2078 A2)

> *Deployment means publishing the application into a self-contained folder of compiled files and hosting it on a server so users can access it.*

**Step 1: test and build**
```bash
dotnet build
dotnet test
```

**Step 2: publish** (produces everything needed to run, in one folder)
```bash
dotnet publish -c Release -o ./publish
```
The folder contains the compiled `MyApp.dll` (including the Razor views), `appsettings.json`, `wwwroot/` (CSS, JS), `web.config` (for IIS), and `MyApp.runtimeconfig.json`. **No `.cs` source files.**

| Framework-dependent (default) | Self-contained |
|---|---|
| `dotnet publish -c Release` | `dotnet publish -c Release -r linux-x64 --self-contained` |
| server needs the .NET runtime | runtime is inside the folder |
| small | larger |

**Step 3: host it.** Pick one.

**(a) IIS on Windows**
1. Enable IIS (Windows Features).
2. Install the **.NET Hosting Bundle** (runtime + ASP.NET Core Module), then `iisreset`.
3. Copy the publish folder to the server (e.g. `C:\inetpub\MyApp`).
4. IIS Manager → **Add Website**: name, physical path, binding (port/host).
5. Application pool → .NET CLR version = **No Managed Code**.
6. Browse to the site.

**(b) Linux with Nginx**
1. Install the ASP.NET Core runtime and Nginx.
2. Copy the publish folder (`scp -r publish/* user@server:/var/www/myapp`).
3. Create a **systemd service** so the app starts on boot and restarts on crash:
```ini
[Service]
WorkingDirectory=/var/www/myapp
ExecStart=/usr/bin/dotnet /var/www/myapp/MyApp.dll
Restart=always
Environment=ASPNETCORE_ENVIRONMENT=Production
Environment=ASPNETCORE_URLS=http://localhost:5000
```
4. Configure **Nginx as a reverse proxy** to Kestrel:
```nginx
location / {
    proxy_pass http://localhost:5000;
}
```
5. `sudo systemctl enable --now myapp` and reload Nginx.

**(c) Docker:** build an image and run a container (see G).

**(d) Azure:** Visual Studio → Publish → Azure App Service (see L).

**Step 4: configure and verify:** production connection string, HTTPS certificate, `ASPNETCORE_ENVIRONMENT=Production`, then browse and check the logs.

**Exam flow to draw:**
```
code → dotnet build → dotnet test → dotnet publish → copy to server → IIS / Nginx+Kestrel / Docker / Azure → browse
```

---

### G. Docker and containerization 🔴 (2079 B12, 2078 B4)

> *Containerization packages an application together with its runtime, libraries and settings into a container that runs the same way on any machine with a container engine. Docker is the most widely used containerization platform.*

| Term | Meaning |
|---|---|
| **Dockerfile** | a text recipe for building an image |
| **Image** | a read-only template: base OS files + runtime + app |
| **Container** | a **running instance** of an image (image → container is like class → object) |
| **Registry** | a store for images: Docker Hub, `mcr.microsoft.com`, Azure Container Registry |
| **Docker Engine** | the service that builds and runs containers |

**Dockerfile for an ASP.NET Core app (multi-stage):**
```dockerfile
# Stage 1: build with the SDK image
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish -c Release -o /app/publish

# Stage 2: run with the small runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "MyApp.dll"]
```

**Commands:**
```bash
docker build -t myapp .               # Dockerfile → image
docker run -d -p 8080:8080 myapp      # image → running container (host port : container port)
docker ps                             # list running containers
docker push <registry>/myapp          # share the image
```

**Benefits:**
1. **Consistency:** it runs the same in development, testing and production ("works on my machine" is solved)
2. **Isolation:** each app has its own dependencies
3. **Lightweight and fast:** starts in seconds, MBs in size
4. **Scalability:** run many copies; orchestration with Kubernetes
5. **Suits microservices and CI/CD**; easy rollback to the previous image

---

### H. VM vs Docker container 🔴 (2082 B11)

```
   VIRTUAL MACHINES                 CONTAINERS
┌────────┐ ┌────────┐          ┌───────┐ ┌───────┐ ┌───────┐
│ App A  │ │ App B  │          │ App A │ │ App B │ │ App C │
│ Libs   │ │ Libs   │          │ Libs  │ │ Libs  │ │ Libs  │
│Guest OS│ │Guest OS│          └───────┘ └───────┘ └───────┘
└────────┘ └────────┘          ┌─────────────────────────────┐
┌───────────────────┐          │       Docker Engine         │
│    Hypervisor     │          ├─────────────────────────────┤
├───────────────────┤          │ Host OS (one shared kernel) │
│ Host OS/hardware  │          ├─────────────────────────────┤
└───────────────────┘          │          Hardware           │
                               └─────────────────────────────┘
```

| | Virtual machine | Container |
|---|---|---|
| Virtualizes | **hardware** | **the operating system** |
| OS | each VM has a **full guest OS** | **shares the host kernel** |
| Managed by | hypervisor (VMware, Hyper-V, VirtualBox) | container engine (Docker) |
| Size | GBs | MBs |
| Start time | minutes | seconds |
| Resources | heavy (RAM reserved per VM) | light |
| Per host | few | many |
| Isolation | **strong** (separate kernels) | weaker (shared kernel) |
| Different OS | yes (a Windows VM on a Linux host) | no (Linux containers need a Linux kernel) |
| Best for | different OSes, strong isolation, legacy apps | microservices, CI/CD, scaling |

> *A VM virtualizes hardware and runs a complete guest OS on a hypervisor; a container virtualizes the OS, sharing the host kernel and packaging only the app and its dependencies, so it is smaller and starts faster but is less strongly isolated.*

---

### A. .NET architecture + design principles 🟠 (2082 B5, 2078 B5)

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

### I. Two hosting models 🟠 (2079 A3, 2079 B5)

These apply when ASP.NET Core runs on **IIS**.

```
IN-PROCESS (default)
Browser → IIS ┌────────── w3wp.exe (IIS worker) ──────────┐
              │ ANCM → IIS HTTP Server → your app         │
              └───────────────────────────────────────────┘

OUT-OF-PROCESS
Browser → IIS ┌─ w3wp.exe ─┐  HTTP   ┌─── dotnet.exe ────┐
              │    ANCM    │ ──────▶ │ Kestrel → your app│
              └────────────┘         └───────────────────┘
```

| | In-process | Out-of-process |
|---|---|---|
| App runs | **inside** the IIS worker process `w3wp.exe` | in a **separate** `dotnet` process |
| Server handling requests | IIS HTTP Server | **Kestrel** |
| IIS's role | host | reverse proxy |
| Performance | **faster** (no extra hop) | slower (IIS → Kestrel over localhost) |
| Default | **yes** (since ASP.NET Core 3.0) | must be set |
| On crash | the worker restarts | ANCM restarts the `dotnet` process |

Set it in the `.csproj`:
```xml
<AspNetCoreHostingModel>InProcess</AspNetCoreHostingModel>   <!-- or OutOfProcess -->
```

> *In the in-process model the app runs inside the IIS worker process for the best performance; in the out-of-process model it runs on Kestrel in a separate process and IIS forwards requests to it as a reverse proxy.*

---

### J. Kestrel 🟠 (2081 B8, Model A3)

> *Kestrel is the default, cross-platform, lightweight and high-performance web server built into ASP.NET Core. It starts with the app (`dotnet run` → "Now listening on http://localhost:5000").*

- Runs on Windows, Linux, macOS and in containers.
- Supports HTTP/1.1, HTTP/2, HTTP/3, HTTPS and WebSockets.
- In production it usually sits **behind a reverse proxy** (IIS, Nginx, Apache):
```
Browser ──HTTPS──▶ Nginx / IIS (reverse proxy) ──HTTP──▶ Kestrel ──▶ app
```
**Why use a reverse proxy:** many sites on port 80/443, HTTPS certificates in one place, load balancing, static file caching, an extra security layer, process management.

---

### C. .NET vs ASP.NET 🟢 (2079 B8)

| .NET | ASP.NET Core |
|---|---|
| a complete development **platform** | a **web framework** built on .NET |
| any app: console, desktop, mobile, cloud, games | web apps, Web APIs, real-time apps |
| provides CLR, BCL, compilers, SDK | adds HTTP, Kestrel, middleware, routing, MVC, Razor, Identity |
| project SDK: `Microsoft.NET.Sdk` | project SDK: `Microsoft.NET.Sdk.Web` |
| example: a console calculator | example: your Student website |

Analogy: .NET is to ASP.NET Core what **PHP is to Laravel**.

### D. Testing .NET Core apps 🟢 (2079 B8)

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

### D + F together: build, run and deploy (2078 A2)

```bash
dotnet new mvc -o MyApp                  # create
cd MyApp
dotnet restore                           # download NuGet packages
dotnet build                             # compile to MSIL (bin/Debug/net10.0/MyApp.dll)
dotnet run                               # build + start Kestrel (http://localhost:5000)
dotnet test                              # run unit tests
dotnet publish -c Release -o ./publish   # deployable folder
```
Then host the publish folder on IIS, Linux + Nginx, Docker or Azure (see F).

### E. Purpose of Web Forms 🟢 (2079 A1, part)

> *ASP.NET Web Forms (2002, .NET Framework) let developers build web pages the way they built desktop forms: drag server controls onto a page and write event handlers in code-behind.*

- **Event-driven:** `Button_Click` in C#, like WinForms.
- **Server controls:** `<asp:TextBox>`, `<asp:Button>` render HTML for you.
- **ViewState:** a hidden field that keeps control values across postbacks, hiding HTTP's statelessness.
- **Postback:** the form posts back to the same page.
- **Rapid development:** drag-and-drop in Visual Studio.
- **Drawbacks** (why MVC replaced it): heavy ViewState, little control over HTML, hard to unit-test, Windows/IIS only. Not available in ASP.NET Core.

### B. .NET Framework vs .NET Core vs Mono 🟢 (Model A3)

| | .NET Framework | .NET Core / .NET 5+ | Mono |
|---|---|---|---|
| Platforms | Windows only | Windows, Linux, macOS | Linux, macOS, Android, iOS |
| Source | mostly closed | open source | open source |
| Install | one system-wide version | **side by side**, or self-contained | bundled with the app |
| Performance | good | highest | moderate |
| Used for | Web Forms, WinForms, WPF (legacy) | ASP.NET Core, cloud, microservices, Docker | Xamarin mobile apps, Unity games |
| Status | maintenance only (4.8.1 is the last) | active, a new release every year | runtime used inside .NET for mobile |

### K. ASP.NET Core Module (ANCM) 🟢 (Model B13)

> *ANCM is a native IIS module, installed by the .NET Hosting Bundle, that plugs ASP.NET Core apps into IIS. In-process it loads the app into `w3wp.exe`; out-of-process it starts the `dotnet` process, forwards requests to Kestrel and restarts it on crash. It is configured in the `web.config` that `dotnet publish` generates.*

### L. Publishing to Azure 🟢 (Model B14)

> *Azure App Service is Microsoft's managed (PaaS) web hosting: Azure manages the servers, OS updates, scaling and HTTPS.*

Visual Studio: right-click the project → **Publish** → **Azure** → **Azure App Service** → sign in and create or pick the app, resource group and plan → **Publish** → the site opens at `https://<name>.azurewebsites.net`.
CLI: `az login`, then `az webapp up --name myapp --resource-group my-rg`.

---

## Part 3: last-minute card

- **Deploy:** build → test → **publish** → copy → IIS (Hosting Bundle, No Managed Code) / Nginx + systemd / Docker / Azure → browse
- **Docker:** Dockerfile → image → container; registry; `docker build -t`, `docker run -p`
- **VM vs container:** hardware vs OS virtualization; guest OS vs **shared kernel**; GBs/minutes vs MBs/seconds
- **Architecture:** source → compiler → **MSIL** (assembly) → **CLR/JIT** → native code; CTS, CLS, BCL, GC
- **Principles:** language independence, interoperability, portability, memory management, type safety, simple deployment
- **Hosting models:** in-process (inside `w3wp.exe`, fast, default) vs out-of-process (Kestrel, IIS = reverse proxy)
- **Kestrel:** built-in, cross-platform server; behind a reverse proxy in production
- **.NET vs ASP.NET:** platform vs web framework (PHP vs Laravel)
- **Testing:** xUnit, `[Fact]`, `[Theory]`, Arrange-Act-Assert, `dotnet test`
