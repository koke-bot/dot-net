# How deep to know each topic (for 50+)

[How to score 50+](1-how-to-score-50-plus.md) tells you **which** topics repeat and **how to lay out** an answer. This guide answers the next question: **how well do you need to know each topic**, so that you can answer it however it's asked, not only the way it was asked before.

1. [What 50+ actually requires](#1-what-50-actually-requires)
2. [Five patterns in how this paper asks questions](#2-five-patterns-in-how-this-paper-asks-questions)
3. [The five depth levels](#3-the-five-depth-levels)
4. [Target depth for every topic](#4-target-depth-for-every-topic)
5. [What separates 3/5 from 5/5](#5-what-separates-35-from-55)
6. [How to know you're ready](#6-how-to-know-youre-ready)

## 1. What 50+ actually requires

The paper is 60 marks: **2 long × 10** (choose 2 of 3) and **8 short × 5** (choose 8 of 9).

| Target | Section A (20) | Section B (40) | Per short answer | Per long answer |
|---|---|---|---|---|
| Pass (24) | 8 | 16 | 2 | 4 |
| 40 | 14 | 26 | 3.3 | 7 |
| **50** | **17** | **33–34** | **4.2** | **8.5** |
| 55 | 18 | 37 | 4.6 | 9 |

So 50+ means: **every short answer at 4+ out of 5, and every long answer at 8+ out of 10.**

What that implies:
- **No weak units.** You can skip only **one** of nine short questions, and they're spread across all nine units. One unit you "didn't get to" can cost 5–10 marks.
- **Every answer must be complete, not just correct.** A correct definition alone gets about half marks. The rest comes from the explanation, the example or code, and the diagram or table.
- **Programs must be written from memory, adapted to the scenario given.** The question never uses the exact names from your notes.

## 2. Five patterns in how this paper asks questions

These come from the 2078–2082 papers and the model questions. Each one tells you something about **how deep** to prepare.

### Pattern 1: the same topic from a new angle

The papers rarely repeat a question word for word. They come back to the same topic from a different side:

| Topic | How it was asked, year by year |
|---|---|
| **Dependency injection** | 2079: "DI and IoC container" · 2080: "two service types and how to register them" · 2081: "life cycle of the DI container" |
| **MVC** | 2079: "explain MVC" · 2080: "importance of MVC in web design" · 2081: "how MVC gives a patterns-based way to build dynamic websites" |
| **SQL injection** | 2078: "program showing it" and "preventing it" · 2079: "problems that lead to it" · 2080: "how it can occur, with a scenario" |
| **State management** | 2078: "advantages of stateless HTTP" · 2080: "managing state on stateless HTTP" · 2081: "define it, client-side techniques" · 2079: "server-side strategies" |
| **Open redirect** | 2078 twice · 2081 again: same topic, three questions |

**What this means for depth:** memorising one past answer per topic isn't enough. You need to understand the topic well enough to answer **any reasonable question about it**: what it is, how it works, why it exists, how it compares, and how to use it in code. Section 4 lists the angles to prepare for each topic, including ones **not asked yet**.

### Pattern 2: long questions join two or three topics from different units

| Question | Topics joined |
|---|---|
| 2079 A1 | collections and generics (Unit 1) + purpose of a web form (Unit 2) |
| 2080 A3 | partial and sealed classes + delegates/events (Unit 1) + deployment steps (Unit 9) |
| 2081 A1 | generics + attributes + custom exceptions (all Unit 1) |
| 2082 A1 | lambda + async file reading (Unit 1) |
| 2080 A1 | EF Core program (Unit 5) + caching (Unit 6) |

**What this means for depth:** each topic must be answerable as a **3–5 mark piece** inside a long question. You can't choose a long question because you know "most" of it: one weak part costs 3–4 marks. Every topic in section 4 marked **L3 or higher** needs a ready, self-contained mini-answer.

### Pattern 3: programs use a new scenario every year

| Topic | Scenarios used |
|---|---|
| ADO.NET / EF Core | `BOOK(ID, NAME, PRICE)` · `FACULTY(Course_Name, CourseID, No_of_Semester, fee)` · `BAG(ID, Brand, Price, Date)` · `MOVIE(id, name, genre)` · `Employee` |
| jQuery validation | "student input in a Library Management System" · "user name, password, 10-digit phone" · "with your own assumptions" |
| Custom exception | "subject is not C#" |
| Roles | "admin can create, update and delete any article" |
| JSON | "movie name and genre" |

**What this means for depth:** you need to know each program's **template** so well that you can **swap in any table, field or rule** without thinking: a model class with the given columns, the right types (`decimal` for money, `DateTime` for dates), the right query (`Where(b => b.Date.Year == 2022)`). Practise each program with **at least two different scenarios**.

### Pattern 4: "with your own assumptions" and scenarios

2080 A2 says "with your own assumptions"; 2081 A2 asks for "a scenario". These reward answers that **state the assumptions first** ("Assume a Student model with Name, Email and Phone; the phone must be 10 digits"), then answer. Examiners can't mark a missing assumption as wrong, but they **can** mark an unclear answer down.

### Pattern 5: "why" questions

"Why ORM is needed", "why validate forms", "why state management is needed", "advantages of stateless HTTP", "importance of MVC", "need for partial and sealed classes", "benefits of async/await".

**What this means for depth:** for every feature, know **the problem it solves**. If you can describe the problem first ("without ORM, you write SQL strings by hand, map rows to objects yourself, and errors appear only at run time"), the advantages follow naturally, and you can answer any "why" question even if you've never seen it.

## 3. The five depth levels

Each topic needs a certain level. Higher levels include the lower ones.

| Level | You can… | Earns marks in |
|---|---|---|
| **L1 Recall** | define it in 2 lines and list 4–5 points | short notes |
| **L2 Explain** | explain how it works, with a diagram, flow or small example | "explain", "discuss" |
| **L3 Compare and justify** | compare it with its alternatives in a 5-row table, and say **why** it exists and **when** to use it | "vs", "importance", "need for", "advantages" |
| **L4 Apply** | write a working program **from a blank page**, adapted to a **new scenario** | every "write a program" question |
| **L5 Reason** | predict output, find a bug, explain an edge case, or connect it to another topic | the last 1–2 marks of a long answer; any unexpected angle |

### One topic at every level: dependency injection

| Level | What it looks like for DI |
|---|---|
| L1 | "DI is a technique where a class receives its dependencies from outside instead of creating them. Benefits: loose coupling, testability, maintainability…" |
| L2 | the flow: register in `Program.cs` → container builds → controller requested → container reads the constructor → creates/reuses `StudentService` → injects it |
| L3 | transient vs scoped vs singleton table; DI vs creating with `new`; framework vs application services |
| L4 | write `IStudentService`, `StudentService`, the registration and the controller from memory, for **any** service (email sender, product repository…) |
| L5 | "what prints if the controller asks for two scoped services?"; "why can't a singleton depend on a scoped `DbContext`?"; "how does DI make unit testing easier?" |

**For 50+:** every frequently asked topic at **L3**, every program topic at **L4**, and L5 for the topics you'll choose for long questions.

## 4. Target depth for every topic

How to read the table:
- **Freq** = papers it appeared in (2078–2082). ★ = asked 3 or more times.
- **Target** = the level you need for 50+.
- **Angles** = ways it can be asked. *Italic* = **not asked yet**, but a natural next angle given Pattern 1.
- **Ready when** = a concrete test you can do.

### Unit 1: C# language preliminaries

| Topic | Freq | Target | Angles | Ready when |
|---|---|---|---|---|
| Collections and generics ★ | 3 | **L4** | collection vs generics; generic vs non-generic; generic class with constructor/field/property/method; program showing both; *generic method; constraints; boxing* | you can write `Box<T>` and a `List`/`Dictionary` program from a blank page, and explain boxing in 3 lines |
| Lambda expressions ★ | 3 | **L3** | short note; define; expression vs statement; *lambda with LINQ; lambda as event handler; `Func`/`Action`/`Predicate`* | you can convert a named method into both lambda forms and pick the right delegate type |
| Delegates and events | 2 | **L4** | relation between them; *multicast; publisher/subscriber program; why event instead of public delegate* | you can write the publisher/subscriber program and explain what `event` restricts |
| Custom exceptions | 2 | **L4** | why handle exceptions; custom exception example; *try/catch/finally flow; multiple catch order; `throw` vs `throw ex`* | you can write the exception class + throw + catch for any rule (age, marks, subject) |
| Attributes | 2 | **L3** | named vs positional; *custom attribute; `AttributeUsage`; built-in examples* | you can write a custom attribute and label which values are positional and named |
| Partial and sealed | 2 | **L3** | need for partial and sealed; use of partial; *abstract vs sealed* | you can give 3 reasons for each with a 5-line example |
| Inheritance and polymorphism | 1 | **L4** | Employee/Engineer/Doctor program; polymorphism short note; *hiding vs overriding; `base`* | you can write the Employee program and predict hiding vs overriding output |
| Abstract vs interface vs sealed | model | **L3** | *the 3-way table with a program* | you can write the 7-row table from memory |
| Async/await | 1 + model | **L4** | async file read; benefits; *why it matters in web apps; `Task.WhenAll`; why `.Result` is harmful* | you can write the async file-read program with try/catch and give 4 benefits |
| LINQ | 1 | **L3** | short note; *query vs method syntax; deferred execution; group program* | you can write the short note with 3 types and 3 advantages, and a group-by query |
| Struct vs enum | 1 | **L3** | *struct vs class; enum with values* | you can write a 5-row struct vs enum table and one example of each |
| File I/O | model | **L2** | *read/write a text file; `StreamReader`/`StreamWriter`* | you can write a 10-line program that writes and reads a file |
| Classes, properties, indexers | — | **L2** | *property vs indexer; constructor types* | you can write an indexer and the property vs indexer table |

### Unit 2: Introduction to ASP.NET

| Topic | Freq | Target | Angles | Ready when |
|---|---|---|---|---|
| .NET CLI: build, run, test, deploy ★ | 4 | **L4** | procedure to build/run/deploy; how to test; *`dotnet new/add/publish` commands; xUnit test* | you can list the commands in order with one line each, plus a 5-line unit test |
| .NET architecture ★ | 3 | **L3** | architecture and design principles; *compilation: source → MSIL → CLR → native* | you can draw the compilation diagram and name CLR, BCL, JIT, GC from memory |
| .NET Framework vs Core vs Mono | model | **L3** | *the 3-way comparison* | you can write a 6-row table |
| .NET vs ASP.NET | 1 | **L3** | *what each is; ASP.NET family (MVC, Razor Pages, Web API, Blazor)* | you can explain the difference in 3 lines with examples |

### Unit 3: HTTP and ASP.NET Core

| Topic | Freq | Target | Angles | Ready when |
|---|---|---|---|---|
| MVC pattern ★ | 3 | **L3+** | explain; importance; patterns-based dynamic websites; *MVC vs Web Forms; fat controller; request flow trace* | you can draw the flow diagram and give 6 reasons it matters without notes |
| HTTP and messages ★ | 3 | **L3** | define HTTP; request/response format; *status codes; methods; stateless; idempotency* | you can write a full POST request and its response with correct headers |
| Reading an HTTP response | 1 | **L4** | four ways; *`HttpClient` program; status handling* | you can write the four `ReadAs...` lines and say when each is used |
| ASP.NET Core architecture | model | **L3** | *Kestrel → middleware → endpoint; vs traditional ASP.NET; middleware order* | you can draw the pipeline and write the 6-row comparison table |

### Unit 4: ASP.NET Core MVC applications

| Topic | Freq | Target | Angles | Ready when |
|---|---|---|---|---|
| Controllers + Razor + tag helpers ★ | 4 | **L4** | create a controller; requirements for rendering HTML; Razor syntax; tag helpers; capture Razor output; *partial views; layouts; passing data (ViewData/ViewBag/model)* | you can write a model + controller + list view + create form with tag helpers for **any** entity |
| Dependency injection ★ | 3 | **L4+L5** | DI and IoC; two service types; container life cycle; *lifetimes with output; constructor vs method injection; testability* | you can write the full DI example and the lifetime table, and predict the Guid output |
| URL routing | 2 | **L3** | meaning; features; *conventional vs attribute; constraints; which action runs* | you can explain `{controller=Home}/{action=Index}/{id?}` and list 6 features |
| Action results / Web API | model | **L4** | result types; Product API with GET/POST/PUT/DELETE; *status codes per action* | you can write the 5-action API controller with correct status codes |
| JSON | 1 | **L4** | extract name and genre; *nested JSON; serialize* | you can deserialize flat and nested JSON with case-insensitive options |
| Model binding and validation | model | **L3** | *binding sources; data annotations; `ModelState`; PRG* | you can write a validated model and the GET/POST action pair |

### Unit 5: Databases (in every paper)

| Topic | Freq | Target | Angles | Ready when |
|---|---|---|---|---|
| EF Core program ★ | 3 | **L4+** | insert; update with a condition; delete with a condition; filter and display; *full CRUD; migrations; LINQ query* | given **any** table, you can write the model, `DbContext`, and insert/update/delete/filter code without notes |
| ADO.NET program ★ | 3 | **L4** | read with a condition; insert then retrieve; *parameterized query; stored procedure* | you can write connection + command with parameter + reader loop for any table |
| ADO.NET components | 2 + model | **L3** | Connection, Command, Reader, Adapter; role of adapter; *connected vs disconnected (DataReader vs DataSet)* | you can explain the four and draw how they work together |
| ORM / EF vs ADO.NET | 2 | **L3** | why ORM is needed; task of an ORM; advantages of EF over ADO.NET | you can write the 6-row EF vs ADO.NET table and 4 reasons for ORM |
| Data model and context | 1 | **L2** | *what `DbSet` and `DbContext` do* | you can explain both with the code |

### Unit 6: State management (in every paper)

| Topic | Freq | Target | Angles | Ready when |
|---|---|---|---|---|
| Why state management / stateless HTTP ★ | 4 | **L3** | define; why needed; managing state on stateless HTTP; advantages of stateless; *client vs server-side table* | you can explain "stateless" and list client-side and server-side techniques with one line each |
| Session | 2 + model | **L4** | discuss session; example of managing session; *session vs cookie; configuration in `Program.cs`* | you can write the session setup + set + get code |
| Query string and hidden field ★ | 4 | **L4** | short notes; creating hidden fields; two-page program | you can write the two-page program both ways |
| Cookies | 1 | **L3** | uses of cookies; *create/read/delete code; persistent vs session cookie* | you can write the cookie code and 4 uses |
| Cache | 1 + model | **L3** | caching client information; cache as server-side state; *`IMemoryCache` example* | you can write `IMemoryCache` set/get with expiry |
| TempData vs Session vs ViewData | model | **L3** | *when each survives* | you can write the 3-way table |

### Unit 7: Client-side (in every paper)

| Topic | Freq | Target | Angles | Ready when |
|---|---|---|---|---|
| jQuery form validation ★ | 4 | **L4+** | validation with own assumptions; library system form; name/password/10-digit phone; *email, matching passwords, age range* | you can write the HTML form + jQuery validation for **any** set of fields and rules |
| SPA ★ | 3 | **L3** | what is an SPA; short note; *SPA vs multi-page; pros and cons* | you can explain SPA with a diagram and a 5-row SPA vs MPA table |
| Why validate / React validation | 1 | **L3** | why validate forms; validation in React; *client vs server validation* | you can give 4 reasons and a small React example |
| Angular vs React | model | **L3** | *with ASP.NET Core backend* | you can write a 6-row table |

### Unit 8: Security (in every paper)

| Topic | Freq | Target | Angles | Ready when |
|---|---|---|---|---|
| SQL injection ★ | 3 | **L4+L5** | program showing it; preventing it; how it occurs; problems that lead to it | you can write vulnerable vs safe code and explain the `' OR 1=1 --` input step by step |
| Roles, claims, policies ★ | 4 | **L4** | assigning them; defining claim and policy; roles vs policies; admin code for articles | you can write the role and policy registration and `[Authorize(Roles/Policy=...)]` for any scenario |
| Open redirect | 2 | **L3** | what it is; *prevention with `Url.IsLocalUrl` / `LocalRedirect`* | you can describe the attack and the fix in code |
| XSS | 2 | **L4** | attack case; defence by output encoding; *stored vs reflected* | you can show the attack input and how Razor encodes it |
| CSRF | 1 | **L3** | short note; *anti-forgery token in forms* | you can explain the attack and `[ValidateAntiForgeryToken]` |
| Identity | model | **L2** | *adding authentication; configuring services* | you can list the setup steps |

### Unit 9: Hosting and deployment

| Topic | Freq | Target | Angles | Ready when |
|---|---|---|---|---|
| Deployment steps ★ | 3 | **L3** | steps to deploy; procedure to build, run, deploy | you can list 6–8 steps with the commands |
| Docker ★ | 3 | **L3** | containerization; VM vs container; *Dockerfile for ASP.NET Core* | you can write a Dockerfile and the 6-row VM vs container table |
| Hosting models / Kestrel | 2 | **L3** | two hosting models; Kestrel; *in-process vs out-of-process* | you can draw both models and write the comparison table |
| ANCM, IIS, Azure | model | **L2** | *ANCM's role; publishing to Azure* | you can explain each in 4 lines |

## 5. What separates 3/5 from 5/5

Same question, two answers. **2079 B10: "Explain dependency injection and the IoC container."**

### A 3/5 answer

> Dependency injection means injecting dependencies into a class. The IoC container manages services. In ASP.NET Core we register services in Program.cs and inject them in the constructor. There are three lifetimes: transient, scoped and singleton.

Correct, but: no clear definition of *what* is injected or *why*; IoC isn't defined; no code; lifetimes are named but not explained.

### A 5/5 answer

> **Dependency injection (DI)** is a design technique in which a class **receives** the objects it depends on from outside, usually through its constructor, instead of creating them with `new`. It follows the **Inversion of Control (IoC)** principle: control over creating objects moves from the class to the framework. The **IoC container** (built into ASP.NET Core as `builder.Services`) registers services, creates them, injects them, and disposes them.
>
> **Benefits:** loose coupling · easy unit testing with fake services · one place to change an implementation · lifetimes managed automatically.
>
> ```csharp
> public interface IMessageService { string Send(); }
> public class EmailService : IMessageService
> {
>     public string Send() { return "Email sent"; }
> }
>
> // Program.cs: register
> builder.Services.AddScoped<IMessageService, EmailService>();
>
> // Controller: constructor injection
> public class HomeController : Controller
> {
>     private readonly IMessageService _service;
>     public HomeController(IMessageService service) { _service = service; }
>     public IActionResult Index() { return Content(_service.Send()); }
> }
> ```
>
> | Lifetime | Instance | Use for |
> |---|---|---|
> | Transient | new every time | light stateless services |
> | Scoped | one per request | `DbContext` |
> | Singleton | one per application | cache, configuration |

### What made the difference

| Element | 3/5 | 5/5 |
|---|---|---|
| Definition that says **what** and **why** | ❌ | ✅ |
| Both terms in the question defined (DI **and** IoC container) | ❌ | ✅ |
| Points (benefits) | ❌ | ✅ 4 points |
| Code showing **register + inject** | ❌ | ✅ |
| Table for the lifetimes | ❌ names only | ✅ |
| Length | 4 lines | ~25 lines: right for 5 marks (about 13 minutes) |

**The formula for a 5-mark answer:** definition (2–3 lines, answering every term in the question) → 4–5 points → code or diagram → table if anything is compared.

**The formula for a 10-mark long answer:** split it into its parts (Pattern 2), give each part a heading, and give each part the 5-mark formula. Finish a program with its **expected output**.

## 6. How to know you're ready

Reading a guide and recognising the answer feels like knowing it, but it isn't the same as writing it. Use these tests instead.

### Per topic: the three-test check

| Test | How | Proves level |
|---|---|---|
| **Blank page** | close everything, write the answer on paper in the time limit (13 min short / 30 min long) | L1–L3 |
| **New scenario** | take the program and change the scenario: a different table, different fields, a different rule. Write it again from scratch | L4 |
| **Explain why** | explain to someone (or out loud) why it exists and what would go wrong without it | L3, L5 |

A topic is **done** only when it passes all the tests its target level needs. Tick it off in [the final checklist](4-final-checklist.md).

### Per unit: the twist test

For each unit, take one past question and **change it** using the italic angles in section 4. Example for Unit 4: "Explain DI" → "Show with output how a scoped service differs from a singleton." If you can answer the twisted version, you're ready for whatever the paper asks.

### Whole paper: two timed mocks

1. Sit one past paper (2082 is the most recent) in **3 hours**, by hand, closed book.
2. Mark it yourself against the guides, using the 3/5 vs 5/5 table above for every short answer.
3. Any answer under 4/5 shows a topic below its target level: go back to that topic.
4. Sit a second paper (or the full mock exams in `Full-Mock-Exams/`) a few days later.

**You're ready for 50+ when:** both timed papers come out at 48+ by honest self-marking, every ★ topic passes the three-test check, and no unit has a topic you'd skip.
