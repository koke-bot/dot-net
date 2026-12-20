# Unit 6 (State management): exam answers only

No concepts, only **what to write**. Every Unit 6 question from 2078–2082 plus the model paper, with the answer ready to reproduce. For explanations and tested output, see [Unit 6 notes](../../Unit-6-State-Management/7-hands-on-notes.md).

**Priority:** 🔴 asked almost every year · 🟠 asked 2–3 times · 🟢 asked once or only in the model paper.

---

## How to score from this unit

Unit 6 has appeared **every year** (2078–2082), usually as 1–2 short questions plus part of a long one.

**The trick:** almost every Unit 6 question is answered by the same four blocks:

1. **Definition + why:** HTTP is stateless, so state management is needed
2. **The techniques table:** client-side vs server-side
3. **Session** (setup + use) and **cookies** (set, read, delete)
4. **The P1 → P2 program** (query string + hidden field), the only full program this unit asks for

**Marks come from:** the definition, the client/server table, the 3 session setup lines, the cookie lines on `Response` / `Request`, and a small diagram of the request flow.

**Mistakes from tonight's quiz to avoid:**
- Session is **data stored on the server**; the browser keeps only the **session ID** in a cookie. It is **not a "connection"**: HTTP closes after every request.
- A redirect is **302** (temporary), not 301.
- The session setup is `WebApplication.CreateBuilder(args)` + `builder.Services.AddDistributedMemoryCache()` + `builder.Services.AddSession()` + `app.UseSession()`.
- Cookies are **set on `Response`** and **read from `Request`**.
- `asp-route-id` makes a route segment (`/P2/5`), **not** a query string. Use a name that isn't in the route pattern (`asp-route-name` → `?name=Ram`), or write the plain `href="/Page/P2?name=Ram"`.

---

## Block 1: Definition and why 🔴

> *HTTP is a stateless protocol: each request is independent, and the server does not remember earlier requests. **State management** is the set of techniques used to keep user and page data across multiple requests.*

```
Request 1: POST /Account/Login  name=Ram   → server: "OK, logged in"
Request 2: GET  /Student/Index             → server: "Who are you?"   ← no memory of request 1
```

## Block 2: The techniques table 🔴 (write it in every Unit 6 answer)

| Client-side (data travels with the browser) | Server-side (data stays on the server) |
|---|---|
| **Cookies** | **Session** |
| **Query string** | **TempData** |
| **Hidden field** | **Cache** (`IMemoryCache`) |
| (localStorage, via JavaScript) | **`HttpContext.Items`** (one request) |

| Point | Client-side | Server-side |
|---|---|---|
| Stored in | browser / page | server memory or a store |
| Security | the user can see and change it | the user sees only an ID |
| Size | small (about 4 KB per cookie) | large |
| Server memory | none | used per user |

---

## The past questions, with answers

### 2081 B6 (short, 5 marks) 🔴: *Define state management. Explain client-side state management techniques.*

**Definition (1 mark):** Block 1 above.

**Client-side techniques (4 marks):**

**1. Cookies:** small text (about 4 KB) that the server sends in a `Set-Cookie` header; the browser stores it and sends it back with every request to that site.
```csharp
Response.Cookies.Append("theme", "dark");          // set
string? theme = Request.Cookies["theme"];          // read
```

**2. Query string:** data in the URL after `?`, as `key=value` pairs, sent with GET. Bookmarkable and shareable.
```
/Student/Search?name=Ram&page=2         read: Request.Query["name"] or a parameter (string name)
```

**3. Hidden field:** `<input type="hidden">`: not displayed, but sent to the server when the form is submitted.
```html
<input type="hidden" name="Id" value="5" />     read: Request.Form["Id"] or a parameter
```

**Note:** all three are visible and editable by the user, so never store passwords, prices or roles in them.

---

### 2080 A2 (long, part, about 5 marks) 🔴: *Managing state on stateless HTTP.*

1. **Block 1** (definition + the request diagram): 1 mark
2. **Block 2** (techniques table): 1 mark
3. **Session**, the main server-side technique (3 marks):

> *Session stores user data **on the server**. The browser keeps only a **session ID** in a cookie, which it sends with every request, so the server can find that user's data. It expires after 20 minutes idle by default.*

```
1. GET /Session/Set   → code: Session.SetString("user", "Ram")
                      ← response + Set-Cookie: .AspNetCore.Session=CfDJ8...   (added by UseSession on the way out)
2. GET /Session/Get   → Cookie: .AspNetCore.Session=CfDJ8...
                        server looks up that ID → finds user = Ram
```

```csharp
// Program.cs: Store, Service, Use
builder.Services.AddDistributedMemoryCache();    // Store: where session data is kept (server memory)
builder.Services.AddSession();                   // Service: registers session
app.UseSession();                                // Use: middleware that reads the cookie and loads the data

// in a controller
HttpContext.Session.SetString("user", "Ram");
string? user = HttpContext.Session.GetString("user");
```

Finish with one line on cookies, query string and hidden fields (the client-side side).

---

### 2078 A3 (long, part, about 3 marks) 🟢: *Advantages of stateless HTTP.*

Stateless is a **design choice**, not a drawback:

| Advantage | Why |
|---|---|
| **Simple server** | nothing to remember between requests |
| **Scalability** | any server in a farm can answer any request (easy load balancing) |
| **Fault tolerance** | one failed request doesn't affect the next |
| **Less memory** | no per-client data kept on the server |
| **Easy caching** | the same request gives the same response |

(Disadvantage: the app must add state itself, using cookies, session and so on.)

---

### 2082 B10 (short, part, about 2.5 marks) 🔴: *Discuss session state.*

> *Session state stores user-specific data on the server for the duration of a user's visit. The browser keeps only a session ID in a cookie (`.AspNetCore.Session`); on each request the session middleware reads the ID and loads that user's data. It expires after an idle timeout (20 minutes by default).*

```csharp
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options => { options.IdleTimeout = TimeSpan.FromMinutes(20); });
app.UseSession();

HttpContext.Session.SetString("user", "Ram");     // write
HttpContext.Session.GetString("user");            // read (null if missing)
HttpContext.Session.Remove("user");               // delete one key
HttpContext.Session.Clear();                      // delete all (logout)
```

Uses: login state, shopping cart, multi-step forms.

---

### 2078 B9 (short, 5 marks) 🔴: *Example of managing session state.*

Write the definition (2082 B10 above), then this controller:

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
        return Content(user + " " + age);           // Ram 22
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return Content("Session cleared");
    }
}
```

Plus the 3 `Program.cs` lines (Store, Service, Use). **Output:** `/Session/Set` redirects to `/Session/Get`, which shows `Ram 22`; after `/Session/Logout`, `/Session/Get` shows `No session data`.

---

### 2079 B6 (short, part, about 2.5 marks) 🟠: *Server-side state strategies.*

| Technique | Scope | Lifetime | Use |
|---|---|---|---|
| **Session** | one user | until idle timeout / `Clear()` | login, cart |
| **TempData** | one user | until read (survives one redirect) | "Saved!" message after a redirect |
| **Cache** (`IMemoryCache`) | **all users** (shared) | until expiry | slow DB results, lookup lists |
| **`HttpContext.Items`** | one request | current request only | passing data from middleware to a controller |
| **Database** | any | permanent | everything that must survive a restart |

Advantages of server-side state: secure (the user can't see or edit it), can hold large data. Disadvantage: uses server memory.

---

### 2079 A2 (long, part, about 3–4 marks) 🟠: *Uses of cookies.*

> *A cookie is a small piece of text (about 4 KB) that the server sends with a response; the browser stores it and returns it with every later request to the same site. It is a client-side state technique.*

**Uses:**
1. **Authentication:** keeping the user logged in (the login cookie)
2. **Session ID:** holding the `.AspNetCore.Session` ID
3. **Preferences:** theme, language, page size
4. **Remember me** / last visited page
5. **Shopping cart** for guest users
6. **Tracking and analytics**

```csharp
// set (persistent: Expires makes it last a week)
CookieOptions options = new CookieOptions();
options.Expires = DateTimeOffset.Now.AddDays(7);
options.HttpOnly = true;                            // JavaScript can't read it
Response.Cookies.Append("theme", "dark", options);

// read
string? theme = Request.Cookies["theme"];

// delete
Response.Cookies.Delete("theme");
```

| Session cookie | Persistent cookie |
|---|---|
| no `Expires` | has `Expires` |
| deleted when the browser closes | kept until that date |

| Cookie | Session |
|---|---|
| data in the browser | data on the server |
| ~4 KB | large |
| the user can read and edit it | only the ID is exposed |

---

### 2082 B7 (short, 5 marks) 🔴: *Two pages: P1 passes a name to P2 by query string and by hidden field.*

```csharp
public class PageController : Controller
{
    public IActionResult P1()
    {
        return View();
    }

    [HttpGet]                                       // the query string arrives on a GET
    public IActionResult P2(string name)
    {
        ViewBag.Name = name;
        ViewBag.Source = "query string";
        return View("P2");
    }

    [HttpPost, ActionName("P2")]                    // the hidden field arrives on a POST
    public IActionResult P2Post(string name)
    {
        ViewBag.Name = name;
        ViewBag.Source = "hidden field";
        return View("P2");
    }
}
```

```html
@* Views/Page/P1.cshtml *@
<a href="/Page/P2?name=Ram">Send by query string</a>

<form action="/Page/P2" method="post">
    <input type="hidden" name="name" value="Ram" />
    <button type="submit">Send by hidden field</button>
</form>

@* Views/Page/P2.cshtml *@
<h3>Welcome @ViewBag.Name (from @ViewBag.Source)</h3>
```

**Output:** the link shows `Welcome Ram (from query string)`; the button shows `Welcome Ram (from hidden field)`.

**Why it works (one line each):**
- `?name=Ram` and `name="name"` both match the parameter `string name` (model binding)
- `[HttpGet]` / `[HttpPost]`: the same URL, and the HTTP method picks the action
- `ActionName("P2")`: C# can't have two `P2(string)` methods, so the second has a different name but the same URL

---

### 2078 B12 (short note, about 2.5 marks) 🟠: *Query string.*

> *A query string is the part of a URL after `?` that carries data to the server as `key=value` pairs separated by `&`, sent with a GET request. It is a client-side state technique.*

```
/Student/Search?name=Ram&page=2
```
```csharp
public IActionResult Search(string name, int page)     // model binding fills them
{
    string? same = Request.Query["name"];               // the manual way
    ...
}
```

- ✅ **Bookmarkable and shareable** (the data is in the URL), so it's the right choice for search, filters and paging
- ❌ **Not secure:** visible in the address bar, history and logs; the user can edit it
- ❌ Limited length; only text

---

### 2081 B12 (short note, part) + 2080 B8 (part) 🟠: *Hidden field / creating hidden fields.*

> *A hidden field is a form input of type `hidden`: its value is not displayed on the page, but it is sent to the server when the form is submitted. It is a client-side state technique used to carry a value from one request to the next (for example, the Id of the record being edited).*

**Creating one (three ways):**
```html
<input type="hidden" name="Id" value="@Model.Id" />    <!-- plain HTML + Razor -->
<input asp-for="Id" type="hidden" />                   <!-- tag helper -->
@Html.HiddenFor(m => m.Id)                             <!-- HTML helper -->
```

**Reading it:** model binding (`Edit(Student student)` fills `student.Id`) or `Request.Form["Id"]`.

| Query string | Hidden field |
|---|---|
| in the URL | inside a `<form>` |
| GET | usually POST |
| visible in the address bar | hidden on screen, but visible in the page source |
| bookmarkable | not bookmarkable |

**Not secure:** the user can change it with DevTools, so re-check it on the server. (The anti-forgery token `__RequestVerificationToken` is itself a hidden field.)

---

### Model B9 (short, 5 marks) 🟢: *TempData vs Session vs ViewData.*

| Point | ViewData / ViewBag | TempData | Session |
|---|---|---|---|
| Lifetime | **current request only** | **until read** (normally the next request) | until idle timeout / `Clear()` |
| Survives a redirect | ❌ | ✅ once | ✅ |
| Stored in | request memory | encrypted cookie (default) | server |
| Setup | none | none | `AddDistributedMemoryCache`, `AddSession`, `UseSession` |
| Typical use | page title, dropdown list | "Student added!" after a redirect | login, cart |

**Why ViewBag is lost after a redirect:** a redirect is **two requests**. Request 1 (POST) ends with a **302**; the browser then makes a **new** request 2 (GET). ViewBag lived only in request 1. TempData is saved in a cookie at the end of request 1, so request 2 can read it; once read, it's deleted. `TempData.Keep("key")` or `TempData.Peek("key")` keeps it for another request.

```csharp
TempData["Message"] = "Student added!";
return RedirectToAction("Index");            // Index view: @TempData["Message"]
```

---

### Model B10 + 2080 A1 (part) 🟢: *Cache as server-side state; caching client information and its uses.*

> *Caching stores frequently used data in fast storage (memory) so later requests can reuse it instead of recomputing it or querying the database again. Unlike session, the cache is **shared by all users**, and entries expire after a set time.*

```csharp
// Program.cs
builder.Services.AddMemoryCache();

// controller (IMemoryCache injected as _cache)
if (!_cache.TryGetValue("count", out int count))
{
    count = db.Students.Count();                              // the slow work
    _cache.Set("count", count, TimeSpan.FromMinutes(5));      // keep for 5 minutes
}
```

| Kind | Where |
|---|---|
| In-memory (`IMemoryCache`) | this server's RAM |
| Distributed (`IDistributedCache`) | Redis / SQL Server, shared by many servers |
| Response / **client** cache | the **browser** keeps the whole page: `[ResponseCache(Duration = 60)]` sends `Cache-Control: max-age=60` |

**Uses / benefits:** faster responses, less database load, better scalability, lower bandwidth (client caching), lookup data (e.g. a list of districts) loaded once for everyone.

---

## If they ask something new

| They ask | Write |
|---|---|
| **localStorage / sessionStorage** | browser storage set by JavaScript (`localStorage.setItem("theme","dark")`), about 5 MB, **never sent to the server automatically**; localStorage stays after closing, sessionStorage is per tab |
| **`HttpContext.Items`** | a dictionary that lives for **one request only**; middleware puts data in (`HttpContext.Items["start"] = DateTime.Now`) and the controller reads it |
| **Cookie vs session** | the cookie vs session table above |
| **Which technique would you use for X?** | bookmark/share/search → query string · carry a value in a form → hidden field · remember a preference for days → cookie with `Expires` · private per-user data (login, cart) → session · message after a redirect → TempData · same data for all users → cache |
| **Application state** | ASP.NET Core has no `Application[...]`; use a **singleton** service or the cache for app-wide data |

---

## Last-minute card

- **Stateless:** each request is independent → state management keeps data across requests
- **Client-side:** cookies, query string, hidden field · **Server-side:** session, TempData, cache, `HttpContext.Items`
- **Session:** data on the **server**, only the **ID** in a cookie · `AddDistributedMemoryCache` → `AddSession` → `UseSession` · `SetString` / `GetString` / `Clear` · 20 min idle
- **Cookie:** set `Response.Cookies.Append`, read `Request.Cookies["x"]`, delete `Response.Cookies.Delete` · `Expires` = persistent · `HttpOnly`
- **Query string:** in the URL, GET, bookmarkable · **Hidden field:** in the form, POST · **neither is secure**
- **TempData:** survives **one redirect** (a redirect = a new request) · ViewBag: current request only
- **Cache:** shared by all users · `AddMemoryCache`, `TryGetValue`, `Set` with expiry
- **P1 → P2:** `<a href="/Page/P2?name=Ram">` + `<input type="hidden" name="name" value="Ram">` → `P2(string name)` with `[HttpGet]` and `[HttpPost, ActionName("P2")]`
