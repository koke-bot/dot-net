# Unit 4 (ASP.NET Core MVC applications): must-see short questions

Section B only (about 5 marks, about 13 minutes each). Full answers: [exam-answers/unit-4.md](../exam-answers/unit-4.md) · Long questions: [9-long-questions.md](../9-long-questions.md)

## Must-see list

| Rank | Question | Asked | Times |
|---|---|---|---|
| 🔴 | Dependency injection, IoC container, service lifetimes, registration | 2081 B9, 2080 B9, 2079 B10 | 3 |
| 🟠 | Tag helpers + Razor syntax | 2080 B11, 2079 B11 | 2 |
| 🟠 | URL routing: meaning and features | 2080 B6, 2078 B8 | 2 |
| 🟠 | Creating a controller + requirements for rendering HTML | 2080 B5 (+ long 2081 A2) | 1 + long |
| 🟢 | Extract values from JSON | 2082 B4 | 1 |
| 🟢 | Model binding + server-side validation with data annotations | Model B7 | model |
| 🟢 *likely* | ViewData vs ViewBag vs strongly typed model | — | 0 |
| 🟢 *likely* | Action result types | (model long A2) | 0 |
| 🟢 *likely* | Layouts, partial views, `_ViewStart` | — | 0 |

---

## 1. Dependency injection + IoC container 🔴 (2081 B9, 2080 B9, 2079 B10)

> *Dependency injection is a design pattern in which a class receives the objects it depends on from outside (through its constructor) instead of creating them with `new`. The **IoC (Inversion of Control) container** built into ASP.NET Core creates these objects, injects them and manages their lifetime.*

```csharp
// 1. Register (Program.cs)
builder.Services.AddScoped<IStudentService, StudentService>();

// 2. Inject (constructor)
public class StudentController : Controller
{
    private readonly IStudentService _service;
    public StudentController(IStudentService service) { _service = service; }
}
```

| Lifetime | Register with | Instance | Example |
|---|---|---|---|
| **Transient** | `AddTransient<I, C>()` | new one every time it's requested | lightweight helpers |
| **Scoped** | `AddScoped<I, C>()` | one per HTTP request | `DbContext` |
| **Singleton** | `AddSingleton<I, C>()` | one for the whole app | cache, config, in-memory list |

**Life cycle (2081 B9):** register at startup → the container builds the provider → each request **resolves** the controller and its dependencies → transient and scoped objects are **disposed** at the end of the request; singletons are disposed when the app stops.

- **Every** injected service must be registered (otherwise: *"Unable to resolve service for type …"*). Framework services such as `IConfiguration` and `ILogger<T>` are pre-registered.
- **Benefits:** loose coupling (swap the implementation in one line), easy unit testing (inject a fake), central configuration, lifetimes managed for you.
- 2080 B9 asks for "two service types": answer with **framework services vs application services**, then the three lifetimes.

---

## 2. Tag helpers + Razor syntax 🟠 (2080 B11, 2079 B11)

> *A tag helper is server-side C# code that runs while a Razor view is rendered and generates or changes HTML elements. It looks like a normal HTML attribute (`asp-…`), so views stay readable HTML.*

| Tag helper | Generates |
|---|---|
| `<form asp-action="Create" method="post">` | `<form action="/Student/Create" method="post">` + a hidden anti-forgery token |
| `<input asp-for="Name" />` | `<input type="text" id="Name" name="Name" value="…" data-val-required="…">` |
| `<span asp-validation-for="Name">` | the validation message for `Name` |
| `<a asp-action="Edit" asp-route-id="5">` | `href="/Student/Edit/5"`: **a route segment**, because `id` is in the route pattern |
| `<a asp-action="Index" asp-route-search="Ram">` | `href="/Student?search=Ram"`: **a query string** |

**What they provide:** HTML-friendly syntax · URLs generated from routing · strong typing (`asp-for="Nmae"` is a compile error) · validation attributes · the CSRF token. They run **on the server**, not in JavaScript.

**Razor syntax:** `@` switches from HTML to C#.
```html
@model List<Student>
@foreach (Student s in Model)
{
    <li>@s.Name (@s.Age)</li>
}
@if (Model.Count == 0) { <p>No students</p> }
```
Output from `@` is **HTML-encoded** (safe against XSS).

---

## 3. URL routing 🟠 (2080 B6, 2078 B8)

> *URL routing maps an incoming URL to a controller action, and generates URLs from route values.*

```csharp
// conventional routing (Program.cs)
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");

// attribute routing
[Route("api/students")]
public class StudentApiController : ControllerBase
{
    [HttpGet("{id:int}")] public IActionResult Get(int id) { ... }    // /api/students/5
}
```

| Feature | Example |
|---|---|
| Default values | `{controller=Home}` → `/` goes to `Home/Index` |
| Optional parameters | `{id?}` |
| Constraints | `{id:int}`, `{name:alpha}` |
| Conventional vs attribute routing | pattern in `Program.cs` vs `[Route]` on the controller |
| URL generation | tag helpers, `Url.Action`, `RedirectToAction` |

`/Student/Edit/5` → `StudentController.Edit(5)`.

---

## 4. Creating a controller + rendering HTML 🟠 (2080 B5)

> *A controller is a class whose name ends in `Controller` and which inherits `Controller`; each public method is an action that handles a request and returns an `IActionResult`.*

```csharp
public class StudentController : Controller
{
    public IActionResult Index()
    {
        List<Student> students = _service.GetAll();
        return View(students);              // → Views/Student/Index.cshtml
    }
}
```

**Requirements for rendering HTML:**
1. `builder.Services.AddControllersWithViews();` and `app.MapControllerRoute(...)`
2. an action that returns `View()` (optionally with a model)
3. a `.cshtml` file at `Views/<Controller>/<Action>.cshtml` (or `Views/Shared/`)
4. `@model` in the view for strongly typed data
5. a layout through `_ViewStart.cshtml` (shared header/footer)

**Flow:** request → routing → controller action → model → `View(data)` → Razor renders HTML → response.

---

## 5. Extract values from JSON 🟢 (2082 B4)

> *`System.Text.Json` converts JSON text to C# objects (deserialize) and back (serialize).*

```csharp
using System.Text.Json;

string json = "{\"name\":\"Inception\",\"genre\":\"Sci-Fi\"}";
JsonSerializerOptions options = new JsonSerializerOptions();
options.PropertyNameCaseInsensitive = true;              // "name" matches Name
Movie? movie = JsonSerializer.Deserialize<Movie>(json, options);
Console.WriteLine("Name: " + movie!.Name + ", Genre: " + movie.Genre);

public class Movie
{
    public string Name { get; set; } = "";
    public string Genre { get; set; } = "";
}
```
Output: `Name: Inception, Genre: Sci-Fi`

- Without `PropertyNameCaseInsensitive`, the values stay empty (JSON is case-sensitive by default).
- Serialize: `JsonSerializer.Serialize(movie)`.
- Nested JSON: `JsonDocument.Parse(json).RootElement.GetProperty("name").GetString()`.

---

## 6. Model binding + server-side validation 🟢 (Model B7)

> *Model binding automatically fills action parameters or model properties from the request (form fields, route values, query string, JSON body) by matching names.*

```csharp
public class Student
{
    [Required] [StringLength(50, MinimumLength = 2)] public string Name { get; set; } = "";
    [Range(15, 20)] public int Age { get; set; }
}

[HttpPost]
public IActionResult Create(Student student)        // filled from the form by name
{
    if (!ModelState.IsValid) { return View(student); }   // show errors
    _service.Add(student);
    return RedirectToAction("Index");                    // PRG
}
```
- Sources: form → route → query string (and `[FromBody]` JSON for APIs).
- Data annotations: `[Required]`, `[StringLength]`, `[Range]`, `[EmailAddress]`, `[RegularExpression]`.
- The view shows errors with `<span asp-validation-for="Name">`.
- Server validation can't be bypassed (unlike client-side checks).

---

## 7. Likely: ViewData vs ViewBag vs strongly typed model 🟢

| | ViewData | ViewBag | Strongly typed model |
|---|---|---|---|
| Type | dictionary `ViewData["Title"]` | dynamic `ViewBag.Title` | `@model Student` |
| Checked at compile time | ❌ | ❌ | ✅ |
| Lifetime | current request | current request | current request |
| Use | small extras (title) | small extras | the main data of the page |

## 8. Likely: action result types 🟢

`View()` (HTML) · `Content()` (text) · `Json()` · `RedirectToAction()` (302) · `Ok()` (200) · `NotFound()` (404) · `BadRequest()` (400) · `CreatedAtAction()` (201) · `NoContent()` (204) · `File()` (download). All implement `IActionResult`.

## 9. Likely: layouts and partial views 🟢

- **Layout** (`_Layout.cshtml`): the shared page frame; `@RenderBody()` marks where each view goes; set for all views in `_ViewStart.cshtml`.
- **Section**: `@RenderSection("Scripts", required: false)` in the layout, `@section Scripts { … }` in a view.
- **Partial view** (`_StudentRow.cshtml`): a reusable piece, rendered with `<partial name="_StudentRow" model="s" />`.

---

## 60-second card

- **DI:** register (Transient / Scoped / Singleton) → inject through the constructor; every injected service must be registered
- **Tag helpers:** server-side `asp-*` attributes → HTML; `asp-for`, `asp-action`, `asp-validation-for`; anti-forgery token
- **Routing:** `{controller=Home}/{action=Index}/{id?}` + `[Route]`; defaults, optional, constraints
- **Controller:** ends in `Controller`, inherits `Controller`, actions return `IActionResult`; `View()` → `Views/<C>/<A>.cshtml`
- **JSON:** `JsonSerializer.Deserialize<T>(json, options)` + `PropertyNameCaseInsensitive = true`
- **Binding + validation:** names match → filled; `[Required]` + `ModelState.IsValid`
