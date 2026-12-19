# Unit 3: hands-on notes (what we learned)

Unit 3 was learned through the same `learning` project as Unit 4 (`/var/www/html/sixth_sem/dot_net/learning`). This file collects the **HTTP and ASP.NET Core** ideas from those lessons, with examples taken from the app. Full theory: [1-guide.md](1-guide.md) and [6-deep-dive.md](6-deep-dive.md).

**Marks:** ✅ must know · 👍 should know · 🙂 good to know · ⏭️ beyond the exam.

## Contents

1. [HTTP: request and response messages](#1-http-request-and-response-messages) ✅
2. [Methods, safe and idempotent](#2-methods-safe-and-idempotent) 👍
3. [Status codes we actually saw](#3-status-codes-we-actually-saw) ✅
4. [The MVC pattern, using our app](#4-the-mvc-pattern-using-our-app) ✅
5. [ASP.NET Core architecture and the pipeline](#5-aspnet-core-architecture-and-the-pipeline) ✅
6. [Four ways to read an HTTP response](#6-four-ways-to-read-an-http-response) ✅
7. [ASP.NET Core vs PHP: what stays in memory](#7-aspnet-core-vs-php-what-stays-in-memory) 👍
8. [Past questions, year by year](#8-past-questions-year-by-year)
9. [Hard mock questions (with answers)](#9-hard-mock-questions)

**Part 2: remaining topics (to be discussed)**

10. [Middleware in depth: `app.Use`, middleware classes, short-circuiting, order](#10-middleware-in-depth-) 👍
11. [Project structure and conventions](#11-project-structure-and-conventions-) 👍
12. [ASP.NET Web Forms vs ASP.NET MVC](#12-aspnet-web-forms-vs-aspnet-mvc-) 👍
13. [Common web application architectures](#13-common-web-application-architectures-) 👍
14. [`HttpClient`: sending requests and handling responses](#14-httpclient-sending-requests-and-handling-responses-) 👍

---

## 1. HTTP: request and response messages

> **Exam:** ✅ 2078 B6, 2079 B9.

**HTTP (HyperText Transfer Protocol)** is an application-layer, **stateless**, request/response protocol between a client (browser) and a web server. Each request is independent: the server doesn't remember the previous one. (That's why Unit 6, state management, exists.)

**Request** = request line + headers + blank line + optional body. This is what your Create form sent:

```http
POST /Student/Create HTTP/1.1
Host: localhost:5004
Content-Type: application/x-www-form-urlencoded
Content-Length: 87

Name=Hari&Age=18&__RequestVerificationToken=CfDJ8...
```

**Response** = status line + headers + blank line + body. This is what your Create action sent back (PRG):

```http
HTTP/1.1 302 Found
Location: /Student/Index
Content-Length: 0
```

and then, for the browser's follow-up GET:

```http
HTTP/1.1 200 OK
Content-Type: text/html; charset=utf-8

<h1>Students List:</h1> <table>...
```

**See it yourself:** DevTools → Network → click a request → Headers / Payload / Response.

---

## 2. Methods, safe and idempotent

> **Exam:** 👍 appears inside many answers; idempotency is a favourite mock question.

| Method | Use | Body | Safe | Idempotent | In our app |
|---|---|---|---|---|---|
| GET | read | no | ✅ | ✅ | Index, Details, showing forms |
| POST | create / change | yes | ❌ | ❌ | Create, Edit, Delete submits |
| PUT | replace the whole item | yes | ❌ | ✅ | Web API only |
| PATCH | change some fields | yes | ❌ | not guaranteed | Web API only |
| DELETE | remove | usually no | ❌ | ✅ | Web API only |

- **Safe:** doesn't change anything on the server.
- **Idempotent:** sending it twice has the same effect as sending it once. Creating twice gives two students (POST ❌); deleting Id 21 twice still leaves it deleted (DELETE ✅).
- **HTML forms only send GET or POST.** That's why our MVC Edit/Delete use POST.
- **Never change data with a GET** (no delete links). Browsers prefetch links, crawlers follow them, and a link can be triggered from another site.
- **F5 repeats the last request.** After a POST, that re-submits the form, which is why we use Post/Redirect/Get (Unit 4 notes §9).

**PUT vs PATCH:** PUT replaces everything, so to change only the age you still send the name. PATCH sends only what changes.

---

## 3. Status codes we actually saw

| Code | Meaning | When it happened in our app |
|---|---|---|
| **200 OK** | success, body included | every normal page |
| **302 Found** | redirect, go to `Location` | `RedirectToAction("Index")` after Create/Edit/Delete |
| **404 Not Found** | no such resource | `NotFound()` for an unknown id; `/Student` before Index existed |
| **405 Method Not Allowed** | URL exists, method doesn't | a link (GET) to `[HttpPost] Delete` |
| **400 Bad Request** | invalid request | (Web API with `[ApiController]` and invalid data) |
| **500 Internal Server Error** | an exception in your code | e.g. a null reference |

**Classes:** 1xx informational · 2xx success · 3xx redirection · 4xx client error · 5xx server error.

---

## 4. The MVC pattern, using our app

> **Exam:** ✅ 2079 B9, 2080 B4, 2081 B5: asked **three years running**.

| Part | Job | In our app |
|---|---|---|
| **Model** | data and business rules (including validation) | `Student` with `[Required]`, `[Range]`; `StudentService` |
| **View** | the HTML the user sees | `Index.cshtml`, `Create.cshtml`, `Edit.cshtml` |
| **Controller** | handles the request, uses the model, picks the view | `StudentController` |

**Flow:** browser request → routing picks `StudentController.Index` → the controller gets the list from the service (model) → `return View(list)` → Razor renders HTML → response.

```
Browser ──request──► Routing ──► Controller ──uses──► Model
   ▲                                │
   └──────── HTML ◄── View ◄────────┘ (passes the model)
```

**Importance (2080 B4):**
1. **Separation of concerns:** the views never touch the list directly; the controller never writes HTML.
2. **Easier maintenance:** we changed storage (instance field → static → service) without touching any view.
3. **Testability:** controllers and services can be unit-tested without a browser.
4. **Parallel development:** a designer works on `.cshtml` while a developer works on the controller.
5. **Reusable models:** one `Student` model feeds the list, details, create and edit views, and its validation rules apply everywhere.
6. **Full control over HTML and clean URLs** (routing: `/Student/Details/21`).

**"Patterns-based way to build dynamic websites" (2081 B5):** ASP.NET Core supports MVC with routing, model binding, validation attributes, DI, Razor views and tag helpers, so pages are generated dynamically from the model while each concern stays separate.

---

## 5. ASP.NET Core architecture and the pipeline

> **Exam:** ✅ Model B6 (architecture vs traditional ASP.NET).

A request reaches **Kestrel** (the cross-platform web server, optionally behind IIS/Nginx) → becomes an `HttpContext` → passes through the **middleware pipeline** set up in `Program.cs` → reaches an **endpoint** (a controller action) → the response goes back through the middleware in reverse.

Your `Program.cs`, annotated:

```csharp
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();           // register services (DI container)
builder.Services.AddSingleton<StudentService>();

var app = builder.Build();                            // build the app + container

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");           // middleware: friendly error page
    app.UseHsts();
}
app.UseHttpsRedirection();                            // middleware: http → https
app.UseRouting();                                     // middleware: decide which endpoint
app.UseAuthorization();                               // middleware: check access
app.MapStaticAssets();                                // serve wwwroot files
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");   // endpoints

app.Run();                                            // start listening
```

**Order matters:** each middleware runs in the order it's added. Authorization must come after routing (it needs to know the endpoint).

**Laravel comparison:** `public/index.php` → middleware (`Kernel`/`bootstrap/app.php`) → router → controller. Service registration ≈ service providers.

| Traditional ASP.NET (Framework) | ASP.NET Core |
|---|---|
| Windows only, IIS | cross-platform, Kestrel (+ IIS/Nginx) |
| `System.Web`, heavy | modular, NuGet packages |
| `Global.asax`, `web.config` | `Program.cs`, `appsettings.json` |
| DI not built in | DI built in |
| Separate MVC and Web API | unified MVC + Web API |
| closed-source releases | open source, side-by-side versions |

---

## 6. Four ways to read an HTTP response

> **Exam:** ✅ 2082 B6.

```csharp
HttpClient client = new HttpClient();
HttpResponseMessage res = await client.GetAsync("https://example.com/api/students/1");

res.EnsureSuccessStatusCode();                               // throw if not 2xx

string text      = await res.Content.ReadAsStringAsync();    // 1. string (HTML, raw JSON)
byte[] bytes     = await res.Content.ReadAsByteArrayAsync(); // 2. bytes (images, PDFs)
Stream stream    = await res.Content.ReadAsStreamAsync();    // 3. stream (large content)
Student? student = await res.Content.ReadFromJsonAsync<Student>();  // 4. typed object (JSON)
```

Also: `res.StatusCode`, `res.IsSuccessStatusCode`, `res.Headers`. (In real code, read the body **once**, using one of the four.)

---

## 7. ASP.NET Core vs PHP: what stays in memory

| | PHP / Laravel | ASP.NET Core |
|---|---|---|
| Code | interpreted per request, so edits show immediately | **compiled** to a DLL; edits need a rebuild (`dotnet run`, or `dotnet watch run` for hot reload) |
| Memory between requests | **everything** is freed after each request (even statics) | the app keeps running; **static fields and singletons survive** until restart |
| Controller | new per request | new per request |

---

## 8. Past questions, year by year

| Year | Q | Question | Here |
|---|---|---|---|
| **2082** | B6 | Any four ways to read the HTTP response in ASP.NET Core. | §6 |
| **2081** | B5 | How MVC gives a patterns-based way to build dynamic websites. | §4 |
| **2080** | B4 | Importance of the MVC pattern in web design. | §4 |
| **2079** | B9 | Define HTTP. Explain the MVC pattern. | §1, §4 |
| **2078** | B6 | Request and response message format, with example. | §1 |
| **Model** | B6 | ASP.NET Core architecture, compared with traditional ASP.NET. | §5 |

**Most repeated:** MVC (3 years) → HTTP messages (2 years).

---

## 9. Hard mock questions

### Q1. Read the raw messages (5 marks)

A user submits the Edit form for student 21 with Age 500. Write the **request** message and the **response** status line. Then do the same for Age 19, plus the request that follows it.

<details><summary>Answer</summary>

Request (both cases):
```http
POST /Student/Edit/21 HTTP/1.1
Host: localhost:5004
Content-Type: application/x-www-form-urlencoded

Name=Ram&Age=500&__RequestVerificationToken=...
```
Age 500: `HTTP/1.1 200 OK` with the Edit form HTML and the error message (validation failed, `return View(student)`).
Age 19: `HTTP/1.1 302 Found` + `Location: /Student/Index`, followed by `GET /Student/Index HTTP/1.1` → `200 OK` with the list.
</details>

### Q2. Safe and idempotent (5 marks)

Classify each as safe/unsafe and idempotent/not, and give a reason: (a) `GET /Student/Index` (b) `POST /Student/Create` (c) `PUT /api/students/21` with the full student (d) `DELETE /api/students/21` (e) `PATCH /api/students/21` with `{"ageIncrease": 1}`.

<details><summary>Answer</summary>

(a) safe, idempotent: only reads.
(b) unsafe, not idempotent: two submits create two students.
(c) unsafe, idempotent: setting the same full value twice gives the same result.
(d) unsafe, idempotent: after the first call it's gone; the second changes nothing more (it may return 404, but the server state is the same).
(e) unsafe, **not** idempotent: each call adds another year.
</details>

### Q3. Status codes (5 marks)

Give the status code for each in our app and explain: (a) `GET /Student/Details/999` (b) `GET /Student/Delete/21` (c) a successful Create (d) `GET /Teacher` (e) the action throws a `NullReferenceException` in Production.

<details><summary>Answer</summary>

(a) 404: `NotFound()` because no student has that id.
(b) 405: the route exists, but `Delete` only accepts POST.
(c) 302 → then 200 for the redirected GET (PRG).
(d) 404: no `TeacherController`.
(e) 500: `UseExceptionHandler("/Home/Error")` shows the error page, still with status 500.
</details>

### Q4. Where does the MVC rule break? (5 marks)

The code below works. Explain which MVC principle it breaks and fix it.

```csharp
public IActionResult Index()
{
    string html = "<ul>";
    foreach (Student s in students) html += "<li>" + s.Name + "</li>";
    return Content(html + "</ul>", "text/html");
}
```

<details><summary>Answer</summary>

The controller is building HTML, which is the **view's** job. That breaks separation of concerns, mixes design into C#, skips HTML encoding (a name like `<script>` would run: XSS), and can't be edited by a designer. Fix: `return View(students);` plus `Index.cshtml` with `@model List<Student>` and a `@foreach` (Razor encodes `@s.Name` automatically).
</details>

### Q5. Middleware order (5 marks)

What goes wrong if `app.UseAuthorization();` is placed **before** `app.UseRouting();`? And why does a change to `StudentController.cs` not show until the app is restarted, when a change to a `.php` file shows immediately?

<details><summary>Answer</summary>

Authorization needs to know **which endpoint** was selected (to read attributes like `[Authorize]`). Before routing, there's no endpoint yet, so the checks can't apply correctly (ASP.NET reports a configuration error for endpoints that need authorization).
C# is compiled: the running app uses the built DLL, so a source change needs a rebuild (or `dotnet watch` hot reload). PHP is interpreted and reads the source file on every request.
</details>

---

# Part 2: Remaining topics (to be discussed)

These topics are in [1-guide.md](1-guide.md) and [6-deep-dive.md](6-deep-dive.md) but haven't been done hands-on yet (⏳). The code was built and run on .NET 10 in throwaway projects (`MwDemo`, `College.Web`, `Client`) so you can see real output; when you do them in `learning`, it will look the same. All Unit 3 past questions are already placed in Part 1 (see §8), so these sections have quick checks and hard questions only.

---

## 10. Middleware in depth ⏳

> **Exam:** 👍 not asked on its own yet, but "middleware pipeline, order matters" is half of Model B6 (§5) and a likely 5-mark question. Learn: what middleware is, `app.Use` inline, a middleware class, short-circuiting, `app.Run`, and the standard order.

### Concepts

#### What middleware is

**Middleware** is a component in the request pipeline. Every request passes through each one in the order they were added in `Program.cs`. Each middleware can:

1. run code **before** the next one,
2. call the **next** one (or not: **short-circuit**),
3. run code **after** the next one returns (on the way out).

Two types you'll see everywhere:
- **`HttpContext`**: everything about one request and its response (`context.Request.Path`, `context.Response.StatusCode`, ...).
- **`RequestDelegate`**: "the rest of the pipeline", a method that takes an `HttpContext` and returns a `Task`.

**Laravel comparison:** exactly Laravel's `handle($request, Closure $next)`. `await next()` is `$next($request)`, and code after it is like changing the `$response` before returning it.

**Exam line:** *Middleware is a component assembled into the ASP.NET Core request pipeline that can inspect or change the request, pass it to the next component or short-circuit it, and inspect or change the response on the way back.*

#### Inline middleware with `app.Use`, and a middleware class

The demo app (`MwDemo/Program.cs`, trimmed):

```csharp
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// A: inline middleware: before AND after the rest of the pipeline
app.Use(async (HttpContext context, Func<Task> next) =>
{
    Console.WriteLine("A: before  " + context.Request.Path);
    await next();
    Console.WriteLine("A: after   " + context.Response.StatusCode);
});

// B: a middleware class
app.UseMiddleware<TimerMiddleware>();

// C: short-circuit /admin unless ?key=tu
app.Use(async (HttpContext context, Func<Task> next) =>
{
    if (context.Request.Path.StartsWithSegments("/admin") && context.Request.Query["key"] != "tu")
    {
        Console.WriteLine("C: blocked, next() not called");
        context.Response.StatusCode = 403;
        await context.Response.WriteAsync("Forbidden");
        return;                                   // do NOT call next()
    }
    await next();
});

app.MapGet("/", () => "Home");
app.MapGet("/admin", () => "Admin panel");
app.Run();
```

```csharp
using System.Diagnostics;

public class TimerMiddleware
{
    private readonly RequestDelegate _next;

    public TimerMiddleware(RequestDelegate next)      // 1. constructor takes the next step
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context) // 2. called once per request
    {
        Console.WriteLine("B: before");
        Stopwatch watch = Stopwatch.StartNew();
        await _next(context);                          // 3. run the rest of the pipeline
        watch.Stop();
        Console.WriteLine("B: after   " + watch.ElapsedMilliseconds + " ms");
    }
}
```

The rules for a middleware **class** (by convention, no interface needed): a public constructor taking `RequestDelegate`, and a public method `Invoke` or `InvokeAsync` taking `HttpContext` and returning `Task`. Register it with `app.UseMiddleware<TimerMiddleware>()`.

**What the server printed** (real run, three requests):

```
GET /                      GET /admin                        GET /admin?key=tu
A: before  /               A: before  /admin                 A: before  /admin
B: before                  B: before                         B: before
B: after   3 ms            C: blocked, next() not called     B: after   2 ms
A: after   200             B: after   0 ms                   A: after   200
                           A: after   403
```

and the browser got `Home [200]`, `Forbidden [403]`, `Admin panel [200]`.

Notice: **A and B still ran their "after" code for the blocked request.** Short-circuiting stops the pipeline *going further in*; everything already entered still unwinds on the way out. Like nested boxes: in A → B → C, out C → B → A.

| Inline `app.Use(...)` | Middleware class |
|---|---|
| quick, a few lines in `Program.cs` | reusable, testable, its own file |
| can't easily receive services by constructor | can take services (singletons in the constructor, scoped ones as extra `InvokeAsync` parameters) |
| fine for demos and one-offs | what built-in middleware (`UseStaticFiles`, `UseAuthentication`) are |

#### Short-circuiting

A middleware **short-circuits** when it writes the response itself and **doesn't call `next`**. Uses: blocking (401/403), serving a static file (`UseStaticFiles` returns the CSS and stops), returning a cached page, health checks, maintenance mode (503).

#### `app.Run`: the terminal middleware

`app.Run(...)` with a handler adds middleware that **never** calls a next one. Anything added **after** it never runs. A real surprise from testing:

```csharp
app.MapGet("/", () => "Home");

app.Run(async (HttpContext context) =>
{
    await context.Response.WriteAsync("Fallback from app.Run");
});

app.Use(async (HttpContext context, Func<Task> next) =>
{
    Console.WriteLine("You will never see this");
    await next();
});

app.Run();   // this one (no arguments) just starts the server
```

```
GET /        → Fallback from app.Run      (not "Home"!)
GET /other   → Fallback from app.Run
```

Why `/` didn't return "Home": `MapGet` only **registers** an endpoint. The endpoint actually **executes** at the end of the pipeline (where `WebApplication` adds it automatically), and the terminal `app.Run` handler sits before that end, so the request never gets there. Use `app.MapFallback(...)` for a "catch everything else" page instead.

Don't mix up the two `Run`s: `app.Run(handler)` = terminal middleware; `app.Run()` = start listening.

| Method | What it does |
|---|---|
| `app.Use(...)` | middleware that can call `next` |
| `app.UseMiddleware<T>()` | add a middleware class |
| `app.Run(handler)` | terminal middleware, no `next` |
| `app.Map("/path", branch)` 🙂 | a separate pipeline for URLs under `/path` |
| `app.UseWhen(condition, branch)` 🙂 | extra middleware only when a condition is true, then rejoins (the API-key example in deep dive §9) |

#### Why order matters

The standard order in a web app (what `dotnet new mvc` and your `learning` app use, with authentication added):

| # | Middleware | Why here |
|---|---|---|
| 1 | `UseExceptionHandler` / developer exception page | first, so it catches exceptions from **everything** after it |
| 2 | `UseHsts`, `UseHttpsRedirection` | redirect to HTTPS before doing any work |
| 3 | `UseStaticFiles` / `MapStaticAssets` | serve CSS/JS/images and stop early: no auth or routing work for them |
| 4 | `UseRouting` | choose the endpoint, so later middleware knows which one |
| 5 | `UseAuthentication` | find out **who** the user is |
| 6 | `UseAuthorization` | decide whether **this user** may reach **this endpoint** (needs 4 and 5) |
| 7 | (session, your custom middleware) | after the user is known |
| 8 | endpoints (`MapControllerRoute`, `MapGet`) | the controller action runs |

Each "why" is a reason order matters: an exception handler added last can't catch earlier errors; authorization before authentication sees everyone as anonymous; static files after authorization make CSS require login.

#### Changing the response after `next()`

Real test: a middleware sets a header **after** `await next()`:

```csharp
app.Use(async (HttpContext context, Func<Task> next) =>
{
    await next();
    context.Response.Headers["X-College"] = "TU";      // too late
});
```

```
InvalidOperationException: Headers are read-only, response has already started.
```

Once the endpoint starts writing the body, the status line and headers have already been sent to the browser. Fixes (both tested, the response then had `X-College: TU`):

```csharp
// Fix 1: set it before calling next()
app.Use(async (HttpContext context, Func<Task> next) =>
{
    context.Response.Headers["X-College"] = "TU";
    await next();
});

// Fix 2: ask to be called just before the headers are sent
app.Use(async (HttpContext context, Func<Task> next) =>
{
    context.Response.OnStarting(() =>
    {
        context.Response.Headers["X-Status-Seen"] = context.Response.StatusCode.ToString();
        return Task.CompletedTask;
    });
    await next();
});
```

#### Shorter syntax

| Long form | Shorter |
|---|---|
| `app.Use(async (HttpContext context, Func<Task> next) => { ... })` | `app.Use(async (context, next) => { ... })` (types inferred) |
| `async (HttpContext context, Func<Task> next) => { await next(); }` | `(context, next) => next(context)` (the `RequestDelegate` overload, no `async` needed) |
| `public TimerMiddleware(RequestDelegate next) { _next = next; }` | primary constructor: `public class TimerMiddleware(RequestDelegate next) { ... }` |

### Questions on this topic

**Quick checks**

1. What are the two parameters an inline middleware receives, and what does each represent?
   <details><summary>Answer</summary>`HttpContext` (this request and its response) and `next` (the rest of the pipeline).</details>
2. What two members must a middleware class have?
   <details><summary>Answer</summary>A constructor taking `RequestDelegate`, and `Invoke`/`InvokeAsync(HttpContext)` returning `Task`.</details>
3. In the `/admin` trace, why did "B: after" print even though the request was blocked?
   <details><summary>Answer</summary>C blocked it after B had already called `next`; when C returned, control unwound back through B and A.</details>
4. `app.Run(handler)` vs `app.Run()`?
   <details><summary>Answer</summary>The first adds terminal middleware (never calls next); the second starts the server.</details>
5. Why must `UseExceptionHandler` be first?
   <details><summary>Answer</summary>It can only catch exceptions thrown by middleware and endpoints **after** it in the pipeline.</details>
6. Why does setting a header after `await next()` fail?
   <details><summary>Answer</summary>The response has already started: headers were sent with the first body bytes and are now read-only.</details>

**Hard**

- **H1.** Predict the console output and the response for `GET /students`:
  ```csharp
  app.Use(async (HttpContext context, Func<Task> next) =>
  {
      Console.WriteLine("1 in");
      await next();
      Console.WriteLine("1 out");
  });
  app.Use(async (HttpContext context, Func<Task> next) =>
  {
      Console.WriteLine("2 in");
      if (context.Request.Path == "/students")
      {
          await context.Response.WriteAsync("Short");
          return;
      }
      await next();
      Console.WriteLine("2 out");
  });
  app.Use(async (HttpContext context, Func<Task> next) =>
  {
      Console.WriteLine("3 in");
      await next();
  });
  app.MapGet("/students", () => "Ram, Hari");
  ```
  <details><summary>Answer</summary>Console: `1 in`, `2 in`, `1 out`. Response: `Short` (200). (Tested: exactly this output.) Middleware 2 short-circuits, so 3 and the endpoint never run, and "2 out" is skipped because 2 returned before reaching it. "1 out" still prints because 1 is unwinding.</details>
- **H2.** A student adds a "site under maintenance" page. Maintenance mode works, but now the real pages also show the maintenance text even when the flag is off. Find the bug.
  ```csharp
  bool maintenance = false;
  app.UseStaticFiles();
  app.UseRouting();
  app.Run(async (HttpContext context) =>
  {
      if (maintenance)
      {
          context.Response.StatusCode = 503;
      }
      await context.Response.WriteAsync("Site under maintenance");
  });
  app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
  ```
  <details><summary>Answer</summary>`app.Run(handler)` is **terminal**: it never calls `next`, so endpoints never execute (as in the tested `app.Run` fallback example) and every non-static URL gets the maintenance text, flag or not; only the status changes. Fix: use `app.Use`, short-circuit only when the flag is on, and call `next` otherwise:
  ```csharp
  app.Use(async (HttpContext context, Func<Task> next) =>
  {
      if (maintenance)
      {
          context.Response.StatusCode = 503;
          await context.Response.WriteAsync("Site under maintenance");
          return;
      }
      await next();
  });
  ```
  Put it early (after the exception handler) so no other work is done during maintenance.</details>

---

## 11. Project structure and conventions ⏳

> **Exam:** 👍 not asked on its own, but needed inside "creating a controller" and "requirements for rendering HTML" (Unit 4: 2080 B5, 2081 A2). Learn what each folder/file is for, and the three naming conventions.

### Concepts

#### The folders and files

`dotnet new mvc -n College.Web` created this (real listing, `obj/` and `wwwroot/lib` hidden):

```
College.Web.csproj
Program.cs
appsettings.json
appsettings.Development.json
Properties/launchSettings.json
Controllers/HomeController.cs
Models/ErrorViewModel.cs
Views/_ViewImports.cshtml
Views/_ViewStart.cshtml
Views/Home/Index.cshtml
Views/Home/Privacy.cshtml
Views/Shared/_Layout.cshtml
Views/Shared/_Layout.cshtml.css
Views/Shared/_ValidationScriptsPartial.cshtml
Views/Shared/Error.cshtml
wwwroot/css/site.css
wwwroot/js/site.js
wwwroot/favicon.ico
```

| File / folder | Job | Laravel equivalent |
|---|---|---|
| `*.csproj` | target framework (`net10.0`), SDK (`Microsoft.NET.Sdk.Web`), NuGet packages | `composer.json` |
| `Program.cs` | entry point: register services, build the pipeline, map routes, start | `bootstrap/app.php` + `routes/web.php` |
| `Controllers/` | controller classes | `app/Http/Controllers/` |
| `Models/` | data and view-model classes | `app/Models/` |
| `Views/<Controller>/<Action>.cshtml` | Razor views | `resources/views/` |
| `Views/Shared/` | layout, partials, error page: used by every controller | `resources/views/layouts/`, `components/` |
| `Views/_ViewStart.cshtml` | runs before every view: sets `Layout = "_Layout"` | `@extends('layouts.app')` in each view |
| `Views/_ViewImports.cshtml` | `@using` lines and `@addTagHelper` shared by all views | (none) |
| `wwwroot/` | the **only** public folder: CSS, JS, images | `public/` |
| `appsettings.json` | configuration (connection strings, settings) | `.env` + `config/*.php` |
| `appsettings.Development.json` | overrides used only in Development | `.env.local` style overrides |
| `Properties/launchSettings.json` | local run profiles: URLs, `ASPNETCORE_ENVIRONMENT` (not deployed) | `APP_URL`, `APP_ENV` in `.env` |
| `bin/`, `obj/` | build output, intermediate files (never commit) | roughly `vendor/` + caches |

The two `_` files, as generated:

```cshtml
@* _ViewImports.cshtml *@
@using College.Web
@using College.Web.Models
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers

@* _ViewStart.cshtml *@
@{
    Layout = "_Layout";
}
```

That `@addTagHelper` line is why `asp-for` and `asp-action` work in your views.

#### Convention over configuration (tested)

**1. Controller discovery.** Tested with three classes:

```csharp
public class Teacher : Controller                  // no "Controller" suffix, but inherits Controller
{
    public IActionResult Index() { return Content("Teacher.Index"); }
}

public class LibraryController                     // suffix, but no base class
{
    public string Index() { return "LibraryController.Index (no base class)"; }
}

public class Helper                                // neither
{
    public string Index() { return "Helper.Index"; }
}
```

```
/Teacher -> Teacher.Index [200]
/Library -> LibraryController.Index (no base class) [200]
/Helper  -> [404]
```

A class is a controller if it's **public, not abstract**, and **either** its name ends in `Controller` **or** it inherits from `Controller`/`ControllerBase` (or has `[Controller]`). The route name drops the `Controller` suffix. Exam advice: always do both (`StudentController : Controller`).

**2. View lookup.** An action that does `return View();` with no view file:

```
System.InvalidOperationException: The view 'Details' was not found. The following locations were searched:
/Views/Student/Details.cshtml
/Views/Shared/Details.cshtml
```

So `StudentController.Details()` → `Views/Student/Details.cshtml`, then `Views/Shared/`. No registration needed.

**3. Configuration.** Add a setting to `appsettings.json`:

```json
{
  "AllowedHosts": "*",
  "CollegeName": "Amrit Campus"
}
```

and read it through DI (`IConfiguration` is a framework service, already registered):

```csharp
public class StudentController : Controller
{
    private readonly IConfiguration _config;

    public StudentController(IConfiguration config)
    {
        _config = config;
    }

    public IActionResult College()
    {
        string name = _config["CollegeName"] ?? "unknown";
        return Content("College: " + name);
    }
}
```

```
GET /Student/College → College: Amrit Campus
```

`??` means "use the right side if the left is null" (Laravel: `config('app.name', 'unknown')`).

**Exam line:** *An ASP.NET Core MVC project follows convention over configuration: controllers in `Controllers/` named `XxxController`, views in `Views/Xxx/Action.cshtml`, shared layouts in `Views/Shared`, public files in `wwwroot`, settings in `appsettings.json`, and startup in `Program.cs`.*

### Questions on this topic

**Quick checks**

1. Where do you put `logo.png` so the browser can load it, and what's its URL?
   <details><summary>Answer</summary>`wwwroot/images/logo.png` → `/images/logo.png`. Files outside `wwwroot` aren't served.</details>
2. Which file makes every view use `_Layout.cshtml`?
   <details><summary>Answer</summary>`Views/_ViewStart.cshtml`.</details>
3. Which file would you edit so all views can write `@model Student` without `@using learning.Models`?
   <details><summary>Answer</summary>`Views/_ViewImports.cshtml`.</details>
4. Is `launchSettings.json` used on the production server?
   <details><summary>Answer</summary>No. It's only for local `dotnet run`/Visual Studio profiles.</details>
5. Where would a `CourseController.Fees()` action look for its view?
   <details><summary>Answer</summary>`Views/Course/Fees.cshtml`, then `Views/Shared/Fees.cshtml`.</details>

**Hard**

- **H1.** A student writes `public class StudentsController : Controller` with `public IActionResult Index() { return View(); }` and puts the view at `Views/Student/Index.cshtml`. Which URL reaches the action, and what happens? Give two fixes.
  <details><summary>Answer</summary>The URL is `/Students` (the class name minus `Controller`). The action runs, then fails with "The view 'Index' was not found", searching `/Views/Students/Index.cshtml` and `/Views/Shared/Index.cshtml`: the folder name must match the controller name exactly. Fixes: rename the folder to `Views/Students/`, or rename the class to `StudentController` (URL becomes `/Student`). (Or, less cleanly, `return View("~/Views/Student/Index.cshtml");`.)</details>
- **H2.** A student puts the database password in `wwwroot/config.json` "so the app can find it". What's wrong, and where should it go?
  <details><summary>Answer</summary>Everything in `wwwroot` is public: anyone can download `/config.json` and read the password. Configuration belongs in `appsettings.json` (outside `wwwroot`, read through `IConfiguration`), and real secrets in environment variables or user secrets rather than committed files (Unit 9).</details>

---

## 12. ASP.NET Web Forms vs ASP.NET MVC ⏳

> **Exam:** 👍 not asked yet, but "ASP.NET and ASP.NET MVC" is in the syllabus for this unit, and Web Forms' purpose was asked in 2079 A1 (answered in Unit 2 notes §5). Learn the 7-row table and the same feature written both ways.

### Concepts

#### Two patterns: page controller vs front controller

- **Web Forms = Page Controller:** each URL is a **file** (`Student.aspx`) with its own code-behind class that handles that page's events.
- **MVC = Front Controller:** **one** entry point receives every request; **routing** picks a controller action; the action picks a view.

#### The same "save a student" in both

**Web Forms** (event-driven, state hidden from you):

```csharp
// Student.aspx.cs
public partial class StudentPage : System.Web.UI.Page
{
    protected void btnSave_Click(object sender, EventArgs e)
    {
        Student student = new Student();
        student.Name = txtName.Text;              // read from a server control
        student.Age = int.Parse(txtAge.Text);
        StudentStore.Add(student);
        lblMessage.Text = "Saved " + student.Name;
    }
}
```
<!-- not run: Web Forms needs .NET Framework (System.Web) on Windows/IIS -->

**MVC** (your `learning` app: request → action → view):

```csharp
public class StudentController : Controller
{
    [HttpPost]
    public IActionResult Create(Student student)  // model binding fills it from the form
    {
        if (!ModelState.IsValid)
        {
            return View(student);
        }
        _service.Add(student);
        return RedirectToAction("Index");
    }
}
```

| Point | Web Forms | MVC |
|---|---|---|
| Pattern | page controller, event-driven (`Button_Click`) | front controller, request → action |
| URL | maps to a physical `.aspx` file (`/Student.aspx`) | maps to an action by routing (`/Student/Create`) |
| State | **ViewState** hidden field, postbacks | none built in; stateless like HTTP (you use TempData, session, DB) |
| HTML | generated by server controls (`<asp:GridView>`) | written by you in Razor: full control |
| Separation | markup + code-behind, but logic and UI are tightly tied | model, view and controller separate |
| Testing | hard (needs the page life cycle and controls) | easy (create the controller with a fake service, call the action) |
| Page size / speed | heavier (ViewState) | lighter |
| Learning curve | easy for desktop developers | needs HTTP knowledge |
| Platform today | .NET Framework only (Windows/IIS) | ASP.NET Core MVC: cross-platform |

**Laravel comparison:** Laravel is a front-controller MVC framework (`public/index.php` + routes + controllers), so it matches ASP.NET MVC. Web Forms has no close PHP match (Livewire is the nearest idea).

**Exam line:** *Web Forms is an event-driven, page-controller model that hides HTTP behind server controls and ViewState, while MVC is a front-controller pattern that routes each request to a controller action, keeps model, view and controller separate, gives full control over HTML and is easy to unit test.*

### Questions on this topic

**Quick checks**

1. Page controller vs front controller in one line each.
   <details><summary>Answer</summary>Page controller: each page file handles its own requests. Front controller: one entry point routes all requests to handlers (actions).</details>
2. Which model has ViewState, and why does MVC not need it?
   <details><summary>Answer</summary>Web Forms. MVC re-renders views from the model you pass, so there's no control state to restore.</details>
3. Why is an MVC controller easier to unit test than a Web Forms page?
   <details><summary>Answer</summary>It's a plain class: create it with a fake service, call the action, check the result. A page needs the whole page life cycle, controls and HTTP context.</details>

**Hard**

- **H1.** A Web Forms page with a `GridView` of 500 students loads slowly, and every click on "Next page" uploads a lot of data. Explain the cause, and how the MVC version of the same list (your `Index` view) avoids it.
  <details><summary>Answer</summary>The `GridView` stores its rows and state in **ViewState**, a hidden field sent to the browser with the page and posted back on every postback (including "Next page"). With 500 rows it's large, in both directions. In MVC, `Index` renders plain HTML from the list and the paging link is a simple GET (`/Student/Index?page=2`) with no hidden state: the server fetches only that page's rows. The trade-off: in MVC you write the paging yourself.</details>

---

## 13. Common web application architectures ⏳

> **Exam:** 👍 not asked yet, but named in the syllabus ("common web application architectures"). Learn the four styles, one diagram each, and a comparison table. Know that MVC is a pattern **for the presentation layer**, not a whole architecture.

### Concepts

#### 1. Monolithic (all-in-one)

The whole application (UI, logic, data access) is **one project, one deployment**. Your `learning` app is a monolith: controller, service and views in one project. A typical Laravel app is too.

Good for small apps and teams; it gets hard to change when it grows, because everything is tangled together.

#### 2. Layered / N-tier

The code is split into **layers**, each using only the one below it:

```
Presentation  (controllers, views)        StudentController
     ↓
Business      (rules, services)           StudentService: "age must be 15–20"
     ↓
Data access   (repositories, EF Core)     IStudentRepository / InMemoryStudentRepository
     ↓
Database
```

A runnable version (console as the presentation layer, so it runs without a browser):

```csharp
// ----- Data layer -----
public interface IStudentRepository
{
    List<Student> GetAll();
    void Add(Student student);
}

public class InMemoryStudentRepository : IStudentRepository
{
    private readonly List<Student> _students = new List<Student>();

    public List<Student> GetAll()
    {
        return _students;
    }

    public void Add(Student student)
    {
        _students.Add(student);
    }
}

// ----- Business layer -----
public class StudentService
{
    private readonly IStudentRepository _repository;

    public StudentService(IStudentRepository repository)
    {
        _repository = repository;
    }

    public string Admit(string name, int age)
    {
        if (age < 15 || age > 20)
        {
            return "Rejected: age must be 15-20";
        }
        Student student = new Student();
        student.Id = _repository.GetAll().Count + 1;
        student.Name = name;
        student.Age = age;
        _repository.Add(student);
        return "Admitted " + name + " with Id " + student.Id;
    }
}

// ----- Presentation layer (a console here; a controller in MVC) -----
public class Program
{
    public static void Main()
    {
        IStudentRepository repository = new InMemoryStudentRepository();
        StudentService service = new StudentService(repository);

        Console.WriteLine(service.Admit("Ram", 18));
        Console.WriteLine(service.Admit("Sita", 25));
        Console.WriteLine(service.Admit("Hari", 19));
        Console.WriteLine("Total: " + repository.GetAll().Count);
    }
}
```

```
Admitted Ram with Id 1
Rejected: age must be 15-20
Admitted Hari with Id 2
Total: 2
```

In ASP.NET Core, `Main` is replaced by the DI container: `builder.Services.AddScoped<IStudentRepository, EfStudentRepository>()` and the controller asks for `StudentService`.

**Layers vs tiers:** *layers* are logical (folders/projects in one app); *tiers* are physical (separate machines: browser, web server, database server). A "3-tier" app = client, web/app server, DB server.

#### 3. Clean architecture (onion / hexagonal)

Same layers, but the **dependencies point inward**: the business core (entities, services, interfaces like `IStudentRepository`) depends on **nothing**. The database code and the web UI are outside and depend on the core.

```
        ┌──────────── Web (controllers, views) ───────────┐
        │   ┌──────── Infrastructure (EF Core repo) ──┐   │
        │   │   ┌──── Core: Student, StudentService, ─┐   │
        │   │   │     IStudentRepository (interface)  │   │
        │   │   └─────────────────────────────────────┘   │
        └─────────────────────────────────────────────────┘
          arrows point inward: outer layers use the core
```

The example above is already halfway there: `StudentService` depends on the **interface**, not on `InMemoryStudentRepository`. Swapping to a database means writing `EfStudentRepository : IStudentRepository` and changing one registration line; the business rule doesn't change. Typical solution: `College.Core`, `College.Infrastructure`, `College.Web`.

#### 4. Microservices

The system is split into **small independent services**, each with its own database, deployed separately, talking over HTTP/JSON (or messages):

```
Browser → API gateway → Student service (own DB)
                      → Fee service     (own DB)
                      → Exam service    (own DB)
```

Each service can be an ASP.NET Core Web API in its own Docker container, scaled and updated on its own. The cost: network calls between services (with `HttpClient`, §14), harder debugging and data consistency.

#### Comparison

| Point | Monolithic | Layered (N-tier) | Clean | Microservices |
|---|---|---|---|---|
| Structure | one project | horizontal layers | core in the centre | many small services |
| Deployment | one unit | one unit (or per tier) | one unit | each service separately |
| Dependency direction | anywhere | top → down to data | outer → inner core | service → service over HTTP |
| Testability | low–medium | medium | high (core has no DB/UI) | high per service, hard end-to-end |
| Best for | small apps, prototypes | most business apps | long-lived, complex apps | large systems, many teams |
| Our example | `learning` | Layers demo above | `College.Core` / `.Infrastructure` / `.Web` | Student/Fee/Exam services |

**Laravel comparison:** a default Laravel app is a monolith; adding `app/Services` and `app/Repositories` makes it layered; Laravel's service container binding an interface to a class is the same trick that makes clean architecture work.

**Exam line:** *Common web architectures are monolithic (one deployable unit), layered/N-tier (presentation, business and data layers), clean architecture (business core independent of UI and database, dependencies pointing inward) and microservices (small independently deployed services communicating over HTTP).*

### Questions on this topic

**Quick checks**

1. Is MVC an architecture like N-tier? Where does it sit?
   <details><summary>Answer</summary>No: MVC is a pattern for the presentation layer. Controllers and views are presentation; the "M" usually calls into the business layer.</details>
2. Layer vs tier?
   <details><summary>Answer</summary>Layer = logical separation in code. Tier = physical separation on different machines/processes.</details>
3. In the Layers demo, why did Sita get no Id?
   <details><summary>Answer</summary>The business layer rejected her (age 25) before anything reached the data layer.</details>
4. What is the one rule of clean architecture?
   <details><summary>Answer</summary>Dependencies point inward: the core depends on nothing; UI and database depend on the core (through interfaces).</details>
5. Give one advantage and one disadvantage of microservices.
   <details><summary>Answer</summary>Advantage: each service deployed and scaled independently. Disadvantage: network calls, harder debugging and data consistency.</details>

**Hard**

- **H1.** Your college asks you to turn the `learning` app into a system used by 30 campuses, with a mobile app later. Recommend an architecture for now and say what you'd change in the current code first. Why not microservices straight away?
  <details><summary>Answer</summary>A **layered/clean monolith**: one ASP.NET Core app with a `Core` project (Student, services, `IStudentRepository`), an `Infrastructure` project (EF Core repository, real database instead of the singleton list), and a `Web` project with MVC controllers plus a Web API for the mobile app. First changes: introduce `IStudentService`/`IStudentRepository` interfaces, move the business rules out of controllers, replace the in-memory list with a database. Not microservices yet: one small team and one domain don't need independent deployment, and microservices add network failures, distributed data and DevOps cost. With clean boundaries, a part (e.g. fees) can be split out later if it really needs to scale separately.</details>

---

## 14. `HttpClient`: sending requests and handling responses ⏳

> **Exam:** 👍 §6 already covers the four `ReadAs...` ways (2082 B6). This section adds what makes a full program: base address and headers, POST/PUT/DELETE, checking status codes vs exceptions, and reusing the client. `IHttpClientFactory` is 🙂.

### Concepts

All output below came from a console client calling the `MwDemo` app (a small Student API: `GET /api/students/{id}`, `POST /api/students`).

#### The long form: build the request message yourself

```csharp
using System.Net.Http.Json;

HttpClient client = new HttpClient();

Student sita = new Student();
sita.Name = "Sita";
sita.Age = 17;

HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Post, "http://localhost:5321/api/students");
request.Headers.Add("Accept", "application/json");
request.Content = JsonContent.Create(sita);              // body + Content-Type

HttpResponseMessage response = await client.SendAsync(request);
Console.WriteLine("Sent: " + request.Method + " " + request.RequestUri);
Console.WriteLine("Request Content-Type: " + request.Content.Headers.ContentType);
Console.WriteLine("Status: " + (int)response.StatusCode + " " + response.ReasonPhrase);
Console.WriteLine("Server header: " + string.Join(",", response.Headers.GetValues("Server")));
Console.WriteLine("Body: " + await response.Content.ReadAsStringAsync());
```

```
Sent: POST http://localhost:5321/api/students
Request Content-Type: application/json; charset=utf-8
Status: 201 Created
Server header: Kestrel
Body: {"id":2,"name":"Sita","age":17}
```

This maps one-to-one onto the HTTP message from §1: `HttpMethod` + URI = request line, `Headers` = headers, `Content` = body. `HttpResponseMessage` = status line (`StatusCode`, `ReasonPhrase`) + `Headers` + `Content`.

#### The everyday form

```csharp
HttpClient client = new HttpClient();
client.BaseAddress = new Uri("http://localhost:5321/");    // relative URLs from now on
client.Timeout = TimeSpan.FromSeconds(10);                 // default is 100 seconds
client.DefaultRequestHeaders.Add("X-College", "TU");       // sent with every request

// GET one student, check the status yourself
HttpResponseMessage res = await client.GetAsync("api/students/1");
Console.WriteLine("GET 1: " + (int)res.StatusCode + " " + res.StatusCode);
if (res.IsSuccessStatusCode)
{
    Student? s = await res.Content.ReadFromJsonAsync<Student>();
    if (s != null)
    {
        Console.WriteLine("  Name = " + s.Name + ", Age = " + s.Age);
    }
}

// GET a missing student: no exception, just a 404
HttpResponseMessage missing = await client.GetAsync("api/students/9");
Console.WriteLine("GET 9: " + (int)missing.StatusCode + " " + missing.StatusCode);
if (missing.StatusCode == HttpStatusCode.NotFound)          // needs using System.Net;
{
    Console.WriteLine("  No such student");
}

// POST JSON (create)
Student hari = new Student();
hari.Name = "Hari";
hari.Age = 19;
HttpResponseMessage created = await client.PostAsJsonAsync("api/students", hari);
Console.WriteLine("POST: " + (int)created.StatusCode + " " + created.StatusCode);
Console.WriteLine("  Location: " + created.Headers.Location);
Console.WriteLine("  Body: " + await created.Content.ReadAsStringAsync());

// POST invalid data: 400
Student empty = new Student();
HttpResponseMessage bad = await client.PostAsJsonAsync("api/students", empty);
Console.WriteLine("POST empty: " + (int)bad.StatusCode + " -> " + await bad.Content.ReadAsStringAsync());

// EnsureSuccessStatusCode throws on non-2xx
try
{
    HttpResponseMessage r = await client.GetAsync("api/students/9");
    r.EnsureSuccessStatusCode();
}
catch (HttpRequestException ex)
{
    Console.WriteLine("Exception: " + ex.Message);
}

// Server not running at all: an exception, not a status code
HttpClient offline = new HttpClient();
try
{
    await offline.GetAsync("http://localhost:5999/");
}
catch (HttpRequestException ex)
{
    Console.WriteLine("Offline: " + ex.Message);
}
```

```
GET 1: 200 OK
  Name = Ram, Age = 18
GET 9: 404 NotFound
  No such student
POST: 201 Created
  Location: /api/students/3
  Body: {"id":3,"name":"Hari","age":19}
POST empty: 400 -> "Name is required"
Exception: Response status code does not indicate success: 404 (Not Found).
Offline: Connection refused (localhost:5999)
```

And with `Timeout = 1 ms`, the call threw `TaskCanceledException`.

**What fails how** (the key table):

| Situation | What you get | How to handle |
|---|---|---|
| 2xx | normal response | read the body |
| 4xx / 5xx | **normal response**, no exception | check `IsSuccessStatusCode` / `StatusCode`, or call `EnsureSuccessStatusCode()` to turn it into an exception |
| server down, DNS fails | `HttpRequestException` | `try/catch` |
| too slow | `TaskCanceledException` | `try/catch`, set `Timeout` |

#### The method family

| HTTP | `HttpClient` method | Laravel `Http::` |
|---|---|---|
| GET | `GetAsync(url)`, `GetStringAsync(url)`, `GetFromJsonAsync<T>(url)` | `Http::get($url)` |
| POST | `PostAsync(url, content)`, `PostAsJsonAsync(url, obj)` | `Http::post($url, $data)` |
| PUT | `PutAsync`, `PutAsJsonAsync(url, obj)` | `Http::put(...)` |
| PATCH | `PatchAsync(url, content)` | `Http::patch(...)` |
| DELETE | `DeleteAsync(url)` | `Http::delete(...)` |
| any | `SendAsync(HttpRequestMessage)` | `Http::send($method, $url)` |
| headers | `DefaultRequestHeaders.Add(...)` / `request.Headers.Add(...)` | `Http::withHeaders([...])` |

#### Reusing the client, and `IHttpClientFactory` 🙂

`HttpClient` is meant to be **created once and reused**. Creating a new one per request in a busy web app can use up network sockets. In ASP.NET Core, register the factory and let DI hand out clients:

```csharp
// Program.cs
builder.Services.AddHttpClient();

// a service
public class WeatherService
{
    private readonly IHttpClientFactory _factory;

    public WeatherService(IHttpClientFactory factory)
    {
        _factory = factory;
    }

    public async Task<string> GetAsync()
    {
        HttpClient client = _factory.CreateClient();
        return await client.GetStringAsync("https://example.com/");
    }
}
```
<!-- built (compiles), not run: would call an external site -->

#### Shorter syntax

| Long form | Shorter |
|---|---|
| `new HttpRequestMessage(HttpMethod.Post, url) { Content = JsonContent.Create(s) }` + `SendAsync` | `PostAsJsonAsync(url, s)` |
| `GetAsync` + `EnsureSuccessStatusCode` + `ReadFromJsonAsync<T>` | `GetFromJsonAsync<T>(url)` (throws on non-2xx) |
| `HttpClient client = new HttpClient();` | `using HttpClient client = new();` (console programs) |
| `Student hari = new Student(); hari.Name = "Hari"; ...` | `new Student { Name = "Hari", Age = 19 }` |

**Exam line:** *`HttpClient` sends HTTP requests (`GetAsync`, `PostAsJsonAsync`, `PutAsJsonAsync`, `DeleteAsync`, `SendAsync`) and returns an `HttpResponseMessage` whose `StatusCode`, `Headers` and `Content` are read by the caller; error statuses don't throw unless `EnsureSuccessStatusCode()` is called.*

### Questions on this topic

**Quick checks**

1. Does `GetAsync` throw for a 404?
   <details><summary>Answer</summary>No. It returns a response with `StatusCode = 404`. Only `EnsureSuccessStatusCode()` (or `GetFromJsonAsync`) turns it into an exception.</details>
2. What exception do you get if the server isn't running?
   <details><summary>Answer</summary>`HttpRequestException` (here: "Connection refused").</details>
3. After a successful `PostAsJsonAsync`, where do you find the new student's URL?
   <details><summary>Answer</summary>`response.Headers.Location` (here `/api/students/3`), from the `201 Created` response.</details>
4. What does `BaseAddress` change?
   <details><summary>Answer</summary>Later calls can use relative URLs like `"api/students/1"`.</details>
5. Why use `IHttpClientFactory` in a web app instead of `new HttpClient()` in each action?
   <details><summary>Answer</summary>It reuses connections properly; creating many clients can exhaust sockets under load.</details>

**Hard**

- **H1.** Spot the bugs. The method should return the student or `null` if not found:
  ```csharp
  public async Task<Student?> Find(int id)
  {
      HttpClient client = new HttpClient();
      HttpResponseMessage res = client.GetAsync("http://localhost:5321/api/students/" + id);
      string text = await res.Content.ReadAsStringAsync();
      Student? s = await res.Content.ReadFromJsonAsync<Student>();
      return s;
  }
  ```
  <details><summary>Answer</summary>(1) Missing `await` on `GetAsync`: it returns a `Task<HttpResponseMessage>`, so this doesn't compile. (2) No status check: for a 404 the body is empty, and `ReadFromJsonAsync` throws (`JsonException: The input does not contain any JSON tokens`, tested) instead of returning `null`; check `if (res.StatusCode == HttpStatusCode.NotFound) return null;` (or `!res.IsSuccessStatusCode`). (3) The body is read twice; read it **once** (drop the `ReadAsStringAsync` line). (4) A new `HttpClient` per call: reuse one (a field, or `IHttpClientFactory` in a web app).</details>
- **H2.** Write the HTTP messages (request and response) that `PostAsJsonAsync("api/students", hari)` produced above, using the real output. What changes if Hari's name is empty?
  <details><summary>Answer</summary>

  ```http
  POST /api/students HTTP/1.1
  Host: localhost:5321
  X-College: TU
  Content-Type: application/json; charset=utf-8

  {"id":0,"name":"Hari","age":19}
  ```
  ```http
  HTTP/1.1 201 Created
  Content-Type: application/json; charset=utf-8
  Server: Kestrel
  Location: /api/students/3

  {"id":3,"name":"Hari","age":19}
  ```
  With an empty name the server's validation rejects it: `HTTP/1.1 400 Bad Request` with body `"Name is required"`, no `Location`. `PostAsJsonAsync` still returns normally; the client must check the status.
  </details>
