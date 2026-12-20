# Exam focus: what has come, what will likely come, and only what you must know

Built from the five papers on the current syllabus (2078–2082) and the model paper. For full explanations, follow the links to each unit's `7-hands-on-notes.md`. This file is the **minimum** that answers the questions that keep coming back.

**Paper:** 60 marks, 3 hours. **Section A:** 2 of 3 long (about 10 each). **Section B:** 8 of 9 short (about 5 each). Pass mark: 24.

**Priority:** 🔴 asked almost every year, so learn it word for word · 🟠 asked 2–3 times · 🟢 asked once or only in the model paper, so learn the definition only.

---

## 1. What the papers show

### 1.1 The long questions follow a pattern

| Slot | 2078 | 2079 | 2080 | 2081 | 2082 | Pattern |
|---|---|---|---|---|---|---|
| **A1** | Unit 1 | Units 2 + 1 | Units 6 + 5 | Unit 1 | Unit 1 | **C# (Unit 1) almost always** |
| **A2** | Units 2, 9 + 8 | Units 6 + 8 | Units 6 + 7 | Unit 4 | Unit 4 | **MVC (Unit 4) the last 2 years; earlier state/security** |
| **A3** | Units 6 + 5 | Units 9 + 7 | Units 1 + 9 | Unit 5 | Unit 5 | **Databases (Unit 5) the last 2 years** |

**So for 2083 expect:** a long **C#** question (lambda, generics, exceptions, async, partial/sealed, delegates), a long **MVC** question (controller, Razor, DI, Web API) and a long **database** question (ADO.NET program + EF Core program + ORM theory). You choose 2 of 3, so **be strong in at least two of Units 1, 4 and 5.**

### 1.2 Every topic, counted

| Topic | Unit | Years asked | Count | Priority |
|---|---|---|---|---|
| ADO.NET / EF Core **program** | 5 | 78, 79, 80, 81, 82 | 5 | 🔴 |
| State management (session, cookies, query string, hidden field) | 6 | 78, 79, 80, 81, 82 | 5 | 🔴 |
| jQuery form validation | 7 | 78, 79, 80, 81, 82 | 5 | 🔴 |
| A web attack (SQL injection, XSS, CSRF, open redirect) | 8 | 78, 79, 80, 81, 82 | 5 | 🔴 |
| Roles, claims, policies | 8 | 79, 80, 81, 82 | 4 | 🔴 |
| Deployment steps / build-run-deploy | 2, 9 | 78, 80, 81 | 3 | 🟠 |
| Docker / containers / VM vs container | 9 | 78, 79, 82 | 3 | 🟠 |
| MVC pattern | 3 | 79, 80, 81 | 3 | 🟠 |
| Dependency injection, IoC, lifetimes | 4 | 79, 80, 81 | 3 | 🟠 |
| Collections vs generics | 1 | 79, 80, 81 | 3 | 🟠 |
| Lambda expressions | 1 | 79, 80, 82 | 3 | 🟠 |
| SPA | 7 | 79, 80, 82 | 3 | 🟠 |
| HTTP request/response messages | 3 | 78, 79 | 2 | 🟠 |
| .NET architecture + design principles | 2 | 78, 82 | 2 | 🟠 |
| Controller + Razor | 4 | 80, 81 | 2 | 🟠 |
| Tag helpers | 4 | 79, 80 | 2 | 🟠 |
| URL routing | 4 | 78, 80 | 2 | 🟠 |
| Custom exception | 1 | 78, 81 | 2 | 🟠 |
| Attributes (positional vs named) | 1 | 78, 81 | 2 | 🟠 |
| Delegates and events | 1 | 79, 80 | 2 | 🟠 |
| Partial class / sealed | 1 | 80, 82 | 2 | 🟠 |
| Hosting models / Kestrel | 9 | 79, 81 | 2 | 🟠 |
| Async/await + file read | 1 | 82 | 1 | 🟢 (but due again) |
| Struct vs enum, LINQ, polymorphism | 1 | 78 / 81 | 1 each | 🟢 |
| Capturing Razor output, JSON extraction, reading HTTP response | 4, 3 | 82 | 1 each | 🟢 |
| .NET vs ASP.NET, testing, web forms | 2 | 79 | 1 | 🟢 |
| Caching | 6 | 80 | 1 | 🟢 |
| Identity, Angular vs React, abstract vs interface, Azure, ANCM | 8, 7, 1, 9 | model paper only | 0 | 🟢 |

### 1.3 What this means

- The **four 🔴 every-year topics** (Units 5, 6, 7, 8) are close to guaranteed marks. Learn their programs word for word.
- **Unit 8 roles/claims/policies** has appeared 4 years running. It's almost certain.
- The examiners **reuse** questions with new table names: MOVIE, BOOK, FACULTY, BAG, Employee. Learn **one** ADO.NET program and **one** EF Core program, then just rename.
- **2082 brought new questions** (capturing Razor output, JSON, reading the HTTP response, async file read). Expect one or two topics that have never been asked. Cover them at definition level.

---

## 2. Unit 1: C# 🔴 (a long question almost every year)

### Lambda 🟠
> *A lambda expression is an anonymous function written with `=>`, used to create delegates and LINQ conditions inline.*

```csharp
Func<int, int> square = x => x * x;                       // expression lambda: implicit return
Func<int, int, int> add = (a, b) => { int s = a + b; return s; };   // statement lambda: { } + return
List<int> evens = numbers.Where(n => n % 2 == 0).ToList();          // used in LINQ
```

### Async/await + file read 🟢 (2082 A1, likely again)
```csharp
public static async Task ReadFileAsync()
{
    string text = await File.ReadAllTextAsync("data.txt");   // the thread is free while the disk reads
    Console.WriteLine(text);
}
await ReadFileAsync();
```
**Benefits:** doesn't block the thread during I/O, so the UI stays responsive and a web server can serve **more requests** with the same threads; the code reads like normal sequential code. Return `Task` / `Task<T>`; name it `…Async`.

### Collections vs generics 🟠
| `ArrayList` (non-generic) | `List<T>` (generic) |
|---|---|
| stores `object` | stores exactly `T` |
| errors at **run time** (`InvalidCastException`) | errors at **compile time** |
| **boxing** for value types: slow | no boxing: fast |
| needs casts | no casts |

```csharp
public class Box<T>
{
    private T _value;                                   // member variable
    public Box(T value) { _value = value; }             // constructor
    public T Value { get { return _value; } }           // property
    public void Show() { Console.WriteLine(_value); }   // method
}
Box<int> b = new Box<int>(5);
```

### Custom exception 🟠
```csharp
public class InvalidSubjectException : Exception
{
    public InvalidSubjectException(string message) : base(message) { }
}
try
{
    if (subject != "C#") throw new InvalidSubjectException("Subject must be C#");
}
catch (InvalidSubjectException ex) { Console.WriteLine(ex.Message); }
finally { Console.WriteLine("Done"); }      // always runs: cleanup (close the connection or file)
```
**Why handle exceptions:** avoids a crash, shows a friendly message, releases resources in `finally`, separates error code from normal code, lets you log the error.

### Attributes 🟠
`[StringLength(50, MinimumLength = 2)]`: **50 = positional** (constructor argument, required, comes first). **MinimumLength = named** (public property, optional, comes after).

### Delegates and events 🟠
> *A delegate is a type-safe reference to a method. An event is a delegate restricted with the `event` keyword: outside code can only `+=` / `-=`, and only the declaring class can raise it (publisher–subscriber).*

```csharp
public class Admin
{
    public event EventHandler? OnUpload;
    public void Upload()
    {
        if (OnUpload != null) OnUpload.Invoke(this, EventArgs.Empty);
    }
}
admin.OnUpload += (sender, e) => Console.WriteLine("Notified");
```

### Partial and sealed 🟠
- **Partial:** one class split across files with `partial`; the compiler joins them. **Why:** generated code + your code in separate files (regeneration doesn't overwrite yours), teamwork, organising a large class. **Rules:** every part says `partial`; same name, namespace and assembly.
- **Sealed:** can't be inherited (`string` is sealed; PHP `final`). **Why:** security, finished design, small speed gain.

### Polymorphism, virtual/override, hiding 🟢
`Employee e = new Doctor(); e.Salary();` runs Doctor's version **only** with `virtual` (parent) + `override` (child). With `new` or nothing, it's **hiding**: the variable type decides.

### Struct vs enum 🟢
| Struct | Enum |
|---|---|
| groups related data (fields, methods) | named **integer** constants |
| value type: copied on assignment | value type, first member = 0 |
| `struct Point { public int X, Y; }` | `enum Day { Sun, Mon, Tue }` |

---

## 3. Unit 2: .NET basics 🟠

### .NET architecture + design principles (2082 B5, 2078 B5)
```
C# source ──C# compiler──► MSIL + metadata (assembly .dll) ──CLR (JIT)──► native code ──► CPU
```
| Piece | Role |
|---|---|
| **CLR** | runs the code: JIT compiling, garbage collection, exceptions, security, threads |
| **CTS** | common data types for every .NET language |
| **CLS** | rules a language follows so others can use its code |
| **BCL/FCL** | the class library (`List<T>`, `File`, `Console`) |

**Design principles:** language independence/interoperability, portability (cross-platform), automatic memory management (GC), type safety and security, simple deployment (side-by-side versions), a rich class library.

### .NET Framework vs .NET Core (.NET) vs Mono (Model A3)
| | .NET Framework | .NET Core / .NET 5+ | Mono |
|---|---|---|---|
| Platform | Windows only | Windows, Linux, macOS | cross-platform |
| Source | mostly closed | open source | open source |
| Use | old desktop / Web Forms | modern web, cloud, containers | mobile (Xamarin), Unity games |

### .NET vs ASP.NET (2079 B8)
**.NET** is the whole platform (runtime + libraries + languages) for any kind of app. **ASP.NET (Core)** is the **web framework** built on top of .NET, for websites and APIs.

### Build, run, test, deploy with the CLI (2078 A2, 2079 B8) 🟠
```bash
dotnet new mvc -o MyApp        # create
dotnet restore                 # download NuGet packages (build does this too)
dotnet build                   # compile to IL (bin/Debug/...)
dotnet run                     # build + run (Kestrel starts)
dotnet new xunit -o MyApp.Tests && dotnet test     # test
dotnet publish -c Release -o ./publish             # deploy-ready output
```
**Testing:** xUnit; `[Fact]` = one test, `[Theory]` + `[InlineData]` = the same test with many inputs; **Arrange, Act, Assert**.

**Web Form purpose (2079 A1, part):** classic ASP.NET Web Forms built pages from server controls with event handlers (`Button_Click`) and ViewState, giving a drag-and-drop, desktop-like model for the web. Replaced by MVC/Razor Pages.

---

## 4. Unit 3: HTTP and ASP.NET Core 🟠

### MVC pattern (2081 B5, 2080 B4, 2079 B9)
> *MVC separates an app into the Model (data and rules), the View (UI) and the Controller (handles requests, connects the model and view).*

`Browser → routing → StudentController.Index() → asks the model (service) → return View(students) → Razor renders HTML → response.`
**Why:** separation of concerns, parallel development, testability, reusability, maintainability, control over HTML and URLs.

### HTTP messages (2078 B6, 2079 B9)
```
POST /Student/Create HTTP/1.1          ← request line: method URL version
Host: localhost:5004                   ← headers
Content-Type: application/x-www-form-urlencoded
                                       ← blank line
Name=Hari&Age=18                       ← body

HTTP/1.1 302 Found                     ← status line: version code reason
Location: /Student                     ← headers
                                       ← blank line
(body)
```
Status groups: 2xx success, 3xx redirect, 4xx client error, 5xx server error.

### Reading an HTTP response 🟢 (2082 B6)
`ReadAsStringAsync()`, `ReadAsByteArrayAsync()`, `ReadAsStreamAsync()`, `ReadFromJsonAsync<T>()` on `response.Content`, after `HttpClient.GetAsync(url)`.

---

## 5. Unit 4: MVC applications 🔴 (long question in 2081 and 2082)

### Controller + Razor (2081 A2, 2080 B5)
```csharp
public class StudentController : Controller          // name ends in "Controller", inherits Controller
{
    public IActionResult Index()                     // action = public method returning IActionResult
    {
        List<Student> students = _service.GetAll();
        return View(students);                       // Views/Student/Index.cshtml
    }
}
```
```html
@model List<Student>
@foreach (Student s in Model)
{
    <li>@s.Name (@s.Age)</li>
}
```
**Requirements for rendering HTML:** a controller action returning `View()`, a `.cshtml` file in `Views/<Controller>/`, `AddControllersWithViews()` + a route in `Program.cs`, and optionally a model (`@model`).

### DI and lifetimes 🟠
`AddTransient` (new every time) · `AddScoped` (one per request, e.g. `DbContext`) · `AddSingleton` (one for the app). Register in `Program.cs`, inject through the constructor. **Every** injected service must be registered.

### Tag helpers 🟠
Server-side code that looks like HTML attributes: `<input asp-for="Name" />` → `<input type="text" id="Name" name="Name" value="…" data-val-required="…">`. They provide HTML-friendly syntax, URLs from routing, strong typing, validation attributes, and the anti-forgery token.

### Routing 🟠
`{controller=Home}/{action=Index}/{id?}`: conventional routing. `[Route("api/students")]`, `[HttpGet("{id:int}")]`: attribute routing. Features: defaults, optional parameters, constraints, URL generation.

### Web API returning JSON 🟢 (Model A2)
```csharp
[ApiController]
[Route("api/products")]
public class ProductApiController : ControllerBase
{
    [HttpGet] public IActionResult GetAll() { return Ok(_service.GetAll()); }
    [HttpGet("{id}")] public IActionResult Get(int id) { Product? p = _service.GetById(id); if (p == null) return NotFound(); return Ok(p); }
    [HttpPost] public IActionResult Create([FromBody] Product p) { _service.Add(p); return CreatedAtAction(nameof(Get), new { id = p.Id }, p); }
    [HttpPut("{id}")] public IActionResult Update(int id, [FromBody] Product p) { /* update */ return NoContent(); }
    [HttpDelete("{id}")] public IActionResult Delete(int id) { /* remove */ return NoContent(); }
}
```

### Capturing Razor output 🟢 (2082 A2)
Render a view into a **string** (for email or PDF) instead of the response: set `ViewData.Model` → find the view with `ICompositeViewEngine.FindView` → render it into a `StringWriter` through a `ViewContext` and `RenderAsync` → `writer.ToString()`. Full code: Unit 4 notes §19.

### JSON extraction 🟢 (2082 B4)
```csharp
JsonSerializerOptions o = new JsonSerializerOptions();
o.PropertyNameCaseInsensitive = true;                     // "name" matches Name
Movie? m = JsonSerializer.Deserialize<Movie>(json, o);
Console.WriteLine(m!.Name + " " + m.Genre);
```

---

## 6. Unit 5: Databases 🔴 (every year; the long question in 2081 and 2082)

### ADO.NET components (Model B8, 2082 A3)
| Component | Role |
|---|---|
| `SqlConnection` | opens/closes the link to the DB using a connection string |
| `SqlCommand` | holds SQL + parameters; `ExecuteReader` (rows), `ExecuteNonQuery` (insert/update/delete, returns the row count), `ExecuteScalar` (one value) |
| `SqlDataReader` | reads rows **forward-only, read-only**, connection open (connected) |
| `SqlDataAdapter` | bridge between the DB and a DataSet: `Fill()` loads, `Update()` saves (disconnected) |
| `DataSet` / `DataTable` | in-memory copy of tables; works without a connection |

**Role of the adapter (2080 B6):** *bridge between the data source and a DataSet. `Fill()` opens the connection, runs the SELECT, loads the DataSet and closes it; `Update()` sends changed rows back. This enables the disconnected model.*

### ADO.NET program: read with a condition (2082 A3, 2079 B7)
```csharp
string cs = "Server=.;Database=Library;Trusted_Connection=True;TrustServerCertificate=True;";
SqlConnection con = new SqlConnection(cs);
con.Open();
SqlCommand cmd = new SqlCommand("SELECT * FROM BOOK WHERE PRICE > @price", con);
cmd.Parameters.AddWithValue("@price", 1000);
SqlDataReader dr = cmd.ExecuteReader();
while (dr.Read())
{
    Console.WriteLine(dr["ID"] + " " + dr["NAME"] + " " + dr["PRICE"]);
}
dr.Close();
con.Close();
```

### ADO.NET program: insert, then fetch one value (2081 A3)
```csharp
SqlCommand ins = new SqlCommand("INSERT INTO FACULTY (Course_Name, CourseID, No_of_Semester, fee) VALUES (@n, @id, @s, @f)", con);
ins.Parameters.AddWithValue("@n", "CSIT");
ins.Parameters.AddWithValue("@id", 1);
ins.Parameters.AddWithValue("@s", 8);
ins.Parameters.AddWithValue("@f", 500000);
int rows = ins.ExecuteNonQuery();

SqlCommand sel = new SqlCommand("SELECT fee FROM FACULTY WHERE Course_Name = @n", con);
sel.Parameters.AddWithValue("@n", "CSIT");
object fee = sel.ExecuteScalar();
Console.WriteLine("Fee of CSIT: " + fee);
```
(MySQL is fine too: `using MySql.Data.MySqlClient;` + `MySqlConnection`/`MySqlCommand`, and the rest is identical. Don't mix providers.)

### ORM + EF Core theory (2082 A3, 2081 A3, 2081 B11)
> *An ORM (Object-Relational Mapper) maps database tables to classes and rows to objects, so you work with C# objects and LINQ instead of SQL. EF Core is .NET's ORM.*

**Tasks of an ORM:** map tables↔classes, generate SQL from LINQ, track changes, manage relationships, migrations, parameterise queries (prevents SQL injection).

| ADO.NET | EF Core |
|---|---|
| you write SQL | you write LINQ / C# |
| returns rows (`dr["Name"]`) | returns objects (`student.Name`) |
| manual mapping | automatic mapping |
| fastest, full control | less code, faster development |
| no change tracking | change tracking + `SaveChanges()` |
| schema created by hand | migrations |

### Data model + DbContext (2078 B8)
```csharp
public class Bag                                    // DATA MODEL (entity) = one table
{
    public int ID { get; set; }                     // primary key by convention
    public string Brand { get; set; } = "";
    public decimal Price { get; set; }
    public DateTime Date { get; set; }
}

public class AppDbContext : DbContext               // DATA CONTEXT = the session with the DB
{
    public DbSet<Bag> Bags { get; set; }            // DbSet = the table

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlServer("Server=.;Database=Shop;Trusted_Connection=True;TrustServerCertificate=True;");
    }
}
```

### EF Core program with conditions (2080 A1: BAG)
```csharp
using (AppDbContext db = new AppDbContext())
{
    // set price 2000 for bags of 2022
    List<Bag> bags2022 = db.Bags.Where(b => b.Date.Year == 2022).ToList();
    foreach (Bag b in bags2022)
    {
        b.Price = 2000;
    }

    // delete bags of 1981
    List<Bag> old = db.Bags.Where(b => b.Date.Year == 1981).ToList();
    db.Bags.RemoveRange(old);

    db.SaveChanges();                               // runs the UPDATEs and DELETEs

    // show brands priced over 500
    List<string> brands = db.Bags.Where(b => b.Price > 500).Select(b => b.Brand).ToList();
    foreach (string brand in brands)
    {
        Console.WriteLine(brand);
    }
}
```

### EF Core insert (2078 A3)
```csharp
using (AppDbContext db = new AppDbContext())
{
    Employee e = new Employee();
    e.EmployeeId = 3;
    e.Name = "John";
    e.Salary = 12000;
    db.Employees.Add(e);
    db.SaveChanges();
}
```
(Because the Id is given, put `[DatabaseGenerated(DatabaseGeneratedOption.None)]` on `EmployeeId`.)

**Setup steps to mention:** install `Microsoft.EntityFrameworkCore.SqlServer` + `.Tools` → model class → DbContext → connection string → `AddDbContext` (scoped) → `dotnet ef migrations add Init` → `dotnet ef database update`.

---

## 7. Unit 6: State management 🔴 (every year)

- **Definition:** HTTP is stateless; state management keeps user data across requests.
- **Client-side:** cookies, query string, hidden field. **Server-side:** session, TempData, cache, `HttpContext.Items`.
- **Session:** data on the **server**; only the ID goes to the browser in a cookie. Setup: `AddDistributedMemoryCache()` → `AddSession()` → `app.UseSession()`. Use: `HttpContext.Session.SetString("user", "Ram")` / `GetString("user")`.
- **Cookie:** write on `Response.Cookies.Append("theme", "dark", options)` (with `Expires` = persistent), read from `Request.Cookies["theme"]`, `Delete("theme")`. Uses: login, session ID, preferences, cart, tracking.
- **TempData:** survives **one redirect** (until read); ViewData/ViewBag: current request only.
- **Cache:** shared by all users; `IMemoryCache.TryGetValue` / `Set` with expiry.

**The P1 → P2 program (2082 B7):**
```html
<a href="/Page/P2?name=Ram">Query string</a>
<form action="/Page/P2" method="post">
    <input type="hidden" name="name" value="Ram" />
    <button type="submit">Hidden field</button>
</form>
```
```csharp
[HttpGet] public IActionResult P2(string name) { return Content("Welcome " + name + " (query string)"); }
[HttpPost, ActionName("P2")] public IActionResult P2Post(string name) { return Content("Welcome " + name + " (hidden field)"); }
```

---

## 8. Unit 7: Client side 🔴 (every year)

### jQuery validation (2081 B7, 2082 B8, 2080 A2, 2079 A3)
```javascript
$(document).ready(function () {
    $("#frm").submit(function (e) {
        var ok = true;
        $(".error").text("");

        var name = $("#name").val().trim();
        if (name === "") { $("#eName").text("Name is required"); ok = false; }

        var pass = $("#pass").val();
        if (pass.length < 8) { $("#ePass").text("At least 8 characters"); ok = false; }

        var phone = $("#phone").val().trim();
        if (!/^\d{10}$/.test(phone)) { $("#ePhone").text("Phone must be 10 digits"); ok = false; }

        if (!ok) { e.preventDefault(); }
    });
});
```
**Checklist:** `#` on every id · `!` before `.test()` · `.ready` · `e.preventDefault()`.

**Why validate on the server too:** client checks can be bypassed (disable JS, DevTools, curl/Postman), so client validation = user experience and server validation = security.

### SPA (2082 B12, 2080 B12, 2079 B6)
> *One HTML page loaded once; JavaScript updates parts of it using JSON from an API, without full reloads (Gmail).*

Advantages: fast and app-like, less data, the API can be reused. Disadvantages: slow first load, SEO is harder, needs JS. Built with React/Angular + an ASP.NET Core Web API.

---

## 9. Unit 8: Security 🔴 (every year)

| Attack | Cause | Defence |
|---|---|---|
| **SQL injection** | input concatenated into SQL: `' OR '1'='1' --` | parameters (`@name`), EF Core, least privilege |
| **XSS** | user input output as HTML: `<script>` runs in other users' browsers | Razor `@` **encodes** (`<` → `&lt;`); never `Html.Raw` on user input; `HttpOnly` cookies |
| **CSRF** | another site's form posts to yours; the browser sends cookies automatically | anti-forgery token (added by `<form asp-…>`), `[ValidateAntiForgeryToken]`, `SameSite` |
| **Open redirect** | `Redirect(returnUrl)` to any site (phishing) | `Url.IsLocalUrl(returnUrl)` or `LocalRedirect(returnUrl)` |

**Vulnerable vs safe (2078 A2):**
```csharp
string sql = "SELECT * FROM Users WHERE Username = '" + user + "'";        // ❌
SqlCommand cmd = new SqlCommand("SELECT * FROM Users WHERE Username = @u", con);
cmd.Parameters.AddWithValue("@u", user);                                    // ✅
```

### Roles, claims, policies 🔴 (4 years running)
- **Authentication** = who you are (401). **Authorization** = what you may do (403).
- **Role** = a group (Admin). **Claim** = a fact about the user (Department = HR). **Policy** = a named rule built from roles, claims or custom logic.

```csharp
// assign (Identity)
await roleManager.CreateAsync(new IdentityRole("Admin"));
await userManager.AddToRoleAsync(user, "Admin");
await userManager.AddClaimAsync(user, new Claim("Department", "HR"));

// define policies (Program.cs)
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
    options.AddPolicy("HROnly", policy => policy.RequireClaim("Department", "HR"));
});

// use (2082 B12: admin can create, update, delete any article)
[Authorize(Roles = "Admin")]
public class ArticleController : Controller
{
    public IActionResult Create() { ... }
    public IActionResult Edit(int id) { ... }
    public IActionResult Delete(int id) { ... }
}
[Authorize(Policy = "HROnly")] public IActionResult Salary() { ... }
[AllowAnonymous] public IActionResult Index() { ... }      // opens one action
```

| Roles | Policies |
|---|---|
| group membership only | roles, claims or any custom logic |
| `[Authorize(Roles = "Admin")]` | `[Authorize(Policy = "HROnly")]` |
| repeated on every action | defined once in `Program.cs` |
| coarse | fine-grained, flexible |

---

## 10. Unit 9: Hosting and deployment 🟠

### Deployment steps (2081 B4, 2080 A3, 2078 B11)
1. `dotnet test`: make sure it works
2. `dotnet publish -c Release -o ./publish`: framework-dependent (small, needs the runtime) or self-contained (`-r linux-x64 --self-contained`, carries the runtime)
3. Copy the publish folder to the server
4. Host it:
   - **IIS:** install the **Hosting Bundle** (includes ANCM), add a site pointing to the folder, app pool = **No Managed Code**
   - **Linux:** install the runtime, run as a `systemd` service, **Nginx** as a reverse proxy to Kestrel
   - **Docker:** build an image and run a container
5. Configure (connection strings, environment = Production) and browse

### Kestrel + hosting models (2081 B8, 2079 A3, B5)
- **Kestrel:** ASP.NET Core's built-in, cross-platform, fast web server. In production it sits behind a **reverse proxy** (IIS/Nginx/Apache): browser → proxy → Kestrel → app.
- **In-process:** the app runs **inside** the IIS worker process (`w3wp.exe`); faster; IIS only.
- **Out-of-process:** IIS forwards requests to a **separate** `dotnet` process running Kestrel.

### Docker (2082 B11, 2079 B12, 2078 B4)
> *Containerisation packages an app with its runtime and dependencies into an image that runs the same everywhere. Dockerfile → image → container; images are stored in a registry (Docker Hub).*

```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet publish -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "MyApp.dll"]
```
`docker build -t myapp .` → `docker run -p 8080:8080 myapp`

| Virtual machine | Container |
|---|---|
| full guest OS on a hypervisor | shares the host OS kernel |
| GBs | MBs |
| boots in minutes | starts in seconds |
| strong isolation | process-level isolation |
| fewer per host | many per host |

---

## 11. Safe to skip (if time runs out)

Never asked in a real paper; the model paper at most. Know one sentence each:
- **ASP.NET Core Identity:** a membership system (users, passwords, roles) using `UserManager`, `SignInManager`, `RoleManager`, stored with EF Core.
- **Angular vs React:** Angular = full framework, TypeScript, two-way binding. React = UI library, JSX, virtual DOM, one-way data flow.
- **Azure publishing:** Visual Studio → Publish → Azure App Service (or `az webapp up`).
- **ANCM:** the IIS module that hosts ASP.NET Core apps (in-process) or forwards requests to Kestrel (out-of-process).
- **Abstract vs interface vs sealed:** abstract = shared code + abstract methods, one base; interface = contract, many allowed; sealed = can't be inherited.
- **Classic ASP / VBScript** (2076 paper): not on the current syllabus.
