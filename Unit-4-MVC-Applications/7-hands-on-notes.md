# Unit 4: hands-on notes (what we built and learned)

Everything here was built step by step in the `learning` project (`/var/www/html/sixth_sem/dot_net/learning`), a Student CRUD app. Use this file to revise **concepts with your own code as the example**. The full theory is in [1-guide.md](1-guide.md) and [6-deep-dive.md](6-deep-dive.md).

**Marks:** ✅ must know · 👍 should know · 🙂 good to know · ⏭️ beyond the exam.

## Contents

0. [Progress](#0-progress)
1. [The app we built (final code)](#1-the-app-we-built-final-code)
2. [Controllers and the request life cycle](#2-controllers-and-the-request-life-cycle) ✅
3. [Action results](#3-action-results) ✅
4. [Routing: route values, `asp-route-*`, choosing between two actions](#4-routing) ✅
5. [Razor and tag helpers](#5-razor-and-tag-helpers) ✅
6. [Model binding](#6-model-binding) 👍
7. [Why attributes matter here](#7-why-attributes-matter-here) ✅
8. [HTTP methods in MVC: GET, POST, PUT, PATCH, DELETE](#8-http-methods-in-mvc) ✅
9. [Post/Redirect/Get](#9-postredirectget-prg) 👍
10. [Validation](#10-validation) 👍
11. [Where data lives: local, instance, static, database](#11-where-data-lives) 👍
12. [Dependency injection and lifetimes](#12-dependency-injection-and-lifetimes) ✅
13. [Bugs we hit (and what they teach)](#13-bugs-we-hit)
14. [Past questions, year by year](#14-past-questions-year-by-year)
15. [Hard mock questions (with answers)](#15-hard-mock-questions)

**Part 2: Remaining topics (to be discussed)**

16. [DI with an interface](#16-di-with-an-interface-) ✅
17. [Web API returning JSON](#17-web-api-returning-json-) ✅
18. [Extracting values from JSON](#18-extracting-values-from-json-) ✅
19. [Capturing Razor output](#19-capturing-razor-output-) ✅
20. [Attribute routing, constraints, features of routing](#20-attribute-routing-constraints-features-of-routing-) ✅
21. [Layouts, `_ViewStart`, `_ViewImports`, sections, partial views, passing data](#21-layouts-_viewstart-_viewimports-sections-partial-views-passing-data-) 👍
22. [Tag helper vs HTML helper, and a custom tag helper](#22-tag-helper-vs-html-helper-and-a-custom-tag-helper-) ✅

---

## 0. Progress

| Topic | Status |
|---|---|
| Controller, actions, Razor views, CRUD (Index, Details, Create, Edit, Delete) | ✅ built |
| Model binding, `[HttpGet]`/`[HttpPost]`, PRG, validation | ✅ built |
| DI: service class, `AddSingleton`, constructor injection, lifetimes | ✅ built |
| DI with an **interface** (`IStudentService`) | ⏳ next: §16 |
| Web API (`[ApiController]`, PUT/PATCH/DELETE, JSON) | ⏳ §17 |
| Extracting values from JSON | ⏳ §18 |
| Capturing Razor output | ⏳ §19 |
| Attribute routing, constraints, features of routing | ⏳ §20 |
| Layouts, `_ViewStart`, `_ViewImports`, sections, partials, ViewData/ViewBag | ⏳ §21 |
| Tag helper vs HTML helper, custom tag helper | ⏳ §22 |

---

## 1. The app we built (final code)

Cleaned up (naming conventions, unused `using`s removed), but it's the same logic you wrote.

### `Models/Student.cs`

```csharp
using System.ComponentModel.DataAnnotations;

namespace learning.Models;

public class Student
{
    public int Id { get; set; }

    [Required]
    [StringLength(50, MinimumLength = 2)]
    public string Name { get; set; } = "";

    [Range(15, 20)]
    public int Age { get; set; }
}
```

### `Services/StudentService.cs`

```csharp
using learning.Models;

namespace learning.Services;

public class StudentService
{
    private List<Student> students = new List<Student>()
    {
        new Student { Id = 1, Name = "Ram", Age = 19 }
    };

    private int counter = 1;

    public List<Student> GetAll()          { return students; }
    public Student? GetById(int id)        { return students.Find(s => s.Id == id); }
    public void Add(Student student)       { student.Id = ++counter; students.Add(student); }
    public void Remove(Student student)    { students.Remove(student); }
}
```

### `Program.cs` (the relevant lines)

```csharp
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<StudentService>();     // one object for the whole app
...
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
```

### `Controllers/StudentController.cs`

```csharp
using Microsoft.AspNetCore.Mvc;
using learning.Models;
using learning.Services;

namespace learning.Controllers;

public class StudentController : Controller
{
    private StudentService _service;

    public StudentController(StudentService service)     // constructor injection
    {
        _service = service;
    }

    [HttpGet]
    public IActionResult Index()
    {
        return View(_service.GetAll());
    }

    [HttpGet]
    public IActionResult Details(int id)
    {
        Student? student = _service.GetById(id);
        if (student == null) return NotFound();
        return View(student);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(Student student)
    {
        if (!ModelState.IsValid) return View(student);    // show the form again, with errors
        _service.Add(student);
        return RedirectToAction("Index");                 // PRG
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        Student? student = _service.GetById(id);
        if (student == null) return NotFound();
        return View(student);
    }

    [HttpPost]
    public IActionResult Edit(Student student)            // Id comes from the route: /Student/Edit/21
    {
        if (!ModelState.IsValid) return View(student);

        Student? existing = _service.GetById(student.Id);
        if (existing == null) return NotFound();

        existing.Name = student.Name;                     // copy the new values onto the stored object
        existing.Age = student.Age;
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        Student? student = _service.GetById(id);
        if (student == null) return NotFound();
        _service.Remove(student);
        return RedirectToAction("Index");
    }
}
```

### `Views/Student/Index.cshtml`

```html
@model List<Student>

<h1>Students</h1>
<table>
    <tr><th>Id</th><th>Name</th><th>Age</th><th>Action</th></tr>
    @foreach (var student in Model)
    {
        <tr>
            <td>@student.Id</td>
            <td><a asp-action="Details" asp-route-id="@student.Id">@student.Name</a></td>
            <td>@student.Age</td>
            <td>
                <a asp-action="Edit" asp-route-id="@student.Id">Edit</a>
                <form asp-action="Delete" asp-route-id="@student.Id" method="post" style="display:inline">
                    <button type="submit">Delete</button>
                </form>
            </td>
        </tr>
    }
</table>
```

### `Views/Student/Create.cshtml` (Edit is the same with `asp-action="Edit"`)

```html
@model Student

<form asp-action="Create" method="post">
    <div asp-validation-summary="All" style="color:red"></div>

    <label asp-for="Name"></label>
    <input asp-for="Name" />
    <span asp-validation-for="Name" style="color:red"></span>

    <label asp-for="Age"></label>
    <input asp-for="Age" />
    <span asp-validation-for="Age" style="color:red"></span>

    <button type="submit">Save</button>
</form>
```

---

## 2. Controllers and the request life cycle

> **Exam:** ✅ 2081 A2, 2080 B5 (creating a controller); the life cycle is useful in any MVC answer.

**Rules for a controller:** the class is public, its name ends in `Controller`, it inherits `Controller` (or `ControllerBase` for APIs), and its public methods are **actions**.

**A new controller object is created for every request** and discarded after the response. So:
- never store data in a controller's instance field (it's gone after one request),
- store it somewhere that outlives the request (a singleton service, a database).

### Life of one request (your Edit submit)

```
1. Browser          POST /Student/Edit/21   body: Name=Shyam&Age=19
2. Middleware       pipeline from Program.cs (HTTPS redirection, routing, authorization...)
3. Routing          {controller}/{action}/{id?} → Student, Edit, id=21
                    [HttpPost] picks Edit(Student student), not Edit(int id)
4. Controller       container creates StudentController, injecting StudentService
5. Model binding    new Student { Id = 21, Name = "Shyam", Age = 19 } + validation → ModelState
6. Action runs      Edit(student): check ModelState, find, copy values
7. Result           RedirectToAction("Index")  → 302
8. Response         sent to the browser
9. Cleanup          controller discarded; the singleton service stays
```

**Laravel comparison:** `public/index.php` → middleware → router → controller → response. The flow is the same. The difference is step 9: PHP frees **all** memory after each request, while an ASP.NET app keeps running, so singletons and statics survive between requests.

**Compiled, not interpreted:** a `.cs` change needs a rebuild (`dotnet run` again). `dotnet watch run` rebuilds or hot-reloads for you, but a restart wipes in-memory data.

---

## 3. Action results

> **Exam:** ✅ Model A2 (a). Every action returns `IActionResult`, so one action can return a page **or** a 404 **or** a redirect.

| Helper | Sends | Where we used it |
|---|---|---|
| `View(model)` | HTML from a Razor view | Index, Details, Create/Edit forms |
| `Content("text")` | plain text | first test of model binding |
| `NotFound()` | 404 | Details/Edit/Delete when the id doesn't exist |
| `RedirectToAction("Index")` | 302 to another action | after Create/Edit/Delete (PRG) |
| `Json(obj)` | JSON (MVC `Controller` only) | ⏳ §17 |
| `Redirect(url)` | 302 to any URL | |
| `File(bytes, type, name)` | a download | |
| `PartialView()` | a piece of HTML | ⏳ §21 |
| `Ok(obj)`, `BadRequest()`, `NoContent()`, `CreatedAtAction(...)` | 200 / 400 / 204 / 201 (APIs) | ⏳ Web API, §17 |
| `StatusCode(500)` | any status code | |

---

## 4. Routing

> **Exam:** ✅ 2078 B8 (meaning), 2080 B6 (features). Attribute routing, constraints and the features list: §20 ⏳.

**Conventional route:** `{controller=Home}/{action=Index}/{id?}`

| URL | Controller | Action | id |
|---|---|---|---|
| `/` | Home | Index | – |
| `/Student` | Student | Index | – |
| `/Student/Details/21` | Student | Details | 21 |

### `asp-route-*`: path or query string

```html
<a asp-action="Edit" asp-route-id="21">                       → /Student/Edit/21
<a asp-action="Edit" asp-route-id="21" asp-route-mode="quick"> → /Student/Edit/21?mode=quick
```

- The name matches a placeholder in the pattern (`{id}`), so it goes **into the path**.
- Any other name becomes a **query string**. The action can read it with a parameter: `Index(string search)`.

### Ambient route values

On the page `/Student/Edit/21`, the form `<form asp-action="Edit">` generated `action="/Student/Edit/21"`: it **reused the current `id`** because the controller and action are the same. That's why your Edit POST knew the Id without a hidden field.

### Two actions with the same name

`Edit(int id)` and `Edit(Student student)` both match `/Student/Edit/21`. **The request's HTTP method plus the `[HttpGet]`/`[HttpPost]` attributes** decide which one runs. Without **any** attributes, ASP.NET throws **`AmbiguousMatchException`** ("multiple actions matched"). If only the POST one has `[HttpPost]`, a POST goes to it (the matching attribute wins) and a GET goes to the other one.

---

## 5. Razor and tag helpers

> **Exam:** ✅ 2079 B11, 2080 B11, 2081 A2.

### Razor in our views

| Syntax | Meaning |
|---|---|
| `@model List<Student>` | the view's model type (strongly typed view) |
| `@Model` | the object passed by `View(...)` |
| `@student.Name` | print a value (HTML-encoded) |
| `@foreach (...) { ... }` | C# loop; inside it, HTML and `@` expressions mix |
| `in Model` | inside a code block you're already in C#, so no extra `@` |

### Tag helpers we used

| Tag helper | Generates |
|---|---|
| `<input asp-for="Name" />` | `<input type="text" id="Name" name="Name" value="Ram" data-val-required="...">` |
| `<label asp-for="Name">` | `<label for="Name">Name</label>` |
| `<a asp-action="Edit" asp-route-id="21">` | `<a href="/Student/Edit/21">` |
| `<form asp-action="Create" method="post">` | `<form action="/Student/Create" method="post">` + hidden `__RequestVerificationToken` |
| `<span asp-validation-for="Age">` | the error message for Age (empty if valid) |
| `<div asp-validation-summary="All">` | a list of all errors |

**Definition:** *Tag helpers are server-side components that let C# code take part in creating and rendering HTML elements in Razor views, using HTML-like attributes such as `asp-for` and `asp-action`.*

**What they provide (2080 B11):** HTML-friendly syntax, IntelliSense and compile-time checks, correct HTML generated from the model and routes, validation integration, anti-forgery tokens (security), and reusable custom tags.

⚠️ **An unknown `asp-*` attribute isn't an error.** `asp-for-id` was printed into the HTML as plain text, and the link lost its id. Only the real names work: `asp-for`, `asp-action`, `asp-controller`, `asp-route-{name}`, `asp-validation-for`, `asp-validation-summary`...

⚠️ Don't add `value="@Model.Age"` to an `asp-for` input. `asp-for` already fills the value, and after a failed submit it shows what the user **typed** (from `ModelState`).

---

## 6. Model binding

> **Exam:** 👍 Model B7.

**Definition:** *Model binding is the process by which ASP.NET Core automatically takes data from the HTTP request (form fields, route values, query string), converts it to the right types, and fills action parameters or model objects.*

```
POST /Student/Create   body: Name=Shyam&Age=20

ASP.NET does:
    Student student = new Student();   // ALWAYS a new object
    student.Name = "Shyam";            // form field "Name" → property Name
    student.Age  = 20;                 // "20" (text) → int
    Create(student);
```

| Fact | Example from our app |
|---|---|
| Sources: form, route, query string | `Details(int id)` got `21` from the **route**; `Create(Student)` from the **form** |
| Names are matched (case-insensitive) | `asp-for="Name"` → `name="Name"` → `student.Name` |
| Unmatched fields are **silently ignored** | `<input name="FullName">` → `student.Name` stays `""`, no error |
| Missing values keep their **default** | no Id field → `student.Id = 0` |
| It **never** loads existing data | for Edit: bind a new object → find the stored one → copy values |

**Laravel:** you read `$request->input('name')` and copy it yourself. ASP.NET does the copying.

⏭️ `TryUpdateModelAsync(existing)` binds onto an existing object. Not needed for the exam.

---

## 7. Why attributes matter here

> **Exam:** ✅ "What are attributes? Explain with examples." (Unit 1, 2078 B5 / 2081 A1), with ASP.NET examples.

An attribute is **metadata**: a label on code that does nothing by itself. The question is **who reads the label**:

| Reader | When | Example |
|---|---|---|
| Compiler | compile time | `[Obsolete]` → warning |
| Your own code | runtime, via reflection | your custom attribute + `GetCustomAttributes()` |
| **The framework** | runtime, via reflection | `[HttpPost]` (routing), `[Required]`/`[Range]` (validation), `[FromServices]` (DI), `[Authorize]` (security) |

At startup, ASP.NET scans every controller method with reflection and builds the routing table from `[HttpGet]`/`[HttpPost]`. During model binding, it reads `[Required]`/`[Range]` and records failures in `ModelState`.

**Laravel:** routes live in `routes/web.php` and rules in `$request->validate()`. ASP.NET puts both **on the code** as attributes.

---

## 8. HTTP methods in MVC

> **Exam:** ✅ action verbs; also Unit 3 (methods, safe/idempotent).

| Method | Meaning | In our MVC app |
|---|---|---|
| GET | read | Index, Details, the Create/Edit **forms** |
| POST | create / any change | Create, Edit, Delete **submits** |
| PUT | replace the **whole** item | Web API only |
| PATCH | change **some** fields | Web API only |
| DELETE | remove | Web API only |

- **HTML forms can only send GET or POST.** So MVC views use **POST** for edit and delete. Visual Studio's scaffolding does the same.
- **Laravel** spoofs with `@method('PUT')` (a hidden `_method` field). ASP.NET doesn't do that by default (⏭️ `UseHttpMethodOverride` exists).
- **PUT vs PATCH:** to change only Age, PATCH sends `{ "age": 20 }`. PUT must send **everything**, `{ "name": "Ram", "age": 20 }`. A missing field becomes its default (`""`).
- **Delete must be a POST form, never a link.** A link is a GET. GETs should be *safe*: browsers prefetch them, crawlers follow them, and an `<img src="/Student/Delete/21">` on another site could delete data. A link inside a form still sends GET; only a **submit button** sends the form.

```csharp
// Web API version (⏳ full code in §17)
[ApiController]
[Route("api/students")]
public class StudentApiController : ControllerBase
{
    [HttpPut("{id}")]    public IActionResult Put(int id, Student student) { ... }
    [HttpPatch("{id}")]  public IActionResult Patch(int id, ...) { ... }
    [HttpDelete("{id}")] public IActionResult Delete(int id) { ... }
}
```

---

## 9. Post/Redirect/Get (PRG)

> **Exam:** 👍 part of the validation / model binding answer.

**Problem:** pressing F5 repeats the **last request**. If the last request was a POST, refreshing re-submits the form ("Confirm form resubmission?"), which means a duplicate student or a duplicate payment.

**Fix:** after a **successful** POST, return a redirect:

```
1. POST /Student/Edit/21     → saves
2. 302 Found, Location: /Student/Index
3. GET /Student/Index        → the browser's last request is now a GET, so F5 is harmless
```

| | `return View("Index", list);` | `return RedirectToAction("Index");` |
|---|---|---|
| Response | 200 + HTML | 302 |
| Address bar | stays `/Student/Edit/21` | `/Student/Index` |
| F5 | ⚠️ re-submits | ✅ reloads the list |

**On validation failure, don't redirect.** `return View(student)` keeps the typed values and the `ModelState` errors, which a redirect (a new request) would lose.

**Laravel:** `return redirect()->route('students.index');`

---

## 10. Validation

> **Exam:** 👍 Model B7: "server-side validation with data annotations".

| Step | Code |
|---|---|
| 1. Rules on the model | `[Required]`, `[StringLength(50, MinimumLength = 2)]`, `[Range(15, 20)]` (namespace `System.ComponentModel.DataAnnotations`) |
| 2. Binding checks them | failures are recorded in `ModelState` |
| 3. **You** check | `if (!ModelState.IsValid) return View(student);` |
| 4. The view shows errors | `<span asp-validation-for="Age">`, `<div asp-validation-summary="All">` |
| 5. On success | save, then `RedirectToAction` (PRG) |

- **Attributes don't stop anything.** They only mark `ModelState` invalid. Without your `if`, Age 500 is saved anyway, which is what happened in Edit before we added the check.
- Rules on the **model** apply to **every** action that binds a `Student` (Create *and* Edit), but each action still needs its own `IsValid` check.
- Custom message: `[Range(15, 20, ErrorMessage = "Age must be 15–20.")]`
- `[Required]` on an `int` is redundant. An `int` is never empty (it defaults to 0). It matters for `string` and nullable types (`int?`).
- **Laravel:** `$request->validate([...])` redirects back automatically. ASP.NET MVC makes you check `ModelState` yourself (Web API controllers with `[ApiController]` return 400 automatically).

---

## 11. Where data lives

| Storage | Lives for | Our example |
|---|---|---|
| Local variable | one method call | `Student? edit = ...` |
| Controller instance field | **one request** | the first `private List<Student> students`: edits vanished |
| `static` field | while the app runs | `private static List<Student>`: survived requests, lost on restart |
| Singleton service | while the app runs | `StudentService` via `AddSingleton` |
| Database | permanently | Unit 5 (EF Core) |

**Static vs singleton:** both give one shared copy. With `static`, the **class** owns the data and every caller is tied to it. With a singleton, the **container** owns the object; the controller only asks for it, so the implementation can be swapped (e.g. for a database version) without touching the controller.

---

## 12. Dependency injection and lifetimes

> **Exam:** ✅ 2079 B10, 2080 B9, 2081 B9: asked **three years running**.

### The three terms

- **Dependency Injection (DI):** a class **receives** its dependencies from outside (usually through its constructor) instead of creating them with `new`.
- **Inversion of Control (IoC):** the principle behind it. Control over creating objects moves from the class to the framework.
- **IoC container:** the component that registers, creates, injects and disposes of services. In ASP.NET Core it's `builder.Services` (built into a service provider by `builder.Build()`).

### What we did

```csharp
// 1. A service class holds the data/logic (Services/StudentService.cs)
// 2. Register it
builder.Services.AddSingleton<StudentService>();

// 3. Ask for it in the constructor
public StudentController(StudentService service) { _service = service; }
```

### Why the list survives (trace)

```
Request 1: new StudentController(?) → container creates StudentService #1 → used, controller discarded
Request 2: new StudentController(?) → container gives #1 AGAIN → Add(Hari)
Request 3: new StudentController(?) → #1 again → list has Ram and Hari ✅
```

Nothing is static. The **container keeps the one object** and hands it to each new controller.

**Analogy:** controllers are waiters who change every shift; the singleton is the restaurant's order book that each new waiter picks up from the counter.

### Lifetimes (2081 B9)

| Lifetime | Registration | Objects | Same request (a vs b) | After refresh | Use for |
|---|---|---|---|---|---|
| **Singleton** | `AddSingleton<T>()` | one for the app | same | same | caches, config, in-memory data |
| **Scoped** | `AddScoped<T>()` | one per request | same | different | `DbContext` (Unit 5) |
| **Transient** | `AddTransient<T>()` | new on every request **for it** | different | different | small stateless helpers |

With **Transient** (or Scoped), our student list would **not** survive: Create adds to one object, and Index gets a different one.

**The experiment** (optional, to see it yourself):

```csharp
public Guid InstanceId { get; } = Guid.NewGuid();     // in StudentService: a unique ID per object

public IActionResult Lifetime([FromServices] StudentService a, [FromServices] StudentService b)
{
    return Content("a: " + a.InstanceId + "\nb: " + b.InstanceId);
}
```

### Container life cycle (2081 B9)

1. **Register** services with a lifetime in `Program.cs`.
2. **Build:** `builder.Build()` creates the container.
3. **Resolve:** when a controller is needed, the container reads its constructor, creates or reuses each dependency based on its lifetime, and injects it (recursively).
4. **Dispose:** transient and scoped objects at the end of the request, singletons when the app shuts down.

### Two service types (2080 B9)

| Type | Examples | Registered by |
|---|---|---|
| **Framework services** | `ILogger<T>`, `IConfiguration`, `IWebHostEnvironment`, MVC itself | ASP.NET automatically, or `AddControllersWithViews()`, `AddDbContext()` |
| **Application services** | your `StudentService` / `IStudentService` | **you**, with `AddSingleton`/`AddScoped`/`AddTransient` |

### With an interface (⏳ our next step, full version in §16)

```csharp
public interface IStudentService { List<Student> GetAll(); /* ... */ }
public class StudentService : IStudentService { ... }

builder.Services.AddSingleton<IStudentService, StudentService>();
public StudentController(IStudentService service) { ... }   // depends on the contract, not the class
```

Swapping to `DbStudentService` later only changes the one registration line.

🙂 **Captive dependency:** a singleton must not depend on a scoped service. It would hold that one scoped object forever.

---

## 13. Bugs we hit

| Symptom | Cause | Lesson |
|---|---|---|
| Edit "worked", but the list still said Ram | list was a controller **instance field** | controllers are per request |
| Create redirected, new student missing | forgot `students.Add(student)` | "worked but nothing changed" → look for the line that **changes data** |
| Delete redirected, student still there | forgot `Remove(student)` | same lesson |
| Edit link opened "doesn't exist" | `asp-for-id` instead of `asp-route-id` | unknown `asp-*` attributes are silently printed as HTML |
| Delete gave 405 | `<a>` inside the form: a link sends GET, the action is `[HttpPost]` | only a submit button sends a form |
| New student would share an Id with Ram | counter started at the same Id as Ram | ids must be unique (a DB does this with auto-increment) |
| Name error showed twice, Age error missing | second span said `asp-validation-for="Name"` | each span names its own property |
| Age 500 saved via Edit | no `ModelState.IsValid` check in Edit | attributes only record errors; your `if` blocks the save |

---

## 14. Past questions, year by year

Full answers: [1-guide.md](1-guide.md) / [6-deep-dive.md](6-deep-dive.md). The last column says where it's covered **in this file**; ⏳ = Part 2 (to be discussed), where each question also has a model answer.

| Year | Q | Type | Question | Here |
|---|---|---|---|---|
| **2082** | A2 | Long | Process to capture Razor output. Features that generate HTML dynamically and separate concerns. | §19 ⏳ |
| 2082 | B4 | Short | Extract movie name and genre from a JSON string. | §18 ⏳ |
| **2081** | A2 | Long | Creating a controller, with example. Rendering HTML with Razor, with a scenario. | §1, §2, §5, §21 ⏳ |
| 2081 | B9 | Short | Life cycle of the DI container. | §12, §16 ⏳ |
| **2080** | B5 | Short | Creating a controller. Requirements for rendering HTML. | §2, §5, §21 ⏳ |
| 2080 | B6 (part) | Short | Features of URL routing. | §4, §20 ⏳ |
| 2080 | B9 | Short | Two service types managed by the IoC container and how to register them. | §12, §16 ⏳ |
| 2080 | B11 | Short | Tag helpers and what they provide. | §5, §22 ⏳ |
| **2079** | B10 | Short | DI and IoC container. | §12, §16 ⏳ |
| 2079 | B11 | Short | Tag helper. Razor syntax with example. | §5, §22 ⏳ |
| **2078** | B8 (part) | Short | Meaning of URL routing. | §4, §20 ⏳ |
| **Model** | A2 | Long | Action result types. API controller for Product with GET, POST, PUT, DELETE. | §3, §17 ⏳ |
| Model | B7 | Short | Model binding. Server-side validation with data annotations. | §6, §10, §17 ⏳ |

**Most repeated:** DI (3 years) → tag helpers/Razor (3 papers) → creating a controller (2 years) → routing (2 years).

---

## 15. Hard mock questions

Try each one on paper first, then open the answer.

### Q1. Per-request controllers (5 marks)

```csharp
public class CounterController : Controller
{
    private int count = 0;
    private static int total = 0;

    public IActionResult Hit()
    {
        count++;
        total++;
        return Content(count + " / " + total);
    }
}
```

`/Counter/Hit` is opened three times, the app is restarted, and it's opened once more. What are the four outputs? Explain.

<details><summary>Answer</summary>

`1 / 1`, `1 / 2`, `1 / 3`, then `1 / 1`.
A new controller is created for each request, so `count` (an instance field) always starts at 0. `total` is static: it belongs to the class and lives for the app process, so it keeps counting until the restart, when the class is loaded fresh.
</details>

### Q2. Model binding traps (5 marks)

The form below is posted to `Create(Student student)` (the model from §1). For each input, give `student.Name`, `student.Age`, `student.Id` and `ModelState.IsValid`.

```html
<input name="FullName" value="Hari" />
<input name="Age" value="18" />
```

(a) as shown, (b) with `name="name"` instead of `FullName`, (c) as (b) but Age `"abc"`.

<details><summary>Answer</summary>

(a) Name `""` (unmatched `FullName` is ignored), Age 18, Id 0. **Invalid**: `[Required]` fails on Name.
(b) Name `"Hari"` (matching is case-insensitive), Age 18, Id 0. **Valid**.
(c) Name `"Hari"`, Age 0 (conversion failed, so it keeps the default), Id 0. **Invalid**: binding records "The value 'abc' is not valid for Age."
</details>

### Q3. Which action runs? (5 marks)

```csharp
public class ShopController : Controller
{
    public IActionResult Buy(int id) { ... }                 // A
    [HttpPost] public IActionResult Buy(Order order) { ... } // B
    [HttpGet]  public IActionResult Cart() { ... }           // C
}
```

For each request, give the action or the outcome: (a) `GET /Shop/Buy/3` (b) `POST /Shop/Buy/3` (c) `POST /Shop/Cart` (d) `GET /Shop/Buy?id=3` (e) `GET /Shop`.

<details><summary>Answer</summary>

(a) A: B only accepts POST.
(b) **B**. Both match (A has no attribute, so it accepts every method), but ASP.NET prefers the action whose HTTP method attribute matches, so there's no exception. (Tested.) It's still clearer to give A `[HttpGet]`. Only when **neither** has an attribute do you get `AmbiguousMatchException`.
(c) **405 Method Not Allowed**: Cart is GET-only.
(d) A, with `id = 3` bound from the query string.
(e) **404**: the default action is `Index`, which doesn't exist.
</details>

### Q4. Spot the bugs (5 marks)

```html
@model List<Student>
@foreach (var s in Model)
{
    <a asp-action="Edit" asp-for-id="@s.Id">Edit</a>
    <form asp-action="Delete" method="post">
        <a asp-action="Delete" asp-route-id="@s.Id">Delete</a>
    </form>
}
```

<details><summary>Answer</summary>

1. `asp-for-id` isn't a tag helper attribute. It's printed as plain HTML, so the link is `/Student/Edit` with no id. Use `asp-route-id`.
2. The `<a>` inside the form sends a **GET** to `/Student/Delete/3`; `[HttpPost] Delete` returns **405**. Use `<button type="submit">`.
3. The form has no id, so the POST would bind `id = 0`. Put `asp-route-id="@s.Id"` on the `<form>`.
4. Deleting through a GET link is unsafe anyway (prefetch, crawlers, CSRF).
</details>

### Q5. Validation flow (5 marks)

Write the POST `Edit` action so that invalid data is never saved, the user sees their typed values with errors, and refreshing after a successful save doesn't re-submit. Explain why the failure path doesn't redirect.

<details><summary>Answer</summary>

See `Edit(Student student)` in §1. On failure `return View(student)` re-renders in the **same request**, so `ModelState` still holds the typed values and the error messages for `asp-validation-for`. A redirect would start a new request with an empty `ModelState`, losing both. On success `RedirectToAction("Index")` (PRG) makes the last request a GET.
</details>

### Q6. Lifetimes (5 marks)

`StudentService` holds the student list. For each registration, say whether a student added on `/Student/Create` appears on `/Student/Index`, and what two `[FromServices]` parameters in **one** action would show (same/different object): (a) `AddSingleton` (b) `AddScoped` (c) `AddTransient`. Which lifetime is used for `DbContext`, and why not singleton?

<details><summary>Answer</summary>

(a) Appears; same object. (b) Doesn't appear (a new object per request); same object within the request. (c) Doesn't appear; different objects even within the request.
`DbContext` is **scoped**: one per request, so each user's unit of work is isolated, and it isn't thread-safe. A singleton DbContext would be shared by every user at once.
</details>

### Q7. Static vs DI (5 marks)

The controller below works. Explain two problems with it and rewrite it using DI with an interface.

```csharp
public class StudentController : Controller
{
    private static List<Student> students = new List<Student>();
    public IActionResult Index() { return View(students); }
}
```

<details><summary>Answer</summary>

Problems: (1) the controller does two jobs (HTTP handling and data storage); (2) it's tightly coupled to an in-memory static list, so switching to a database means editing every action, and it can't be replaced with a fake for unit tests. (Also, `List<T>` isn't thread-safe for simultaneous requests.)

```csharp
public interface IStudentService { List<Student> GetAll(); }
public class StudentService : IStudentService
{
    private List<Student> students = new List<Student>();
    public List<Student> GetAll() { return students; }
}
// Program.cs
builder.Services.AddSingleton<IStudentService, StudentService>();
// Controller
public class StudentController : Controller
{
    private IStudentService _service;
    public StudentController(IStudentService service) { _service = service; }
    public IActionResult Index() { return View(_service.GetAll()); }
}
```
</details>

### Q8. PUT vs PATCH vs MVC (5 marks)

A student is `{ id: 21, name: "Ram", age: 19 }`. Give the result of (a) `PUT /api/students/21` with `{ "age": 20 }` on an API that replaces the whole object, (b) `PATCH` with the same body, (c) why an MVC Edit form can't send either, and how Laravel works around it.

<details><summary>Answer</summary>

(a) `{ id: 21, name: "", age: 20 }`: PUT replaces everything, and the missing Name binds to its default. (On our real `Student`, `[Required]` rejects the empty Name, so `[ApiController]` answers 400 instead; tested in §17.)
(b) `{ id: 21, name: "Ram", age: 20 }`: PATCH changes only the fields sent.
(c) HTML forms support only GET and POST, so MVC uses `[HttpPost]` for Edit. Laravel adds a hidden `_method=PUT` field (`@method('PUT')`) and its router treats the POST as PUT.
</details>

---

# Part 2: Remaining topics (to be discussed)

Every snippet below was built and run in a **copy** of the `learning` app (same `Student`, `StudentService`, `StudentController`), so the outputs are real. Your own project wasn't touched: when we do these steps together, you'll type them yourself.

---

## 16. DI with an interface ⏳

> **Exam:** ✅ 2080 B9 (two service types and how to register them), plus 2079 B10 and 2081 B9 (DI, IoC container, its life cycle), all asked as short questions. Learn: the interface, the two-type registration line, and **why** (swap implementations, testing).

### Concepts

#### 16.1 The interface is the contract

Right now the controller asks for the **class** `StudentService`. With an interface, it asks for a **contract**: "anything that can GetAll, GetById, Add, Remove".

```csharp
// Services/IStudentService.cs
using learning.Models;

namespace learning.Services;

public interface IStudentService
{
    List<Student> GetAll();
    Student? GetById(int id);
    void Add(Student student);
    void Remove(Student student);
}
```

```csharp
// Services/StudentService.cs: only the first line changes
public class StudentService : IStudentService
{
    // ... same list, counter and four methods as in §1
}
```

An interface has **no fields and no code** (just method signatures). `StudentService : IStudentService` is a promise: "I have all four methods". If you forget one, the build fails.

**Laravel:** the same idea as a PHP `interface StudentServiceInterface` + `class StudentService implements StudentServiceInterface`. C# uses `:` for both "extends" and "implements".

#### 16.2 Registering with two types

```csharp
// Program.cs
builder.Services.AddSingleton<IStudentService, StudentService>();
//                            ^ what is asked for  ^ what is created
```

```csharp
// Controllers/StudentController.cs: only the type changes
private IStudentService _service;

public StudentController(IStudentService service)
{
    _service = service;
}
```

**What happens (trace):**

```
1. Request for /Student arrives.
2. Container sees: StudentController needs an IStudentService.
3. It looks up IStudentService in its table → "StudentService, singleton".
4. First time: new StudentService(). Later: the same object again.
5. new StudentController(thatObject)
```

| Laravel (`AppServiceProvider::register`) | ASP.NET Core (`Program.cs`) |
|---|---|
| `$this->app->singleton(StudentServiceInterface::class, StudentService::class);` | `builder.Services.AddSingleton<IStudentService, StudentService>();` |
| `$this->app->bind(...)` (new object each time) | `builder.Services.AddTransient<IStudentService, StudentService>();` |
| `$this->app->scoped(...)` | `builder.Services.AddScoped<IStudentService, StudentService>();` |

**Tested:** if only the interface is registered and some class asks for the concrete `StudentService`, the request fails with *"Unable to resolve service for type 'learning.Services.StudentService' while attempting to activate 'learning.Controllers.…'"* (500). The container only knows what's in its table.

#### 16.3 Why bother: swapping and testing

Swapping: a second class with the same contract.

```csharp
// Services/FakeStudentService.cs
public class FakeStudentService : IStudentService
{
    public List<Student> GetAll()
    {
        List<Student> list = new List<Student>();
        list.Add(new Student { Id = 99, Name = "Test", Age = 18 });
        return list;
    }
    public Student? GetById(int id)     { return null; }
    public void Add(Student student)    { }
    public void Remove(Student student) { }
}
```

Change **one line** in `Program.cs`, and every controller now gets the fake. No controller is edited:

```csharp
builder.Services.AddSingleton<IStudentService, FakeStudentService>();
```

| Reason | What it means for our app |
|---|---|
| **Loose coupling** | the controller knows only the four method names, not the list inside |
| **Swap implementations** | in-memory today, `DbStudentService` (EF Core, Unit 5) tomorrow: one line changes |
| **Unit testing** | a test can do `new StudentController(new FakeStudentService())` with no web server |
| **One place to configure** | lifetimes and implementations are all in `Program.cs` |

**Analogy:** a wall socket. The lamp (controller) needs "something that gives 220 V" (the interface). Whether the power comes from the grid or an inverter (the implementation) is decided at the fuse box (`Program.cs`), not inside the lamp.

#### 16.4 Framework services vs application services (2080 B9)

| | Framework services | Application services |
|---|---|---|
| Who writes them | Microsoft | you |
| Examples | `ILogger<T>`, `IConfiguration`, `IWebHostEnvironment`, `ICompositeViewEngine` (used in §19) | `IStudentService` / `StudentService` |
| Who registers them | ASP.NET itself (logging, configuration), or one call like `AddControllersWithViews()`, `AddDbContext<T>()`, `AddSession()` | **you**, one line each: `AddSingleton` / `AddScoped` / `AddTransient` |
| How you get them | constructor injection | constructor injection (same!) |

Both kinds can be injected into the **same** constructor:

```csharp
public StudentController(IStudentService service, ILogger<StudentController> logger)
{
    _service = service;      // application service: registered by you
    _logger = logger;        // framework service: registered by ASP.NET
}
```

**Definition to write:** *The IoC container manages two types of services: framework services, which ASP.NET Core provides and registers (for example `ILogger`, `IConfiguration`, and the MVC services added by `AddControllersWithViews()`), and application services, which the developer writes and registers in `Program.cs` with a lifetime using `AddSingleton`, `AddScoped` or `AddTransient`.*

#### Shorter syntax

| Long form | Short form |
|---|---|
| `private IStudentService _service;` | `private readonly IStudentService _service;` (`readonly` = can only be set in the constructor; recommended) |
| constructor with a body | primary constructor: `public class StudentController(IStudentService service) : Controller { ... }` then use `service` directly |

### Questions on this topic

**Quick checks**

1. In `AddSingleton<IStudentService, StudentService>()`, which type is asked for and which is created?
   <details><summary>Answer</summary>The controller asks for <code>IStudentService</code> (first type); the container creates <code>StudentService</code> (second type).</details>
2. You switch to `FakeStudentService`. How many controllers do you edit?
   <details><summary>Answer</summary>None. Only the registration line in <code>Program.cs</code> changes, because the controllers depend on the interface.</details>
3. Is `ILogger<T>` an application service or a framework service? Do you register it?
   <details><summary>Answer</summary>A framework service. ASP.NET registers logging itself, so you just ask for it in the constructor.</details>
4. Only `AddSingleton<IStudentService, StudentService>()` is registered. A constructor asks for `StudentService`. What happens?
   <details><summary>Answer</summary>500: "Unable to resolve service for type 'StudentService'…". Only <code>IStudentService</code> is in the container's table.</details>

**Exam-style**

- **2080 B9:** Describe the two types of services managed by the IoC container. How are they registered? (5 marks)
  <details><summary>Model answer</summary>

  The IoC container in ASP.NET Core (`builder.Services`) creates and injects two kinds of services.

  1. **Framework services** are provided by ASP.NET Core, e.g. `ILogger<T>`, `IConfiguration`, `IWebHostEnvironment`. Many are registered automatically by `WebApplication.CreateBuilder()`. Others are registered by one extension method, e.g. `AddControllersWithViews()` (MVC, Razor view engine), `AddDbContext<T>()`, `AddSession()`.
  2. **Application services** are classes the developer writes. They are registered in `Program.cs` with a lifetime:

  ```csharp
  builder.Services.AddSingleton<IStudentService, StudentService>();  // one object for the app
  builder.Services.AddScoped<IOrderService, OrderService>();        // one per request
  builder.Services.AddTransient<IMailService, MailService>();       // new every time
  ```

  Both are consumed the same way, through constructor injection:

  ```csharp
  public StudentController(IStudentService service, ILogger<StudentController> logger)
  {
      _service = service;
      _logger = logger;
  }
  ```

  Registering against an interface keeps classes loosely coupled: the implementation can be swapped by changing one line.
  </details>

- **2079 B10:** What is dependency injection? Explain the IoC container. (5 marks)
  <details><summary>Model answer</summary>

  **Dependency injection** is a design pattern in which a class receives the objects it depends on from outside (usually through its constructor) instead of creating them itself with `new`. **Inversion of Control** is the principle behind it: control over creating objects moves from the class to the framework. The **IoC container** is the component that does this: it registers services with a lifetime, creates them, injects them into constructors, and disposes of them. In ASP.NET Core it is built in: `builder.Services`.

  ```csharp
  public interface IStudentService { List<Student> GetAll(); }
  public class StudentService : IStudentService
  {
      private List<Student> students = new List<Student>();
      public List<Student> GetAll() { return students; }
  }

  builder.Services.AddSingleton<IStudentService, StudentService>();   // register

  public class StudentController : Controller
  {
      private IStudentService _service;
      public StudentController(IStudentService service) { _service = service; }  // injected
      public IActionResult Index() { return View(_service.GetAll()); }
  }
  ```

  Benefits: loose coupling, easy unit testing with fake implementations, one place to change an implementation or lifetime, automatic disposal.
  </details>

- **2081 B9:** Explain the life cycle of the dependency injection container. (5 marks)
  <details><summary>Model answer</summary>

  1. **Register:** in `Program.cs`, each service is added with a lifetime: `AddSingleton<IStudentService, StudentService>()`.
  2. **Build:** `builder.Build()` turns the registrations into a service provider (the container).
  3. **Resolve:** when a request needs `StudentController`, the container reads its constructor, finds `IStudentService` in its table, creates or reuses the object according to its lifetime, and injects it (and that object's own dependencies, recursively).
  4. **Dispose:** transient and scoped objects are disposed at the end of the request (scope); singletons when the application shuts down.

  | Lifetime | Created | Disposed |
  |---|---|---|
  | Transient | every time it is requested | end of request |
  | Scoped | once per HTTP request | end of request |
  | Singleton | once, on first request | app shutdown |

  (Add the Guid experiment from §12 if you have time: two transient parameters show different Guids, two scoped ones the same Guid until refresh, singleton the same forever.)
  </details>

**Hard**

- `Program.cs` contains, in this order:
  ```csharp
  builder.Services.AddSingleton<IStudentService, StudentService>();
  builder.Services.AddSingleton<IStudentService, FakeStudentService>();
  builder.Services.AddSingleton<StudentService>();
  ```
  (a) Which class does `StudentController(IStudentService service)` get? (b) An action takes `[FromServices] IStudentService a, [FromServices] StudentService b`. Is `a` the same object as `b`?
  <details><summary>Answer</summary>(a) <code>FakeStudentService</code>: when one service is registered twice, the <b>last</b> registration wins. (b) No (tested: <code>ReferenceEquals</code> printed False). <code>a</code> is the fake; <code>b</code> comes from a separate registration, so it's a separate <code>StudentService</code> singleton. Even if both registrations pointed at <code>StudentService</code>, they'd still be two objects with two separate lists: one registration = one singleton.</details>
- Why can't you write `builder.Services.AddSingleton<StudentService, IStudentService>();`?
  <details><summary>Answer</summary>The second type must be a concrete class the container can create with <code>new</code>, and it must implement the first. An interface can't be instantiated, and <code>IStudentService</code> doesn't inherit from <code>StudentService</code>, so it doesn't compile. Tested: <i>error CS0311: The type 'IStudentService' cannot be used as type parameter 'TImplementation'…</i></details>

---

## 17. Web API returning JSON ⏳

> **Exam:** ✅ Model A2 (b): an API controller for Product with GET, POST, PUT, DELETE. Model B7 (binding and validation) is answered here too, since `[ApiController]` changes how both work. Learn: the 5-action controller, the status code of each action, and what `[ApiController]` adds.

### Concepts

#### 17.1 MVC controller vs API controller

| | `StudentController` (MVC) | `StudentApiController` (API) |
|---|---|---|
| Base class | `Controller` | `ControllerBase` (no views: no `View()`, no `Json()`) |
| Returns | HTML (`View`) | data (`Ok(obj)` → JSON) |
| Routing | conventional `{controller}/{action}/{id?}` | attribute: `[Route("api/students")]` |
| Methods | GET + POST (HTML forms) | GET, POST, PUT, PATCH, DELETE |
| Invalid input | you check `ModelState.IsValid` | `[ApiController]` returns 400 for you |
| Client | a browser | JavaScript, a mobile app, another server, `curl` |

**Laravel:** `routes/api.php` + `Route::apiResource('students', StudentApiController::class)` and `return response()->json($student);`.

#### 17.2 The controller, using the same service

Both controllers get the **same singleton** `IStudentService`, so a student added through the API shows up on `/Student` (tested).

```csharp
// Controllers/StudentApiController.cs
using Microsoft.AspNetCore.Mvc;
using learning.Models;
using learning.Services;

namespace learning.Controllers;

[ApiController]
[Route("api/students")]
public class StudentApiController : ControllerBase
{
    private IStudentService _service;

    public StudentApiController(IStudentService service)
    {
        _service = service;
    }

    // GET api/students
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_service.GetAll());
    }

    // GET api/students/1
    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        Student? student = _service.GetById(id);
        if (student == null)
        {
            return NotFound();
        }
        return Ok(student);
    }

    // POST api/students
    [HttpPost]
    public IActionResult Create(Student student)
    {
        _service.Add(student);
        return CreatedAtAction(nameof(GetById), new { id = student.Id }, student);
    }

    // PUT api/students/1   (replace everything)
    [HttpPut("{id:int}")]
    public IActionResult Update(int id, Student student)
    {
        Student? existing = _service.GetById(id);
        if (existing == null)
        {
            return NotFound();
        }
        existing.Name = student.Name;
        existing.Age = student.Age;
        return NoContent();
    }

    // PATCH api/students/1   (change only what was sent)
    [HttpPatch("{id:int}")]
    public IActionResult Patch(int id, StudentPatch patch)
    {
        Student? existing = _service.GetById(id);
        if (existing == null)
        {
            return NotFound();
        }
        if (patch.Name != null)
        {
            existing.Name = patch.Name;
        }
        if (patch.Age != null)
        {
            existing.Age = patch.Age.Value;
        }
        return NoContent();
    }

    // DELETE api/students/1
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        Student? existing = _service.GetById(id);
        if (existing == null)
        {
            return NotFound();
        }
        _service.Remove(existing);
        return NoContent();
    }
}
```

The simple PATCH uses a separate class where every property is **nullable**, so "not sent" (`null`) is different from "sent":

```csharp
// Models/StudentPatch.cs
public class StudentPatch
{
    [StringLength(50, MinimumLength = 2)]
    public string? Name { get; set; }      // null = not sent

    [Range(15, 20)]
    public int? Age { get; set; }          // null = not sent
}
```

⏭️ The "official" PATCH format is JSON Patch (`[{"op":"replace","path":"/age","value":19}]`), which needs an extra package. Not for the exam.

#### 17.3 Tested with curl

```bash
curl -i http://localhost:5077/api/students
curl -i -X POST http://localhost:5077/api/students -H "Content-Type: application/json" -d '{"name":"Hari","age":18}'
curl -i -X PUT http://localhost:5077/api/students/1 -H "Content-Type: application/json" -d '{"name":"Ram Sharma","age":20}'
curl -i -X PATCH http://localhost:5077/api/students/2 -H "Content-Type: application/json" -d '{"age":19}'
curl -i -X DELETE http://localhost:5077/api/students/2
```

| Request | Status | Body / header (actual output) |
|---|---|---|
| `GET /api/students` | **200** | `[{"id":1,"name":"Ram","age":19}]` |
| `GET /api/students/1` | **200** | `{"id":1,"name":"Ram","age":19}` |
| `GET /api/students/99` | **404** | a ProblemDetails JSON: `{"title":"Not Found","status":404,...}` |
| `GET /api/students/abc` | **404** | `{id:int}` doesn't match `abc`, so no route |
| `POST` `{"name":"Hari","age":18}` | **201** | `Location: http://localhost:5077/api/students/2` + `{"id":2,"name":"Hari","age":18}` |
| `PUT /1` `{"name":"Ram Sharma","age":20}` | **204** | empty |
| `PATCH /2` `{"age":19}` | **204** | Hari's name kept, age now 19 |
| `GET /api/students` | **200** | `[{"id":1,"name":"Ram Sharma","age":20},{"id":2,"name":"Hari","age":19}]` |
| `DELETE /2` | **204**, then again **404** | |

Notes:
- **JSON comes out camelCase** (`"name"`, not `"Name"`), and incoming JSON matches case-insensitively. ASP.NET configures both for you.
- **`CreatedAtAction(nameof(GetById), new { id = 2 }, student)`** = "201, the new item lives at the URL of the `GetById` action with id 2". It builds the `Location` header from the route.
- `/Student` (the MVC page) showed "Ram Sharma, 20" afterwards: one singleton, two controllers.

#### 17.4 What `[ApiController]` adds (tested with and without it)

| Feature | With `[ApiController]` | Without it (only `ControllerBase`) |
|---|---|---|
| **Automatic 400** | `{"name":"H","age":50}` → **400** with the errors, the action never runs | the action runs with invalid data; you must check `ModelState.IsValid` |
| **Binding source inference** | complex type (`Student`) = from the **JSON body**; `int id` = from route/query | `Create(Student student)` with a JSON body bound **nothing**: got `{"id":0,"name":"","age":0}`. You need `[FromBody]` |
| **Attribute routing required** | must have `[Route]` / `[HttpGet("...")]` | conventional routing allowed |
| **ProblemDetails errors** | 400/404 bodies in a standard JSON format | plain status codes |

The actual automatic 400 for `POST {"name":"H","age":50}`:

```json
HTTP/1.1 400 Bad Request
Content-Type: application/problem+json; charset=utf-8

{"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1",
 "title":"One or more validation errors occurred.","status":400,
 "errors":{"Age":["The field Age must be between 15 and 20."],
           "Name":["The field Name must be a string with a minimum length of 2 and a maximum length of 50."]}}
```

**Same `Student` model, same `[Range(15, 20)]`, two behaviours:** the MVC form re-shows the page with red messages (because *you* wrote `return View(student)`); the API returns 400 JSON (because `[ApiController]` did it).

**Binding sources** you can write explicitly:

| Attribute | Reads from | Example |
|---|---|---|
| `[FromRoute]` | URL segment | `[FromRoute] int id` for `/api/students/2` |
| `[FromQuery]` | `?name=Ram` | `[FromQuery] string name` |
| `[FromBody]` | JSON body | `[FromBody] Student student` |
| `[FromForm]` | HTML form fields | `[FromForm] Student student` |
| `[FromHeader]` | a request header | `[FromHeader(Name = "X-Key")] string key` |
| `[FromServices]` | the DI container | `[FromServices] IStudentService s` |

#### 17.5 API results: which helper for which case

(The full action-result table is in §3. These are the ones an API uses.)

| Action | Success | Helper | Failure |
|---|---|---|---|
| GET all | 200 | `Ok(list)` | — |
| GET one | 200 | `Ok(item)` | 404 `NotFound()` |
| POST | 201 | `CreatedAtAction(...)` | 400 (automatic) |
| PUT / PATCH | 204 | `NoContent()` (or 200 `Ok(item)`) | 404, 400 |
| DELETE | 204 | `NoContent()` | 404 |
| bad request you detect yourself | — | `BadRequest("reason")` | 400 |
| duplicate | — | `Conflict()` | 409 |

#### Shorter syntax

| Long form | Short form |
|---|---|
| `Student? s = _service.GetById(id); if (s == null) { return NotFound(); } return Ok(s);` | `Student? s = _service.GetById(id); return s == null ? NotFound() : Ok(s);` |
| `public IActionResult GetAll() { return Ok(_service.GetAll()); }` | `public IActionResult GetAll() => Ok(_service.GetAll());` |
| `IActionResult` | `ActionResult<Student>` lets you `return student;` directly (200) or `return NotFound();` 🙂 |
| `[Route("api/students")]` | `[Route("api/[controller]")]` gives `api/StudentApi` here (the class name minus `Controller`) |

### Questions on this topic

**Quick checks**

1. Why does `StudentApiController` inherit `ControllerBase` and not `Controller`?
   <details><summary>Answer</summary><code>Controller</code> = <code>ControllerBase</code> + view support (<code>View()</code>, <code>PartialView()</code>, <code>Json()</code>, ViewBag). An API returns data, not views, so it doesn't need that.</details>
2. A POST succeeds. Which status code and which header should the response have?
   <details><summary>Answer</summary>201 Created, with a <code>Location</code> header pointing to the new item (<code>CreatedAtAction</code> does both).</details>
3. `POST /api/students` with `{"name":"H","age":50}`. Does `Create` run?
   <details><summary>Answer</summary>No. <code>[ApiController]</code> sees the invalid <code>ModelState</code> and returns 400 before the action runs.</details>
4. Remove `[ApiController]` and POST valid JSON to `Create(Student student)`. What does the action receive?
   <details><summary>Answer</summary>An empty student (<code>Id 0, Name "", Age 0</code>; tested). Without <code>[ApiController]</code>, a complex parameter isn't read from the JSON body unless you add <code>[FromBody]</code>.</details>
5. Why does the PATCH model use `int?` instead of `int`?
   <details><summary>Answer</summary>To tell "not sent" (<code>null</code>) from "sent". With <code>int</code>, a missing Age would be 0 and you couldn't know whether the client meant 0.</details>
6. Which status code does each return: `Ok()`, `NoContent()`, `NotFound()`, `BadRequest()`, `Conflict()`?
   <details><summary>Answer</summary>200, 204, 404, 400, 409.</details>

**Exam-style**

- **Model A2 (b):** Write an API controller that returns JSON for a `Product` (Id, Name, Price) with GET, POST, PUT and DELETE. (≈ 6 marks of a 10-mark question; part (a), action result types, is §3)
  <details><summary>Model answer</summary>

  ```csharp
  // Models/Product.cs
  public class Product
  {
      public int Id { get; set; }
      public string Name { get; set; } = "";
      public decimal Price { get; set; }
  }
  ```

  ```csharp
  // Controllers/ProductsController.cs
  using Microsoft.AspNetCore.Mvc;

  [ApiController]
  [Route("api/[controller]")]                 // → api/Products
  public class ProductsController : ControllerBase
  {
      private static List<Product> products = new List<Product>()
      {
          new Product { Id = 1, Name = "Pen", Price = 20 },
          new Product { Id = 2, Name = "Notebook", Price = 120 }
      };

      // GET api/products
      [HttpGet]
      public IActionResult GetAll()
      {
          return Ok(products);
      }

      // GET api/products/1
      [HttpGet("{id}")]
      public IActionResult Get(int id)
      {
          Product? product = products.Find(p => p.Id == id);
          if (product == null)
          {
              return NotFound();
          }
          return Ok(product);
      }

      // POST api/products
      [HttpPost]
      public IActionResult Create(Product product)
      {
          int maxId = 0;
          foreach (Product p in products)
          {
              if (p.Id > maxId) maxId = p.Id;
          }
          product.Id = maxId + 1;
          products.Add(product);
          return CreatedAtAction(nameof(Get), new { id = product.Id }, product);
      }

      // PUT api/products/1
      [HttpPut("{id}")]
      public IActionResult Update(int id, Product product)
      {
          Product? existing = products.Find(p => p.Id == id);
          if (existing == null)
          {
              return NotFound();
          }
          existing.Name = product.Name;
          existing.Price = product.Price;
          return NoContent();
      }

      // DELETE api/products/1
      [HttpDelete("{id}")]
      public IActionResult Delete(int id)
      {
          Product? existing = products.Find(p => p.Id == id);
          if (existing == null)
          {
              return NotFound();
          }
          products.Remove(existing);
          return NoContent();
      }
  }
  ```

  Tested: `GET` → 200 `[{"id":1,"name":"Pen","price":20},...]`; `GET /api/products/99` → 404; `POST {"name":"Bag","price":1500}` → 201, `Location: .../api/Products/3`; `PUT /1` → 204; `DELETE /2` → 204.

  Points to write around the code: `ControllerBase` (no views), `[ApiController]` (automatic 400, body binding), attribute routing, results serialized to JSON automatically, status codes 200/201/204/404/400. (In a real app the static list becomes an injected service or an EF Core `DbContext`, Unit 5. The static list keeps the answer self-contained; say so in one line.)
  </details>

- **Model B7:** What is model binding? Explain server-side validation using data annotations. (5 marks)
  <details><summary>Model answer</summary>

  **Model binding** automatically takes values from the HTTP request (form fields, route values, query string, or a JSON body), converts them to the parameter types, and fills action parameters or model objects. Names are matched case-insensitively; unmatched values are ignored; failed conversions are recorded as errors.

  **Server-side validation:** rules are written as attributes (data annotations, `System.ComponentModel.DataAnnotations`) on the model. During binding they're checked, and failures go into `ModelState`.

  ```csharp
  public class Student
  {
      public int Id { get; set; }

      [Required]
      [StringLength(50, MinimumLength = 2)]
      public string Name { get; set; } = "";

      [Range(15, 20, ErrorMessage = "Age must be 15–20.")]
      public int Age { get; set; }
  }

  [HttpPost]
  public IActionResult Create(Student student)      // bound from the form
  {
      if (!ModelState.IsValid)
      {
          return View(student);                     // re-show the form with errors
      }
      _service.Add(student);
      return RedirectToAction("Index");             // PRG
  }
  ```

  The view shows messages with `<span asp-validation-for="Age">` and `<div asp-validation-summary="All">`. Other annotations: `[EmailAddress]`, `[RegularExpression]`, `[Compare("Password")]`. Server-side validation is needed even with client-side JavaScript checks, because a client can bypass the browser. In an API controller, `[ApiController]` does the `IsValid` check for you and returns 400.
  </details>

**Hard**

- Our `Student` has `[Required]` on `Name`. A client sends `PUT /api/students/1` with only `{"age":17}`. What exactly comes back, and how is that different from §15 Q8 (a)?
  <details><summary>Answer</summary>400 Bad Request (tested), with <code>"errors":{"Name":["The Name field is required.", "...minimum length of 2..."]}</code>. Name binds to its default <code>""</code> (as Q8 says), but <code>[Required]</code> rejects an empty string, and <code>[ApiController]</code> stops the request before <code>Update</code> runs. Q8's <code>{name: ""}</code> result is what happens on a model <b>without</b> validation rules. Either way, PUT expects the whole object.</details>
- Spot the bugs (3):
  ```csharp
  [Route("api/students")]
  public class StudentApiController : Controller
  {
      [HttpPost]
      public IActionResult Create(Student student)
      {
          _service.Add(student);
          return Ok();
      }
      [HttpGet("{id}")]
      public IActionResult Get(int id) { return Json(_service.GetById(id)); }
  }
  ```
  <details><summary>Answer</summary>
  1. No <code>[ApiController]</code> and no <code>[FromBody]</code>: the JSON body isn't bound, so an empty student is added, and invalid data isn't rejected.<br>
  2. <code>Create</code> returns 200 with no body. REST convention: 201 + <code>Location</code> via <code>CreatedAtAction</code>.<br>
  3. <code>Get</code> returns <code>Json(null)</code> (200 with <code>null</code>) for a missing id instead of 404. Also: inherit <code>ControllerBase</code> and use <code>Ok()</code>; <code>Json()</code> exists only on <code>Controller</code>.
  </details>

---

## 18. Extracting values from JSON ⏳

> **Exam:** ✅ 2082 B4: extract the movie name and genre from a JSON string. Learn: `JsonSerializer.Deserialize<T>` with case-insensitive options, and `JsonDocument` for nested JSON.

### Concepts

#### 18.1 `System.Text.Json` = PHP's `json_decode` / `json_encode`

| PHP | C# (`using System.Text.Json;`) |
|---|---|
| `json_decode($json)` → object | `JsonSerializer.Deserialize<Movie>(json, options)` → a `Movie` |
| `json_decode($json, true)` → array | `JsonDocument.Parse(json)` → walk with `GetProperty` |
| `json_encode($movie)` | `JsonSerializer.Serialize(movie)` |

The difference: C# needs a **type** (a class with properties) to deserialize into, or it reads the JSON as a tree (`JsonDocument`).

#### 18.2 Flat JSON into a class (the 2082 B4 answer)

```csharp
using System.Text.Json;

string json = "{\"name\":\"Inception\",\"genre\":\"Sci-Fi\"}";

JsonSerializerOptions options = new JsonSerializerOptions();
options.PropertyNameCaseInsensitive = true;            // "name" matches Name

Movie? movie = JsonSerializer.Deserialize<Movie>(json, options);
if (movie != null)
{
    Console.WriteLine("Name: " + movie.Name + ", Genre: " + movie.Genre);
}

public class Movie
{
    public string Name { get; set; } = "";
    public string Genre { get; set; } = "";
}
```

Output: `Name: Inception, Genre: Sci-Fi`

**Without the options** (tested), the same code prints `[] []`: two empty strings, no error. By default `System.Text.Json` is **case-sensitive**, so `"name"` ≠ `Name`, the property is skipped, and it keeps its default `""`. This is the #1 mistake in this question.

`\"` inside a C# string is an escaped double quote. (Shorter: a raw string `"""{"name":"Inception","genre":"Sci-Fi"}"""`, C# 11+.)

#### 18.3 Nested JSON with `JsonDocument`

When the JSON is nested and you only need two values, skip the classes and walk the tree:

```csharp
string nested = "{\"cinema\":\"QFX\",\"movie\":{\"name\":\"Loot\",\"genre\":\"Crime\",\"year\":2012}}";

using (JsonDocument doc = JsonDocument.Parse(nested))
{
    JsonElement movieEl = doc.RootElement.GetProperty("movie");
    string? name = movieEl.GetProperty("name").GetString();
    string? genre = movieEl.GetProperty("genre").GetString();
    int year = movieEl.GetProperty("year").GetInt32();
    Console.WriteLine("Nested: " + name + " (" + genre + ", " + year + ")");
}
```

Output: `Nested: Loot (Crime, 2012)`

| Method | Does |
|---|---|
| `JsonDocument.Parse(json)` | reads the text into a tree (dispose it: `using`) |
| `.RootElement` | the outer `{ }` |
| `.GetProperty("movie")` | go one level down (**case-sensitive**, throws `KeyNotFoundException` if missing; tested) |
| `.TryGetProperty("rating", out el)` | safe version: returns `false` if missing |
| `.GetString()` / `.GetInt32()` / `.GetDouble()` / `.GetBoolean()` | read the value |
| `.EnumerateArray()` | loop over a JSON array |

Arrays:

```csharp
string list = "{\"movies\":[{\"name\":\"Inception\",\"genre\":\"Sci-Fi\"},{\"name\":\"Loot\",\"genre\":\"Crime\"}]}";
using (JsonDocument doc = JsonDocument.Parse(list))
{
    foreach (JsonElement m in doc.RootElement.GetProperty("movies").EnumerateArray())
    {
        Console.WriteLine(m.GetProperty("name").GetString() + " - " + m.GetProperty("genre").GetString());
    }
}
```

Output: `Inception - Sci-Fi`, `Loot - Crime`.

#### 18.4 Our API's output, read back

The JSON from `GET /api/students` (§17) can be turned back into `Student` objects, the way a client app would:

```csharp
string apiJson = "[{\"id\":1,\"name\":\"Ram\",\"age\":19},{\"id\":2,\"name\":\"Hari\",\"age\":18}]";
List<Student>? students = JsonSerializer.Deserialize<List<Student>>(apiJson, options);
// Student: 1 Ram 19
// Student: 2 Hari 18
```

#### 18.5 Serializing

```csharp
Console.WriteLine(JsonSerializer.Serialize(movie));        // {"Name":"Inception","Genre":"Sci-Fi"}

JsonSerializerOptions camel = new JsonSerializerOptions();
camel.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
Console.WriteLine(JsonSerializer.Serialize(movie, camel)); // {"name":"Inception","genre":"Sci-Fi"}
```

Plain `Serialize` keeps C#'s PascalCase. ASP.NET's `Ok(...)` gave camelCase in §17 because the web defaults turn on camelCase (and case-insensitive reading).

| | `Deserialize<T>` | `JsonDocument` |
|---|---|---|
| Needs a class | yes | no |
| Case-insensitive option | yes (`PropertyNameCaseInsensitive`) | no: `GetProperty` is exact |
| Best for | whole objects you'll use | picking a few values from deep JSON |
| Missing property | keeps the default | `GetProperty` throws; use `TryGetProperty` |

#### Shorter syntax

| Long form | Short form |
|---|---|
| `JsonSerializerOptions options = new JsonSerializerOptions(); options.PropertyNameCaseInsensitive = true;` | `var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };` |
| `using (JsonDocument doc = ...) { ... }` | `using JsonDocument doc = ...;` (disposed at the end of the method) |
| `"Name: " + movie.Name + ", Genre: " + movie.Genre` | `$"Name: {movie.Name}, Genre: {movie.Genre}"` |
| `movie != null` check then use | `movie?.Name` |

### Questions on this topic

**Quick checks**

1. What's the C# equivalent of PHP's `json_decode`?
   <details><summary>Answer</summary><code>JsonSerializer.Deserialize&lt;T&gt;(json)</code> (into a class), or <code>JsonDocument.Parse(json)</code> (as a tree).</details>
2. Deserializing `{"name":"Inception"}` into `Movie` gives an empty `Name`, no error. Why?
   <details><summary>Answer</summary>Matching is case-sensitive by default; <code>"name"</code> ≠ <code>Name</code>. Set <code>PropertyNameCaseInsensitive = true</code>.</details>
3. When would you choose `JsonDocument` over a class?
   <details><summary>Answer</summary>When the JSON is nested or large and you only need a few values, so writing classes for every level isn't worth it.</details>
4. How do you loop over a JSON array with `JsonDocument`?
   <details><summary>Answer</summary><code>foreach (JsonElement e in element.EnumerateArray())</code>.</details>

**Exam-style**

- **2082 B4:** Write a C# program to extract the movie name and genre from the JSON string `{"name":"Inception","genre":"Sci-Fi"}`. (5 marks)
  <details><summary>Model answer</summary>

  ```csharp
  using System;
  using System.Text.Json;

  public class Movie
  {
      public string Name { get; set; } = "";
      public string Genre { get; set; } = "";
  }

  public class Program
  {
      public static void Main()
      {
          string json = "{\"name\":\"Inception\",\"genre\":\"Sci-Fi\"}";

          JsonSerializerOptions options = new JsonSerializerOptions();
          options.PropertyNameCaseInsensitive = true;

          Movie? movie = JsonSerializer.Deserialize<Movie>(json, options);
          if (movie != null)
          {
              Console.WriteLine("Movie name: " + movie.Name);
              Console.WriteLine("Genre: " + movie.Genre);
          }
      }
  }
  ```

  Output: `Movie name: Inception` / `Genre: Sci-Fi`.

  Explain in 2-3 lines: `System.Text.Json` is .NET's built-in JSON library; `Deserialize<T>` maps JSON properties to C# properties; the option is needed because JSON uses camelCase and C# uses PascalCase. **Alternative** (if the JSON is nested, e.g. `{"movie":{"name":...}}`): `JsonDocument.Parse(json).RootElement.GetProperty("movie").GetProperty("name").GetString()`.
  </details>

**Hard**

- Predict the output:
  ```csharp
  string json = "{\"Name\":\"Loot\",\"genre\":\"Crime\",\"year\":\"2012\"}";
  Movie? m = JsonSerializer.Deserialize<Movie>(json);   // Movie has Name, Genre (strings)
  Console.WriteLine("[" + m!.Name + "][" + m.Genre + "]");
  using JsonDocument d = JsonDocument.Parse(json);
  Console.WriteLine(d.RootElement.GetProperty("year").GetInt32());
  ```
  <details><summary>Answer</summary><code>[Loot][]</code> (tested): <code>"Name"</code> matches exactly, <code>"genre"</code> doesn't (no options), and the extra <code>year</code> is ignored. The second line throws <code>InvalidOperationException</code>: <code>"2012"</code> is a JSON <b>string</b>, and <code>GetInt32()</code> only reads JSON numbers (tested). Use <code>int.Parse(...GetString())</code>.</details>
- From `{"student":{"name":"Ram","marks":[70,85,90]}}`, print the name and the average mark using `JsonDocument`.
  <details><summary>Answer</summary>

  ```csharp
  using (JsonDocument doc = JsonDocument.Parse(json))
  {
      JsonElement s = doc.RootElement.GetProperty("student");
      int total = 0;
      int count = 0;
      foreach (JsonElement mark in s.GetProperty("marks").EnumerateArray())
      {
          total = total + mark.GetInt32();
          count = count + 1;
      }
      Console.WriteLine(s.GetProperty("name").GetString() + ": " + ((double)total / count));
  }
  ```
  Prints `Ram: 81.66666666666667` (tested). The `(double)` cast matters: `245 / 3` with two ints would be `81`.
  </details>

---

## 19. Capturing Razor output ⏳

> **Exam:** ✅ 2082 A2 (10-mark long question, the most recent paper). Learn: the four-step process, the `RenderViewToStringAsync` method, and the features list.

### Concepts

#### 19.1 What "capturing" means

Normally `return View(student)` renders the HTML **straight into the response**; your code never sees it. Capturing = rendering the same view into a **string** in C#, so you can:

- send it as an **email** body (a "welcome student" mail),
- save it as a file, or convert it to a **PDF** (a report card),
- return it inside JSON.

**Laravel:** `$html = view('emails.card', ['student' => $s])->render();`. ASP.NET has no one-liner; you drive the view engine yourself.

#### 19.2 The four steps

1. **Set the model** on `ViewData`.
2. **Find the view** with the view engine: `ICompositeViewEngine.FindView(...)`.
3. **Render it into a `StringWriter`**: make a `ViewContext` whose writer is a `StringWriter`, then `await view.RenderAsync(viewContext)`.
4. **Read the string**: `writer.ToString()`.

**Analogy:** a printer normally prints onto the response "paper". You swap in your own paper (the `StringWriter`), print, and keep the sheet.

#### 19.3 The code (in our app)

`ICompositeViewEngine` is a **framework service** (§16.4): you don't register it, `AddControllersWithViews()` did.

```csharp
// Controllers/ReportController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;        // ViewContext
using Microsoft.AspNetCore.Mvc.ViewEngines;      // ICompositeViewEngine, ViewEngineResult
using Microsoft.AspNetCore.Mvc.ViewFeatures;     // HtmlHelperOptions
using learning.Models;
using learning.Services;

namespace learning.Controllers;

public class ReportController : Controller
{
    private ICompositeViewEngine _viewEngine;      // framework service
    private IStudentService _service;              // application service

    public ReportController(ICompositeViewEngine viewEngine, IStudentService service)
    {
        _viewEngine = viewEngine;
        _service = service;
    }

    public async Task<IActionResult> Card(int id)
    {
        Student? student = _service.GetById(id);
        if (student == null)
        {
            return NotFound();
        }

        string html = await RenderViewToStringAsync("StudentCard", student);

        // html is now an ordinary string: email it, save it, make a PDF...
        return Content("Captured " + html.Length + " characters:\n" + html);
    }

    private async Task<string> RenderViewToStringAsync(string viewName, object model)
    {
        // 1. Give the view its model
        ViewData.Model = model;

        // 2. Find the view
        ViewEngineResult result = _viewEngine.FindView(ControllerContext, viewName, false);
        if (result.View == null)
        {
            throw new InvalidOperationException("View " + viewName + " not found");
        }

        // 3. Render it into a StringWriter instead of the response
        using (StringWriter writer = new StringWriter())
        {
            ViewContext viewContext = new ViewContext(
                ControllerContext, result.View, ViewData, TempData, writer, new HtmlHelperOptions());

            await result.View.RenderAsync(viewContext);

            // 4. Read the captured HTML
            return writer.ToString();
        }
    }
}
```

```cshtml
@* Views/Report/StudentCard.cshtml *@
@model Student
@{
    Layout = null;
}
<div class="card">
    <h2>@Model.Name</h2>
    <p>Age: @Model.Age</p>
</div>
```

`GET /Report/Card/1` returned (tested; `/Report/Card/99` gave 404):

```
Captured 62 characters:
<div class="card">
    <h2>Ram</h2>
    <p>Age: 19</p>
</div>
```

| Piece | Role |
|---|---|
| `ICompositeViewEngine` | finds `.cshtml` files (the same engine `View()` uses) |
| `FindView(ControllerContext, "StudentCard", false)` | searches `Views/Report/StudentCard.cshtml`, then `Views/Shared/...`; `false` = not the main page of the request |
| `ViewEngineResult.View` | the found view, or `null` |
| `ViewContext` | everything the view needs: model (`ViewData`), `TempData`, **the writer** |
| `RenderAsync` | runs the Razor code, writing HTML into the writer |
| `Layout = null` | keeps the site's layout (nav, footer) out of an email body |

(Same code as 6-deep-dive §10, in long form. The deep dive's `StudentCard` prints `Model.Email`; our `Student` has no Email, so ours prints Age. Tested: leaving out the `ViewFeatures` using gives *CS0246: 'HtmlHelperOptions' could not be found*.)

#### 19.4 Features that generate HTML dynamically and separate concerns (2082 A2, part 2)

| Feature | Dynamic HTML / separation |
|---|---|
| **MVC pattern** | model = data, view = HTML, controller = request handling |
| **Razor views** | C# + HTML; HTML built on the server from data (`@foreach`, `@if`) |
| **Strongly typed views** (`@model Student`) | compile-checked access to the model |
| **Layouts** + `_ViewStart` | one page frame for every view (§21) |
| **Sections** (`@RenderSection`, `@section`) | a view adds content to a named area of the layout (§21) |
| **Partial views** | reusable piece of a view (`_StudentRow`, §21) |
| **View components** | reusable widget with its own logic (a mini controller + view) 🙂 |
| **Tag helpers** / **HTML helpers** | generate correct form fields, links and validation messages from the model (§22) |
| **`_ViewImports`** | shared `@using` / `@addTagHelper` for all views |

#### Shorter syntax

| Long form | Short form |
|---|---|
| `using (StringWriter writer = new StringWriter()) { ... return writer.ToString(); }` | `using var writer = new StringWriter();` then the code below it |
| `ViewEngineResult result = ...` | `var result = ...` |

### Questions on this topic

**Quick checks**

1. Name three reasons to capture a view as a string.
   <details><summary>Answer</summary>Email body, PDF/report generation, saving HTML to a file (or returning HTML inside JSON).</details>
2. What replaces the response as the output target?
   <details><summary>Answer</summary>A <code>StringWriter</code>, passed into the <code>ViewContext</code>.</details>
3. Why set `Layout = null` in the captured view?
   <details><summary>Answer</summary>Otherwise <code>_ViewStart</code> wraps it in <code>_Layout</code>, and the string contains the whole site page (nav, scripts), not just the card.</details>
4. Who registers `ICompositeViewEngine`?
   <details><summary>Answer</summary>ASP.NET, as part of <code>AddControllersWithViews()</code>. It's a framework service; you only inject it.</details>

**Exam-style**

- **2082 A2:** Explain the process of capturing Razor output. What features of ASP.NET Core MVC help generate HTML dynamically while keeping concerns separate? (10 marks)
  <details><summary>Model answer</summary>

  **Intro (2 lines).** A Razor view normally writes its HTML directly to the HTTP response. Capturing Razor output means rendering the view into a string instead, so it can be used as an email body, saved, or converted to PDF.

  **Process.**
  1. Set the model: `ViewData.Model = model;`
  2. Find the view with the injected `ICompositeViewEngine`: `FindView(ControllerContext, viewName, false)`. Stop if `result.View` is null.
  3. Create a `StringWriter`, build a `ViewContext` with it (plus `ControllerContext`, the view, `ViewData`, `TempData`, `HtmlHelperOptions`), and call `await result.View.RenderAsync(viewContext)`.
  4. Read the HTML: `writer.ToString()`.

  **Code:** the `ReportController` with `RenderViewToStringAsync` from §19.3, plus the `StudentCard.cshtml` view with `Layout = null`. Show the output (the `<div class="card">` HTML as a string).

  **Features (with one line each):** MVC pattern, Razor syntax, strongly typed views, layouts and `_ViewStart`, sections, partial views, view components, tag helpers and HTML helpers, `_ViewImports` (the table in §19.4). End with: each feature puts markup in views and logic in controllers/services, so designers and developers can work separately and pieces are reused.
  </details>

**Hard**

- A classmate's version returns an empty string. Find the bug.
  ```csharp
  StringWriter writer = new StringWriter();
  ViewContext ctx = new ViewContext(ControllerContext, result.View, ViewData, TempData,
                                    new StringWriter(), new HtmlHelperOptions());
  result.View.RenderAsync(ctx);
  return writer.ToString();
  ```
  <!-- not run: reasoning question -->
  <details><summary>Answer</summary>Two bugs. (1) The <code>ViewContext</code> gets a <b>new</b> <code>StringWriter</code>, not <code>writer</code>, so the HTML goes into a different object, and <code>writer</code> stays empty. (2) <code>RenderAsync</code> isn't awaited, so the method may read the string before rendering finishes. Pass <code>writer</code> and write <code>await result.View.RenderAsync(ctx);</code> (the method must be <code>async Task&lt;string&gt;</code>).</details>

---

## 20. Attribute routing, constraints, features of routing ⏳

> **Exam:** ✅ 2078 B8 (meaning of URL routing) and 2080 B6 (features). Conventional routing is in §4. Learn: attribute routing, the conventional vs attribute table, constraints, and the 7 features.

### Concepts

#### 20.1 Attribute routing

The URL is written **on** the action (or controller), not in `Program.cs`. We added two to `StudentController`:

```csharp
// GET /students/age/19
[HttpGet("students/age/{age:int:range(15,20)}")]
public IActionResult ByAge(int age)
{
    List<Student> result = _service.GetAll().FindAll(s => s.Age == age);
    return Content(result.Count + " student(s) aged " + age);
}

// GET /students/search/Ram
[HttpGet("students/search/{name:alpha:minlength(2)}")]
public IActionResult Search(string name)
{
    return Content("Searching for " + name);
}
```

Tested:

| Request | Result | Why |
|---|---|---|
| `/students/age/19` | 200 `1 student(s) aged 19` | 19 is an int in 15–20 |
| `/students/age/30` | 404 | fails `range(15,20)` |
| `/Student/ByAge?age=19` | **404** | an attribute-routed action is **no longer reachable by the conventional route** |
| `/students/search/Ram` | 200 `Searching for Ram` | letters only, length ≥ 2 |
| `/students/search/R1` | 404 | `1` isn't a letter (`alpha`) |
| `/students/search/R` | 404 | shorter than `minlength(2)` |

On a controller, the `[Route]` prefix combines with each action's template (that's what `StudentApiController` does):

```
[Route("api/students")]  +  [HttpGet("{id:int}")]  =  GET api/students/5
```

| Token | Replaced by | Example |
|---|---|---|
| `[controller]` | class name minus `Controller` | `[Route("api/[controller]")]` on `ProductsController` → `api/Products` |
| `[action]` | method name | `[Route("[controller]/[action]")]` → `Student/ByAge` |

**Laravel:** `Route::get('/students/age/{age}', [StudentController::class, 'byAge'])->whereNumber('age');`. Laravel keeps routes in a file (like conventional); attribute routing is like Symfony's `#[Route('/students/age/{age}')]`.

#### 20.2 Conventional vs attribute routing

| | Conventional (§4) | Attribute |
|---|---|---|
| Where | once, in `Program.cs` (`MapControllerRoute`) | on each controller/action (`[Route]`, `[HttpGet("...")]`) |
| URLs | follow one pattern `{controller}/{action}/{id?}` | each action chooses its own |
| Best for | MVC page apps (our Student pages) | **Web APIs** (required with `[ApiController]`) |
| Change a URL | change the pattern (affects all) | change one attribute |
| Example | `/Student/Details/21` | `/api/students/21`, `/students/age/19` |

Both work in one app: our app has conventional `/Student/...` and attribute `/api/students/...` side by side.

#### 20.3 Route constraints

A constraint restricts what a segment may contain. If it fails, the route **doesn't match** (404), so the action never runs with bad input.

| Constraint | Matches | Example |
|---|---|---|
| `int` | whole numbers | `{id:int}` |
| `min(n)`, `max(n)`, `range(a,b)` | number limits | `{age:int:range(15,20)}` |
| `alpha` | letters only | `{name:alpha}` |
| `minlength(n)`, `maxlength(n)`, `length(a,b)` | string length | `{name:minlength(2)}` |
| `bool`, `datetime`, `guid`, `decimal` | that type | `{active:bool}` |
| `regex(...)` | a pattern | `{code:regex(^CSIT-\\d{{3}}$)}` |

Chain them with `:`. `?` still means optional: `{id:int?}`. Constraints are for **choosing a route**, not validation: for "age 15–20" on a form, use `[Range]` (§10), which gives a message instead of a 404.

#### 20.4 Meaning and features (2078 B8, 2080 B6)

**Definition:** *URL routing is the ASP.NET Core mechanism that matches an incoming request URL (and HTTP method) to a controller action, extracts values such as `id` from the URL, and also generates URLs from route information.*

**Features:**
1. **Clean, SEO-friendly URLs:** `/Student/Details/21` instead of `student.aspx?id=21`.
2. **Independent of files:** a URL maps to an action, not a physical file.
3. **Default values and optional parameters:** `{controller=Home}`, `{id?}`.
4. **Constraints:** `{id:int}`, `range(15,20)`.
5. **Two styles:** conventional and attribute, usable together.
6. **URL generation:** `asp-action`, `asp-route-id`, `Url.Action()`, `RedirectToAction()`, `CreatedAtAction()` build URLs from routes, so links don't break when a route changes.
7. **HTTP method matching:** `[HttpGet]`/`[HttpPost]` send the same URL to different actions (§4).
8. **Tokens and prefixes:** `[controller]`, `[action]`, a controller-level `[Route]` prefix.

#### Shorter syntax

| Long form | Short form |
|---|---|
| `[Route("students/age/{age}")]` + `[HttpGet]` | `[HttpGet("students/age/{age}")]` |
| `[Route("api/students")]` | `[Route("api/[controller]")]` (only if you're happy with the class name in the URL) |

### Questions on this topic

**Quick checks**

1. Where is a conventional route defined, and where is an attribute route?
   <details><summary>Answer</summary>Conventional: once in <code>Program.cs</code> with <code>MapControllerRoute</code>. Attribute: on the controller/action with <code>[Route]</code> or <code>[HttpGet("...")]</code>.</details>
2. `[Route("api/[controller]")]` is on `StudentApiController`. What's the URL?
   <details><summary>Answer</summary><code>api/StudentApi</code> (the class name without the <code>Controller</code> suffix).</details>
3. `/students/age/30` with `{age:int:range(15,20)}`: 400 or 404?
   <details><summary>Answer</summary>404. A failed constraint means no route matched; the action never runs.</details>
4. Why should APIs use attribute routing?
   <details><summary>Answer</summary>Each endpoint needs its own resource-style URL and HTTP verb (<code>GET api/students/5</code>, <code>DELETE api/students/5</code>), and <code>[ApiController]</code> requires it.</details>

**Exam-style**

- **2078 B8 (part):** What is URL routing? (≈ 2-3 marks)
  <details><summary>Model answer</summary>

  URL routing is the mechanism that maps an incoming URL to a controller action and extracts values from it. With the default conventional route `{controller=Home}/{action=Index}/{id?}`, `/Student/Details/21` runs `StudentController.Details(21)`: the first segment picks the controller, the second the action, and the third binds to `id` (optional). Routes are defined either in `Program.cs` (conventional) or with attributes such as `[HttpGet("api/students/{id}")]` (attribute routing). Routing also works in reverse, generating URLs for links (`asp-action`, `Url.Action`).
  </details>

- **2080 B6 (part):** Explain the features of URL routing. (≈ 3 marks)
  <details><summary>Model answer</summary>

  Write the definition line, then the features list from §20.4 (at least six, each with a one-line example). Add the small conventional vs attribute table (§20.2) if the part is worth more than 2 marks:

  ```csharp
  app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");

  [HttpGet("students/age/{age:int:range(15,20)}")]
  public IActionResult ByAge(int age) { ... }
  ```
  </details>

**Hard**

- Our app has the conventional default route. What does each request do? (a) `GET /students/age/19` (b) `GET /Student/ByAge/19` (c) `GET /students/search/Ram2` (d) `DELETE /api/students/abc` (e) `GET /api/students/1`
  <details><summary>Answer</summary>(a) <code>ByAge(19)</code>, 200. (b) 404: once an action has an attribute route, the conventional route can't reach it (tested). (c) 404: <code>alpha</code> rejects the digit. (d) 404: <code>{id:int}</code> fails, so no route matches (a 405 needs the URL to match first). (e) <code>GetById(1)</code>, 200 JSON.</details>
- Write one attribute route so that `/results/2081/csit` calls `Results(int year, string faculty)`, accepting only a 4-digit year from 2070 to 2090 and letters for the faculty.
  <details><summary>Answer</summary>

  ```csharp
  [HttpGet("results/{year:int:range(2070,2090)}/{faculty:alpha}")]
  public IActionResult Results(int year, string faculty) { ... }
  ```
  <!-- not run: same constraint kinds as the tested routes above -->
  `range(2070,2090)` already forces 4 digits. Parameter names must match the placeholders.
  </details>

---

## 21. Layouts, `_ViewStart`, `_ViewImports`, sections, partial views, passing data ⏳

> **Exam:** 👍 not asked on its own, but it's the "requirements for rendering HTML" (2080 B5) and "rendering HTML with Razor, with a scenario" (2081 A2) material, and part of the 2082 A2 features list. Learn: what each special file does, and model vs ViewData vs ViewBag.

### Concepts

#### 21.1 The layout: one page frame

Your app already has one: `Views/Shared/_Layout.cshtml` (nav bar, footer, Bootstrap). Each view's HTML is inserted at `@RenderBody()`.

```cshtml
@* Views/Shared/_Layout.cshtml (cut down) *@
<!DOCTYPE html>
<html>
<head>
    <title>@ViewData["Title"] - learning</title>
</head>
<body>
    <nav> ... </nav>
    <main>
        @RenderBody()                                         @* the view goes here *@
    </main>
    @await RenderSectionAsync("Scripts", required: false)     @* optional slot *@
</body>
</html>
```

#### 21.2 The special files

| File | What it does | Blade equivalent |
|---|---|---|
| `Views/Shared/_Layout.cshtml` | the page frame | `layouts/app.blade.php` |
| `@RenderBody()` | where each view's content goes | `@yield('content')` |
| `Views/_ViewStart.cshtml` | code that runs **before every view**: `@{ Layout = "_Layout"; }` | writing `@extends(...)` in every view |
| `Views/_ViewImports.cshtml` | shared `@using` and `@addTagHelper` for all views | — |
| `@RenderSection("Scripts", required: false)` | a named slot in the layout | `@yield('scripts')` / `@stack('scripts')` |
| `@section Scripts { ... }` (in a view) | fills that slot | `@section('scripts') ... @endsection` / `@push` |
| `<partial name="_StudentRow" model="s" />` | inserts a reusable piece | `@include('student-row', ['s' => $s])` |

Your `_ViewImports.cshtml` is why `@model Student` works without `learning.Models.` in front, and why `asp-for` works at all:

```cshtml
@using learning
@using learning.Models
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
```

A view can opt out of the layout with `@{ Layout = null; }` (we did that for the captured card, §19).

#### 21.3 Sections

A view adds content to a named place in the layout. Our Index:

```cshtml
@section Scripts {
    <script>console.log("only on the Students page");</script>
}
```

Tested: the script appeared at the bottom of the Students page only, where the layout has `RenderSectionAsync("Scripts", ...)`. If the layout had `required: true` and a view didn't define the section, rendering fails with an exception. The `Create`/`Edit` scaffolded views use this slot for `_ValidationScriptsPartial` (client-side validation).

#### 21.4 Partial views

A partial is a small `.cshtml` (name starts with `_` by convention) with no layout, reused inside other views. We moved one table row into a partial:

```cshtml
@* Views/Shared/_StudentRow.cshtml *@
@model Student
<tr>
    <td>@Model.Id</td>
    <td><a asp-action="Details" asp-route-id="@Model.Id">@Model.Name</a></td>
    <td><age-badge age="@Model.Age"></age-badge></td>
</tr>
```

```cshtml
@* Views/Student/Index.cshtml *@
@model List<Student>

<h1>@ViewData["Title"] (@ViewBag.Count)</h1>
<table>
    <tr><th>Id</th><th>Name</th><th>Age</th></tr>
    @foreach (var student in Model)
    {
        <partial name="_StudentRow" model="student" />
    }
</table>
```

Rendered (tested): `<h1>Students (1)</h1>` and a row `<td>1</td> <td><a href="/Student/Details/1">Ram</a></td> <td><span class="badge adult">19 (adult)</span></td>`. (`<age-badge>` is the custom tag helper from §22.)

| | Partial view | Layout | View component 🙂 |
|---|---|---|---|
| Is | a piece inside a view | the frame around a view | a widget with its own C# class |
| Gets data | from the parent view (`model="..."`) | `ViewData` / the view | its own `Invoke()` method (can use services) |
| Example | `_StudentRow`, a form shared by Create/Edit | `_Layout` | "latest 5 students" box in the sidebar |
| Controller returns it alone | `return PartialView("_StudentRow", s);` (e.g. for AJAX) | no | no |

#### 21.5 Passing data: model vs ViewData vs ViewBag

```csharp
public IActionResult Index()
{
    ViewData["Title"] = "Students";                  // dictionary, string key
    ViewBag.Count = _service.GetAll().Count;          // dynamic property
    return View(_service.GetAll());                  // the model
}
```

| | Model | `ViewData` | `ViewBag` |
|---|---|---|---|
| Syntax | `View(list)` + `@model List<Student>` | `ViewData["Title"] = ...` | `ViewBag.Title = ...` |
| Type | **strongly typed**: IntelliSense, compile errors | `object` (cast to use) | `dynamic` (no checks) |
| Typo | compile error | `null` at runtime | `null` at runtime |
| Use for | the page's main data | small extras (title) | small extras |
| Lives | this request | this request | this request |

**They share storage.** `ViewBag` is a dynamic wrapper over `ViewData`. Tested: setting `ViewData["Title"] = "Students"` and printing `@ViewBag.Title` gave `Students`; `ViewBag.Count = 1` was readable as `ViewData["Count"]`.

`TempData` (survives **one redirect**, for "Saved!" messages after PRG) is Unit 6.

**Laravel:** `return view('students.index', ['students' => $s, 'title' => 'Students']);`. Everything is one array; ASP.NET separates the typed model from the loose extras.

#### Shorter syntax

| Long form | Short form |
|---|---|
| `<partial name="_StudentRow" model="student" />` | `@await Html.PartialAsync("_StudentRow", student)` (HTML-helper style, same result) |
| `@foreach (var student in Model)` | (already short; `var` = `Student`) |

### Questions on this topic

**Quick checks**

1. Which file makes every view use `_Layout` without writing it in each view?
   <details><summary>Answer</summary><code>Views/_ViewStart.cshtml</code> (<code>@{ Layout = "_Layout"; }</code>).</details>
2. You delete `@addTagHelper` from `_ViewImports.cshtml`. What happens to `<input asp-for="Name" />`?
   <details><summary>Answer</summary>No error, but it's sent to the browser unchanged: no <code>name</code>, <code>id</code> or <code>value</code>, so the form posts nothing.</details>
3. What's the difference between `@RenderBody()` and `@RenderSection()`?
   <details><summary>Answer</summary><code>RenderBody</code> outputs the view's main content (exactly one per layout). <code>RenderSection</code> outputs a named block the view may (or must) define with <code>@section</code>.</details>
4. `ViewData["Title"] = "X"`. What does `@ViewBag.Title` print?
   <details><summary>Answer</summary><code>X</code>. ViewBag reads the same dictionary.</details>
5. Why prefer the model over ViewBag for the student list?
   <details><summary>Answer</summary>It's strongly typed: a typo like <code>Model.Nmae</code> is a compile error, while <code>ViewBag.Studnets</code> is just <code>null</code> at runtime.</details>

**Exam-style**

- **2080 B5:** How do you create a controller? What is required to render HTML? (5 marks)
  <details><summary>Model answer</summary>

  **Creating a controller:** a public class in `Controllers/`, name ending in `Controller`, inheriting `Controller`; its public methods are actions.

  ```csharp
  public class StudentController : Controller
  {
      private IStudentService _service;
      public StudentController(IStudentService service) { _service = service; }

      public IActionResult Index()
      {
          ViewData["Title"] = "Students";
          return View(_service.GetAll());       // renders Views/Student/Index.cshtml
      }
  }
  ```

  **Required to render HTML:**
  1. `builder.Services.AddControllersWithViews();` (MVC + Razor view engine).
  2. A route: `app.MapControllerRoute(... "{controller=Home}/{action=Index}/{id?}")`.
  3. An action that returns `View(model)`.
  4. A Razor view at `Views/Student/Index.cshtml` (`@model List<Student>`).
  5. Usually: `_Layout.cshtml` (page frame) chosen by `_ViewStart.cshtml`, and `_ViewImports.cshtml` (namespaces, tag helpers).
  </details>

- **2081 A2:** Explain how to create a controller, with an example. Describe how Razor renders HTML, with a scenario. (10 marks)
  <details><summary>Model answer</summary>

  1. **Controller (≈ 4 marks):** the rules (above), the steps (`dotnet new mvc`, add model, add controller, add view, run), the `StudentController` from §1 (Index + Details with `NotFound()`), and the request life cycle in one line each (§2).
  2. **Razor (≈ 6 marks):** Razor is the view engine that mixes C# with HTML in `.cshtml`; C# runs on the server and only HTML reaches the browser; `@` switches to C#, output is HTML-encoded. **Scenario:** "a college lists its students and marks each as adult or minor". Write `Index.cshtml` from §21.4 (`@model`, `@foreach`, `@Model.Name`, a partial or an `@if`), and say that `_ViewStart` wraps it in `_Layout`, whose `@RenderBody()` receives it, and `ViewData["Title"]` fills the `<title>`. Finish with the Razor syntax table from §5 (`@model`, `@Model`, `@{ }`, `@if`, `@foreach`, `@(...)`).
  </details>

**Hard**

- The Students page shows the list but no nav bar, and `asp-action` links come out as plain `<a asp-action="Edit">`. Name the two missing files (or lines).
  <details><summary>Answer</summary>No nav bar: no layout applied, so <code>_ViewStart.cshtml</code> (<code>Layout = "_Layout"</code>) is missing, or the view sets <code>Layout = null</code>. Raw <code>asp-action</code>: <code>@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers</code> missing from <code>_ViewImports.cshtml</code>.</details>
- The controller sets `ViewBag.Count = 5;` and then `ViewData["Count"] = "five";`. What does `@ViewBag.Count` print, and why?
  <!-- not run as this exact pair; the shared storage was tested above -->
  <details><summary>Answer</summary><code>five</code>. Both write the same <code>"Count"</code> key in one dictionary; the last write wins.</details>

---

## 22. Tag helper vs HTML helper, and a custom tag helper ⏳

> **Exam:** ✅ 2079 B11 (tag helper, Razor syntax) and 2080 B11 (tag helpers and what they provide). The basics and the "what they provide" list are in §5; this extends them. Learn: the comparison table and one small custom tag helper.

### Concepts

#### 22.1 Tag helper vs HTML helper

HTML helpers are the older way: C# method calls on `Html` inside the view. We put both in one view and compared the output:

```cshtml
@model Student
<input asp-for="Name" />                                     @* tag helper *@
<a asp-action="Details" asp-route-id="@Model.Id">View</a>

@Html.TextBoxFor(m => m.Name)                                 @* HTML helper *@
@Html.ActionLink("View", "Details", new { id = Model.Id })
```

Both produced the same HTML (tested):

```html
<input type="text" data-val="true" data-val-required="The Name field is required." ... id="Name" maxlength="50" name="Name" value="Ram" />
<a href="/Student/Details/1">View</a>
```

(Detail you may notice: on one page, the `data-val-*` validation attributes are only written the first time a field is rendered.)

| Tag helper | HTML helper |
|---|---|
| `<input asp-for="Name" />` | `@Html.TextBoxFor(m => m.Name)` |
| `<label asp-for="Name"></label>` | `@Html.LabelFor(m => m.Name)` |
| `<span asp-validation-for="Name"></span>` | `@Html.ValidationMessageFor(m => m.Name)` |
| `<a asp-action="Details" asp-route-id="1">View</a>` | `@Html.ActionLink("View", "Details", new { id = 1 })` |
| `<form asp-action="Create">` | `@using (Html.BeginForm("Create", "Student")) { }` |
| `<partial name="_StudentRow" />` | `@await Html.PartialAsync("_StudentRow")` |
| looks like HTML (designer-friendly) | looks like C# |
| attributes added normally: `class="form-control"` | attributes via an anonymous object: `new { @class = "form-control" }` |
| needs `@addTagHelper` | always available |
| modern default (ASP.NET Core) | older (MVC 5), still supported |

**Laravel:** HTML helpers ≈ Laravel Collective's `{!! Form::text('name') !!}`; tag helpers ≈ Blade components `<x-input name="name" />`.

#### 22.2 A custom tag helper: `<age-badge>`

Goal: `<age-badge age="19"></age-badge>` → `<span class="badge adult">19 (adult)</span>`, and minors get a different class.

```csharp
// TagHelpers/AgeBadgeTagHelper.cs
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace learning.TagHelpers;

public class AgeBadgeTagHelper : TagHelper          // "AgeBadge" → <age-badge>
{
    public int Age { get; set; }                     // age="..." attribute

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = "span";                     // <age-badge> becomes <span>
        if (Age >= 18)
        {
            output.Attributes.SetAttribute("class", "badge adult");
            output.Content.SetContent(Age + " (adult)");
        }
        else
        {
            output.Attributes.SetAttribute("class", "badge minor");
            output.Content.SetContent(Age + " (minor)");
        }
    }
}
```

Register it in `Views/_ViewImports.cshtml` (the assembly = project name):

```cshtml
@addTagHelper *, learning
```

Use: `<age-badge age="@Model.Age"></age-badge>` (in `_StudentRow`, §21.4). Rendered: `<span class="badge adult">19 (adult)</span>`.

| Rule | Here |
|---|---|
| Inherit `TagHelper`, override `Process` | `AgeBadgeTagHelper : TagHelper` |
| Class name minus `TagHelper`, in kebab-case = the tag | `AgeBadge` → `<age-badge>` |
| Public property = attribute (kebab-case too) | `Age` → `age="..."`; `StudentName` would be `student-name` |
| The attribute value is converted to the property type | `age="@Model.Age"` → `int` |
| `output.TagName` | the real element to send |
| `output.Attributes.SetAttribute` / `output.Content.SetContent` | add attributes / replace the inner text (encoded) |
| Register | `@addTagHelper *, <AssemblyName>` |

**Definition to write:** *A custom tag helper is a C# class that inherits `TagHelper` and overrides `Process()` to change how a matching HTML element is rendered on the server; it is enabled in views with `@addTagHelper`.*

#### Shorter syntax

| Long form | Short form |
|---|---|
| `if (Age >= 18) { ...adult... } else { ...minor... }` | `string kind = Age >= 18 ? "adult" : "minor";` then one `SetAttribute("class", "badge " + kind)` |
| `Age + " (adult)"` | `$"{Age} ({kind})"` |

### Questions on this topic

**Quick checks**

1. Write the HTML-helper version of `<input asp-for="Age" class="form-control" />`.
   <details><summary>Answer</summary><code>@Html.TextBoxFor(m => m.Age, new { @class = "form-control" })</code>. <code>@class</code> because <code>class</code> is a C# keyword.</details>
2. Which tag does a class named `StudentCardTagHelper` target?
   <details><summary>Answer</summary><code>&lt;student-card&gt;</code>.</details>
3. You wrote the class but `<age-badge>` appears unchanged in the browser. What's missing?
   <details><summary>Answer</summary><code>@addTagHelper *, learning</code> in <code>_ViewImports.cshtml</code>.</details>
4. Give two advantages of tag helpers over HTML helpers.
   <details><summary>Answer</summary>They look like HTML (designers can read and style them, normal attributes like <code>class</code>), and they have IntelliSense on the <code>asp-*</code> attributes; they also keep the markup structure visible.</details>

**Exam-style**

- **2079 B11:** What is a tag helper? Explain Razor syntax with an example. (5 marks)
  <details><summary>Model answer</summary>

  **Tag helper:** a server-side component that lets C# take part in rendering HTML elements in Razor views through HTML-like attributes (`asp-for`, `asp-action`, `asp-route-id`). Enabled by `@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers` in `_ViewImports.cshtml`.

  ```cshtml
  <form asp-action="Create" method="post">
      <label asp-for="Name"></label>
      <input asp-for="Name" />
      <span asp-validation-for="Name"></span>
      <button type="submit">Save</button>
  </form>
  ```
  generates `<form action="/Student/Create" method="post">`, `<input type="text" id="Name" name="Name" value="">` and an anti-forgery token.

  **Razor syntax:** `@` switches from HTML to C#.

  ```cshtml
  @model List<Student>
  @{ int adults = 0; }
  <ul>
  @foreach (var s in Model)
  {
      if (s.Age >= 18) { adults++; }
      <li>@s.Name (@s.Age)</li>
  }
  </ul>
  <p>Adults: @adults, total: @(Model.Count)</p>
  ```
  `@{ }` code block, `@expr` output (HTML-encoded), `@( )` explicit expression, `@if`/`@foreach` control flow, `@model` the type, `@* *@` comments.
  </details>

- **2080 B11:** What are tag helpers? What do they provide? (5 marks)
  <details><summary>Model answer</summary>

  Definition (as above) + example (`asp-for` input and `asp-action` link with the HTML they generate). **They provide:** HTML-friendly syntax; IntelliSense and compile-time checks; correct `name`/`id`/`value` from the model and correct URLs from routes; validation integration (`data-val-*`, `asp-validation-for`); automatic anti-forgery tokens in forms; and **custom tag helpers** for reuse. Show the 6-line `AgeBadgeTagHelper` and the tag helper vs HTML helper table (3-4 rows) if there's room.
  </details>

**Hard**

- Write a tag helper so that `<student-link id="21" name="Ram"></student-link>` renders exactly `<a href="/Student/Details/21">Ram</a>`. Will the `<a>` still carry `id="21"` and `name="Ram"`?
  <details><summary>Answer</summary>

  ```csharp
  public class StudentLinkTagHelper : TagHelper     // → <student-link>
  {
      public int Id { get; set; }                   // id="21"
      public string Name { get; set; } = "";        // name="Ram"

      public override void Process(TagHelperContext context, TagHelperOutput output)
      {
          output.TagName = "a";
          output.Attributes.SetAttribute("href", "/Student/Details/" + Id);
          output.Content.SetContent(Name);
      }
  }
  ```
  Tested output: `<a href="/Student/Details/21">Ram</a>`. No, the `id` and `name` attributes don't appear: an attribute that binds to a tag helper property is **consumed** by the tag helper and removed from the output. (Hard-coding `/Student/Details/` breaks if the route changes; a fuller version builds the URL from the route with `IUrlHelperFactory` ⏭️.)
  </details>
