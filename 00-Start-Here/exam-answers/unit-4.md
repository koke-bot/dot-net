# Unit 4 (ASP.NET Core MVC applications): exam answers only

No concepts here, only **what to write**. Every Unit 4 question from 2078–2082 plus the model paper, with the answer ready to reproduce. For explanations, see [Unit 4 notes](../../Unit-4-MVC-Applications/7-hands-on-notes.md).

**Priority:** 🔴 asked 3+ times · 🟠 asked twice · 🟢 asked once or only in the model paper.

---

## How to score from this unit

Unit 4 is the biggest unit (10 teaching hours), and it was **the long question A2 in both 2081 and 2082** (10 marks each), plus 1–4 short questions every year.

| Topic | Asked | Priority |
|---|---|---|
| **Dependency injection / IoC / lifetimes** | 2079 B10, 2080 B9, 2081 B9 | 🔴 |
| **Creating a controller + rendering HTML with Razor** | 2080 B5, 2081 A2 (long) | 🔴 |
| **Tag helpers + Razor syntax** | 2079 B11, 2080 B11 | 🔴 |
| **URL routing** | 2078 B8, 2080 B6 | 🟠 |
| Capturing Razor output + dynamic-HTML features | 2082 A2 (long) | 🟢 (but the latest long question) |
| JSON extraction | 2082 B4 | 🟢 |
| Action results + Web API (GET/POST/PUT/DELETE) | Model A2 | 🟢 |
| Model binding + validation | Model B7 | 🟢 |

**The trick:** many questions overlap. Learn **five blocks** and you can assemble any Unit 4 answer:
1. **Controller** (rules + example + request life cycle)
2. **Razor + tag helpers** (syntax table + what `asp-for` generates)
3. **DI** (definition + lifetimes table + register/inject code)
4. **Routing** (definition + pattern table + features)
5. **Action results** (table)

**Fix from tonight's quiz:** your ideas were right but too short. Every 5-mark answer needs **definition → table/diagram → code → points**.

---

## The past questions, with answers

### 2081 A2 (long, 10 marks): *How to create a controller, with example. Rendering HTML with Razor, with a scenario.*

**(a) Creating a controller (5 marks)**

> *A controller is a class that handles incoming HTTP requests, works with the model and returns a response (usually a view). Its public methods are called **actions**.*

**Rules:**
1. The class is `public` and its name **ends in `Controller`** (`StudentController`)
2. It **inherits** `Controller` (or `ControllerBase` for an API)
3. It is placed in the `Controllers` folder (convention)
4. Each **public method** is an action, usually returning `IActionResult`
5. It is reached through routing: `/Student/Index` → `StudentController.Index()`

```csharp
public class StudentController : Controller
{
    private readonly IStudentService _service;

    public StudentController(IStudentService service)    // dependency injected
    {
        _service = service;
    }

    public IActionResult Index()                         // GET /Student/Index
    {
        List<Student> students = _service.GetAll();
        return View(students);                           // renders Views/Student/Index.cshtml
    }

    public IActionResult Details(int id)                 // GET /Student/Details/5
    {
        Student? student = _service.GetById(id);
        if (student == null)
        {
            return NotFound();                           // 404
        }
        return View(student);
    }
}
```

**Request life cycle (draw it):**
```
Request → middleware → routing (picks controller + action) → controller created (DI)
        → model binding → action runs → returns a result (View/Redirect/NotFound) → response
```
A **new controller object is created for every request** and discarded afterwards.

**(b) Rendering HTML with Razor: scenario (5 marks)**

> *Razor is a markup syntax that mixes C# with HTML in `.cshtml` files. The server runs the C# parts and sends plain HTML to the browser. `@` switches from HTML to C#.*

**Scenario:** show the list of students in a table.

```html
@* Views/Student/Index.cshtml *@
@model List<Student>

<h2>Students (@Model.Count)</h2>
<table>
    <tr><th>Name</th><th>Age</th></tr>
    @foreach (Student s in Model)
    {
        <tr>
            <td>@s.Name</td>
            <td>@s.Age</td>
            <td><a asp-action="Details" asp-route-id="@s.Id">View</a></td>
        </tr>
    }
</table>
@if (Model.Count == 0)
{
    <p>No students yet.</p>
}
```

| Razor syntax | Meaning |
|---|---|
| `@model List<Student>` | declares the view's model type (strongly typed view) |
| `@Model` | the object passed from `View(students)` |
| `@s.Name` | prints a value, **HTML-encoded** (safe against XSS) |
| `@foreach`, `@if` | C# loops and conditions inside HTML |
| `@{ ... }` | a C# code block |
| `@* ... *@` | a Razor comment (not sent to the browser) |

**How it renders:** controller `return View(students)` → Razor engine finds `Views/Student/Index.cshtml` → runs the C# with the model → produces HTML → sent to the browser. **Laravel twin:** Blade (`{{ }}`, `@foreach`).

---

### 2080 B5 🔴: *Creating a controller. Requirements for rendering HTML.*

Write **(a)** from 2081 A2 above (definition, 5 rules, short code). Then:

**Requirements for rendering HTML:**
1. **MVC registered:** `builder.Services.AddControllersWithViews();` in `Program.cs`
2. **A route:** `app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");`
3. **A controller action** that returns `View()` or `View(model)`
4. **A Razor view** at `Views/<Controller>/<Action>.cshtml` (or `Views/Shared/`)
5. *(optional)* **A model** passed to the view, declared with `@model`
6. *(optional)* **A layout** (`_Layout.cshtml` via `_ViewStart.cshtml`) for the shared header and footer, and **`_ViewImports.cshtml`** for `@using` and tag helpers

---

### 2079 B10 🔴: *Dependency injection and the IoC container.*

> *Dependency Injection (DI) is a design pattern in which a class receives the objects it depends on from outside, usually through its constructor, instead of creating them with `new`.*
>
> *Inversion of Control (IoC) is the principle behind it: control over creating objects moves from the class to the framework. The **IoC container** (`builder.Services` in ASP.NET Core) registers services, creates them, injects them and disposes of them.*

```csharp
// 1. Register (Program.cs)
builder.Services.AddScoped<IStudentService, StudentService>();

// 2. Inject (constructor)
public class StudentController : Controller
{
    private readonly IStudentService _service;
    public StudentController(IStudentService service)    // the container passes a StudentService
    {
        _service = service;
    }
}
```

**Rule:** **every service you inject must be registered**, or the app throws *"Unable to resolve service for type …"*. Exception: framework services (`IConfiguration`, `ILogger<T>`, `IWebHostEnvironment`) are **pre-registered** by ASP.NET Core.

**Benefits:** loose coupling (depend on the interface; swap the class in one line), easy unit testing (inject a fake), central configuration, lifetimes managed automatically.

**Laravel twin:** the service container: `$this->app->bind(Interface::class, Class::class)`.

---

### 2080 B9 🔴: *Two service types managed by the IoC container, and how to register them.*

| Type | Examples | Registered by |
|---|---|---|
| **Framework services** | `IConfiguration`, `ILogger<T>`, `IWebHostEnvironment`, MVC itself | ASP.NET Core automatically, or methods like `AddControllersWithViews()`, `AddDbContext()` |
| **Application services** | your `IStudentService` / `StudentService` | **you**, in `Program.cs` |

**How to register application services: choose a lifetime**

| Lifetime | Registration | Instance | Use for |
|---|---|---|---|
| **Transient** | `builder.Services.AddTransient<IStudentService, StudentService>();` | new **every time** it's requested | small stateless helpers |
| **Scoped** | `builder.Services.AddScoped<IStudentService, StudentService>();` | **one per HTTP request** | `DbContext` |
| **Singleton** | `builder.Services.AddSingleton<IStudentService, StudentService>();` | **one for the whole app** | caches, configuration, in-memory data |

---

### 2081 B9 🔴: *Life cycle of the dependency injection container.*

> *The DI container manages services from registration to disposal according to each service's lifetime.*

**The life cycle (draw as 4 boxes):**
```
① Register  ──►  ② Build  ──►  ③ Resolve (per request)  ──►  ④ Dispose
Program.cs       builder.Build()   create/reuse + inject        end of request / app
```
1. **Register:** services are added with a lifetime in `Program.cs` (`AddTransient`, `AddScoped`, `AddSingleton`).
2. **Build:** `builder.Build()` creates the service provider (the container).
3. **Resolve:** when a request needs a controller, the container reads its constructor, **creates or reuses** each dependency according to its lifetime, and injects it (recursively for their dependencies).
4. **Dispose:** **transient and scoped** objects are disposed at the end of the request; **singletons** when the app shuts down.

Then add the **lifetimes table** from 2080 B9.

**Example of the effect:** with `AddSingleton`, an in-memory student list survives between requests; with `AddTransient`, each request gets a new empty list.

---

### 2079 B11 🔴: *What is a tag helper? Explain Razor syntax with an example.*

**Tag helper**
> *A tag helper is server-side C# code that runs while a Razor view is rendered and changes or generates HTML elements. It is written like an HTML attribute (`asp-…`), so the view stays readable HTML. Tag helpers run **on the server**; they are not JavaScript, and the browser receives plain HTML.*

| Tag helper | Generates |
|---|---|
| `<a asp-controller="Student" asp-action="Edit" asp-route-id="5">` | `<a href="/Student/Edit/5">` |
| `<form asp-action="Create" method="post">` | `<form action="/Student/Create" method="post">` + a hidden anti-forgery token |
| `<input asp-for="Name" />` | `<input type="text" id="Name" name="Name" value="…" data-val-required="…">` |
| `<label asp-for="Name">` | `<label for="Name">Name</label>` |
| `<span asp-validation-for="Name">` | the validation error message for Name |

Note: `asp-route-id` becomes a **route segment** (`/Student/Edit/5`) because `id` is in the route pattern. Any other name (`asp-route-search="Ram"`) becomes a **query string** (`?search=Ram`).

**Razor syntax:** write the Razor table and the student-list example from 2081 A2 (b).

---

### 2080 B11 🔴: *Tag helpers and what they provide.*

Write the **definition and table** from 2079 B11, then:

**What tag helpers provide:**
1. **HTML-friendly syntax:** views look like normal HTML, so designers can work on them
2. **URLs from routing:** `asp-action` builds the correct URL; if a route changes, every link updates
3. **Strong typing:** `asp-for="Nmae"` is a compile error; a plain `name="Nmae"` would fail silently
4. **Model binding + validation:** correct `name`, `id`, `value` and `data-val-*` attributes generated from the model
5. **Security:** the form tag helper adds the anti-forgery token (CSRF protection) automatically
6. **Reusability:** custom tag helpers can be written for your own elements

| Tag helper | HTML helper (older) |
|---|---|
| `<input asp-for="Name" />` | `@Html.TextBoxFor(m => m.Name)` |
| looks like HTML | looks like C# method calls |
| easy to add CSS/attributes | attributes passed as an anonymous object |

---

### 2078 B8 (part) 🟠: *Meaning of URL routing.*

> *URL routing is the ASP.NET Core mechanism that matches an incoming request URL (and HTTP method) to a controller action, extracts values such as `id` from the URL, and also generates URLs from route information.*

```csharp
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
```

| URL | Controller | Action | id |
|---|---|---|---|
| `/` | Home | Index | – |
| `/Student` | Student | Index | – |
| `/Student/Details/21` | Student | Details | 21 |

`=Home` and `=Index` are **default values**; `id?` is **optional**.

---

### 2080 B6 (part) 🟠: *Features of URL routing.*

Write the definition and the table from 2078 B8, then:

1. **Clean, SEO-friendly URLs:** `/Student/Details/21` instead of `student.aspx?id=21`
2. **Independent of files:** a URL maps to an action, not a physical file
3. **Default values and optional parameters:** `{controller=Home}`, `{id?}`
4. **Constraints:** `{id:int}`, `{age:range(15,20)}`; a non-matching URL gives 404
5. **Two styles, usable together:**

| Conventional routing | Attribute routing |
|---|---|
| one pattern in `Program.cs` | on each action: `[Route("api/students")]`, `[HttpGet("{id}")]` |
| best for MVC pages | best for Web APIs |
| `/Student/Details/21` | `/api/students/21` |

6. **URL generation:** `asp-action`, `asp-route-id`, `Url.Action()`, `RedirectToAction()`, so links don't break when routes change
7. **HTTP method matching:** `[HttpGet]` / `[HttpPost]` send the same URL to different actions

---

### 2082 A2 (long, 10 marks): *Explain the process of capturing Razor output. What features generate HTML dynamically and separate concerns?*

**(a) Capturing Razor output (6 marks)**

> *Normally `return View(model)` renders the HTML straight into the HTTP response. **Capturing** means rendering the same view into a **string** in C#, so it can be emailed, saved to a file, converted to PDF, or returned inside JSON.*

**The four steps:**
1. **Set the model** on `ViewData.Model`
2. **Find the view** with the view engine: `ICompositeViewEngine.FindView(...)`
3. **Render it into a `StringWriter`**: create a `ViewContext` whose writer is a `StringWriter`, then `await view.RenderAsync(viewContext)`
4. **Read the string**: `writer.ToString()`

```csharp
public class ReportController : Controller
{
    private readonly ICompositeViewEngine _viewEngine;      // framework service: no registration needed

    public ReportController(ICompositeViewEngine viewEngine)
    {
        _viewEngine = viewEngine;
    }

    public async Task<IActionResult> Card()
    {
        Student student = new Student { Id = 1, Name = "Ram", Age = 19 };

        ViewData.Model = student;                                                   // 1. model
        ViewEngineResult result = _viewEngine.FindView(ControllerContext, "StudentCard", false);   // 2. find

        using (StringWriter writer = new StringWriter())                            // 3. render into a writer
        {
            ViewContext context = new ViewContext(ControllerContext, result.View!, ViewData,
                                                  TempData, writer, new HtmlHelperOptions());
            await result.View!.RenderAsync(context);

            string html = writer.ToString();                                        // 4. the captured HTML
            return Content(html);                                                   // or email it / save it
        }
    }
}
```

**Analogy:** a printer normally prints onto the response; you swap in your own paper (the `StringWriter`) and keep the printed sheet. **Laravel twin:** `view('card', [...])->render()`.

**(b) Features that generate HTML dynamically and separate concerns (4 marks)**

| Feature | What it does |
|---|---|
| **MVC pattern** | model = data, view = HTML, controller = request handling |
| **Razor views** | C# + HTML; HTML built on the server from data (`@foreach`, `@if`) |
| **Strongly typed views** (`@model Student`) | compile-checked access to the model |
| **Layouts** (`_Layout.cshtml`) + `_ViewStart` | one shared page frame (header, menu, footer) for every view |
| **Sections** (`@RenderSection`, `@section`) | a view fills a named area of the layout (e.g. page scripts) |
| **Partial views** | reusable pieces of a view (`<partial name="_StudentRow" />`) |
| **View components** | reusable widgets with their own logic |
| **Tag helpers / HTML helpers** | generate forms, links and validation from the model and routes |
| **`_ViewImports.cshtml`** | shared `@using` and `@addTagHelper` for all views |

---

### 2082 B4 🟢: *Extract the movie name and genre from a JSON string.*

> *`System.Text.Json` converts JSON text into C# objects (deserialization). Matching property names are filled automatically.*

```csharp
using System.Text.Json;

public class Movie
{
    public string Name { get; set; } = "";
    public string Genre { get; set; } = "";
}

string json = "{\"name\":\"Inception\",\"genre\":\"Sci-Fi\"}";

JsonSerializerOptions options = new JsonSerializerOptions();
options.PropertyNameCaseInsensitive = true;          // "name" in JSON matches Name in C#

Movie? movie = JsonSerializer.Deserialize<Movie>(json, options);
if (movie != null)
{
    Console.WriteLine("Name: " + movie.Name + ", Genre: " + movie.Genre);
}
```
Output: `Name: Inception, Genre: Sci-Fi`

**Key point:** without `PropertyNameCaseInsensitive`, `"name"` doesn't match `Name`, and the values stay empty **with no error**. The reverse (object → JSON) is `JsonSerializer.Serialize(movie)`. **PHP twin:** `json_decode` / `json_encode`.

---

### Model A2 (long, 10 marks): *Action result types. API controller returning JSON for Product with GET, POST, PUT, DELETE.*

**(a) Action result types (4 marks)**

> *An action returns an `IActionResult`, so one action can return a page, a redirect, an error or data.*

| Helper | Sends | Status |
|---|---|---|
| `View(model)` | HTML from a Razor view | 200 |
| `PartialView()` | a piece of HTML | 200 |
| `Content("text")` | plain text | 200 |
| `Json(obj)` / `Ok(obj)` | JSON | 200 |
| `RedirectToAction("Index")` / `Redirect(url)` | redirect | 302 |
| `NotFound()` | not found | 404 |
| `BadRequest()` | invalid request | 400 |
| `CreatedAtAction(...)` | created + `Location` header | 201 |
| `NoContent()` | success, no body | 204 |
| `File(bytes, type, name)` | a download | 200 |
| `StatusCode(500)` | any status | any |

**(b) API controller (6 marks)**

```csharp
[ApiController]
[Route("api/products")]
public class ProductApiController : ControllerBase
{
    private readonly IProductService _service;
    public ProductApiController(IProductService service) { _service = service; }

    [HttpGet]                                            // GET api/products
    public IActionResult GetAll()
    {
        return Ok(_service.GetAll());                    // 200 + JSON list
    }

    [HttpGet("{id}")]                                    // GET api/products/5
    public IActionResult Get(int id)
    {
        Product? p = _service.GetById(id);
        if (p == null) return NotFound();                // 404
        return Ok(p);                                    // 200 + JSON
    }

    [HttpPost]                                           // POST api/products
    public IActionResult Create([FromBody] Product product)
    {
        _service.Add(product);
        return CreatedAtAction(nameof(Get), new { id = product.Id }, product);   // 201
    }

    [HttpPut("{id}")]                                    // PUT api/products/5
    public IActionResult Update(int id, [FromBody] Product product)
    {
        Product? existing = _service.GetById(id);
        if (existing == null) return NotFound();
        existing.Name = product.Name;
        existing.Price = product.Price;
        return NoContent();                              // 204
    }

    [HttpDelete("{id}")]                                 // DELETE api/products/5
    public IActionResult Delete(int id)
    {
        Product? existing = _service.GetById(id);
        if (existing == null) return NotFound();
        _service.Remove(existing);
        return NoContent();                              // 204
    }
}
```

**Points:** `ControllerBase` (no views); `[ApiController]` returns **400 automatically** for invalid models and binds complex types from the body; attribute routing; objects are **serialized to JSON** automatically.

---

### Model B7 🟢: *Model binding. Server-side validation with data annotations.*

**Model binding**
> *Model binding automatically takes data from the HTTP request (form fields, route values, query string), converts it to the right types and fills action parameters or model objects.*

```
POST /Student/Create   body: Name=Hari&Age=18
→ ASP.NET creates new Student(), sets Name = "Hari", Age = 18 (text → int), calls Create(student)
```
Sources: **form**, **route** (`/Details/5` → `id`), **query string** (`?search=Ram`), **body** (JSON in APIs). Names are matched case-insensitively; unmatched fields are ignored.

**Server-side validation**
```csharp
public class Student
{
    [Required]
    [StringLength(50, MinimumLength = 2)]
    public string Name { get; set; } = "";

    [Range(15, 20, ErrorMessage = "Age must be 15–20")]
    public int Age { get; set; }
}

[HttpPost]
public IActionResult Create(Student student)
{
    if (!ModelState.IsValid)
    {
        return View(student);                 // redisplay the form with errors
    }
    _service.Add(student);
    return RedirectToAction("Index");         // Post/Redirect/Get
}
```
```html
<span asp-validation-for="Age"></span>     <!-- shows the error message -->
```
Steps: rules on the model → binding checks them and records errors in `ModelState` → **you check `ModelState.IsValid`** → the view shows the errors. The attributes alone don't block saving. Server validation can't be bypassed, unlike client-side validation.

---

## If they ask something new

### Layouts, partial views, `_ViewStart`, `_ViewImports` 🟢
| File / feature | Role |
|---|---|
| `_Layout.cshtml` | shared page frame; `@RenderBody()` marks where each view goes |
| `_ViewStart.cshtml` | runs before every view; sets `Layout = "_Layout";` |
| `_ViewImports.cshtml` | shared `@using` and `@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers` |
| Sections | `@RenderSection("Scripts", required: false)` in the layout, `@section Scripts { }` in a view |
| Partial view | a reusable view piece: `<partial name="_StudentRow" model="s" />` |

### Passing data controller → view 🟢
| Way | Example | Notes |
|---|---|---|
| **Model** (strongly typed) | `return View(students);` + `@model List<Student>` | best: compile-checked |
| `ViewData` | `ViewData["Title"] = "Students";` | dictionary, needs casts |
| `ViewBag` | `ViewBag.Title = "Students";` | dynamic wrapper over ViewData |
| `TempData` | `TempData["Message"] = "Saved";` | survives one redirect |

### Post/Redirect/Get 🟢
> *After a successful POST, return a redirect (302) to a GET page, so refreshing the browser doesn't resubmit the form.* `return RedirectToAction("Index");`

### HTTP methods in MVC 🟢
HTML forms send only **GET** and **POST**, so MVC uses POST for create, edit and delete; **PUT, PATCH and DELETE** are used in Web APIs. Never delete with a GET link.

---

## Last-minute card

- **Controller:** public, name ends in `Controller`, inherits `Controller`, public methods = actions returning `IActionResult`; new object per request.
- **Razor:** `@` = C#; `@model`, `@Model`, `@foreach`, `@if`, `@{ }`; output is HTML-encoded.
- **Rendering needs:** `AddControllersWithViews` + route + action returning `View()` + `Views/<Controller>/<Action>.cshtml`.
- **Tag helpers:** server-side, `asp-*`; `asp-for` → `id`, `name`, `value`, `data-val`; forms get the anti-forgery token; `asp-route-id` → path, other names → query string.
- **DI:** class receives dependencies via the constructor; IoC container registers → builds → resolves → disposes. **Every injected service must be registered** (framework services already are). Transient = every time · Scoped = per request · Singleton = whole app.
- **Routing:** URL → controller action; `{controller=Home}/{action=Index}/{id?}`; defaults, optional, constraints, conventional + attribute, URL generation.
- **Capture Razor:** model → `FindView` → `RenderAsync` into a `StringWriter` → `ToString()`.
- **JSON:** `JsonSerializer.Deserialize<Movie>(json, options)` with `PropertyNameCaseInsensitive = true`.
- **API:** `ControllerBase`, `[ApiController]`, `[Route]`, `Ok`, `NotFound`, `CreatedAtAction`, `NoContent`.
- **Validation:** data annotations → `ModelState.IsValid` → `return View(model)` or redirect.
