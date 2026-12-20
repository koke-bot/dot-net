# Long questions only (Section A): what has come, what will come, what to write

Section A = **3 long questions, attempt 2**, about **10 marks each** (20 of 60). This file covers only the long questions: every one asked since 2078, the pattern, the **programs you must be able to write**, and a full answer for each kind.

For the short questions, use the [per-unit exam answers](exam-answers/unit-1.md).

---

## 1. Every long question asked (2078–2082 + model)

| Paper | Question (parts) | Units | Program asked? |
|---|---|---|---|
| **2082 A1** | Lambda: define, expression vs statement. **Program: read a file asynchronously.** Benefits of async/await | 1 | ✅ async file read |
| **2082 A2** | Process to **capture Razor output**. Features that generate HTML dynamically and separate concerns | 4 | ✅ capture view to string |
| **2082 A3** | Why ORM. ADO.NET components. **Function: books with price > 1000** from BOOK(ID, NAME, PRICE) | 5 | ✅ ADO.NET SELECT |
| **2081 A1** | Collection vs generics. Named vs positional attribute parameters. **Custom exception** when subject ≠ "C#" | 1 | ✅ custom exception |
| **2081 A2** | How to **create a controller**, with example. **Rendering HTML with Razor**, with a scenario | 4 | ✅ controller + view |
| **2081 A3** | Advantages of EF over ADO.NET. **IOST / FACULTY: insert, then show the fee of CSIT** | 5 | ✅ ADO.NET INSERT + SELECT |
| **2080 A1** | **Caching** client info and uses. **EF Core on BAG**: price 2000 for 2022, delete 1981, brands > 500 | 6, 5 | ✅ EF Core |
| **2080 A2** | Managing state on stateless HTTP. **Form validation with jQuery** | 6, 7 | ✅ jQuery validation |
| **2080 A3** | Need for **partial and sealed** classes. Delegates ↔ events. **Steps to deploy** | 1, 9 | (small snippets) |
| **2079 A1** | Purpose of a **web form**. **Program showing collections and generics** | 2, 1 | ✅ generics |
| **2079 A2** | Uses of **cookies**. Vulnerabilities in web apps. **XSS attack case** | 6, 8 | (snippets) |
| **2079 A3** | Two **hosting models**. **jQuery validation for a Library Management System** form | 9, 7 | ✅ jQuery validation |
| **2078 A1** | **Struct vs enum**. Why handle exceptions. **Custom exception** example | 1 | ✅ custom exception |
| **2078 A2** | **Build, run, deploy** .NET Core apps. **Program showing SQL injection** | 2, 9, 8 | ✅ SQL injection |
| **2078 A3** | Advantages of **stateless HTTP**. **EF method to insert (3, "John", 12000) into Employee** | 6, 5 | ✅ EF insert |
| Model A1 | Abstract class vs interface vs sealed, when to use each, **with a program** | 1 | ✅ |
| Model A2 | **Action result types**. **API controller for Product with GET, POST, PUT, DELETE** returning JSON | 4 | ✅ Web API |
| Model A3 | .NET vs .NET Core vs Mono. Compilation with CLI, MSIL, CLR. Hosting with IIS, Nginx, Kestrel, Docker | 2, 9 | (Dockerfile) |

**Every real long question (15 of 15) has included a program or code.** Theory alone won't get full marks.

---

## 2. The pattern, and what to expect in 2083

| Slot | 2078 | 2079 | 2080 | 2081 | 2082 |
|---|---|---|---|---|---|
| A1 | C# | Web Forms + C# | State + **DB** | C# | C# |
| A2 | Deploy + **security** | State + **security** | State + **jQuery** | **MVC** | **MVC** |
| A3 | State + **DB** | Hosting + **jQuery** | C# + deploy | **DB** | **DB** |

**Prediction for 2083** (the last two papers used the same layout):
- **A1 = C# (Unit 1):** lambda / generics / custom exception / async / delegates / partial-sealed, with **one program**
- **A2 = MVC (Unit 4):** controller + Razor, Web API, DI, or capturing output, possibly mixed with state (Unit 6) or jQuery (Unit 7)
- **A3 = Database (Unit 5):** ORM/EF theory + an **ADO.NET or EF Core program**

**Your strategy:** be ready for **A3 (DB)** and **A1 (C#)**, which are your strongest after tonight, and keep **A2 (MVC)** as the backup. If a mixed question appears (state + jQuery, cookies + XSS), the jQuery and attack answers below cover it.

---

## 3. The programs you must not miss (ranked)

| # | Program | Asked in long questions | Section |
|---|---|---|---|
| 1 | **ADO.NET: SELECT with WHERE / INSERT / fetch one value** | 2082, 2081 (+ short 2079) | §4.1 |
| 2 | **EF Core: model + DbContext + insert / update / delete / where** | 2080, 2078 | §4.2 |
| 3 | **Custom exception** | 2081, 2078 | §4.3 |
| 4 | **Generics program** (`List<T>` + your own `Box<T>`) | 2079 (+ short 2080) | §4.4 |
| 5 | **jQuery form validation** | 2080, 2079 | §4.5 |
| 6 | **Async file read + lambda** | 2082 | §4.6 |
| 7 | **Controller + Razor view** | 2081 | §4.7 |
| 8 | **SQL injection: vulnerable vs safe** | 2078 | §4.8 |
| 9 | Web API CRUD (Product) | model | §4.9 |
| 10 | Capture Razor output | 2082 | §4.10 |

---

## 4. Full answers, by kind of long question

**How to lay out a 10-mark answer:** split it into its parts with headings → each theory part: **definition + table + 3–5 points** → program with **comments** → **expected output** → 2-line conclusion. About 30 minutes each.

---

### 4.1 Database long question (A3 in 2081 and 2082) 🔴

**Theory parts that come with it:** why ORM / EF vs ADO.NET / ADO.NET components (all in §5).

**2082 A3, the function:**
```csharp
using Microsoft.Data.SqlClient;

public static void GetCostlyBooks()
{
    string cs = "Server=.;Database=Library;Trusted_Connection=True;TrustServerCertificate=True;";
    SqlConnection con = new SqlConnection(cs);
    con.Open();                                                         // open the connection

    SqlCommand cmd = new SqlCommand("SELECT ID, NAME, PRICE FROM BOOK WHERE PRICE > @price", con);
    cmd.Parameters.AddWithValue("@price", 1000);                        // parameter: prevents SQL injection

    SqlDataReader dr = cmd.ExecuteReader();                             // run the SELECT
    while (dr.Read())                                                   // read row by row
    {
        Console.WriteLine(dr["ID"] + "  " + dr["NAME"] + "  " + dr["PRICE"]);
    }
    dr.Close();
    con.Close();                                                        // always close
}
```

**2081 A3, insert then show one value:**
```csharp
string cs = "Server=.;Database=IOST;Trusted_Connection=True;TrustServerCertificate=True;";
SqlConnection con = new SqlConnection(cs);
con.Open();

SqlCommand ins = new SqlCommand(
    "INSERT INTO FACULTY (Course_Name, CourseID, No_of_Semester, fee) VALUES (@name, @id, @sem, @fee)", con);
ins.Parameters.AddWithValue("@name", "CSIT");
ins.Parameters.AddWithValue("@id", 1);
ins.Parameters.AddWithValue("@sem", 8);
ins.Parameters.AddWithValue("@fee", 500000);
int rows = ins.ExecuteNonQuery();                                       // INSERT → number of rows
Console.WriteLine(rows + " record inserted");

SqlCommand sel = new SqlCommand("SELECT fee FROM FACULTY WHERE Course_Name = @name", con);
sel.Parameters.AddWithValue("@name", "CSIT");
object fee = sel.ExecuteScalar();                                       // one value
Console.WriteLine("Fee of CSIT: " + fee);

con.Close();
```
Output: `1 record inserted` / `Fee of CSIT: 500000`

**Rename recipe:** only the table, the columns and the condition change from paper to paper.

---

### 4.2 EF Core program (2080 A1, 2078 A3) 🔴

```csharp
using Microsoft.EntityFrameworkCore;

public class Bag                                            // DATA MODEL = table
{
    public int ID { get; set; }
    public string Brand { get; set; } = "";
    public decimal Price { get; set; }
    public DateTime Date { get; set; }
}

public class AppDbContext : DbContext                       // DATA CONTEXT = session with the DB
{
    public DbSet<Bag> Bags { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlServer("Server=.;Database=Shop;Trusted_Connection=True;TrustServerCertificate=True;");
    }
}

public static void ManageBags()
{
    using (AppDbContext db = new AppDbContext())
    {
        // set price 2000 for bags of 2022
        List<Bag> bags2022 = db.Bags.Where(b => b.Date.Year == 2022).ToList();
        foreach (Bag b in bags2022)
        {
            b.Price = 2000;
        }

        // delete bags of 1981
        List<Bag> bags1981 = db.Bags.Where(b => b.Date.Year == 1981).ToList();
        db.Bags.RemoveRange(bags1981);

        db.SaveChanges();                                   // sends all UPDATEs and DELETEs

        // show brands with price over 500
        List<string> brands = db.Bags.Where(b => b.Price > 500).Select(b => b.Brand).ToList();
        foreach (string brand in brands)
        {
            Console.WriteLine(brand);
        }
    }
}
```

**2078 A3 insert** (same model + context pattern):
```csharp
public class Employee
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]       // we give the Id (3) ourselves
    public int EmployeeId { get; set; }
    public string Name { get; set; } = "";
    public decimal Salary { get; set; }
}
// in the context: public DbSet<Employee> Employees { get; set; }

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
**Setup line to add:** install `Microsoft.EntityFrameworkCore.SqlServer`, then `dotnet ef migrations add Init` and `dotnet ef database update`.

---

### 4.3 Custom exception (2081 A1, 2078 A1) 🔴

```csharp
public class InvalidSubjectException : Exception              // 1. inherit Exception
{
    public InvalidSubjectException(string message) : base(message)   // 2. pass the message to base
    {
    }
}

class Program
{
    static void CheckSubject(string subject)
    {
        if (subject != "C#")
        {
            throw new InvalidSubjectException("Invalid subject: " + subject + ". Only C# is allowed.");   // 3. throw
        }
        Console.WriteLine("Subject accepted");
    }

    static void Main()
    {
        try
        {
            CheckSubject("Java");
        }
        catch (InvalidSubjectException ex)                    // 4. catch your own type
        {
            Console.WriteLine("Error: " + ex.Message);
        }
        finally
        {
            Console.WriteLine("Check complete");              // always runs (cleanup)
        }
    }
}
```
Output: `Error: Invalid subject: Java. Only C# is allowed.` / `Check complete`

**Why handle exceptions (2078 A1):** prevents the program from crashing, shows a friendly message instead of a stack trace, releases resources in `finally` (closing files and connections), separates error-handling code from normal logic, and lets you log the error.

---

### 4.4 Collections and generics (2081 A1, 2079 A1) 🔴

| Non-generic (`ArrayList`) | Generic (`List<T>`) |
|---|---|
| stores `object` | stores exactly `T` |
| errors at run time (`InvalidCastException`) | errors at compile time |
| boxing for value types: slow | no boxing: fast |
| casting needed | no casting |
| `System.Collections` | `System.Collections.Generic` |

```csharp
using System.Collections;
using System.Collections.Generic;

// non-generic: anything goes in, casting comes out
ArrayList list = new ArrayList();
list.Add(10);
list.Add("ten");                               // compiles, but...
// int x = (int)list[1];                       // ...InvalidCastException at run time

// generic collections
List<int> marks = new List<int>();
marks.Add(80);
marks.Add(95);
// marks.Add("ten");                           // compile error: type-safe

Dictionary<string, int> ages = new Dictionary<string, int>();
ages.Add("Ram", 20);

// your own generic class: member variable, constructor, property, method
public class Box<T>
{
    private T _item;                           // member variable
    public Box(T item) { _item = item; }       // constructor
    public T Item { get { return _item; } }    // property
    public void Show() { Console.WriteLine("Box holds: " + _item); }   // method
}

Box<int> b1 = new Box<int>(5);
Box<string> b2 = new Box<string>("Ram");
b1.Show();                                     // Box holds: 5
b2.Show();                                     // Box holds: Ram
```

**Attribute parameters (the 2081 A1 middle part):** `[StringLength(50, MinimumLength = 2)]`: **50 = positional** (constructor argument, required, comes first); **MinimumLength = named** (public property, optional, written `Name = value`, comes after).

---

### 4.5 jQuery form validation (2080 A2, 2079 A3) 🔴

```html
<form id="frm" method="post">
    Name: <input type="text" id="name" /> <span class="error" id="eName"></span><br />
    Email: <input type="text" id="email" /> <span class="error" id="eEmail"></span><br />
    Phone: <input type="text" id="phone" /> <span class="error" id="ePhone"></span><br />
    <button type="submit">Submit</button>
</form>

<script src="https://code.jquery.com/jquery-3.7.1.min.js"></script>
<script>
$(document).ready(function () {
    $("#frm").submit(function (e) {
        var ok = true;
        $(".error").text("");                                      // clear old messages

        var name = $("#name").val().trim();
        if (name === "") {
            $("#eName").text("Name is required");
            ok = false;
        }

        var email = $("#email").val().trim();
        if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email)) {
            $("#eEmail").text("Enter a valid email");
            ok = false;
        }

        var phone = $("#phone").val().trim();
        if (!/^\d{10}$/.test(phone)) {
            $("#ePhone").text("Phone must be exactly 10 digits");
            ok = false;
        }

        if (!ok) {
            e.preventDefault();                                    // stop the submit
        }
    });
});
</script>
```
**Library Management System (2079 A3):** use the same script with fields such as Student ID (`/^\d+$/`), Name, Email, Phone, Book ID.
**Checklist:** `#` on ids · `!` before `.test()` · `.ready` · `e.preventDefault()`.
**Add one line:** *client validation gives instant feedback, but the server must validate again (`[Required]`, `ModelState.IsValid`) because client checks can be bypassed.*

**Usually paired with (2080 A2), managing state:** HTTP is stateless → client-side (cookies, query string, hidden field) and server-side (session, TempData, cache). Session: data on the server, ID in a cookie; `AddDistributedMemoryCache()` → `AddSession()` → `app.UseSession()`; `HttpContext.Session.SetString("user", "Ram")`.

---

### 4.6 Lambda + async file read (2082 A1) 🔴

**Lambda:** *an anonymous function written with `=>`, used to create delegates and LINQ conditions inline.*

| Expression lambda | Statement lambda |
|---|---|
| one expression, implicit return | a `{ }` block, explicit `return` |
| `Func<int, int> square = x => x * x;` | `Func<int, int, int> add = (a, b) => { int s = a + b; return s; };` |

```csharp
List<int> evens = numbers.Where(n => n % 2 == 0).ToList();     // the usual use: LINQ
```

**Program: read a file asynchronously:**
```csharp
using System.IO;
using System.Threading.Tasks;

class Program
{
    static async Task<string> ReadFileAsync(string path)
    {
        string content = await File.ReadAllTextAsync(path);    // thread is free while the disk reads
        return content;
    }

    static async Task Main()
    {
        Console.WriteLine("Reading file...");
        string text = await ReadFileAsync("data.txt");
        Console.WriteLine(text);
        Console.WriteLine("Done");
    }
}
```
**Benefits of async/await:**
1. **Non-blocking:** the thread isn't stuck waiting for I/O (disk, network, database)
2. **Scalability:** a web server serves **more requests** with the same threads
3. **Responsive UI:** desktop apps don't freeze
4. **Readable:** looks like normal sequential code (no callbacks)
5. Built-in exception handling with `try/catch` around `await`

---

### 4.7 Controller + Razor (2081 A2) 🟠

**Creating a controller:** a class in `Controllers/` whose name ends in **Controller**, inheriting **`Controller`**; each **public method** is an **action** returning `IActionResult`.

```csharp
public class StudentController : Controller
{
    public IActionResult Index()
    {
        List<Student> students = new List<Student>();
        students.Add(new Student { Id = 1, Name = "Ram", Age = 19 });
        students.Add(new Student { Id = 2, Name = "Sita", Age = 17 });
        return View(students);                       // → Views/Student/Index.cshtml
    }
}
```
```html
@* Views/Student/Index.cshtml *@
@model List<Student>
<h2>Students</h2>
<ul>
@foreach (Student s in Model)
{
    <li>@s.Name (@s.Age)</li>
}
</ul>
@if (Model.Count == 0)
{
    <p>No students yet</p>
}
```
**Flow:** `GET /Student/Index` → routing `{controller}/{action}/{id?}` → `StudentController.Index()` → `View(students)` → Razor renders HTML → response.
**Razor:** `@` switches to C# (`@Model`, `@if`, `@foreach`); output is HTML-encoded (safe against XSS).
**Requirements for rendering HTML:** `AddControllersWithViews()` + `MapControllerRoute` in `Program.cs`, an action returning `View()`, a `.cshtml` file in `Views/<Controller>/`, optionally `@model`, and the layout through `_ViewStart`.

---

### 4.8 SQL injection program (2078 A2) 🔴

```csharp
// ❌ VULNERABLE: input concatenated into SQL
string sql = "SELECT * FROM Users WHERE Username = '" + username + "' AND Password = '" + password + "'";
SqlCommand cmd = new SqlCommand(sql, con);
```
Attacker types username `' OR '1'='1' --` →
```sql
SELECT * FROM Users WHERE Username = '' OR '1'='1' --' AND Password = '...'
```
`'1'='1'` is always true and `--` comments out the password check, so the login is bypassed.

```csharp
// ✅ SAFE: parameterised query
SqlCommand cmd = new SqlCommand("SELECT * FROM Users WHERE Username = @u AND Password = @p", con);
cmd.Parameters.AddWithValue("@u", username);
cmd.Parameters.AddWithValue("@p", password);
```
**Other defences:** EF Core/LINQ, input validation, least-privilege DB account, no raw DB errors shown to users, stored procedures.

**Usually paired with build, run, deploy:** `dotnet new` → `restore` → `build` → `run` → `test` → `publish -c Release -o ./publish` → host on IIS (Hosting Bundle, app pool "No Managed Code") / Linux (systemd + Nginx reverse proxy) / Docker.

**XSS case (2079 A2):** a user saves `<script>…document.cookie…</script>` as a comment; if it's output as raw HTML, it runs in every visitor's browser and steals cookies. Razor's `@` **encodes** it (`<` → `&lt;`), so it's shown as text; never use `Html.Raw` on user input; `HttpOnly` cookies.

---

### 4.9 Web API CRUD + action result types (Model A2) 🟢

| Action result | Helper | Use |
|---|---|---|
| `ViewResult` | `View()` | render a Razor view |
| `ContentResult` | `Content("text")` | plain text |
| `JsonResult` | `Json(obj)` | JSON |
| `RedirectToActionResult` | `RedirectToAction("Index")` | redirect (302) |
| `OkObjectResult` | `Ok(obj)` | 200 + data |
| `NotFoundResult` | `NotFound()` | 404 |
| `BadRequestResult` | `BadRequest()` | 400 |
| `CreatedAtActionResult` | `CreatedAtAction(...)` | 201 + location |
| `NoContentResult` | `NoContent()` | 204 |
| `FileResult` | `File(bytes, "application/pdf")` | download |

```csharp
[ApiController]
[Route("api/products")]
public class ProductController : ControllerBase
{
    private static List<Product> products = new List<Product>();

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(products);                                   // 200 + JSON list
    }

    [HttpGet("{id}")]
    public IActionResult Get(int id)
    {
        Product? p = products.Find(x => x.Id == id);
        if (p == null) return NotFound();                      // 404
        return Ok(p);
    }

    [HttpPost]
    public IActionResult Create([FromBody] Product p)
    {
        products.Add(p);
        return CreatedAtAction(nameof(Get), new { id = p.Id }, p);   // 201
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] Product p)
    {
        Product? existing = products.Find(x => x.Id == id);
        if (existing == null) return NotFound();
        existing.Name = p.Name;
        existing.Price = p.Price;
        return NoContent();                                    // 204
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        Product? existing = products.Find(x => x.Id == id);
        if (existing == null) return NotFound();
        products.Remove(existing);
        return NoContent();
    }
}
```

---

### 4.10 Capturing Razor output (2082 A2) 🟢

**Meaning:** render a view into a **string** instead of the response, for an email body, a PDF or a saved file.

**The 4 steps:** (1) set `ViewData.Model` → (2) find the view with `ICompositeViewEngine.FindView` → (3) render it into a `StringWriter` through a `ViewContext` with `RenderAsync` → (4) `writer.ToString()`.

```csharp
private async Task<string> RenderViewToStringAsync(string viewName, object model)
{
    ViewData.Model = model;                                                     // 1
    ViewEngineResult result = _viewEngine.FindView(ControllerContext, viewName, false);   // 2
    using (StringWriter writer = new StringWriter())
    {
        ViewContext ctx = new ViewContext(ControllerContext, result.View, ViewData,
                                          TempData, writer, new HtmlHelperOptions());
        await result.View.RenderAsync(ctx);                                     // 3
        return writer.ToString();                                               // 4
    }
}
```
(`_viewEngine` is an `ICompositeViewEngine` injected through the constructor.)

**Features that generate HTML dynamically and separate concerns:** the MVC pattern, Razor views (`@foreach`, `@if`), strongly typed views (`@model`), layouts + `_ViewStart`, sections, partial views, view components, tag helpers, `_ViewImports`.

---

### 4.11 The C# theory halves (2080 A3, 2078 A1, Model A1) 🟠

**Partial + sealed (2080 A3):** *partial* = one class split across files with `partial`, joined by the compiler (generated code + your code, teamwork, large classes; same name, namespace and assembly; every part says `partial`). *sealed* = can't be inherited (security, finished design; `string` is sealed).

**Delegates ↔ events (2080 A3):** a delegate is a type-safe reference to a method; an event is built on a delegate but outside code can only `+=` / `-=`, and only the owning class raises it (publisher–subscriber).
```csharp
public class Admin
{
    public event EventHandler? OnUpload;
    public void Upload()
    {
        if (OnUpload != null) OnUpload.Invoke(this, EventArgs.Empty);   // only Admin can raise it
    }
}
admin.OnUpload += (sender, e) => Console.WriteLine("Notified");       // subscriber
```

**Struct vs enum (2078 A1):**

| Struct | Enum |
|---|---|
| groups related data (fields, methods, constructor) | named integer constants |
| value type: copied on assignment | value type, first member = 0 |
| `struct Point { public int X; public int Y; }` | `enum Day { Sun, Mon, Tue }` → `(int)Day.Mon` = 1 |

**Abstract vs interface vs sealed (Model A1):** abstract = shared code + abstract methods, one base, can't `new`; interface = contract, many allowed; sealed = can't be inherited. Program: `interface IPayable { double Pay(); }`, `abstract class Employee : IPayable { public abstract double Pay(); }`, `sealed class Doctor : Employee { public override double Pay() { return 100000; } }`.

---

## 5. Theory parts that come with the programs (learn these tables)

**ADO.NET components (2082 A3):**

| Component | Role |
|---|---|
| `SqlConnection` | opens/closes the link to the database |
| `SqlCommand` | holds SQL + parameters, executes it (`ExecuteReader` / `ExecuteNonQuery` / `ExecuteScalar`) |
| `SqlDataReader` | forward-only, read-only rows; connected |
| `SqlDataAdapter` | bridge to a DataSet: `Fill()` / `Update()`; disconnected |
| `DataSet` | in-memory tables, no open connection needed |

**Why ORM (2082 A3):** maps tables ↔ classes and rows ↔ objects; no SQL strings; compile-time checking; automatic parameters (no SQL injection); change tracking + `SaveChanges()`; migrations; switch database with one line.

**EF vs ADO.NET (2081 A3):**

| ADO.NET | EF Core |
|---|---|
| SQL by hand | LINQ, SQL generated |
| rows (`dr["fee"]`) | objects (`f.Fee`) |
| more code | less code |
| errors at run time | checked by the compiler |
| manual parameters | automatic |
| schema by hand | migrations |
| no change tracking | `SaveChanges()` |

**Caching (2080 A1):** *stores frequently used data in memory so later requests reuse it; shared by all users.* `IMemoryCache` with `TryGetValue` / `Set` + expiry; client-side caching with `[ResponseCache(Duration = 60)]` → `Cache-Control: max-age=60`. Uses: faster pages, less DB load, scalability.

**Stateless HTTP advantages (2078 A3):** simple server, scales (any server can answer), fault tolerant, less memory, easy caching.

**Cookies uses (2079 A2):** login, session ID, preferences (theme, language), remember me, guest cart, tracking. Set: `Response.Cookies.Append("theme", "dark", options)`; read: `Request.Cookies["theme"]`.

**Hosting models (2079 A3):** in-process = inside IIS's `w3wp.exe`, faster, the default; out-of-process = separate `dotnet` process on Kestrel, IIS as reverse proxy.

**Web form purpose (2079 A1):** event-driven pages with server controls and ViewState, like desktop programming (`Button_Click`); replaced by MVC.

---

## 6. Exam-day checklist for Section A

- [ ] Read all three; pick the two where you can **write the program** fully
- [ ] Number the parts (a), (b), (c) exactly as asked
- [ ] Every theory part: **definition → table → points**
- [ ] Every program: `using` lines, **comments**, `Open()`/`Close()`, **parameters**, expected **output**
- [ ] Don't mix `Sql…` and `MySql…`; jQuery: `#`, `!`, `.ready`, `preventDefault`
- [ ] About 30 minutes per long question; leave 5 minutes to re-read the code
