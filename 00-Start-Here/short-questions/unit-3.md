# Unit 3 (HTTP and ASP.NET Core): must-see short questions

Section B only (5 marks, about 13 minutes each). Full answers: [exam-answers/unit-3.md](../exam-answers/unit-3.md) · Long questions: [9-long-questions.md](../9-long-questions.md)

**Format of every answer:** 2-line definition → table or diagram → small code (only if needed) → 4–5 points. Keywords alone scored 1.5/5 tonight; each point needs a full sentence.

---

## Must-see list

| # | Question | Asked as a short question | Times | Priority |
|---|---|---|---|---|
| 1 | MVC pattern: explain it and its importance | 2081 B5, 2080 B4, 2079 B9 | 3 | 🔴 |
| 2 | Define HTTP; request and response message format | 2078 B6, 2079 B9 | 2 | 🟠 |
| 3 | Four ways to read an HTTP response | 2082 B6 | 1 | 🟢 |
| 4 | ASP.NET Core architecture vs traditional ASP.NET | Model B6 | model | 🟢 |
| 5 | *Likely:* middleware and the request pipeline | — | 0 | 🟠 |
| 6 | *Likely:* ASP.NET Web Forms vs ASP.NET MVC | — | 0 | 🟢 |
| 7 | *Likely:* HTTP methods and status codes | — | 0 | 🟢 |

---

## 1. MVC pattern 🔴 (asked 3 years running)

> *MVC (Model-View-Controller) is a design pattern that separates an application into the Model (data and business rules), the View (user interface) and the Controller (handles requests and connects the two).*

| Part | Role | Example (Student app) |
|---|---|---|
| **Model** | data + rules | `Student` class (`[Required]`), `StudentService` |
| **View** | HTML output, no logic | `Views/Student/Index.cshtml` |
| **Controller** | receives the request, gets data, picks the view | `StudentController.Index()` |

```
Browser ─① GET /Student/Index─► Routing ─②─► StudentController.Index()
                                                │ ③ asks the Model (StudentService.GetAll())
                                                ▼
                                    ④ return View(students) → Index.cshtml renders HTML
Browser ◄────────────⑤ HTML response───────────┘
```
**Importance:**
- **Separation of concerns:** changing the HTML doesn't touch data code
- **Parallel development:** designers on views, developers on controllers
- **Testability:** controllers and models tested without a browser
- **Reusability:** one model serves many views (HTML page, JSON API)
- **Control** over HTML and clean URLs (`/Student/Edit/5`), unlike Web Forms

## 2. HTTP and its messages 🟠

> *HTTP (HyperText Transfer Protocol) is a stateless, request–response, application-layer protocol for communication between a client (browser) and a web server.*

```
POST /Student/Create HTTP/1.1                     ← request line: method, URL, version
Host: localhost:5004                              ← headers
Content-Type: application/x-www-form-urlencoded
                                                  ← blank line
Name=Hari&Age=18                                  ← body

HTTP/1.1 302 Found                                ← status line: version, code, reason
Location: /Student                                ← headers
Set-Cookie: ...
                                                  ← blank line
(body: HTML or JSON; empty for this 302)          ← body
```

| Part | Request | Response |
|---|---|---|
| first line | **request line** (method URL version) | **status line** (version code reason) |
| headers | Host, Content-Type, Cookie, User-Agent | Content-Type, Set-Cookie, Location |
| blank line | ends the headers | same |
| body | form data / JSON (empty for GET) | HTML / JSON |

Status groups: 1xx info · 2xx success · 3xx redirect · 4xx client error · 5xx server error.

## 3. Four ways to read an HTTP response 🟢

```csharp
HttpClient client = new HttpClient();
HttpResponseMessage res = await client.GetAsync("https://example.com/api/students/1");
res.EnsureSuccessStatusCode();                                  // throws if not 2xx

string text = await res.Content.ReadAsStringAsync();            // 1. as a string (HTML, raw JSON)
byte[] bytes = await res.Content.ReadAsByteArrayAsync();        // 2. as bytes (images, PDFs)
Stream stream = await res.Content.ReadAsStreamAsync();          // 3. as a stream (large content)
Student? s = await res.Content.ReadFromJsonAsync<Student>();    // 4. as a typed object (JSON)
```
Also available: `res.StatusCode`, `res.IsSuccessStatusCode`, `res.Headers`. In real code, read the body **once**, with one of the four.

## 4. ASP.NET Core architecture vs traditional ASP.NET 🟢

```
Browser → (IIS/Nginx) → Kestrel → Middleware pipeline → Routing → Controller action → Response
```

| Traditional ASP.NET | ASP.NET Core |
|---|---|
| Windows + IIS only | cross-platform; Kestrel (+ IIS/Nginx) |
| `System.Web`, one heavy assembly | modular NuGet packages |
| `Global.asax`, `web.config` | `Program.cs`, `appsettings.json` |
| no built-in DI | DI built in |
| MVC and Web API separate | unified |
| slower, closed release cycle | fast, open source, side-by-side |

## 5. *Likely:* middleware 🟠

> *Middleware is a component in the request pipeline that can handle a request, pass it to the next component, and act on the response on the way back. The order is set in `Program.cs`.*

```csharp
app.UseHttpsRedirection();     // redirect http → https
app.UseStaticFiles();          // serve wwwroot files
app.UseRouting();              // match the URL to an endpoint
app.UseAuthentication();       // who are you
app.UseAuthorization();        // are you allowed
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
```
- **Order matters** (authentication before authorization)
- A middleware can **short-circuit** (return without calling the next one)
- Custom middleware: `app.Use(async (context, next) => { …; await next(); … });`
- Laravel twin: middleware in `Kernel.php` / `bootstrap/app.php`

## 6. *Likely:* Web Forms vs MVC 🟢

| Web Forms | MVC |
|---|---|
| event-driven (`Button_Click`) | request → controller action |
| server controls + ViewState | plain HTML + Razor |
| little control over HTML | full control over HTML |
| hard to unit-test | easy to test |
| `.aspx` page = URL | routing, clean URLs |

## 7. *Likely:* HTTP methods 🟢

| Method | Use | Safe | Idempotent |
|---|---|---|---|
| GET | read | ✅ | ✅ |
| POST | create / submit a form | ❌ | ❌ |
| PUT | replace | ❌ | ✅ |
| PATCH | partly update | ❌ | ❌ |
| DELETE | remove | ❌ | ✅ |

---

## 60-second card

- MVC: Model = data, View = HTML, Controller = request handler; draw the 5-step flow
- MVC benefits: separation, parallel work, testability, reuse, HTML/URL control
- HTTP: stateless request–response; request line / status line → headers → blank line → body
- 2xx ok · 3xx redirect · 4xx client error · 5xx server error
- Read a response: `ReadAsStringAsync`, `ReadAsByteArrayAsync`, `ReadAsStreamAsync`, `ReadFromJsonAsync<T>`
- Core vs old ASP.NET: cross-platform, Kestrel, middleware, built-in DI, `Program.cs`
- Middleware order matters; authentication before authorization
