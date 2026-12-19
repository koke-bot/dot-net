# Unit 3: HTTP and ASP.NET Core, deep dive

Read the parts in order. Each one uses the one before it.

**Marks:** ✅ must know · 👍 should know · 🙂 good to know · ⏭️ beyond the exam. Each section also starts with an **Exam:** line saying exactly what to learn from it.

0. [How much you need for the exam](#0-how-much-you-need-for-the-exam)
1. [HTTP: what it is](#1-http-what-it-is) ✅
2. [The request message](#2-the-request-message) ✅
3. [The response message](#3-the-response-message) ✅
4. [Methods, safety and idempotency](#4-methods-safety-and-idempotency) 👍
5. [Seeing HTTP inside ASP.NET Core](#5-seeing-http-inside-aspnet-core) 👍
6. [Calling HTTP from C#: four ways to read a response](#6-calling-http-from-c-four-ways-to-read-a-response) ✅
7. [The MVC pattern](#7-the-mvc-pattern) ✅
8. [ASP.NET Core architecture](#8-aspnet-core-architecture) ✅
9. [Middleware: the pipeline in detail](#9-middleware-the-pipeline-in-detail) 👍
10. [Project structure](#10-project-structure) 👍
11. [Web Forms vs MVC, and web architectures](#11-web-forms-vs-mvc-and-web-architectures) 👍
12. [Common traps](#12-common-traps) 🙂
13. [Exam answers](#13-exam-answers) ✅
14. [Practice](#14-practice)

**Coming from Laravel?** Most of this unit is the same web you already know, with different names. The comparison tables in each section map ASP.NET Core to what you use in Laravel.

**Every output in this guide is real.** The code was built into an ASP.NET Core 10 MVC app and called with `curl`; the responses shown are what it returned.

## 0. How much you need for the exam

Unit 3 is a small unit (3 hours). The [official syllabus](https://hamrocsit.com/semester/sixth/ncc/syllabus/) lists: HTTP and the request/response message format, common web application architectures, the MVC pattern, ASP.NET Core architecture, projects and conventions, and ASP.NET vs ASP.NET MVC. It's asked almost entirely as **short questions**:

| Paper | Question | Section |
|---|---|---|
| **2078 B6** | Request and response message format, with example | 2, 3, 13 |
| **2079 B9** | Define HTTP. Explain the MVC pattern | 1, 7, 13 |
| **2080 B4** | Importance of the MVC pattern in web design | 7, 13 |
| **2081 B5** | How MVC gives a patterns-based way to build dynamic websites | 7, 13 |
| **2082 B6** | Any four ways to read the HTTP response in ASP.NET Core | 6, 13 |
| Model B6 | ASP.NET Core architecture, compared with traditional ASP.NET | 8, 13 |

**MVC has been asked three years in a row**, and the HTTP message format three times. Those two are the answers to know by heart.

| Priority | Topics | Sections |
|---|---|---|
| ✅ **Must know** | HTTP definition, request and response format with an example, status code classes, the MVC pattern and why it matters, the four ways to read a response, ASP.NET Core architecture and the comparison with traditional ASP.NET | 1–3, 6–8, 13 |
| 👍 **Should know** | Methods and idempotency, `HttpContext.Request`/`Response`, middleware order, custom middleware, project structure and conventions, Web Forms vs MVC, common web architectures | 4, 5, 9, 10, 11 |
| 🙂 **Good to know** | Traps | 12 |
| ⏭️ **Beyond the exam** | HTTP/2 and HTTP/3 internals, Kestrel configuration | — |

**If you're short on time:** sections 2, 3, 7 and 13, then write the request/response example and the MVC answer by hand once.

## 1. HTTP: what it is

> **Exam:** ✅ **Must know.** The one-line definition opens both the HTTP and the message-format answers.

> **HTTP (HyperText Transfer Protocol)** is an **application-layer**, **request/response**, **stateless** protocol used between a client (usually a browser) and a web server.

Each word earns marks:

| Word | Meaning |
|---|---|
| **Application layer** | it sits on top of TCP/IP (top layer of the TCP/IP model); it doesn't care how bytes travel, only what they mean |
| **Request/response** | the client always speaks first; the server only answers |
| **Stateless** | each request is independent; the server doesn't remember the previous one. Logins and carts are kept with cookies and sessions (Unit 6) |
| **Text-based** (HTTP/1.1) | messages are readable text: a start line, headers, a blank line, a body |

**One round trip:**

```
Browser                                   Server (Kestrel)
   │  ── request:  GET /Student/Details/1 ──►  │
   │                                            │  runs the controller,
   │                                            │  builds the HTML
   │  ◄── response: 200 OK + HTML ───────────   │
```

HTTPS is the same protocol inside an encrypted TLS connection.

## 2. The request message

> **Exam:** ✅ **Must know.** Learn the four parts and one GET and one POST example by heart (2078 B6).

A request has **four parts**, always in this order:

```
1. Request line      METHOD  PATH  VERSION
2. Headers           Name: value   (one per line)
3. Blank line        (marks the end of the headers)
4. Body              (optional: form data or JSON)
```

### A GET request (no body)

```http
GET /Student/Details/1?lang=en HTTP/1.1
Host: www.college.edu.np
User-Agent: Mozilla/5.0
Accept: text/html
Accept-Language: en-US

```

- **Request line:** method `GET`, path `/Student/Details/1`, query string `?lang=en`, version `HTTP/1.1`.
- No body: GET sends its data in the URL.

### A POST request (with a body)

```http
POST /Student/Create HTTP/1.1
Host: www.college.edu.np
Content-Type: application/x-www-form-urlencoded
Content-Length: 35
Cookie: .AspNetCore.Antiforgery=CfDJ8...

Name=Hari&Email=hari%40x.com&Age=20
```

- `Content-Type` says **how the body is encoded**: `application/x-www-form-urlencoded` for a normal HTML form, `application/json` for an API, `multipart/form-data` for file uploads.
- `Content-Length` is the size of the body in bytes.

### Common request headers

| Header | Meaning | Example |
|---|---|---|
| `Host` | which website (one server can host many) | `www.college.edu.np` |
| `User-Agent` | the client software | `Mozilla/5.0 ...` |
| `Accept` | formats the client wants back | `text/html`, `application/json` |
| `Content-Type` | format of the request body | `application/json` |
| `Content-Length` | size of the body | `33` |
| `Cookie` | cookies the browser stored for this site | `session=abc123` |
| `Authorization` | credentials or a token | `Bearer eyJhbGci...` |

## 3. The response message

> **Exam:** ✅ **Must know.** The four parts, one example, and the five status code classes.

A response also has **four parts**:

```
1. Status line       VERSION  STATUS-CODE  REASON
2. Headers
3. Blank line
4. Body              (HTML, JSON, an image...)
```

This is a real response from the test app for `GET /Student/Details/1`:

```http
HTTP/1.1 200 OK
Content-Type: text/html; charset=utf-8
Date: Fri, 18 Dec 2026 16:06:36 GMT
Server: Kestrel
Transfer-Encoding: chunked

<!DOCTYPE html>
<html>
<head>
    <title>Ram - College</title>
...
```

And a JSON response from the API (`GET /api/products/1`):

```http
HTTP/1.1 200 OK
Content-Type: application/json; charset=utf-8
Server: Kestrel

{"id":1,"name":"Pen","price":20}
```

`Server: Kestrel` shows that ASP.NET Core's built-in web server answered (section 8).

### Status codes

The **first digit** gives the class. Learn the classes and about ten codes:

| Class | Meaning | Codes you should know |
|---|---|---|
| **1xx** | Informational | `101 Switching Protocols` |
| **2xx** | Success | `200 OK`, `201 Created`, `204 No Content` |
| **3xx** | Redirection | `301 Moved Permanently`, `302 Found`, `304 Not Modified` |
| **4xx** | **Client** error: the request was wrong | `400 Bad Request`, `401 Unauthorized`, `403 Forbidden`, `404 Not Found`, `405 Method Not Allowed`, `409 Conflict` |
| **5xx** | **Server** error: the server failed | `500 Internal Server Error`, `503 Service Unavailable` |

**401 vs 403**, which examiners like: `401` means "I don't know who you are" (not logged in); `403` means "I know who you are, but you're not allowed".

### Common response headers

| Header | Meaning |
|---|---|
| `Content-Type` | format of the body |
| `Content-Length` | size of the body |
| `Location` | where to go next (redirects) or where a created item lives (`201`) |
| `Set-Cookie` | tells the browser to store a cookie |
| `Cache-Control` | how long the response may be cached |
| `Server` | the server software |

## 4. Methods, safety and idempotency

> **Exam:** 👍 **Should know.** The method table appears in many answers. Idempotency is in the mock questions.

| Method | Use | Body? | Typical success code | Laravel route |
|---|---|---|---|---|
| `GET` | read | no | `200` | `Route::get` |
| `POST` | create | yes | `201` (API) or `302` redirect (MVC form) | `Route::post` |
| `PUT` | replace the whole item | yes | `200` or `204` | `Route::put` |
| `PATCH` | change part of an item | yes | `200` or `204` | `Route::patch` |
| `DELETE` | remove | usually no | `204` | `Route::delete` |

**Safe** means "doesn't change anything on the server". **Idempotent** means "sending it twice has the same effect as sending it once".

| Method | Safe | Idempotent | Why |
|---|---|---|---|
| `GET` | ✅ | ✅ | only reads |
| `PUT` | ❌ | ✅ | "set product 1 to X" twice still leaves X |
| `DELETE` | ❌ | ✅ | deleting product 1 twice: it's still gone |
| `POST` | ❌ | ❌ | "create a product" twice creates **two** products |
| `PATCH` | ❌ | not guaranteed | "add 1 to stock" twice adds 2 |

That's why a browser warns you before re-submitting a POST form, and why a payment API retry needs care: a repeated POST can charge twice.

## 5. Seeing HTTP inside ASP.NET Core

> **Exam:** 👍 **Should know.** Shows the request and response from section 2–3 as C# objects. Useful in any "explain with example" answer.

Every request becomes an **`HttpContext`** object with two halves: `Request` and `Response`. It's the same as Laravel's `$request` and the `response()` helper.

```csharp
public class HomeController : Controller
{
    public IActionResult Inspect()
    {
        HttpRequest request = HttpContext.Request;

        string method = request.Method;                         // GET
        string path = request.Path;                             // /Home/Inspect
        string query = request.QueryString.ToString();          // ?name=Ram&page=2
        string name = request.Query["name"].ToString();         // Ram
        string agent = request.Headers["User-Agent"].ToString();

        HttpContext.Response.Headers["X-College"] = "TU";       // add a response header
        HttpContext.Response.StatusCode = 200;

        return Content("Method: " + method + "\n" +
                       "Path: " + path + "\n" +
                       "Query: " + query + "\n" +
                       "name = " + name + "\n" +
                       "User-Agent: " + agent);
    }
}
```

Calling `GET /Home/Inspect?name=Ram&page=2` returned:

```http
HTTP/1.1 200 OK
Content-Length: 90
Content-Type: text/plain; charset=utf-8
Server: Kestrel
X-College: TU

Method: GET
Path: /Home/Inspect
Query: ?name=Ram&page=2
name = Ram
User-Agent: Mozilla/5.0
```

The `X-College: TU` header we set appears in the response.

| Laravel | ASP.NET Core |
|---|---|
| `$request->method()` | `Request.Method` |
| `$request->path()` | `Request.Path` |
| `$request->query('name')` | `Request.Query["name"]` |
| `$request->header('User-Agent')` | `Request.Headers["User-Agent"]` |
| `response()->header('X-College', 'TU')` | `Response.Headers["X-College"] = "TU"` |
| `abort(404)` | `return NotFound();` |

In practice you rarely read `Request` directly: **model binding** (Unit 4) fills your action's parameters from the query, route and form for you.

## 6. Calling HTTP from C#: four ways to read a response

> **Exam:** ✅ **Must know**, but small. `HttpClient` isn't named in the syllabus; it was asked in 2082 B6 under "HTTP request/response". Learn the four `ReadAs...` methods and when to use each, and nothing more.

Section 5 was your app **receiving** HTTP. This is your app **sending** a request to another server, for example calling a payment API or a weather service. The class is **`HttpClient`**, the equivalent of Laravel's `Http::get()`.

The response comes back as an `HttpResponseMessage`. Its body is in `response.Content`, and there are four ways to read it:

| # | Method | Gives you | Use when |
|---|---|---|---|
| 1 | `ReadAsStringAsync()` | `string` | text, HTML, or JSON you want to see raw |
| 2 | `ReadAsByteArrayAsync()` | `byte[]` | images, PDFs, any binary file |
| 3 | `ReadAsStreamAsync()` | `Stream` | **large** downloads: read bit by bit instead of loading all into memory |
| 4 | `ReadFromJsonAsync<T>()` | a C# object `T` | JSON APIs: converts the JSON straight into your class |

```csharp
using System.Net.Http.Json;

class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
}

class Program
{
    static async Task Main()
    {
        using HttpClient client = new HttpClient();
        string url = "http://localhost:5099/api/products/1";

        // Status and headers
        HttpResponseMessage response = await client.GetAsync(url);
        Console.WriteLine("Status: " + (int)response.StatusCode + " " + response.StatusCode);
        Console.WriteLine("Success? " + response.IsSuccessStatusCode);
        Console.WriteLine("Content-Type: " + response.Content.Headers.ContentType);

        // 1. As a string
        HttpResponseMessage r1 = await client.GetAsync(url);
        r1.EnsureSuccessStatusCode();                // throws if status is not 2xx
        string text = await r1.Content.ReadAsStringAsync();
        Console.WriteLine("1. String: " + text);

        // 2. As a byte array
        HttpResponseMessage r2 = await client.GetAsync(url);
        byte[] bytes = await r2.Content.ReadAsByteArrayAsync();
        Console.WriteLine("2. Bytes: " + bytes.Length + " bytes");

        // 3. As a stream
        HttpResponseMessage r3 = await client.GetAsync(url);
        using Stream stream = await r3.Content.ReadAsStreamAsync();
        using StreamReader reader = new StreamReader(stream);
        string fromStream = await reader.ReadToEndAsync();
        Console.WriteLine("3. Stream: " + fromStream);

        // 4. As a C# object (JSON deserialized)
        HttpResponseMessage r4 = await client.GetAsync(url);
        Product? product = await r4.Content.ReadFromJsonAsync<Product>();
        if (product != null)
        {
            Console.WriteLine("4. Object: " + product.Name + " costs Rs. " + product.Price);
        }

        // Shortcut: request + read as object in one call
        Product? again = await client.GetFromJsonAsync<Product>(url);
        Console.WriteLine("GetFromJsonAsync: " + again?.Name);

        // A failed request
        HttpResponseMessage missing = await client.GetAsync("http://localhost:5099/api/products/99");
        Console.WriteLine("Missing: " + (int)missing.StatusCode + " " + missing.StatusCode);
    }
}
```

Output (run against the Web API from the Unit 4 guide):

```
Status: 200 OK
Success? True
Content-Type: application/json; charset=utf-8
1. String: {"id":1,"name":"Pen","price":20}
2. Bytes: 32 bytes
3. Stream: {"id":1,"name":"Pen","price":20}
4. Object: Pen costs Rs. 20
GetFromJsonAsync: Pen
Missing: 404 NotFound
```

Notes:
- **Why a new request for each way?** A response body is meant to be **read once**. When this program first read the stream to the end and then called `ReadFromJsonAsync` on the same response, it crashed with `JsonReaderException: The input does not contain any JSON tokens`: the stream was already at its end. In real code you pick **one** way per response.
- `EnsureSuccessStatusCode()` throws `HttpRequestException` if the status isn't 2xx. Without it, check `IsSuccessStatusCode` yourself.
- A `404` is **not** an exception by itself: `GetAsync` returns normally and you check the status.
- Also mention, for full marks: **`response.StatusCode`** and **`response.Headers`** to read the status and headers.

| Laravel | ASP.NET Core |
|---|---|
| `Http::get($url)` | `await client.GetAsync(url)` |
| `$response->body()` | `ReadAsStringAsync()` |
| `$response->json()` | `ReadFromJsonAsync<T>()` |
| `$response->status()` | `response.StatusCode` |
| `$response->successful()` | `response.IsSuccessStatusCode` |
| `$response->throw()` | `response.EnsureSuccessStatusCode()` |

## 7. The MVC pattern

> **Exam:** ✅ **Must know.** Asked in 2079, 2080 and 2081. Learn the three roles, the request flow, and the "why it matters" list.

**MVC (Model–View–Controller)** is a design pattern that splits an application into three parts, each with **one responsibility** (separation of concerns).

| Part | Responsibility | In ASP.NET Core | In Laravel |
|---|---|---|---|
| **Model** | data, business rules, validation | classes in `Models/` (+ EF Core) | Eloquent models |
| **View** | the user interface (HTML) | Razor `.cshtml` files in `Views/` | Blade templates |
| **Controller** | receives the request, uses the model, picks the view | classes in `Controllers/` | controllers |

### How a request flows

![The controller handles the request, the view builds the HTML (MVC request flow)](mvc-flow.png)

```
 Browser                                                         
   │ 1. GET /Student/Details/1                                   
   ▼                                                             
 Routing ── 2. picks StudentController.Details(1)                
   ▼                                                             
 Controller ── 3. asks the Model for student 1 ──► Model (data)  
   │          ◄─ 4. Student { Name = "Ram" } ──────              
   │ 5. return View(student)                                     
   ▼                                                             
 View (Razor) ── 6. builds HTML using the student                
   ▼                                                             
 Browser ◄── 7. 200 OK + HTML                                    
```

The **controller is the coordinator**: it never builds HTML itself, and the view never talks to the database.

### Why MVC matters (2080 B4: "importance")

1. **Separation of concerns:** each part has one job, so code is easier to understand and maintain.
2. **Parallel development:** designers work on views while programmers work on controllers and models.
3. **Testability:** controllers and models can be unit-tested without a browser.
4. **Reuse:** one model can be shown by many views (web page, mobile API, PDF).
5. **Full control over HTML** and clean, SEO-friendly URLs through routing.
6. **Scalability:** large applications stay organised as they grow.

### "A patterns-based way to build dynamic websites" (2081 B5)

Explain the flow above, then name the ASP.NET Core features that support the pattern (all covered in Unit 4):

| Feature | Which part it serves |
|---|---|
| **Routing** | maps URLs to controller actions |
| **Model binding** | fills action parameters from the request |
| **Validation** (data annotations) | keeps rules in the model |
| **Dependency injection** | gives controllers their services |
| **Razor views, layouts, partials** | build HTML dynamically |
| **Tag helpers** | generate correct HTML from the model |
| **Filters** | run code before/after actions (auth, logging) |

### What breaks MVC: the fat controller

```csharp
public IActionResult Total(int id)
{
    var db = new AppDbContext();                                     // ❌ creates its own database
    var s = db.Students.Find(id);                                    // ❌ no null check
    return Content("<h1>" + s.Name + " fee: " + (s.Fee * 1.13m) + "</h1>", "text/html");
    //              ❌ HTML built in the controller   ❌ business rule (13% tax) in the controller
}
```

Each ❌ puts one part's job into another. The fix: inject the database (DI), move the tax calculation into the model or a service, return `NotFound()` if missing, and let a view build the HTML.

## 8. ASP.NET Core architecture

> **Exam:** ✅ **Must know.** The request path (Kestrel → middleware → endpoint) and the comparison table (Model B6).

**ASP.NET Core** is Microsoft's **cross-platform, open-source** framework for web apps and APIs. It's a complete rewrite of the older ASP.NET (sometimes called ASP.NET Framework).

### The request path

```
 Internet
    │
    ▼
 Reverse proxy (optional: Nginx, IIS, Apache)
    │
    ▼
 Kestrel  ← ASP.NET Core's built-in web server
    │  turns raw HTTP into an HttpContext
    ▼
 Middleware pipeline   (static files → routing → authentication → authorization → ...)
    │
    ▼
 Endpoint  (a controller action, a Razor page, or a minimal API)
    │
    ▼
 Response goes back through the middleware in reverse order, then out through Kestrel
```

- **Kestrel:** the cross-platform web server built into every ASP.NET Core app. This is why `Server: Kestrel` appeared in our responses. In production it usually sits behind a reverse proxy (Unit 9).
- **Middleware:** small components that each handle part of the request, in order (section 9).
- **Endpoint:** the code that finally produces the response.

### `Program.cs`: where it's all set up

```csharp
var builder = WebApplication.CreateBuilder(args);

// 1. Register services in the DI container
builder.Services.AddControllersWithViews();

var app = builder.Build();

// 2. Build the middleware pipeline (order matters)
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// 3. Map endpoints
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// 4. Start Kestrel and listen for requests
app.Run();
```

Read it as three phases: **register services → build the pipeline → map endpoints**. In .NET 5 and earlier, the same code was split into a `Startup.cs` class with `ConfigureServices()` (phase 1) and `Configure()` (phases 2–3).

| Laravel | ASP.NET Core |
|---|---|
| `public/index.php` + `bootstrap/app.php` | `Program.cs` |
| service providers (`register()`) | `builder.Services.Add...()` |
| middleware in `bootstrap/app.php` / `Kernel.php` | `app.Use...()` |
| `routes/web.php` | `app.MapControllerRoute(...)` or `[Route]` attributes |
| `php artisan serve` / PHP-FPM | Kestrel |

### Traditional ASP.NET vs ASP.NET Core (Model B6)

| ASP.NET (traditional) | ASP.NET Core |
|---|---|
| **Windows only** | **Cross-platform**: Windows, Linux, macOS |
| Runs only on **IIS** | Kestrel, behind IIS, Nginx, Apache, or in **Docker** |
| Closed source originally | **Open source** |
| Configuration in `web.config`, `Global.asax` | `appsettings.json`, environment variables, `Program.cs` |
| **No built-in** dependency injection | **Built-in** DI container |
| HTTP modules and handlers | Lightweight **middleware** pipeline |
| Depends on the large `System.Web` library | **Modular**: only the NuGet packages you use |
| Separate MVC and Web API frameworks | **Unified**: one framework for MVC and APIs |
| Slower | Much **faster**, high performance |

## 9. Middleware: the pipeline in detail

> **Exam:** 👍 **Should know.** "Order matters" is a common point in architecture answers. Custom middleware is in the mock questions.

**Middleware** is a component that sits in the request path. Each one can:
1. do something **before** the next middleware runs,
2. call the **next** middleware (or not: it can **short-circuit** and answer straight away),
3. do something **after** the next one finishes.

It's exactly Laravel middleware's `handle($request, $next)`, where `await next()` is `$next($request)`.

### Seeing the order

```csharp
app.Use(async (context, next) =>
{
    Console.WriteLine("1. first middleware: before");
    await next();
    Console.WriteLine("1. first middleware: after");
});

app.Use(async (context, next) =>
{
    Console.WriteLine("2. second middleware: before");
    await next();
    Console.WriteLine("2. second middleware: after");
});
```

The server console for one request:

```
1. first middleware: before
2. second middleware: before
GET /JsonDemo -> 200 in 4 ms
2. second middleware: after
1. first middleware: after
```

Like nested boxes: the request goes **in** 1 → 2 → endpoint, and the response comes **out** 2 → 1.

### A custom middleware class: timing every request

```csharp
using System.Diagnostics;

public class RequestTimerMiddleware
{
    private readonly RequestDelegate _next;

    public RequestTimerMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        Stopwatch watch = Stopwatch.StartNew();

        await _next(context);                       // pass to the next middleware

        watch.Stop();
        Console.WriteLine(context.Request.Method + " " + context.Request.Path +
                          " -> " + context.Response.StatusCode +
                          " in " + watch.ElapsedMilliseconds + " ms");
    }
}

// Program.cs
app.UseMiddleware<RequestTimerMiddleware>();
```

That's the `GET /JsonDemo -> 200 in 4 ms` line above.

### Short-circuiting: blocking a request

```csharp
public class ApiKeyMiddleware
{
    private readonly RequestDelegate _next;

    public ApiKeyMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (!context.Request.Headers.ContainsKey("X-Api-Key"))
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("API key missing");
            return;                                 // stop: don't call _next
        }

        await _next(context);
    }
}

// Program.cs: only for URLs starting with /api
app.UseWhen(ctx => ctx.Request.Path.StartsWithSegments("/api"),
            branch => branch.UseMiddleware<ApiKeyMiddleware>());
```

Tested:

```
GET /api/products/1                     → API key missing  [401]
GET /api/products/1  (X-Api-Key: abc)   → {"id":1,"name":"Pen","price":20}  [200]
GET /Home/Index                         → Home page  [200]   (not under /api, so not checked)
```

### Why order matters

```csharp
app.UseStaticFiles();     // 1
app.UseRouting();         // 2
app.UseAuthorization();   // 3  ❌ wrong: checks permissions...
app.UseAuthentication();  // 4  ...before knowing who the user is
```

Two bugs here:
1. **Authorization before authentication:** when authorization runs, nobody has identified the user yet, so even logged-in users are treated as anonymous and get redirected to the login page. **Authentication must come first.**
2. **Static files first** means images and CSS are served **before** any security check, so they're public. That's usually intended (CSS must load on the login page), but private files must not go in `wwwroot/`.

The standard order: `UseStaticFiles` → `UseRouting` → `UseAuthentication` → `UseAuthorization` → endpoints.

## 10. Project structure

> **Exam:** 👍 **Should know.** Appears in "creating a controller" and "requirements for rendering HTML" answers (Unit 4).

Created with `dotnet new mvc -n College`:

| ASP.NET Core | Purpose | Laravel equivalent |
|---|---|---|
| `Program.cs` | entry point: services, middleware, routes | `bootstrap/app.php`, `routes/web.php` |
| `Controllers/` | controllers; names **end in `Controller`** | `app/Http/Controllers/` |
| `Models/` | data classes | `app/Models/` |
| `Views/<Controller>/<Action>.cshtml` | views, found **by name** | `resources/views/` |
| `Views/Shared/_Layout.cshtml` | shared page layout | `resources/views/layouts/app.blade.php` |
| `wwwroot/` | public static files: CSS, JS, images | `public/` |
| `appsettings.json` | configuration, connection strings | `.env` and `config/` |
| `*.csproj` | project file and NuGet packages | `composer.json` |
| `bin/`, `obj/` | build output | `vendor/` (roughly) |

**Convention over configuration:** `StudentController.Details()` automatically uses `Views/Student/Details.cshtml`, with no registration needed.

## 11. Web Forms vs MVC, and web architectures

> **Exam:** 👍 **Should know.** Not asked in recent papers, but both are named in the [official syllabus](https://hamrocsit.com/semester/sixth/ncc/syllabus/) for Unit 3 ("common web application architectures", "ASP.NET and ASP.NET MVC"), so be ready for a short answer on either.

**ASP.NET Web Forms** was Microsoft's older, desktop-like model: drag controls onto a page and handle events like `Button_Click`.

| Web Forms | MVC |
|---|---|
| Event-driven (`Button_Click`), page controller | Front controller with routing |
| Uses **ViewState** (hidden field storing page state) | No ViewState: lighter pages |
| URL maps to a physical `.aspx` file | URL maps to an **action** |
| Server controls generate the HTML | **Full control** of the HTML |
| Hard to unit-test | Easy to unit-test |

**Common web architectures:**
- **Monolithic:** the whole app is one deployable unit (a typical Laravel app).
- **N-tier / layered:** presentation, business and data layers.
- **Clean architecture:** business logic at the centre, independent of the database and UI.
- **Microservices:** many small services, each deployed independently, talking over HTTP.

## 12. Common traps

> **Exam:** 🙂 **Good to know.** Saves time in labs and in "find the error" questions.

### Wrong method or Content-Type for the body

```http
GET /api/products HTTP/1.1          ❌ creating something with GET
Content-Type: text/html             ❌ the body is JSON, not HTML

{"name":"Pen","price":20}
```

Use `POST` and `Content-Type: application/json`. The success response should be **`201 Created`** with a `Location` header, not `200`. And an error like "name already exists" should be **`409 Conflict`**, not `200 OK` with an error message in the body.

### Reading the response body twice

See section 6: read it **once**, one way.

### Forgetting `await`

`client.GetAsync(url)` without `await` gives a `Task<HttpResponseMessage>`, not the response.

### Creating a new `HttpClient` for every request in a server app

Fine in a small console program, but in a web app it can exhaust connections under load. ASP.NET Core apps register it once with `builder.Services.AddHttpClient()` and inject `IHttpClientFactory`.

### Middleware in the wrong order

Authentication after authorization (section 9).

## 13. Exam answers

> **Exam:** ✅ **Must know.** Learn these by heart.

### Define HTTP and explain the request/response format (2078 B6, 2079 B9)

> **HTTP (HyperText Transfer Protocol)** is an application-layer, stateless, request/response protocol for communication between a client (browser) and a web server. The client sends a request; the server returns a response. Each request is independent.
>
> **Request message:** request line (method, path, HTTP version), headers, a blank line, and an optional body.
>
> ```http
> POST /Student/Create HTTP/1.1
> Host: www.college.edu.np
> Content-Type: application/x-www-form-urlencoded
> Content-Length: 23
>
> Name=Hari&Email=h@x.com
> ```
>
> **Response message:** status line (version, status code, reason phrase), headers, a blank line, and a body.
>
> ```http
> HTTP/1.1 200 OK
> Content-Type: text/html; charset=utf-8
> Content-Length: 21
>
> <h1>Student Hari</h1>
> ```
>
> **Methods:** GET (read), POST (create), PUT (replace), PATCH (partial update), DELETE (remove).
>
> **Status code classes:** 1xx informational, 2xx success (200, 201, 204), 3xx redirection (301, 302), 4xx client error (400, 401, 403, 404), 5xx server error (500).

### Explain the MVC pattern and its importance (2079 B9, 2080 B4, 2081 B5)

> **MVC (Model–View–Controller)** is an architectural pattern that separates an application into three components:
> - **Model:** the data and business logic, including validation rules.
> - **View:** the user interface; in ASP.NET Core, Razor views (`.cshtml`) that generate HTML.
> - **Controller:** handles the incoming request, works with the model, and selects the view to return.
>
> **Flow:** the browser sends a request → routing selects a controller action → the controller gets data from the model → it passes the model to a view → the view renders HTML → the response is sent to the browser.
>
> *(draw the diagram from section 7)*
>
> **Importance:** separation of concerns, easier maintenance, parallel development, unit testing, reusable models with multiple views, full control over HTML, clean URLs through routing.
>
> **For "patterns-based dynamic websites":** add that ASP.NET Core supports the pattern with routing, model binding, validation attributes, dependency injection, filters, Razor views/layouts/partials and tag helpers, so HTML is generated dynamically from the model while each concern stays separate.

### Four ways to read an HTTP response (2082 B6)

> After sending a request with `HttpClient` (`HttpResponseMessage res = await client.GetAsync(url);`), the body in `res.Content` can be read as:
> 1. **String:** `await res.Content.ReadAsStringAsync()`, for text, HTML or raw JSON.
> 2. **Byte array:** `await res.Content.ReadAsByteArrayAsync()`, for binary data such as images and PDFs.
> 3. **Stream:** `await res.Content.ReadAsStreamAsync()`, for large content read in parts.
> 4. **Typed object:** `await res.Content.ReadFromJsonAsync<Product>()`, which deserializes JSON into a C# object.
>
> The status is read from `res.StatusCode` / `res.IsSuccessStatusCode` (or `res.EnsureSuccessStatusCode()`), and headers from `res.Headers` and `res.Content.Headers`.
>
> *(add the code from section 6)*

### ASP.NET Core architecture vs traditional ASP.NET (Model B6)

> A request reaches **Kestrel**, ASP.NET Core's cross-platform web server (optionally behind a reverse proxy such as IIS or Nginx). Kestrel creates an `HttpContext` and passes it through the **middleware pipeline** (static files, routing, authentication, authorization...), configured in `Program.cs`. The pipeline ends at an **endpoint** such as a controller action, and the response travels back through the middleware in reverse order. Services are registered in the built-in **DI container**.
>
> *(add the `Program.cs` code and the comparison table from section 8)*

## 14. Practice

1. Write the full HTTP **request** a browser sends when you submit a login form with `email` and `password`, and the **response** that redirects to `/Dashboard` and sets a cookie. (Sections 2, 3)
2. For each, give the status code: a created product; a deleted product; a wrong password; a logged-in student opening the admin page; a missing page; a database crash. (Section 3)
3. Explain why sending `POST /payments` twice is dangerous but `PUT /students/5` twice isn't. (Section 4)
4. Write an action that returns the value of the query string `?city=...`, and adds a response header `X-Powered-By: College`. (Section 5)
5. Write a console program that downloads `https://example.com/logo.png` and saves it to a file. Which of the four ways do you use, and why? (Section 6)
6. Draw the MVC flow for `GET /Student/Details/5` when student 5 doesn't exist. What changes? (Sections 7, 8)
7. Write a middleware that adds the header `X-Response-Time` to every response. Where in `Program.cs` do you register it, and why there? (Section 9. Trap: headers can't be changed once the body has started sending, so setting them **after** `await _next(context)` fails. Look up `context.Response.OnStarting(...)`.)
8. Write the MVC short answer (2080 B4) from memory in 10 minutes, then compare with section 13.
