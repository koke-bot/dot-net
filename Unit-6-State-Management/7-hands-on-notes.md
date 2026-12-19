# Unit 6: hands-on notes (state management)

This unit has not been built in the `learning` app yet, so every topic below is ⏳. The examples **extend your Student CRUD app** (`Student {Id, Name, Age}`, `StudentService` with `AddSingleton`, `StudentController` with `RedirectToAction` after Create). Every C# snippet was compiled and tested with `curl` in a scratch `dotnet new mvc` app on .NET 10. Outputs shown are the ones actually seen. The short theory is in [1-guide.md](1-guide.md).

**Marks:** ✅ must know · 👍 should know · 🙂 good to know · ⏭️ beyond the exam.

## Contents

1. [Why state management is needed (HTTP is stateless)](#1-why-state-management-is-needed-) ✅
2. [Session state](#2-session-state-) ✅
3. [TempData vs Session vs ViewData/ViewBag](#3-tempdata-vs-session-vs-viewdataviewbag-) 👍
4. [HttpContext and caching](#4-httpcontext-and-caching-) 👍
5. [Cookies](#5-cookies-) ✅
6. [Query string and hidden fields](#6-query-string-and-hidden-fields-) ✅
7. [The two-page program (P1 → P2)](#7-the-two-page-program-p1--p2-) ✅
8. [Past questions, year by year](#8-past-questions-year-by-year)

---

## 1. Why state management is needed ⏳

> **Exam:** ✅ 2081 B6, 2080 A2 (part), 2079 B6 (part), 2078 A3 (part). Asked in four different years from four different angles. Learn: what "stateless" means, why it is a problem, and the client-side vs server-side table.

### Concepts

#### 1.1 HTTP is stateless (link to Unit 3)

Each request is a separate conversation. When it ends, the server forgets you.

```
Request 1: POST /Account/Login   name=Ram   → server: "OK, logged in"
Request 2: GET  /Student/Index              → server: "Who are you?"
```

Nothing in request 2 says "I am the Ram from request 1". You already saw this inside your own app:

| What you saw in `learning` | Why |
|---|---|
| A controller field `private List<Student> students` lost edits | a **new controller object per request** |
| `StudentService` with `AddSingleton` kept the list | one object **for the whole app**, shared by **all users** |

A singleton fixes "remember between requests", but not "remember **per user**". If Ram and Sita both use the app, a singleton cart would be one cart for both. State management gives each user their own data.

**Analogy:** HTTP is a shop counter with a new clerk every time you walk up. State management is either a **token you carry** (client-side: cookie, hidden field) or a **locker at the shop with your number** (server-side: session).

**Exam definition:** *State management is the set of techniques used to keep user and page data across multiple requests, because HTTP is stateless and does not remember earlier requests.*

#### 1.2 Advantages of stateless HTTP (2078 A3)

Stateless is a **design choice**, not a bug.

| Advantage | Why |
|---|---|
| Simple server | nothing to remember between requests |
| Scales well | any server in a farm can answer any request |
| Fault tolerant | one failed request doesn't break the next |
| Less memory | no per-client data kept |
| Easy caching | the same request gives the same response |

#### 1.3 Client-side vs server-side techniques (2081 B6, 2079 B6)

| Client-side (data travels with the browser) | Server-side (data stays on the server) |
|---|---|
| **Cookies**: small text stored by the browser | **Session**: per-user data, only an ID in a cookie |
| **Query string**: `?name=Ram` in the URL | **TempData**: survives one redirect |
| **Hidden field**: `<input type="hidden">` in a form | **Cache** (`IMemoryCache`): shared by all users |
| (🙂 browser `localStorage`, via JavaScript) | **`HttpContext.Items`**: one request only |
| | (Database: permanent; Unit 5) |

| Point | Client-side | Server-side |
|---|---|---|
| Stored in | browser / page | server memory or store |
| Security | user can see and change it | user sees only an ID |
| Size | small (about 4 KB per cookie) | large |
| Server memory | none | used per user |
| Survives server restart | yes | in-memory: no |

**Laravel:** same ideas. `session()`, `cookie()`, `Cache::`, `request()->query()`, and `@csrf` is itself a hidden field.

### Questions on this topic

**Quick checks**

1. In one line, what does "HTTP is stateless" mean?
   <details><summary>Answer</summary>The server keeps no memory of earlier requests; every request must carry everything the server needs.</details>
2. Your singleton `StudentService` already keeps data between requests. Why is it not "state management" for a shopping cart?
   <details><summary>Answer</summary>It is one object shared by every user. A cart must be per user, so you need session (or a cookie / database keyed by user).</details>
3. Give two advantages of statelessness.
   <details><summary>Answer</summary>Any server can handle any request (scalability), and no memory is used per client.</details>
4. Name three client-side and three server-side techniques.
   <details><summary>Answer</summary>Client: cookies, query string, hidden field. Server: session, TempData, cache (also `HttpContext.Items`).</details>

**Exam-style**

- **2081 B6:** Define state management. Explain the client-side techniques. (5)
  <details><summary>Model answer</summary>

  **Definition:** HTTP is stateless: each request is independent and the server forgets the client once the response is sent. State management is the set of techniques that keep data (login, cart, form values) across requests.

  **Client-side techniques** store the data in the browser or page, so no server memory is used, but the user can see and change it.

  1. **Cookies:** small text (about 4 KB) the server asks the browser to store; the browser sends it back on every request. Session cookies end when the browser closes; persistent cookies last until `Expires`.
     `Response.Cookies.Append("theme", "dark");` / `Request.Cookies["theme"]`
  2. **Query string:** data appended to the URL after `?`, e.g. `/Student/Details?id=5`. Visible, bookmarkable, length-limited, sent with GET.
  3. **Hidden field:** `<input type="hidden" name="id" value="5" />` inside a form; posted back with the form. Not shown on screen, but visible in page source.

  None of these is secure: never store passwords or prices there, and validate them on the server.
  </details>

- **2080 A2 (part):** How is state managed on a stateless protocol like HTTP? (≈5 of 10)
  <details><summary>Model answer</summary>

  HTTP does not remember earlier requests, so the application must make each request carry or point to the user's data.

  - **Client-side:** the data itself travels with each request: cookies, query strings, hidden fields.
  - **Server-side:** the data stays on the server and the browser carries only a key. **Session** is the main one: on the first `Session.SetString`, ASP.NET Core creates a session, stores the data on the server, and sends a cookie `.AspNetCore.Session` with an ID. Each later request sends that cookie back, and the server finds the data.
  - Others: TempData (one redirect), cache (shared data), `HttpContext.Items` (one request), database (permanent).

  ```csharp
  // Program.cs
  builder.Services.AddDistributedMemoryCache();
  builder.Services.AddSession();
  app.UseSession();
  // Controller
  HttpContext.Session.SetString("user", "Ram");
  string? user = HttpContext.Session.GetString("user");
  ```

  Choose client-side for small, non-sensitive data; server-side for login, carts and anything that must not be changed by the user.
  </details>

- **2079 B6 (part):** Explain server-side state management strategies. (5)
  <details><summary>Model answer</summary>

  Server-side state keeps the data on the server; the client holds only an identifier, so it is more secure and can hold more data, but uses server memory.

  | Strategy | Lifetime | Scope | Use |
  |---|---|---|---|
  | Session | until idle timeout (20 min default) or `Clear()` | one user | login, cart |
  | TempData | until read (normally the next request) | one user | message after redirect |
  | Cache (`IMemoryCache`) | until expiry | all users | lists from the database |
  | `HttpContext.Items` | one request | one request | middleware → controller |
  | Database | permanent | all | real data |

  Session needs `AddDistributedMemoryCache()`, `AddSession()` and `app.UseSession()`, then `HttpContext.Session.SetString/GetString`. Cache needs `AddMemoryCache()` and an injected `IMemoryCache`. Limitation: in-memory session/cache is lost on restart and not shared between servers; a distributed store such as Redis or SQL Server fixes that.
  </details>

- **2078 A3 (part):** Advantages of the stateless nature of HTTP. (≈4)
  <details><summary>Model answer</summary>

  Because the server keeps nothing between requests: (1) the server is simpler; (2) it scales, since a load balancer can send any request to any server; (3) a failure in one request does not affect others; (4) no memory is held per client, so more clients can be served; (5) responses are easier to cache. The cost is that applications must add state management (cookies, session) when they need to remember users.
  </details>

**Hard**

- Your site runs on two servers behind a load balancer. Which techniques keep working unchanged, and which break? Classify all six techniques.
  <details><summary>Answer</summary>Unchanged: cookies, query string, hidden fields (data travels with the request), and cookie-based TempData (the default; both servers must share the Data Protection keys, which the cookie is encrypted with). Break: in-memory session and in-memory cache, because each server has its own memory. Fix: distributed cache (Redis/SQL Server) for session, or sticky sessions.</details>

---

## 2. Session state ⏳

> **Exam:** ✅ 2078 B9 (example), 2082 B10 (discuss). Learn the three setup lines, `SetString/GetString/SetInt32/GetInt32`, and how the session cookie links the browser to the data.

### Concepts

#### 2.1 How it works

```
1. GET /Session/Set      → code calls Session.SetString("user","Ram")
                         ← 302 + Set-Cookie: .AspNetCore.Session=CfDJ8...; path=/; samesite=lax; httponly
2. GET /Session/Get      → Cookie: .AspNetCore.Session=CfDJ8...
                           server looks up that ID → finds user=Ram
                         ← "Ram 22"
3. Same URL, no cookie   ← "No session data"
```

(These are real responses from the test app.)

- Data is on the **server**. The browser keeps only the **session ID** in a cookie.
- The cookie has no `Expires`, so it dies when the browser closes.
- On the server, data expires after **20 minutes idle** by default (`IdleTimeout`). Every request resets the timer.
- The cookie is only sent once you **write** to the session. Reading an empty session sends no cookie (seen in the test).
- **Analogy:** a cloakroom. You get a numbered token (cookie); your coat (data) stays behind the counter.

**Connect to DI:** session behaves like a **per-user singleton**: one store per browser, found by the cookie ID.

#### 2.2 Setup (`Program.cs`)

```csharp
builder.Services.AddControllersWithViews();
builder.Services.AddSingleton<StudentService>();

builder.Services.AddDistributedMemoryCache();      // where session data is kept (server memory)
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(20);
    options.Cookie.HttpOnly = true;                 // JavaScript can't read the ID
    options.Cookie.IsEssential = true;
});

var app = builder.Build();
app.UseRouting();
app.UseSession();                                  // after UseRouting, before MapControllerRoute
```

| Line | Why |
|---|---|
| `AddDistributedMemoryCache()` | session needs a store; this one is server memory |
| `AddSession()` | registers the session feature |
| `app.UseSession()` | middleware that reads the cookie and loads the data, before your controller runs |

Forget `UseSession()` and `HttpContext.Session` throws `InvalidOperationException: Session has not been configured for this application or request.` (tested: a 500 error).

#### 2.3 Reading and writing

```csharp
public class SessionController : Controller
{
    public IActionResult Set()
    {
        HttpContext.Session.SetString("user", "Ram");
        HttpContext.Session.SetInt32("age", 22);
        return RedirectToAction("Get");
    }

    public IActionResult Get()
    {
        string? user = HttpContext.Session.GetString("user");
        int? age = HttpContext.Session.GetInt32("age");
        if (user == null)
        {
            return Content("No session data");
        }
        return Content(user + " " + age);            // Ram 22
    }

    public IActionResult Visits()
    {
        int? count = HttpContext.Session.GetInt32("visits");
        if (count == null)
        {
            count = 0;
        }
        count = count + 1;
        HttpContext.Session.SetInt32("visits", count.Value);
        return Content("Visits: " + count);          // 1, 2, 3 ... per browser
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();                 // or Remove("user") for one key
        return Content("Cleared");
    }
}
```

Tested with a curl cookie jar: `Visits: 1`, `Visits: 2`, `Visits: 3`, then `Cleared`, then `Visits: 1`.

| Method | Does |
|---|---|
| `SetString(key, value)` / `GetString(key)` | store/read text (`null` if missing) |
| `SetInt32(key, value)` / `GetInt32(key)` | store/read int (`int?`) |
| `Set(key, byte[])` / `TryGetValue(key, out byte[])` | raw bytes |
| `Remove(key)` / `Clear()` | delete one / all |

#### 2.4 Storing an object (your Student, or a cart) 👍

Session only stores bytes, strings and ints. For an object, turn it into JSON text:

```csharp
using System.Text.Json;

public static class SessionExtensions
{
    public static void SetObject<T>(this ISession session, string key, T value)
    {
        string json = JsonSerializer.Serialize(value);
        session.SetString(key, json);
    }

    public static T? GetObject<T>(this ISession session, string key)
    {
        string? json = session.GetString(key);
        if (json == null)
        {
            return default(T);
        }
        return JsonSerializer.Deserialize<T>(json);
    }
}

// usage
HttpContext.Session.SetObject("lastStudent", student);
Student? last = HttpContext.Session.GetObject<Student>("lastStudent");
```

⚠️ You get a **copy**. If you change the list you read, call `SetObject` again or the change is lost.

#### 2.5 Laravel comparison

| Laravel | ASP.NET Core |
|---|---|
| works out of the box (`SESSION_DRIVER=file`) | must add `AddDistributedMemoryCache`, `AddSession`, `UseSession` |
| `session(['user' => 'Ram'])` | `HttpContext.Session.SetString("user", "Ram")` |
| `session('user')` | `HttpContext.Session.GetString("user")` |
| stores arrays directly | strings/ints only; objects via JSON |
| `session()->forget('user')` / `flush()` | `Remove("user")` / `Clear()` |
| cookie `laravel_session` | cookie `.AspNetCore.Session` |

**Exam definition:** *Session state stores user-specific data on the server across requests; the browser keeps only a session ID in a cookie, and the data expires after an idle timeout (20 minutes by default).*

#### Shorter syntax

| Long | Short |
|---|---|
| `int? count = ...GetInt32("visits"); if (count == null) { count = 0; }` | `int count = HttpContext.Session.GetInt32("visits") ?? 0;` |
| `string? user = ...GetString("user");` | `var user = HttpContext.Session.GetString("user");` |
| `if (cart == null) { cart = new List<CartItem>(); }` | `var cart = ...GetObject<List<CartItem>>("cart") ?? new();` |

### Questions on this topic

**Quick checks**

1. Where is session data stored, and what does the browser hold?
   <details><summary>Answer</summary>On the server (here, server memory via `AddDistributedMemoryCache`). The browser holds only the session ID in the `.AspNetCore.Session` cookie.</details>
2. What three lines are needed to turn session on?
   <details><summary>Answer</summary>`AddDistributedMemoryCache()`, `AddSession()`, `app.UseSession()`.</details>
3. What does `GetInt32` return for a missing key?
   <details><summary>Answer</summary>`null` (its type is `int?`).</details>
4. How do you store a `Student` object in session?
   <details><summary>Answer</summary>Serialize it to JSON with `JsonSerializer.Serialize` and store the string; deserialize when reading.</details>
5. Laravel's session works without setup. What does ASP.NET make you add?
   <details><summary>Answer</summary>The services (`AddDistributedMemoryCache`, `AddSession`) and the middleware (`UseSession`).</details>

**Exam-style**

- **2078 B9:** Give an example of managing session state in ASP.NET Core. (5)
  <details><summary>Model answer</summary>

  Session keeps per-user data on the server; the browser stores only the session ID cookie.

  ```csharp
  // Program.cs
  builder.Services.AddControllersWithViews();
  builder.Services.AddDistributedMemoryCache();
  builder.Services.AddSession(options => options.IdleTimeout = TimeSpan.FromMinutes(20));
  var app = builder.Build();
  app.UseRouting();
  app.UseSession();
  app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
  app.Run();

  // Controllers/AccountController.cs
  public class AccountController : Controller
  {
      [HttpPost]
      public IActionResult Login(string name)
      {
          HttpContext.Session.SetString("user", name);
          return RedirectToAction("Dashboard");
      }

      public IActionResult Dashboard()
      {
          string? user = HttpContext.Session.GetString("user");
          if (user == null)
          {
              return RedirectToAction("Login");
          }
          return Content("Welcome " + user);
      }

      public IActionResult Logout()
      {
          HttpContext.Session.Clear();
          return RedirectToAction("Login");
      }
  }
  ```

  Flow: Login stores the name and the response sets the `.AspNetCore.Session` cookie. Dashboard reads it on the next request using that cookie. Logout clears it. After 20 idle minutes the data is removed automatically.
  </details>

- **2082 B10 (part):** Discuss session state. (≈3-5)
  <details><summary>Model answer</summary>

  - **What:** server-side storage of one user's data across requests (login, cart, wizard steps).
  - **How:** on first write, the server creates a session and sends an ID in a cookie (`.AspNetCore.Session`, HttpOnly). The browser returns the cookie; `UseSession` middleware loads the data for that ID.
  - **Lifetime:** idle timeout, 20 minutes by default, reset on each request; `Clear()` ends it early; the cookie dies with the browser.
  - **API:** `SetString/GetString`, `SetInt32/GetInt32`, `Remove`, `Clear`; objects via JSON.
  - **Setup:** `AddDistributedMemoryCache()`, `AddSession()`, `app.UseSession()`.
  - **Pros:** secure (data not in the browser), larger data. **Cons:** uses server memory; in-memory data is lost on restart and not shared across servers (use Redis/SQL Server distributed cache).
  </details>

**Hard**

- Spot the bug. "Add to cart" always shows only one item:
  ```csharp
  List<CartItem>? cart = HttpContext.Session.GetObject<List<CartItem>>("cart");
  if (cart == null)
  {
      cart = new List<CartItem>();
      HttpContext.Session.SetObject("cart", cart);
  }
  cart.Add(new CartItem { Name = name, Quantity = 1 });
  ```
  <details><summary>Answer</summary>`GetObject` returns a <b>copy</b> deserialized from JSON. The new item is added to that copy, which is never saved. The only save happens when the cart is empty. Fix: call `SetObject("cart", cart)` <b>after</b> adding (and increase `Quantity` if the item exists). Tested fix output after adding Pen, Book, Pen: `Pen x2; Book x1;`.</details>
- The visit counter shows `Visits: 1` on every refresh in Postman, but counts correctly in Chrome. Why?
  <details><summary>Answer</summary>The client isn't storing/sending the `.AspNetCore.Session` cookie (e.g. cookies disabled in that client), so every request starts a new empty session. Session depends on the cookie.</details>

---

## 3. TempData vs Session vs ViewData/ViewBag ⏳

> **Exam:** 👍 Model B9. Learn the lifetime of each and the "flash message after redirect" use of TempData.

### Concepts

#### 3.1 ViewData / ViewBag: one request (you've used these)

`ViewData["x"]` (dictionary) and `ViewBag.x` (dynamic) are the **same storage**, used to pass data from controller to **its own view**. A redirect is a **new request**, so they are empty after `RedirectToAction`.

#### 3.2 TempData: survives one redirect

Your `Create` already does PRG: POST → `RedirectToAction("Index")` → GET. How do you say "Student added!" on the Index page? ViewBag is gone after the redirect. **TempData** is made for exactly this.

```csharp
// StudentController
[HttpPost]
public IActionResult Create(Student student)
{
    if (!ModelState.IsValid)
    {
        return View(student);
    }
    StudentService.Add(student);
    TempData["Message"] = "Student " + student.Name + " added!";
    return RedirectToAction("Index");
}
```

```html
@* Views/Student/Index.cshtml, at the top *@
@if (TempData["Message"] != null)
{
    <p class="flash">@TempData["Message"]</p>
}
```

What the test showed (POST `Name=Hari&Age=18`):

```
POST /Student/Create      ← 302 Location: /Student
                            Set-Cookie: .AspNetCore.Mvc.CookieTempDataProvider=CfDJ8...
GET  /Student             ← <p class="flash">Student Hari added!</p>   + the list
GET  /Student  (F5)       ← list only, message gone
```

**Rules:**

- **Read = marked for deletion**, removed at the end of that request.
- `TempData.Peek("key")` reads **without** marking.
- `TempData.Keep("key")` (after reading) keeps it for one more request.
- Default storage is an **encrypted cookie** (`CookieTempDataProvider`), not session. 🙂 To store it in session instead: `AddControllersWithViews().AddSessionStateTempDataProvider()` plus session setup.

**Laravel:** this is `session()->flash('message', 'Student added!')` or `redirect()->route('students.index')->with('message', '...')`, read once with `session('message')`.

#### 3.3 The comparison (Model B9)

| Point | ViewData / ViewBag | TempData | Session |
|---|---|---|---|
| Lifetime | current request | until read (normally next request) | until idle timeout / `Clear()` |
| Survives redirect | ❌ | ✅ (once) | ✅ |
| Stored in | memory, for the request | encrypted cookie (default) or session | server (needs `AddSession`) |
| Setup | none | none | `AddDistributedMemoryCache`, `AddSession`, `UseSession` |
| Type | `ViewData`: dictionary, `ViewBag`: dynamic | dictionary | strings/ints/bytes |
| Typical use | page title, dropdown list | "Saved!" after PRG | login, cart |
| Laravel | `view('x', [...])` | `session()->flash()` | `session()` |

**Exam definition:** *TempData stores data from one request until it is read in a later request, typically to show a one-time message after a redirect; ViewData/ViewBag live only for the current request; Session lives until timeout.*

### Questions on this topic

**Quick checks**

1. Why does `ViewBag.Msg = "Saved"; return RedirectToAction("Index");` show nothing?
   <details><summary>Answer</summary>The redirect makes the browser send a new request; ViewBag only lives for the request that set it.</details>
2. Where is TempData stored by default?
   <details><summary>Answer</summary>In an encrypted cookie (`.AspNetCore.Mvc.CookieTempDataProvider`).</details>
3. `Peek` vs `Keep`?
   <details><summary>Answer</summary>`Peek` reads without marking for deletion. `Keep` un-marks a value that was already read, so it survives one more request.</details>
4. ViewData vs ViewBag?
   <details><summary>Answer</summary>Same storage; ViewData uses string keys (`ViewData["x"]`), ViewBag is a dynamic wrapper (`ViewBag.x`).</details>

**Exam-style**

- **Model B9:** Differentiate TempData, Session and ViewData with examples. (5)
  <details><summary>Model answer</summary>

  All three pass data, but they live for different times.

  | | ViewData | TempData | Session |
  |---|---|---|---|
  | Lifetime | current request | until read | until timeout/clear |
  | Redirect | lost | survives once | survives |
  | Storage | request memory | cookie (default) | server |
  | Use | controller → view | message after redirect | login, cart |

  ```csharp
  public IActionResult Index()
  {
      ViewData["Title"] = "Students";            // view of this request only
      return View();
  }

  [HttpPost]
  public IActionResult Create(Student s)
  {
      TempData["Message"] = "Student added!";    // shown once on the next page
      return RedirectToAction("Index");
  }

  public IActionResult Login(string name)
  {
      HttpContext.Session.SetString("user", name);   // every page until logout
      return RedirectToAction("Index");
  }
  ```

  TempData can be extended with `Keep()` or read without removal using `Peek()`. Session needs `AddSession()` and `UseSession()`.
  </details>

**Hard**

- Output prediction. Each line is a separate request from the same browser:
  ```csharp
  public IActionResult SetMsg()      { TempData["m"] = "Hello"; return Content("set"); }
  public IActionResult PeekMsg()     { return Content("peek: " + TempData.Peek("m")); }
  public IActionResult ReadMsg()     { return Content("read: " + TempData["m"]); }
  public IActionResult ReadKeepMsg() { object? v = TempData["m"]; TempData.Keep("m"); return Content("read+keep: " + v); }
  ```
  Order: SetMsg, PeekMsg, PeekMsg, ReadMsg, ReadMsg, SetMsg, ReadKeepMsg, ReadMsg, ReadMsg.
  <details><summary>Answer</summary>

  Tested output: `set`, `peek: Hello`, `peek: Hello`, `read: Hello`, `read: ` (empty), `set`, `read+keep: Hello`, `read: Hello`, `read: ` (empty).
  Peek never removes. A normal read removes at the end of that request. Keep cancels the removal once.
  </details>

---

## 4. HttpContext and caching ⏳

> **Exam:** 👍 2080 A1 (part, with an EF Core program), Model B10. Learn what `HttpContext` holds, `HttpContext.Items`, and `IMemoryCache` with expiry.

### Concepts

#### 4.1 HttpContext

One `HttpContext` object is created per request and holds everything about it.

| Property | Holds | Your app |
|---|---|---|
| `Request` | method, URL, query, form, cookies, headers | `Request.Cookies["theme"]` |
| `Response` | status, headers, cookies to set | `Response.Cookies.Append(...)` |
| `Session` | this user's session | `HttpContext.Session.GetString("user")` |
| `User` | logged-in user and claims (Unit 8) | `User.Identity.Name` |
| `Items` | a dictionary for **this request only** | below |

In a controller, `HttpContext`, `Request`, `Response` are properties of the `Controller` base class. **Laravel:** the `Request` object plus `$request->attributes`.

#### 4.2 `HttpContext.Items`: share within one request 🙂

```csharp
// Program.cs: a middleware stores a value
app.Use(async (context, next) =>
{
    context.Items["StartedAt"] = DateTime.Now.ToString("HH:mm:ss.fff");
    await next();
});

// Any controller later in the same request
object? started = HttpContext.Items["StartedAt"];    // tested: found
```

Gone after the response. Use it to pass data from middleware to a controller.

#### 4.3 Caching with `IMemoryCache`

**Cache** = keep the result of slow work (a database query) in server memory and reuse it. Unlike session, the cache is **shared by all users**.

```csharp
// Program.cs
builder.Services.AddMemoryCache();

// Controllers/CacheController.cs
using Microsoft.Extensions.Caching.Memory;

public class CacheController : Controller
{
    private readonly IMemoryCache _cache;

    public CacheController(IMemoryCache cache)
    {
        _cache = cache;
    }

    public IActionResult Index()
    {
        string? value;
        string source;
        if (_cache.TryGetValue("time", out value))
        {
            source = "from cache";
        }
        else
        {
            value = DateTime.Now.ToString("HH:mm:ss.fff");          // pretend this is a slow DB call
            MemoryCacheEntryOptions options = new MemoryCacheEntryOptions();
            options.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
            _cache.Set("time", value, options);
            source = "fresh";
        }
        return Content(value + " (" + source + ")");
    }

    public IActionResult Clear()
    {
        _cache.Remove("time");                // invalidate when the data changes
        return Content("removed");
    }
}
```

Tested: `08:46:54.599 (fresh)`, then `08:46:54.599 (from cache)` (same time), then `removed`, then a new time `(fresh)`.

This pattern (check cache → if missing, load and store → return) is called **cache-aside**.

| Expiry | Meaning |
|---|---|
| `AbsoluteExpirationRelativeToNow = 10 min` | removed 10 min after it was added, used or not |
| `SlidingExpiration = 2 min` | removed if **not used** for 2 min; each read resets it |
| both | sliding, but never older than the absolute limit |

**Student example:** cache `StudentService.GetAll().Count` for a dashboard; call `_cache.Remove("count")` in `Create` so a new student shows at once.

#### 4.4 Kinds of cache, and caching on the client (2080 A1)

| Kind | Where | ASP.NET Core |
|---|---|---|
| In-memory | this server's RAM | `IMemoryCache` |
| Distributed | Redis / SQL Server, shared by servers | `IDistributedCache` |
| Response / browser cache | the browser (or proxy) keeps the whole response | `[ResponseCache(Duration = 60, Location = ResponseCacheLocation.Client)]` |

The `[ResponseCache]` attribute above produced the header `Cache-Control: private,max-age=60` in the test, which tells the **browser** to reuse the page for 60 seconds without asking the server. That is "caching on the client".

**Laravel:** `Cache::remember('count', 600, fn() => Student::count());`, `Cache::forget('count')`.

**Exam definition:** *Caching stores frequently used data in fast storage (memory) so later requests can reuse it instead of recomputing or re-querying it; the cache is shared by all users and entries expire after a set time.*

#### Shorter syntax

| Long | Short |
|---|---|
| `TryGetValue` + `if` + `Set` | `string time = _cache.GetOrCreate("time", entry => { entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5); return DateTime.Now.ToString(); })!;` |
| field + constructor | 🙂 primary constructor: `public class CacheController(IMemoryCache cache) : Controller` |

### Questions on this topic

**Quick checks**

1. Session vs cache in one line?
   <details><summary>Answer</summary>Session: one user's data. Cache: shared data for all users.</details>
2. What is `HttpContext.Items` for?
   <details><summary>Answer</summary>Sharing data between components (e.g. middleware and controller) during one request.</details>
3. Absolute vs sliding expiration?
   <details><summary>Answer</summary>Absolute: removed at a fixed time after adding. Sliding: removed after a period without use; each access resets the timer.</details>
4. What registers `IMemoryCache`?
   <details><summary>Answer</summary>`builder.Services.AddMemoryCache();`, then constructor injection.</details>

**Exam-style**

- **Model B10:** How is cache used as a server-side state technique? Benefits. (5)
  <details><summary>Model answer</summary>

  A cache keeps data in server memory so it doesn't have to be fetched or computed again. It is shared by all users (unlike session), and each entry has an expiry.

  ```csharp
  builder.Services.AddMemoryCache();

  public class StudentController : Controller
  {
      private readonly IMemoryCache _cache;
      private readonly StudentService _service;
      public StudentController(IMemoryCache cache, StudentService service)
      {
          _cache = cache;
          _service = service;
      }

      public IActionResult Count()
      {
          int count;
          if (!_cache.TryGetValue("count", out count))
          {
              count = _service.GetAll().Count;              // slow work
              _cache.Set("count", count, TimeSpan.FromMinutes(10));
          }
          return Content("Students: " + count);
      }
  }
  ```

  **Benefits:** faster responses; fewer database calls; lower server and DB load, so better scalability; works for any user.
  **Types:** in-memory, distributed (Redis/SQL Server), response caching.
  **Care:** stale data (remove the entry when data changes); memory use; in-memory cache is per server.
  </details>

- **2080 A1 (part):** How can client information be cached, and what are its uses? (≈4-5 of 10)
  <details><summary>Model answer</summary>

  1. **On the server, per user:** session (`HttpContext.Session.SetString("user", name)`), so the user's details aren't reloaded from the database every request.
  2. **On the server, shared:** `IMemoryCache` for data all clients need (e.g. a list of departments), with `AddMemoryCache()` and `Set(key, value, TimeSpan)`.
  3. **On the client (browser cache):** `[ResponseCache(Duration = 60, Location = ResponseCacheLocation.Client)]` sends `Cache-Control: private,max-age=60`, so the browser reuses the response for 60 seconds. Cookies can also hold small preferences on the client.

  **Uses:** faster pages, fewer database round trips, less network traffic, the server handles more users, user preferences remembered. Cached data must expire or be removed when the source changes.
  </details>

**Hard**

- A product page caches "price" with `SlidingExpiration = 5 min`. The admin changes the price, but customers see the old one for hours. Why, and give two fixes.
  <details><summary>Answer</summary>A popular page is read every few seconds, and each read resets the sliding timer, so the entry never expires. Fixes: call `_cache.Remove("price")` when the admin saves; and/or add `AbsoluteExpirationRelativeToNow` as an upper limit.</details>

---

## 5. Cookies ⏳

> **Exam:** ✅ 2079 A2 (part). Learn: what a cookie is, session vs persistent cookie, the write/read/delete code, the flags, and four uses.

### Concepts

#### 5.1 What a cookie is

Small text (about 4 KB) the server asks the browser to store. The browser sends it back on **every** request to that site.

```
Response:  Set-Cookie: theme=dark; expires=...; path=/; secure; samesite=lax; httponly
Later:     Cookie: theme=dark
```

| Kind | Has `Expires`? | Lives |
|---|---|---|
| **Session cookie** | no | until the browser closes |
| **Persistent cookie** | yes | until that date |

#### 5.2 Write, read, delete

```csharp
public class CookieController : Controller
{
    public IActionResult Set()
    {
        CookieOptions options = new CookieOptions();
        options.Expires = DateTimeOffset.Now.AddDays(7);   // persistent
        options.HttpOnly = true;                           // JavaScript can't read it
        options.Secure = true;                             // HTTPS only
        options.SameSite = SameSiteMode.Lax;               // not sent on cross-site POSTs
        Response.Cookies.Append("theme", "dark", options);

        Response.Cookies.Append("lang", "ne");             // no options = session cookie
        return Content("cookies set");
    }

    public IActionResult Read()
    {
        string? theme = Request.Cookies["theme"];          // null if absent
        string? lang = Request.Cookies["lang"];
        return Content("theme=" + theme + " lang=" + lang);
    }

    public IActionResult Delete()
    {
        Response.Cookies.Delete("lang");
        return Content("deleted");
    }
}
```

Headers seen in the test:

```
Set-Cookie: theme=dark; expires=Sat, 26 Dec 2026 03:01:55 GMT; path=/; secure; samesite=lax; httponly
Set-Cookie: lang=ne; path=/
Delete →  Set-Cookie: lang=; expires=Thu, 01 Jan 1970 00:00:00 GMT; path=/
```

- **Write** on `Response`, **read** from `Request`. A cookie you just appended isn't in `Request.Cookies` until the **next** request.
- **Delete** = send the same cookie with a date in the past.
- The value is **plain text** (`theme=dark`). Laravel encrypts cookies by default; ASP.NET's `Response.Cookies` does not. Don't store secrets.

#### 5.3 Uses (2079 A2)

1. Keeping a user logged in (the auth cookie, Unit 8)
2. Holding the session ID (`.AspNetCore.Session`)
3. Preferences: theme, language, page size of the Student list
4. Remember me / last visited page
5. Shopping cart for guests
6. Tracking and analytics

#### 5.4 Cookie vs session

| | Cookie | Session |
|---|---|---|
| Data stored in | browser | server |
| Size | ~4 KB | large |
| Security | user can read/edit | only the ID is exposed |
| Lifetime | until `Expires` / browser close | idle timeout |
| Relation | — | **uses** a cookie for the ID |

**Laravel:** `cookie('theme', 'dark', 60 * 24 * 7)` (minutes), `$request->cookie('theme')`, `Cookie::forget('theme')`.

**Exam definition:** *A cookie is a small piece of text that the server sends with a response and the browser stores and returns with every later request to the same site; it is a client-side state technique.*

#### Shorter syntax

```csharp
Response.Cookies.Append("theme", "dark", new CookieOptions
{
    Expires = DateTimeOffset.Now.AddDays(7), HttpOnly = true, Secure = true, SameSite = SameSiteMode.Lax
});
string theme = Request.Cookies["theme"] ?? "light";     // default when missing
```

### Questions on this topic

**Quick checks**

1. Session cookie vs persistent cookie?
   <details><summary>Answer</summary>A session cookie has no expiry and dies when the browser closes; a persistent cookie has `Expires` and lasts until then.</details>
2. What do `HttpOnly` and `Secure` do?
   <details><summary>Answer</summary>`HttpOnly`: JavaScript (`document.cookie`) can't read it. `Secure`: sent only over HTTPS.</details>
3. How do you delete a cookie?
   <details><summary>Answer</summary>`Response.Cookies.Delete("name")`, which sends it back with an expiry in 1970.</details>
4. Is session a cookie?
   <details><summary>Answer</summary>No; the data is on the server. Session only uses a cookie to carry its ID.</details>

**Exam-style**

- **2079 A2 (part):** What are cookies? Explain their uses with code. (≈5 of 10)
  <details><summary>Model answer</summary>

  A cookie is small text (about 4 KB) that the server sends in a `Set-Cookie` header; the browser stores it and sends it back in the `Cookie` header on every request to that site. It is a client-side state technique. Session cookies end when the browser closes; persistent cookies last until their expiry date.

  ```csharp
  // write
  CookieOptions options = new CookieOptions();
  options.Expires = DateTimeOffset.Now.AddDays(7);
  options.HttpOnly = true;
  options.Secure = true;
  Response.Cookies.Append("theme", "dark", options);
  // read
  string? theme = Request.Cookies["theme"];
  // delete
  Response.Cookies.Delete("theme");
  ```

  **Uses:** keep users logged in (authentication cookie); carry the session ID; remember preferences (theme, language); remember-me; guest shopping carts; tracking/analytics.
  **Limits:** small size, sent with every request, user can view/change it, so no sensitive data; use `HttpOnly`, `Secure`, `SameSite`.
  </details>

**Hard**

- This code always shows "theme=" on the first call. Why?
  ```csharp
  public IActionResult SetAndShow()
  {
      Response.Cookies.Append("theme", "dark");
      return Content("theme=" + Request.Cookies["theme"]);
  }
  ```
  <details><summary>Answer</summary>`Append` only adds a `Set-Cookie` header to the <b>response</b>. `Request.Cookies` holds what the browser sent <b>with this request</b>, before the cookie existed. It appears from the next request. Use the local value directly if you need it now.</details>

---

## 6. Query string and hidden fields ⏳

> **Exam:** ✅ 2078 B12 (query string), 2080 B8 (creating hidden fields), 2081 B12 (hidden field). Learn how each is created and read, and the comparison table.

### Concepts

#### 6.1 Query string

Data in the URL after `?`, as `key=value` pairs joined by `&`.

```
/Student?search=Ram&page=2
```

**Create it** (tag helper; any `asp-route-*` that isn't in the route pattern becomes a query string, Unit 4 §4):

```html
<a asp-controller="Student" asp-action="Index" asp-route-search="Ram" asp-route-page="2">Find Ram</a>
<!-- generates href="/Student?search=Ram&page=2" -->
<form method="get" asp-action="Index"><input name="search" /><button>Search</button></form>
```

**Read it** (model binding matches the name, or read it directly):

```csharp
public IActionResult Index(string search, int page)
{
    string? same = Request.Query["search"];       // the manual way
    List<Student> result = new List<Student>();
    foreach (Student s in StudentService.GetAll())
    {
        if (search == null || s.Name.Contains(search))
        {
            result.Add(s);
        }
    }
    return View(result);
}
```

Good for: search, filters, paging, sorting: things a user may **bookmark or share**. **Laravel:** `$request->query('search')`.

#### 6.2 Hidden field

`<input type="hidden">` is not shown but is **posted with the form**. It carries a value from one request to the next.

**Create it** (three ways):

```html
<input type="hidden" name="Id" value="@Model.Id" />     <!-- plain HTML + Razor -->
<input asp-for="Id" type="hidden" />                    <!-- tag helper -->
@Html.HiddenFor(m => m.Id)                              <!-- HTML helper -->
```

**Your app:** your Edit POST got `Id` from the URL (ambient route value, Unit 4 §4). Putting `<input asp-for="Id" type="hidden" />` in the Edit form is the more common way.

**Read it:** model binding (`Edit(Student student)` fills `student.Id`) or `Request.Form["Id"]`.

Also: the `<form>` tag helper adds a hidden `__RequestVerificationToken` to POST forms automatically (seen in the test page). Laravel's `@csrf` is the same idea (Unit 8).

#### 6.3 Not secure

Both are **visible and editable**. In the test, a curl POST with `name=Hacker` to P2 was accepted and shown as "Welcome Hacker (from hidden field)". Never trust them for passwords, prices, roles. Re-check on the server (e.g. load the price from the database by product ID).

#### 6.4 Comparison

| | Query string | Hidden field |
|---|---|---|
| Where | URL after `?` | inside `<form>` |
| Method | GET (links too) | usually POST |
| Visible | in the address bar, history, logs | not on screen, but in page source |
| Bookmark/share | yes | no |
| Size | URL length limit | no practical limit |
| Needs | a link or GET form | a form submit |
| Read | `Request.Query["x"]` / parameter | `Request.Form["x"]` / parameter |

**Exam definitions:**
- *A query string is the part of a URL after `?` that carries data as key=value pairs to the server with a GET request.*
- *A hidden field is a form input of type hidden whose value is not displayed but is sent to the server when the form is submitted; it is a client-side state technique.*

### Questions on this topic

**Quick checks**

1. Write the URL for `asp-action="Index" asp-route-search="Ram"` on the Student controller.
   <details><summary>Answer</summary>`/Student?search=Ram`.</details>
2. Is a hidden field hidden from the user?
   <details><summary>Answer</summary>Only from the screen. It's visible in page source and dev tools and can be changed before submit.</details>
3. Two ways to read a posted hidden field `Id` in a controller?
   <details><summary>Answer</summary>A parameter or model property named `Id` (model binding), or `Request.Form["Id"]`.</details>
4. When would you choose a query string over a hidden field?
   <details><summary>Answer</summary>When the value should be bookmarkable/shareable and the request is a GET (search, page number).</details>

**Exam-style**

- **2078 B12:** Write a short note on query string. (2.5-5)
  <details><summary>Model answer</summary>

  A query string is the part of a URL after `?`, holding `key=value` pairs separated by `&`, e.g. `/Student?search=Ram&page=2`. It is a client-side state technique used to pass data between pages with GET requests.

  - **Create:** a link `<a asp-action="Index" asp-route-search="Ram">` or a `<form method="get">`.
  - **Read:** an action parameter `Index(string search)` (model binding) or `Request.Query["search"]`.
  - **Pros:** simple, no server memory, bookmarkable and shareable.
  - **Cons:** visible in the address bar and logs, limited length, easily edited, so never for passwords; always validate.
  - **Uses:** search, filtering, sorting, paging, passing an ID.
  </details>

- **2080 B8 (part):** How are hidden fields created? (≈3)
  <details><summary>Model answer</summary>

  A hidden field is an `<input type="hidden">` that is not displayed but is posted with the form. In an ASP.NET Core view:

  ```html
  <form asp-action="Edit" method="post">
      <input type="hidden" name="Id" value="@Model.Id" />  @* HTML *@
      <input asp-for="Id" type="hidden" />                  @* tag helper *@
      @Html.HiddenFor(m => m.Id)                            @* HTML helper *@
      <input asp-for="Name" />
      <button type="submit">Save</button>
  </form>
  ```

  (Use one of the three.) On submit, `Edit(Student student)` receives `student.Id` through model binding, or `Request.Form["Id"]`. It keeps values such as a record ID across the post-back; it is not secure, so check it on the server.
  </details>

- **2081 B12 (part):** Short note on hidden field. (2.5)
  <details><summary>Model answer</summary>

  A hidden field (`<input type="hidden" name="Id" value="5" />`) stores a value in a form without showing it; the browser sends it to the server when the form is posted. It is a client-side state technique, used to carry record IDs, the current step of a wizard, or the anti-forgery token across requests. It uses no server memory and has no size limit like a URL, but it is visible in page source and can be edited, so it must not hold sensitive data and must be validated on the server. Created with HTML, `<input asp-for="Id" type="hidden" />` or `@Html.HiddenFor(m => m.Id)`; read through model binding or `Request.Form["Id"]`.
  </details>

**Hard**

- Your Edit form has `<input asp-for="Id" type="hidden" />`. A user changes it from 5 to 1 in dev tools and saves. What happens in your `Edit(Student student)` action, and how would you guard against it?
  <details><summary>Answer</summary>`GetById(1)` finds Ram and overwrites Ram's Name and Age: the user edited a record they never opened. Guard: on the server, check the user is allowed to edit that ID (ownership/role, Unit 8), or take the ID from the route and compare it with the posted one. Never trust a hidden field.</details>

---

## 7. The two-page program (P1 → P2) ⏳

> **Exam:** ✅ 2082 B7. Write it both ways, query string and hidden field, from memory.

### Concepts

#### 7.1 The program (tested)

```csharp
// Controllers/PageController.cs
public class PageController : Controller
{
    public IActionResult P1()
    {
        return View();
    }

    [HttpGet]                                    // query string arrives on a GET
    public IActionResult P2(string name)
    {
        ViewBag.Name = name;
        ViewBag.Source = "query string";
        return View("P2");
    }

    [HttpPost, ActionName("P2")]                 // hidden field arrives on a POST
    public IActionResult P2Post(string name)     // C# can't have two P2(string) methods
    {
        ViewBag.Name = name;
        ViewBag.Source = "hidden field";
        return View("P2");
    }
}
```

```html
@* Views/Page/P1.cshtml *@
@{ string name = "Ram"; }
<a asp-controller="Page" asp-action="P2" asp-route-name="@name">Send by query string</a>

<form asp-controller="Page" asp-action="P2" method="post">
    <input type="hidden" name="name" value="@name" />
    <button type="submit">Send by hidden field</button>
</form>

@* Views/Page/P2.cshtml *@
<h3>Welcome @ViewBag.Name (from @ViewBag.Source)</h3>
```

What the test showed:

```
P1 renders:  <a href="/Page/P2?name=Ram">Send by query string</a>
             <form method="post" action="/Page/P2"> ... hidden name=Ram ... </form>
GET  /Page/P2?name=Ram   → <h3>Welcome Ram (from query string)</h3>
POST /Page/P2  name=Ram  → <h3>Welcome Ram (from hidden field)</h3>
```

#### 7.2 Why each piece is there

| Piece | Reason |
|---|---|
| `asp-route-name` | `name` isn't in `{controller}/{action}/{id?}`, so it becomes `?name=Ram` |
| `[HttpGet]` / `[HttpPost]` | same URL, the **method** picks the action (Unit 4) |
| `ActionName("P2")` | the C# method needs a different name; the route name stays P2 |
| `name="name"` | must match the parameter `string name` for model binding |
| ViewBag | P2's action passes data to its own view (one request) |

**Laravel:** `route('p2', ['name' => 'Ram'])` and `<input type="hidden" name="name" value="{{ $name }}">`, read with `$request->input('name')`.

🙂 Variation: let the user type the name in P1 (`<input type="text" name="name" />`) and copy it into a hidden field on P2 for a P3: same pattern.

### Questions on this topic

**Quick checks**

1. Why can't both P2 actions be called `P2(string name)`?
   <details><summary>Answer</summary>C# doesn't allow two methods with the same name and same parameter types. `[ActionName("P2")]` keeps the URL while the method is named `P2Post`.</details>
2. What URL does the link generate?
   <details><summary>Answer</summary>`/Page/P2?name=Ram`.</details>
3. What happens if the hidden input is `name="userName"`?
   <details><summary>Answer</summary>Model binding finds no `name` value; the parameter is `null`, so P2 shows "Welcome  (from hidden field)" (tested).</details>

**Exam-style**

- **2082 B7:** Create two pages P1 and P2. Pass a name from P1 to P2 using (a) query string (b) hidden field. (5)
  <details><summary>Model answer</summary>

  Write the controller and the two views exactly as in 7.1, then explain:
  - **Query string:** the anchor tag helper generates `/Page/P2?name=Ram`; clicking it sends a GET; model binding fills `P2(string name)` from the query.
  - **Hidden field:** the form posts `name=Ram` in the body; `[HttpPost, ActionName("P2")]` receives it through model binding.
  - P2 shows the name with `ViewBag`. Both techniques are client-side and visible to the user, so they shouldn't carry sensitive data.
  </details>

**Hard**

- Rewrite P2 so that **one** action handles both cases and still reports the source correctly.
  <details><summary>Answer</summary>

  ```csharp
  [AcceptVerbs("GET", "POST")]
  public IActionResult P2(string name)
  {
      ViewBag.Name = name;
      if (Request.Method == "POST")
      {
          ViewBag.Source = "hidden field";
      }
      else
      {
          ViewBag.Source = "query string";
      }
      return View();
  }
  ```
  Model binding reads `name` from either the form or the query string, so one parameter works for both. Tested: GET `?name=Ram` → "from query string", POST `name=Ram` → "from hidden field".
  </details>

---

## 8. Past questions, year by year

Full answers: [1-guide.md](1-guide.md). The last column says where it's covered **in this file**.

| Year | Q | Type | Question | Here |
|---|---|---|---|---|
| **2082** | B7 | Short | Two pages: P1 passes a name to P2 by query string and hidden field. | §7 |
| 2082 | B10 (part) | Short | Discuss session state. | §2 |
| **2081** | B6 | Short | Define state management. Client-side techniques. | §1 |
| 2081 | B12 (part) | Short note | Hidden field. | §6 |
| **2080** | A1 (part) | Long | Caching client information and its uses. | §4 |
| 2080 | A2 (part) | Long | Managing state on stateless HTTP. | §1 |
| 2080 | B8 (part) | Short | Creating hidden fields. | §6 |
| **2079** | A2 (part) | Long | Uses of cookies. | §5 |
| 2079 | B6 (part) | Short | Server-side state strategies. | §1 |
| **2078** | A3 (part) | Long | Advantages of stateless HTTP. | §1 |
| 2078 | B9 | Short | Example of managing session state. | §2 |
| 2078 | B12 | Short note | Query string. | §6 |
| **Model** | B9 | Short | TempData vs Session vs ViewData. | §3 |
| Model | B10 | Short | Cache as server-side state. Benefits. | §4 |

**Most repeated:** stateless HTTP / why state management (4 years: 2078, 2079, 2080, 2081) → query string and hidden field (4 years: 2078, 2080, 2081, 2082) → session (2078, 2082, plus 2079 server-side) → cache (2080 + model).
