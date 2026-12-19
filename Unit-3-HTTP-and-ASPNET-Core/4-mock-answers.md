# Unit 3: mock answers

Try [3-mock-questions.md](3-mock-questions.md) first.

## Q1. Find the errors in an HTTP exchange (5 marks)

| Fault | Correction |
| --- | --- |
| `GET` used to create | `POST` |
| No `Host` header | Required in HTTP/1.1 |
| `text/html` for a JSON body | `application/json` |
| No `Content-Length` | Send it, or use chunked transfer |
| `200 OK` for a failure | `409 Conflict` |

```http
POST /api/products HTTP/1.1
Host: shop.com
Content-Type: application/json
Content-Length: 25

{"name":"Pen","price":20}
```

```http
HTTP/1.1 409 Conflict
Content-Type: application/json

{"error":"name already exists"}
```

A successful create should return `201 Created` with a `Location` header.

---

## Q2. PUT vs POST vs PATCH, and idempotency (5 marks)

**Idempotent** means that repeating the same request leaves the server in the same state as sending it once.

| Method | Purpose | Idempotent |
| --- | --- | --- |
| POST | Create or process | No |
| PUT | Replace the whole resource | Yes |
| PATCH | Change some fields | Not guaranteed |
| DELETE | Remove | Yes |

- Retrying `POST /payments` can charge the customer twice.
- Retrying `PUT /payments/abc123` writes the same payment again, so there is one charge.

**Safe retry:** the client sends a unique key, for example in an `Idempotency-Key` header. The server stores the key with the result and returns the stored result when the key repeats.

---

## Q3. Middleware order bug (5 marks)

- **Login problem:** authorization runs before authentication, so the user has not been identified when access is checked. Every user looks anonymous. Swap them: `UseAuthentication()` first, then `UseAuthorization()`.
- **Images:** `UseStaticFiles()` is first and ends the request when it finds a file, so later middleware never runs. This is correct for public images. Private files should sit outside `wwwroot` and be returned by an action with `[Authorize]`.

```csharp
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapDefaultControllerRoute();
```

**Note:** `WebApplication` adds authentication middleware automatically when authentication services are registered, so the bug may be hidden in newer projects. The correct order should still be written.

---

## Q4. Write custom middleware (5 marks)

```csharp
public class ApiKeyMiddleware
{
    private readonly RequestDelegate _next;
    public ApiKeyMiddleware(RequestDelegate next) { _next = next; }

    public async Task InvokeAsync(HttpContext context)
    {
        var watch = System.Diagnostics.Stopwatch.StartNew();
        if (!context.Request.Headers.ContainsKey("X-Api-Key"))
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("API key missing");
            return;                        // short-circuit
        }
        await _next(context);              // go to the next middleware
        Console.WriteLine($"{context.Request.Path} took {watch.ElapsedMilliseconds} ms");
    }
}
```

Register it with `app.UseMiddleware<ApiKeyMiddleware>();` before the endpoints.

**Order:** code before `_next` runs on the way in. Code after `_next` runs on the way out, in reverse order. Returning without calling `_next` stops the pipeline.

---

## Q5. Refactor a fat controller (5 marks)

**Problems**

- It creates the context with `new`, so it is tightly coupled and hard to test.
- The 13% tax rule is in the controller.
- HTML is built in the controller, with no encoding, so it allows XSS.
- A missing student causes a `NullReferenceException`.

```csharp
// Business rule in a service
public interface IFeeService { decimal WithTax(decimal fee); }
public class FeeService : IFeeService
{
    public decimal WithTax(decimal fee) { return fee * 1.13m; }
}

// View model
public class FeeViewModel
{
    public string Name { get; set; } = "";
    public decimal Total { get; set; }
}

// Thin controller
public class FeeController : Controller
{
    private readonly AppDbContext _db;
    private readonly IFeeService _fees;
    public FeeController(AppDbContext db, IFeeService fees) { _db = db; _fees = fees; }

    public IActionResult Total(int id)
    {
        var s = _db.Students.Find(id);
        if (s == null) return NotFound();
        return View(new FeeViewModel { Name = s.Name, Total = _fees.WithTax(s.Fee) });
    }
}
```

```html
@model FeeViewModel
<h1>@Model.Name fee: @Model.Total</h1>
```

---

## Q6. Trace a request from end to end (10 marks)

**Diagram:** `Browser → DNS → Nginx/IIS → Kestrel → Middleware → Routing → Controller ⇄ Model/DB → View → HTML back through the middleware`

1. The browser finds the IP address using **DNS** and opens a TCP and TLS connection.
2. It sends the request:

```http
GET /Student/Details/5 HTTP/1.1
Host: college.edu.np
Accept: text/html
```

3. The **reverse proxy** handles HTTPS and forwards the request to **Kestrel**.
4. Kestrel creates an `HttpContext` and passes it to the **middleware** pipeline.
5. **Routing** matches `{controller}/{action}/{id?}` to `StudentController.Details`, with `id = 5`.
6. Authentication and authorization run.
7. The **DI container** creates the controller and injects `AppDbContext`.
8. **Model binding** converts the route value "5" to `int id`.
9. The action asks the **model**, and EF Core runs a parameterized SELECT.
10. `View(student)` runs `Views/Student/Details.cshtml`, and **Razor** produces encoded HTML.
11. The response passes back through the middleware to the browser:

```http
HTTP/1.1 200 OK
Content-Type: text/html; charset=utf-8

<h2>Ram</h2>
```

12. The browser parses the HTML and requests CSS, JavaScript and images, served by `UseStaticFiles()`.

**If student 5 does not exist:** `Find` returns null, the action returns `NotFound()`, and the status line is `HTTP/1.1 404 Not Found`. Without the null check, the view would throw an exception and the user would get 500.

**Marking guide:** diagram 2, steps 5, messages 2, missing case 1.
