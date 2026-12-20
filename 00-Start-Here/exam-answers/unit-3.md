# Unit 3 (HTTP and ASP.NET Core): exam answers only

No concepts here, only **what to write**. Every Unit 3 question from 2078–2082 plus the model paper, with the answer ready to reproduce. For explanations, see [Unit 3 notes](../../Unit-3-HTTP-and-ASPNET-Core/7-hands-on-notes.md).

**Priority:** 🔴 asked 3+ times · 🟠 asked twice · 🟢 asked once or only in the model paper.

---

## How to score from this unit

Unit 3 is **short questions only** (5 marks each), about one a year. Only two topics really repeat:

| Topic | Asked | Priority |
|---|---|---|
| **MVC pattern** | 2079 B9, 2080 B4, 2081 B5 | 🔴 three years running |
| **HTTP + request/response messages** | 2078 B6, 2079 B9 | 🟠 |
| Four ways to read an HTTP response | 2082 B6 | 🟢 |
| ASP.NET Core architecture vs traditional ASP.NET | Model B6 | 🟢 |

**Where marks are lost:** writing keywords instead of explanations. For a 5-mark answer, always give **definition → table or diagram → example from your Student app → 5–6 points**. A list of keywords ("modular, flexible, clean") scored 1.5/5 tonight. The same ideas, each expanded into a sentence, score 5/5.

---

## The past questions, with answers

### 2081 B5 / 2080 B4 / 2079 B9 🔴: *The MVC pattern: explain it, its importance, how it gives a patterns-based way to build dynamic websites.*

**Definition (1 mark)**
> *MVC (Model-View-Controller) is a design pattern that separates an application into three parts: the **Model** (data and business rules), the **View** (the user interface) and the **Controller** (handles requests and connects the model and the view).*

**The three parts (1 mark)**

| Part | Job | In the Student app |
|---|---|---|
| **Model** | data + business rules (including validation) | `Student` class with `[Required]`, `[Range]`; `StudentService` |
| **View** | shows data as HTML; no business logic | `Views/Student/Index.cshtml` (Razor) |
| **Controller** | receives the request, asks the model for data, chooses the view | `StudentController` with `Index()`, `Create()`, … |

**Request flow (1 mark): draw this**

```
Browser ──① GET /Student/Index──► Routing ──②──► StudentController.Index()
                                                       │ ③ asks the Model
                                                       ▼
                                                StudentService.GetAll()
                                                       │ returns List<Student>
                                                       ▼
                                             ④ return View(students)
                                                       │
                                                       ▼
                                          Index.cshtml renders the HTML
Browser ◄──────────────⑤ HTML response─────────────────┘
```

1. The browser sends the request.
2. **Routing** maps `/Student/Index` to `StudentController.Index()`.
3. The **controller** asks the **model** for the data.
4. It passes the data to the **view**.
5. The **view** renders HTML, which is sent back.

**Importance (2 marks): each point is a full sentence**
1. **Separation of concerns:** the UI, logic and data live in separate places, so changing the HTML doesn't touch the data code.
2. **Easier maintenance:** storage can change (list → database) without touching any view.
3. **Testability:** controllers and models can be unit-tested without a browser.
4. **Parallel development:** a designer works on the views while a developer works on the controllers.
5. **Reusability:** one model feeds many views (list, details, edit, and a JSON API).
6. **Full control over HTML and clean URLs** (`/Student/Details/21`), unlike Web Forms.

**"Patterns-based way to build dynamic websites" (2081 B5), one extra paragraph:**
> *ASP.NET Core MVC implements this pattern with routing (URL → controller action), model binding (request data → model objects), validation attributes, dependency injection, and Razor views with tag helpers. Pages are generated dynamically on the server from the model for each request, while each concern stays in its own layer.*

---

### 2078 B6 / 2079 B9 🟠: *Define HTTP. Explain the request and response message format with an example.*

**Definition**
> *HTTP (HyperText Transfer Protocol) is a stateless, request–response, application-layer protocol used for communication between a client (browser) and a web server. Each request is independent; the server does not remember earlier requests.*

**Request message**

```
POST /Student/Create HTTP/1.1                       ← request line: METHOD  URL  VERSION
Host: localhost:5004                                ┐
Content-Type: application/x-www-form-urlencoded     │ headers (name: value)
Content-Length: 16                                  ┘
                                                    ← blank line (end of headers)
Name=Hari&Age=18                                    ← body (empty for GET)
```

**Response message**

```
HTTP/1.1 200 OK                                     ← status line: VERSION  CODE  REASON
Content-Type: text/html; charset=utf-8              ┐ headers
Content-Length: 512                                 ┘
                                                    ← blank line
<html> … list of students … </html>                 ← body
```

| Part | Request | Response |
|---|---|---|
| First line | **request line**: method + URL + version | **status line**: version + status code + reason |
| Headers | `Host`, `Content-Type`, `Cookie`, `User-Agent`, `Accept` | `Content-Type`, `Content-Length`, `Set-Cookie`, `Location` |
| Blank line | separates headers from body | same |
| Body | form data / JSON (none for GET) | HTML / JSON |

**Common methods:** GET (read), POST (create/change), PUT (replace), PATCH (partial change), DELETE (remove).

**Status code classes:** 1xx informational · **2xx success** (200 OK, 201 Created) · **3xx redirect** (301, 302) · **4xx client error** (400, 401, 403, 404) · **5xx server error** (500).

---

### 2082 B6 🟢: *Any four ways to read the HTTP response in ASP.NET Core.*

> *`HttpClient` sends a request and returns an `HttpResponseMessage`. Its `Content` can be read in four ways, depending on what the server sent.*

```csharp
HttpClient client = new HttpClient();
HttpResponseMessage res = await client.GetAsync("https://example.com/api/students/1");
res.EnsureSuccessStatusCode();                                        // throw if not 2xx

string text = await res.Content.ReadAsStringAsync();                  // 1. as a string
byte[] bytes = await res.Content.ReadAsByteArrayAsync();              // 2. as bytes
Stream stream = await res.Content.ReadAsStreamAsync();                // 3. as a stream
Student? student = await res.Content.ReadFromJsonAsync<Student>();    // 4. as a typed object
```

| Method | Returns | Use for |
|---|---|---|
| `ReadAsStringAsync()` | `string` | HTML, raw JSON, text |
| `ReadAsByteArrayAsync()` | `byte[]` | images, PDFs, files |
| `ReadAsStreamAsync()` | `Stream` | large downloads (read piece by piece) |
| `ReadFromJsonAsync<T>()` | `T` object | JSON from an API, deserialised directly |

Also useful: `res.StatusCode`, `res.IsSuccessStatusCode`, `res.Headers`. (In real code, read the body **once**, using one of the four.)

---

### Model B6 🟢: *ASP.NET Core architecture, compared with traditional ASP.NET.*

> *In ASP.NET Core, a request is received by **Kestrel** (the built-in cross-platform web server, optionally behind IIS or Nginx), wrapped in an `HttpContext`, passed through a **middleware pipeline** configured in `Program.cs`, routed to an **endpoint** (a controller action), and the response travels back through the middleware.*

```
Browser → (IIS/Nginx) → Kestrel → Middleware pipeline → Routing → Controller action → Response
                                  (HTTPS redirect, static files, authentication, authorization)
```

```csharp
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();          // 1. register services (DI)
var app = builder.Build();
app.UseHttpsRedirection();                           // 2. middleware, in order
app.UseRouting();
app.UseAuthorization();
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");   // 3. endpoints
app.Run();                                           // 4. start Kestrel
```

| Traditional ASP.NET (.NET Framework) | ASP.NET Core |
|---|---|
| Windows only, IIS only | cross-platform; Kestrel (+ IIS / Nginx) |
| `System.Web`: one heavy assembly | modular, NuGet packages |
| `Global.asax`, `web.config` | `Program.cs`, `appsettings.json` |
| DI not built in | DI built in |
| separate MVC and Web API frameworks | MVC + Web API unified |
| closed-source release cycle | open source, side-by-side versions |
| slower | high performance |

---

## If they ask something new

Syllabus topics not yet asked in a real paper. One ready answer each.

### Middleware 🟢
> *Middleware is a component in the ASP.NET Core request pipeline. Each middleware receives the request, can do work, then either passes it to the next one (`next()`) or ends it (short-circuits); on the way back it can modify the response. The order in `Program.cs` is the order they run.*

```csharp
app.Use(async (context, next) =>
{
    Console.WriteLine("Before: " + context.Request.Path);
    await next();                                   // call the next middleware
    Console.WriteLine("After: " + context.Response.StatusCode);
});
```
Built-in examples: `UseHttpsRedirection`, `UseStaticFiles`, `UseRouting`, `UseAuthentication`, `UseAuthorization`, `UseSession`. **Order matters:** authorization must come after routing. **Laravel twin:** middleware in `bootstrap/app.php`.

### ASP.NET Web Forms vs ASP.NET MVC 🟢

| Web Forms | MVC |
|---|---|
| **page controller**: each URL is a `.aspx` file with its code-behind | **front controller**: routing sends every request to a controller action |
| event-driven (`Button_Click`) | action methods |
| **ViewState** hides statelessness (heavy pages) | no ViewState; stateless, light pages |
| server controls generate the HTML | full control of HTML (Razor) |
| hard to unit-test | easy to test |
| URLs are files (`student.aspx?id=5`) | clean URLs (`/Student/Details/5`) |
| .NET Framework only | ASP.NET Core (cross-platform) |

### Common web application architectures 🟢
> *Monolithic (one deployable unit), layered / N-tier (presentation, business and data layers), clean architecture (a business core independent of UI and database, dependencies pointing inward) and microservices (small, independently deployed services communicating over HTTP).*

| | Monolithic | Layered | Clean | Microservices |
|---|---|---|---|---|
| Structure | one project | horizontal layers | core in the centre | many small services |
| Deploy | one unit | one unit | one unit | each service separately |
| Best for | small apps | most business apps | long-lived, complex apps | large systems, many teams |

### HTTP methods: safe and idempotent 🟢

| Method | Use | Safe | Idempotent |
|---|---|---|---|
| GET | read | ✅ | ✅ |
| POST | create | ❌ | ❌ |
| PUT | replace | ❌ | ✅ |
| PATCH | partial update | ❌ | not guaranteed |
| DELETE | remove | ❌ | ✅ |

*Safe* = changes nothing on the server. *Idempotent* = sending it twice has the same effect as once. HTML forms can only send GET and POST.

---

## Last-minute card

- **MVC:** Model = data + rules · View = HTML · Controller = handles the request, picks the view. **Draw the flow.** Benefits: separation, maintenance, testing, parallel work, reuse, clean URLs.
- **HTTP:** stateless request–response protocol. **Request** = request line + headers + blank line + body. **Response** = **status line** + headers + blank line + **body**. Give the `POST /Student/Create` example.
- **Status codes:** 2xx success, 3xx redirect, 4xx client error, 5xx server error (200, 302, 404, 500).
- **Read a response:** `ReadAsStringAsync`, `ReadAsByteArrayAsync`, `ReadAsStreamAsync`, `ReadFromJsonAsync<T>`.
- **Core architecture:** Kestrel → middleware pipeline → routing → controller → response; cross-platform, built-in DI, `Program.cs`.
- **Middleware:** components in order; each calls `next()` or short-circuits.
