# Unit 8: mock answers

Try [3-mock-questions.md](3-mock-questions.md) first.

## Q1. Work out the injected query (5 marks)

**(a)**

```sql
SELECT * FROM Users WHERE Name='admin'--' AND Pass=''
```

Everything after `--` is a comment, so the attacker logs in as admin without a password.

**(b)**

```sql
SELECT * FROM Users WHERE Name='x' AND Pass='' OR '1'='1'
```

`AND` runs before `OR`, so the condition is (false) OR true. All rows are returned, and the app usually logs in the first user.

**(c)**

```sql
SELECT * FROM Users WHERE Name=''; DROP TABLE Users;--' AND Pass=''
```

A second statement deletes the table, if the account has that right.

**Doubling quotes is not enough.** It does nothing for numeric input such as `WHERE Id = " + id`, where `1 OR 1=1` needs no quote. It is also easy to forget in one place. Parameters keep code and data separate, so use them everywhere.

---

## Q2. Is EF Core always safe? (5 marks)

| Line | Safe? | Reason |
| --- | --- | --- |
| a | Yes | LINQ values become parameters |
| b | **No** | Input is joined before EF sees the string |
| c | Yes | Interpolated values become parameters |
| d | Yes | `{0}` becomes a parameter |

**Sort column:** a column name cannot be a parameter, so use an allow-list.

```csharp
public class StudentQuery
{
    public IQueryable<Student> Sort(IQueryable<Student> q, string? column)
    {
        return column switch
        {
            "name" => q.OrderBy(s => s.Name),
            "fee"  => q.OrderBy(s => s.Fee),
            _      => q.OrderBy(s => s.Id)      // anything else
        };
    }
}
```

---

## Q3. XSS by context (5 marks)

| Line | Safe? | Reason |
| --- | --- | --- |
| 1 | Yes | HTML-encoded by Razor |
| 2 | **No** | Encoding is turned off |
| 3 | **No** | HTML encoding is the wrong kind inside JavaScript; a backslash, for example, can break the string |
| 4 | **No** | Encoding does not stop `javascript:alert(1)` |

**Fixes**

- 2: remove `Html.Raw`, or clean the HTML with a sanitizer library.
- 3: use a data attribute, `<div id="d" data-x="@Model.Input"></div>`, and read it with JavaScript. `@Json.Serialize(Model.Input)` without quotes also works.
- 4: accept only URLs that start with `http://` or `https://`.

**Types:** stored (saved in the database), reflected (from the URL or form straight into the response), DOM-based (created by JavaScript in the browser).

---

## Q4. Custom policy: minimum age (5 marks)

```csharp
public class MinAgeRequirement : IAuthorizationRequirement
{
    public int Age { get; }
    public MinAgeRequirement(int age) { Age = age; }
}

public class MinAgeHandler : AuthorizationHandler<MinAgeRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context, MinAgeRequirement requirement)
    {
        var claim = context.User.FindFirst(ClaimTypes.DateOfBirth);
        if (claim != null
            && DateTime.TryParse(claim.Value, out DateTime dob)
            && dob.AddYears(requirement.Age) <= DateTime.Today)
        {
            context.Succeed(requirement);
        }
        return Task.CompletedTask;
    }
}

public class MovieController : Controller
{
    [Authorize(Policy = "Adult")]
    public IActionResult Watch() { return Content("Enjoy"); }
}
```

```csharp
// Program.cs
builder.Services.AddSingleton<IAuthorizationHandler, MinAgeHandler>();
builder.Services.AddAuthorization(o =>
    o.AddPolicy("Adult", p => p.Requirements.Add(new MinAgeRequirement(18))));
```

A role is a fixed label. Someone would have to add each user to an "Adult" role on their birthday. A policy calculates the age at every request.

---

## Q5. Users can edit others' posts (5 marks)

The flaw is **broken access control**, also called an insecure direct object reference (IDOR). `[Authorize]` proves that the user is logged in, not that they own post 6.

```csharp
public class Post
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string OwnerId { get; set; } = "";
}
public class BlogContext : DbContext
{
    public BlogContext(DbContextOptions<BlogContext> o) : base(o) { }
    public DbSet<Post> Posts { get; set; }
}

[Authorize]
public class PostController : Controller
{
    private readonly BlogContext _db;
    public PostController(BlogContext db) { _db = db; }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Edit(int id, string title)
    {
        var post = _db.Posts.Find(id);
        if (post == null) return NotFound();

        string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (post.OwnerId != userId && !User.IsInRole("Admin"))
            return Forbid();                       // 403

        post.Title = title;
        _db.SaveChanges();
        return RedirectToAction("Index");
    }
}
```

The owner is read from the database and the user ID from the login. Neither comes from the form. Hiding the Edit button is not security.

---

## Q6. CSRF step by step (5 marks)

**Attack page**

```html
<h1>You won a prize!</h1>
<img src="https://bank.com/transfer?to=attacker&amount=5000" width="0" />
```

The browser loads the image and attaches the bank's cookie, so the bank sees a valid user.

**Defences**

- **POST only:** GET must not change data, so the image trick fails. A hidden auto-submitting form can still POST, so this is not enough alone.
- **Anti-forgery token:** the server puts a random token in its form and a matching one in a cookie. The attacker's site cannot read the token, so validation fails with 400.
- **`SameSite=Lax` or `Strict`:** the browser does not attach the cookie to POST requests from other sites.

**Header-based APIs:** the browser adds cookies by itself, but never adds an `Authorization: Bearer` header. Another site cannot add the user's token, because it cannot read it. If the token is kept in a cookie, the risk returns.

---

## Q7. Audit and repair this login (10 marks)

| Fault | Danger | Fix |
| --- | --- | --- |
| `[HttpGet]` with a password | Password in URL, history and logs | `[HttpPost]` and HTTPS |
| Joined SQL | SQL injection | Identity or parameters |
| Plain-text password | Exposed if the database leaks | Salted hash |
| User name in raw HTML | Reflected XSS | Razor view with encoding |
| Message reveals which users exist | User enumeration | One general message |
| Role in a plain cookie | User edits it to become Admin | Identity's encrypted cookie |
| `Redirect(returnUrl)` | Open redirect | `Url.IsLocalUrl` |
| No anti-forgery token | Login CSRF | `[ValidateAntiForgeryToken]` |
| No attempt limit | Password guessing | Account lockout |

```csharp
public class LoginModel
{
    [Required] public string User { get; set; } = "";
    [Required, DataType(DataType.Password)] public string Password { get; set; } = "";
    public string? ReturnUrl { get; set; }
}

public class SecureAccountController : Controller
{
    private readonly SignInManager<IdentityUser> _signIn;
    public SecureAccountController(SignInManager<IdentityUser> signIn) { _signIn = signIn; }

    [HttpGet]
    public IActionResult Login(string? returnUrl)
    {
        return View(new LoginModel { ReturnUrl = returnUrl });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginModel m)
    {
        if (!ModelState.IsValid) return View(m);
        var r = await _signIn.PasswordSignInAsync(m.User, m.Password,
                    isPersistent: false, lockoutOnFailure: true);
        if (!r.Succeeded)
        {
            ModelState.AddModelError("", "Invalid user name or password");
            return View(m);
        }
        if (Url.IsLocalUrl(m.ReturnUrl)) return Redirect(m.ReturnUrl!);
        return RedirectToAction("Index", "Home");
    }
}
```

**Marking guide:** six faults with fixes 5, safe code 5.

---

## Q8. Role, claim and policy in one system (10 marks)

```csharp
public static class Seeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var users = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();

        foreach (string r in new[] { "Admin", "Teacher", "Student" })
            if (!await roles.RoleExistsAsync(r))
                await roles.CreateAsync(new IdentityRole(r));

        if (await users.FindByNameAsync("hari") == null)
        {
            var hari = new IdentityUser { UserName = "hari", Email = "hari@college.edu.np" };
            var result = await users.CreateAsync(hari, "Hari@1234");
            if (result.Succeeded)
            {
                await users.AddToRoleAsync(hari, "Teacher");
                await users.AddClaimAsync(hari, new Claim("Department", "CSIT"));
            }
        }
    }
}

[Authorize]                                        // all actions need login
public class MarksController : Controller
{
    public IActionResult View(int id) { return Content("Marks of " + id); }

    [Authorize(Policy = "CanAddMarks")]
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Add(string department, int studentId, int marks)
    {
        if (!User.IsInRole("Admin") && !User.HasClaim("Department", department))
            return Forbid();
        return RedirectToAction("View", new { id = studentId });
    }

    [Authorize(Roles = "Admin")]
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Delete(int id) { return RedirectToAction("View", new { id }); }
}
```

```csharp
// Program.cs
builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddAuthorization(o =>
    o.AddPolicy("CanAddMarks", p => p.RequireAssertion(c =>
        c.User.IsInRole("Admin") ||
        (c.User.IsInRole("Teacher") && c.User.HasClaim(x => x.Type == "Department")))));

var app = builder.Build();
await Seeder.SeedAsync(app.Services);
app.UseAuthentication();
app.UseAuthorization();
```

- **Role** gives the broad group: Admin, Teacher or Student.
- **Claim** gives the detail: the teacher's department.
- **Policy** joins both in one named rule.
- The last check compares the claim with the department being edited. In a real app, read that department from the student's database record, not from the form.

**Marking guide:** Identity setup 2, seeding and claim 3, policy 2, controller 3.
