# Unit 4: ASP.NET Core MVC applications (10 hrs)

Full tutorial with tested code, exam priorities and Laravel comparisons: [6-deep-dive.md](6-deep-dive.md)

This is the largest unit. Learn one small Student example and reuse it for controller, Razor, tag helper, validation and routing questions.

## Creating a controller (2080 B5, 2081 A2)

A controller is a class that handles requests. Its public methods are called actions. Rules: put it in `Controllers/`, end the name with `Controller`, and inherit from `Controller`.

**Steps**

1. Create the project: `dotnet new mvc -n College`.
2. Add a model in `Models/Student.cs`.
3. Add `StudentController.cs` in `Controllers/`.
4. Write an action that returns `View(model)`.
5. Add the view at `Views/Student/Index.cshtml`.
6. Run and open `/Student/Index`.

```csharp
// Models/Student.cs
public class Student
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

// Controllers/StudentController.cs
public class StudentController : Controller
{
    public IActionResult Index()
    {
        var list = new List<Student>
        {
            new Student { Id = 1, Name = "Ram" },
            new Student { Id = 2, Name = "Sita" }
        };
        return View(list);
    }
}
```

```html
@* Views/Student/Index.cshtml *@
@model List<Student>
<h2>Students</h2>
<ul>
@foreach (var s in Model)
{
    <li>@s.Id - @s.Name</li>
}
</ul>
```

**Requirements for rendering HTML:** a controller action, a matching `.cshtml` view, a route, `AddControllersWithViews()` in `Program.cs`, and optionally a model and a layout page.

## Action results (Model A2)

`IActionResult` is the general return type, so one action can return different results.

| Result type | Helper method | Returns |
| --- | --- | --- |
| ViewResult | `View()` | HTML page |
| PartialViewResult | `PartialView()` | Part of a page |
| JsonResult | `Json(obj)` | JSON |
| ContentResult | `Content("hi")` | Plain text |
| RedirectResult | `Redirect(url)` | Redirect to a URL |
| RedirectToActionResult | `RedirectToAction("Index")` | Redirect to an action |
| FileResult | `File(bytes, type)` | File download |
| OkResult, NotFoundResult, BadRequestResult | `Ok()`, `NotFound()`, `BadRequest()` | Status code |

## Razor syntax (2079 B11, 2081 A2)

Razor is a view engine that mixes C# with HTML in `.cshtml` files. C# runs on the server, and only HTML goes to the browser. `@` switches from HTML to C#.

```html
@{ var name = "Ram"; int marks = 55; }        @* code block *@
<p>Hello @name, total: @(marks + 5)</p>       @* expressions *@
@if (marks >= 24) { <p>Pass</p> } else { <p>Fail</p> }
@for (int i = 1; i <= 3; i++) { <span>@i</span> }
```

Other directives: `@model`, `@using`, `@inject`, `@section`, `@RenderBody()`.

## Tag helpers (2079 B11, 2080 B11)

A tag helper lets server-side code create and change HTML elements in Razor files, using attributes such as `asp-for`.

**What they provide**

- HTML-friendly syntax that designers can read.
- IntelliSense and compile-time checks.
- Correct URLs, names and ids generated from routes and models.
- Automatic anti-forgery tokens in forms.
- Reusable custom tags.

```html
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers

<form asp-controller="Student" asp-action="Create" method="post">
    <label asp-for="Name"></label>
    <input asp-for="Name" />
    <span asp-validation-for="Name"></span>
    <button type="submit">Save</button>
</form>
<a asp-controller="Student" asp-action="Details" asp-route-id="1">View</a>
```

| Tag helper | HTML helper |
| --- | --- |
| `<input asp-for="Name" />` | `@Html.TextBoxFor(m => m.Name)` |
| Looks like HTML | Looks like C# |
| Attribute based | Method based |

## Capturing Razor output (2082 A2)

Normally `View()` writes HTML straight to the response. To capture it as a string (for an email or PDF), run the view yourself with a `StringWriter`.

**Process:** find the view, create a `ViewContext` that writes to a `StringWriter`, call `RenderAsync`, then read the string.

```csharp
public class ReportController : Controller
{
    private readonly ICompositeViewEngine _engine;
    public ReportController(ICompositeViewEngine engine) { _engine = engine; }

    private async Task<string> RenderAsync(string viewName, object model)
    {
        ViewData.Model = model;
        using var writer = new StringWriter();
        var result = _engine.FindView(ControllerContext, viewName, false);
        if (result.View == null) throw new Exception("View not found");
        var ctx = new ViewContext(ControllerContext, result.View, ViewData,
                                  TempData, writer, new HtmlHelperOptions());
        await result.View.RenderAsync(ctx);
        return writer.ToString();          // captured HTML
    }
}
```

**Features that generate HTML and separate concerns:** Razor views, layouts and `_ViewStart`, partial views, view components, tag helpers, HTML helpers, strongly typed models, and the MVC pattern itself.

## Model binding and validation (Model B7)

Model binding maps request data to action parameters by name. It reads form values first, then route values, then the query string. JSON bodies use `[FromBody]`.

```csharp
public class Student
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required")]
    [StringLength(50, MinimumLength = 3)]
    public string Name { get; set; } = "";

    [Required, EmailAddress]
    public string Email { get; set; } = "";

    [Range(18, 60)]
    public int Age { get; set; }

    [RegularExpression(@"^\d{10}$", ErrorMessage = "Enter 10 digits")]
    public string Phone { get; set; } = "";
}

[HttpGet]
public IActionResult Create() { return View(); }

[HttpPost]
[ValidateAntiForgeryToken]
public IActionResult Create(Student s)       // bound from the form
{
    if (!ModelState.IsValid) return View(s); // show errors again
    // save to database
    return RedirectToAction("Index");
}
```

## URL routing (2078 B8, 2080 B6)

Routing matches an incoming URL to a controller action.

| Conventional routing | Attribute routing |
| --- | --- |
| Defined once in `Program.cs` | Written on the controller or action |
| Best for MVC pages | Best for Web APIs |
| `{controller=Home}/{action=Index}/{id?}` | `[Route("api/[controller]")]`, `[HttpGet("{id}")]` |

With the default pattern, `/Student/Details/5` calls `Details(5)` in `StudentController`.

**Features:** clean and SEO-friendly URLs, default values, optional parameters, constraints such as `{id:int}`, URL generation from route names, and URLs independent of physical files.

## Web API returning JSON (Model A2)

An API controller inherits `ControllerBase` and uses `[ApiController]`, which adds automatic validation and binding.

```csharp
public class Product
{
    public int ProductId { get; set; }
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public string Category { get; set; } = "";
}

[Route("api/[controller]")]
[ApiController]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _db;
    public ProductsController(AppDbContext db) { _db = db; }

    [HttpGet]                                   // GET api/products
    public async Task<IActionResult> GetAll() => Ok(await _db.Products.ToListAsync());

    [HttpGet("{id}")]                           // GET api/products/1
    public async Task<IActionResult> Get(int id)
    {
        var p = await _db.Products.FindAsync(id);
        return p == null ? NotFound() : Ok(p);
    }

    [HttpPost]                                  // POST api/products
    public async Task<IActionResult> Create(Product p)
    {
        _db.Products.Add(p);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = p.ProductId }, p);
    }

    [HttpPut("{id}")]                           // PUT api/products/1
    public async Task<IActionResult> Update(int id, Product p)
    {
        if (id != p.ProductId) return BadRequest();
        _db.Products.Update(p);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]                        // DELETE api/products/1
    public async Task<IActionResult> Delete(int id)
    {
        var p = await _db.Products.FindAsync(id);
        if (p == null) return NotFound();
        _db.Products.Remove(p);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
```

## Extracting values from JSON (2082 B4)

```csharp
using System.Text.Json;

class Movie
{
    public string Name { get; set; } = "";
    public string Genre { get; set; } = "";
}

string json = "{\"name\":\"Inception\",\"genre\":\"Sci-Fi\"}";
var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
Movie? m = JsonSerializer.Deserialize<Movie>(json, options);
Console.WriteLine($"{m!.Name}, {m.Genre}");        // Inception, Sci-Fi
```

If the JSON in the question is nested, use `JsonDocument.Parse(json).RootElement.GetProperty("movie").GetProperty("name").GetString()`.

## Dependency injection and IoC container (2079 B10, 2080 B9, 2081 B9)

**Dependency injection (DI)** gives a class the objects it needs from outside, instead of the class creating them with `new`. **Inversion of Control (IoC)** is the principle: control of object creation moves from the class to a container. The **IoC container** creates, injects and disposes those objects.

- Loose coupling between classes.
- Easy unit testing with fake objects.
- One place to change an implementation.
- Types of injection: constructor (default), method (`[FromServices]`) and property (not built in).

```csharp
public interface IMessageService { string Send(); }
public class EmailService : IMessageService
{
    public string Send() { return "Email sent"; }
}

// Program.cs: register
builder.Services.AddScoped<IMessageService, EmailService>();

// Controller: inject
public class HomeController : Controller
{
    private readonly IMessageService _service;
    public HomeController(IMessageService service) { _service = service; }
    public IActionResult Index() { return Content(_service.Send()); }
}
```

**Two service types managed by the container (2080 B9)**

- **Framework services:** supplied by ASP.NET Core, such as `ILogger` and `IConfiguration`. Many are registered already, others by calls like `AddControllersWithViews()`.
- **Application services:** your own classes, registered with one of the lifetimes below.

**Service lifetimes (2081 B9)**

| Lifetime | Object created | Register with | Use for |
| --- | --- | --- | --- |
| Transient | Every time it is requested | `AddTransient<I, C>()` | Light, stateless services |
| Scoped | Once per HTTP request | `AddScoped<I, C>()` | `DbContext`, repositories |
| Singleton | Once for the whole app | `AddSingleton<I, C>()` | Cache, configuration |

**Container life cycle:** register the service, resolve it when a class asks, then dispose it when its lifetime ends.
