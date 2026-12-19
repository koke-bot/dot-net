# Unit 3: HTTP and ASP.NET Core (3 hrs)

Full tutorial with tested code, exam priorities and Laravel comparisons: [6-deep-dive.md](6-deep-dive.md)

The MVC pattern and the HTTP message format are the two answers to know by heart.

## HTTP and its messages (2078 B6, 2079 B9)

HTTP (HyperText Transfer Protocol) is a stateless, application-layer request/response protocol between client and server.

**Request format:** request line, headers, blank line, optional body.

```http
POST /students/create HTTP/1.1
Host: www.college.edu.np
Content-Type: application/x-www-form-urlencoded
Content-Length: 15

name=Ram&age=22
```

**Response format:** status line, headers, blank line, body.

```http
HTTP/1.1 200 OK
Content-Type: text/html
Content-Length: 20

<h1>Student Ram</h1>
```

| Method | Use | Status code | Meaning |
| --- | --- | --- | --- |
| GET | Read | 200 / 201 | OK / Created |
| POST | Create | 301 / 302 | Moved / Found (redirect) |
| PUT | Replace | 400 / 401 | Bad request / Unauthorized |
| PATCH | Partial update | 403 / 404 | Forbidden / Not found |
| DELETE | Remove | 500 | Internal server error |

## Four ways to read an HTTP response (2082 B6)

Use `HttpClient` to call the service, then read the body in any of these ways:

```csharp
using HttpClient client = new HttpClient();
HttpResponseMessage res = await client.GetAsync(url);
res.EnsureSuccessStatusCode();

string text   = await res.Content.ReadAsStringAsync();              // 1. string
byte[] bytes  = await res.Content.ReadAsByteArrayAsync();           // 2. bytes, e.g. image
Stream stream = await res.Content.ReadAsStreamAsync();              // 3. stream, large data
Product? p    = await res.Content.ReadFromJsonAsync<Product>();     // 4. JSON to object
```

Also mention `res.StatusCode` and `res.Headers` for the status and headers.

## MVC pattern (2079 B9, 2080 B4, 2081 B5)

MVC splits an application into three parts so that each has one responsibility.

![The controller handles the request, the view builds the HTML (MVC request flow)](mvc-flow.png)

- **Model:** data, business rules and validation.
- **View:** the user interface, written in Razor.
- **Controller:** receives the request, uses the model and picks the view.

**Why it matters:**

- Separation of concerns makes code easier to maintain.
- Designers and programmers can work in parallel.
- Controllers and models can be unit tested.
- One model can serve many views.
- Full control over HTML, and clean URLs through routing.

**For "patterns-based way to build dynamic websites" (2081 B5):** explain the diagram, then name the features that support it: routing, model binding, validation, dependency injection, filters, Razor and tag helpers.

## ASP.NET Core architecture (Model B6)

A request reaches Kestrel, passes through a middleware pipeline, and ends at an endpoint such as a controller action. The response travels back through the same middleware in reverse.

```csharp
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();      // register services

var app = builder.Build();
app.UseStaticFiles();                            // middleware, order matters
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
app.Run();
```

In .NET 5 and earlier, the same code sits in `Startup.cs`, in `ConfigureServices()` and `Configure()`.

| ASP.NET (traditional) | ASP.NET Core |
| --- | --- |
| Windows only | Cross-platform |
| Runs on IIS | Kestrel, IIS, Nginx, Apache, Docker |
| `web.config`, `Global.asax` | `appsettings.json`, `Program.cs` |
| No built-in DI container | Built-in DI |
| HTTP modules and handlers | Lightweight middleware |
| Depends on `System.Web` | Modular NuGet packages |

## Project structure and conventions

- `Controllers/`: names end in `Controller`.
- `Models/`: data classes.
- `Views/<Controller>/<Action>.cshtml`: matched by name.
- `wwwroot/`: static files such as CSS and JavaScript.
- `appsettings.json`: settings and connection strings.
- `Program.cs`: entry point.

## ASP.NET Web Forms vs ASP.NET MVC

| Web Forms | MVC |
| --- | --- |
| Event driven, page controller | Front controller with routing |
| Uses ViewState | No ViewState |
| URL maps to an `.aspx` file | URL maps to an action |
| Server controls generate HTML | Full control of HTML |
| Hard to unit test | Easy to unit test |

## Common web architectures

- **Monolithic:** the whole app is one unit.
- **N-tier / layered:** presentation, business and data layers.
- **Clean architecture:** business logic sits at the centre and does not depend on the database or UI.
- **Microservices:** small services deployed independently.
