# Unit 4: mock answers

Try [3-mock-questions.md](3-mock-questions.md) first.

## Q1. Which lifetime prints what? (5 marks)

| Lifetime | `a.Id == b.Id` in one request | Same ID after refresh |
| --- | --- | --- |
| Transient | False | No |
| Scoped | True | No |
| Singleton | True | Yes |

**Captive dependency:** a singleton that takes a scoped service, such as `AppDbContext`, in its constructor. The singleton lives for the whole app, so it holds the scoped object far beyond its request. The `DbContext` is then shared by many threads, giving stale data and exceptions.

In the Development environment ASP.NET Core detects this and throws an error.

**Fix:** make the outer service scoped, or inject `IServiceScopeFactory` and create a scope when needed:

```csharp
public class ReportJob
{
    private readonly IServiceScopeFactory _factory;
    public ReportJob(IServiceScopeFactory factory) { _factory = factory; }
    public int CountStudents()
    {
        using var scope = _factory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        return db.Students.Count();
    }
}
```

---

## Q2. Custom validation attribute (5 marks)

```csharp
public class MinAgeAttribute : ValidationAttribute
{
    private readonly int _age;
    public MinAgeAttribute(int age) { _age = age; }

    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        if (value is DateTime dob && dob.AddYears(_age) <= DateTime.Today)
            return ValidationResult.Success;
        return new ValidationResult($"You must be at least {_age} years old");
    }
}

public class Registration
{
    [Required, EmailAddress]
    public string Email { get; set; } = "";

    [Compare("Email", ErrorMessage = "Emails do not match")]
    public string ConfirmEmail { get; set; } = "";

    [DataType(DataType.Date)]
    [MinAge(16)]
    public DateTime DateOfBirth { get; set; }
}

public class RegistrationController : Controller
{
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Create(Registration r)
    {
        if (!ModelState.IsValid) return View(r);
        return RedirectToAction("Success");
    }
}
```

`dob.AddYears(16) <= Today` handles birthdays correctly. Subtracting only the years would accept someone whose birthday has not arrived.

---

## Q3. Route matching (5 marks)

| Request | Result | Reason |
| --- | --- | --- |
| (a) `/5` | `Get(5)` | Matches `int` and `min(1)` |
| (b) `/abc` | 404 | Fails the `int` constraint, and there is no other match |
| (c) `/search?title=net` | `Search("net")` | Literal segment; `title` comes from the query string |
| (d) `/0` | 404 | Fails `min(1)` |
| (e) DELETE `/5` | 405 Method Not Allowed | The path matches but not the method |

A failed constraint gives 404, not 400. Constraints choose routes; they are not meant for input validation.

---

## Q4. Over-posting attack (5 marks)

Model binding fills every public property that matches a posted name. The attacker adds `IsAdmin=true` to the request using browser tools, so the property is set and saved. This is called **over-posting** or mass assignment.

**Fix:** bind to a view model that has only the allowed fields.

```csharp
public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public bool IsAdmin { get; set; }
}

public class UserInput
{
    [Required] public string Name { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
}

public class UserController : Controller
{
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Create(UserInput input)
    {
        if (!ModelState.IsValid) return View(input);
        var user = new User { Name = input.Name, Email = input.Email, IsAdmin = false };
        // save user
        return RedirectToAction("Index");
    }
}
```

`[Bind("Name,Email")]` on the parameter also works. Hiding the field in the form does not help.

---

## Q5. Write a custom tag helper (5 marks)

```csharp
public class EmailTagHelper : TagHelper          // <email>
{
    public string To { get; set; } = "";         // to="..."

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = "a";
        output.Attributes.SetAttribute("href", "mailto:" + To);
    }
}
```

```html
@* _ViewImports.cshtml *@
@addTagHelper *, MyApp

<email to="info@college.edu.np">Contact</email>
```

**Output:** `<a href="mailto:info@college.edu.np">Contact</a>`

| Tag helper | Partial view |
| --- | --- |
| C# class | `.cshtml` file |
| Changes one element or tag | Reuses a block of markup |
| Good for logic and attributes | Good for layout pieces |

---

## Q6. Parse nested JSON (5 marks)

```csharp
using System.Text.Json;

string json = """
{"cinema":"QFX","movies":[
 {"name":"Inception","genres":["Sci-Fi","Action"],"rating":8.8},
 {"name":"Loot","genres":["Crime"],"rating":8.2},
 {"name":"Interstellar","genres":["Sci-Fi"],"rating":8.5}]}
""";
var opt = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
Cinema c = JsonSerializer.Deserialize<Cinema>(json, opt)!;

foreach (var m in c.Movies.Where(m => m.Genres.Contains("Sci-Fi")))
    Console.WriteLine(m.Name);
Console.WriteLine($"Average: {c.Movies.Average(m => m.Rating):F1}");

class Cinema { public List<Movie> Movies { get; set; } = new(); }
class Movie
{
    public string Name { get; set; } = "";
    public List<string> Genres { get; set; } = new();
    public double Rating { get; set; }
}
```

```text
Inception
Interstellar
Average: 8.5
```

The C# classes copy the JSON shape: an object becomes a class and an array becomes a list. Extra JSON fields are ignored.

---

## Q7. Complete MVC module (10 marks)

```csharp
public class Course
{
    public int Id { get; set; }
    [Required, StringLength(60, MinimumLength = 3)]
    public string Title { get; set; } = "";
    [Range(1, 6)]
    public int CreditHours { get; set; }
}

public interface ICourseService
{
    List<Course> GetAll();
    void Add(Course c);
}
public class CourseService : ICourseService
{
    private readonly List<Course> _items = new();
    public List<Course> GetAll() { return _items; }
    public void Add(Course c) { c.Id = _items.Count + 1; _items.Add(c); }
}

public class CourseController : Controller
{
    private readonly ICourseService _service;
    public CourseController(ICourseService service) { _service = service; }

    public IActionResult Index() { return View(_service.GetAll()); }

    [HttpGet]
    public IActionResult Create() { return View(); }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Create(Course c)
    {
        if (!ModelState.IsValid) return View(c);
        _service.Add(c);
        TempData["msg"] = "Course added";
        return RedirectToAction("Index");
    }
}
```

```csharp
// Program.cs: singleton because the list is kept in memory
builder.Services.AddSingleton<ICourseService, CourseService>();
```

```html
@* Views/Course/Create.cshtml *@
@model Course
<form asp-action="Create" method="post">
    <label asp-for="Title"></label>
    <input asp-for="Title" />
    <span asp-validation-for="Title"></span>
    <label asp-for="CreditHours"></label>
    <input asp-for="CreditHours" />
    <span asp-validation-for="CreditHours"></span>
    <button type="submit">Save</button>
</form>

@* Views/Course/Index.cshtml *@
@model List<Course>
<p>@TempData["msg"]</p>
<a asp-action="Create">Add course</a>
<table>
@foreach (var c in Model)
{
    <tr><td>@c.Title</td><td>@c.CreditHours</td></tr>
}
</table>
```

**Why redirect (Post-Redirect-Get):** if the POST returned a page directly, refreshing the browser would submit the form again and add a duplicate. After a redirect, the last request is a GET, so a refresh is safe. `ViewBag` would be lost in the redirect, so `TempData` is used.

**Note:** this list is not thread-safe. A real app uses a database and a scoped service.

**Marking guide:** model 1, service and DI 3, controller 3, views 2, explanation 1.

---

## Q8. Design a REST API (10 marks)

| Action | Method and URL | Success | Failure |
| --- | --- | --- | --- |
| List students | `GET /api/students?page=1` | 200 | - |
| One student | `GET /api/students/5` | 200 | 404 |
| Add | `POST /api/students` | 201 | 400 |
| Replace | `PUT /api/students/5` | 204 | 400, 404 |
| Delete | `DELETE /api/students/5` | 204 | 404 |
| List enrolments | `GET /api/students/5/enrolments` | 200 | 404 |
| Enrol | `POST /api/students/5/enrolments` | 201 | 400, 404, 409 |

```csharp
public class Enrolment
{
    public int Id { get; set; }
    public int StudentId { get; set; }
    public string CourseCode { get; set; } = "";
}
public class EnrolInput { [Required] public string CourseCode { get; set; } = ""; }

public class SchoolContext : DbContext
{
    public SchoolContext(DbContextOptions<SchoolContext> o) : base(o) { }
    public DbSet<Student> Students { get; set; }
    public DbSet<Enrolment> Enrolments { get; set; }
}

[ApiController]
[Route("api/students/{studentId:int}/enrolments")]
public class EnrolmentsController : ControllerBase
{
    private readonly SchoolContext _db;
    public EnrolmentsController(SchoolContext db) { _db = db; }

    [HttpGet]
    public async Task<IActionResult> GetAll(int studentId)
    {
        if (!await _db.Students.AnyAsync(s => s.Id == studentId)) return NotFound();
        return Ok(await _db.Enrolments.Where(e => e.StudentId == studentId).ToListAsync());
    }

    [HttpPost]
    public async Task<IActionResult> Enrol(int studentId, EnrolInput input)
    {
        if (!await _db.Students.AnyAsync(s => s.Id == studentId)) return NotFound();
        bool exists = await _db.Enrolments.AnyAsync(e =>
            e.StudentId == studentId && e.CourseCode == input.CourseCode);
        if (exists) return Conflict("Already enrolled");

        var e = new Enrolment { StudentId = studentId, CourseCode = input.CourseCode };
        _db.Enrolments.Add(e);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAll), new { studentId }, e);
    }
}
```

`[ApiController]` returns 400 automatically when `CourseCode` is missing. URLs use nouns, and the HTTP method gives the action.

**Marking guide:** endpoint table 4, checks 3, create and 201 2, explanation 1.
