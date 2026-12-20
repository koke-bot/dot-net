# Unit 6 (State management): must-see short questions

Section B only (about 5 marks, about 13 minutes each). Full answers: [exam-answers/unit-6.md](../exam-answers/unit-6.md) · Long questions: [9-long-questions.md](../9-long-questions.md)

## Must-see list

| Rank | Question | Asked | Times |
|---|---|---|---|
| 🔴 | Query string and hidden field (incl. the P1 → P2 program) | 2082 B7, 2081 B12, 2080 B8, 2078 B12 | 4 |
| 🔴 | Session state (with an example) | 2082 B10, 2078 B9, 2079 B6 | 3 |
| 🟠 | Define state management; client-side techniques | 2081 B6 | 1 |
| 🟠 | Server-side state strategies | 2079 B6 | 1 |
| 🟢 | TempData vs Session vs ViewData | Model B9 | model |
| 🟢 | Cache as server-side state; benefits | Model B10 (+ long 2080 A1) | model + long |
| 🟢 *likely* | Cookies: uses, create/read/delete | (long 2079 A2) | 0 as short |
| 🟢 *likely* | Advantages of stateless HTTP | (long 2078 A3) | 0 as short |
| 🟢 *likely* | Cookie vs session | — | 0 |

---

## 1. P1 → P2 with query string and hidden field 🔴 (2082 B7)

```html
@* P1.cshtml *@
<a href="/Page/P2?name=Ram">Send by query string</a>

<form action="/Page/P2" method="post">
    <input type="hidden" name="name" value="Ram" />
    <button type="submit">Send by hidden field</button>
</form>
```
```csharp
public class PageController : Controller
{
    public IActionResult P1() { return View(); }

    [HttpGet]                                          // ?name=Ram arrives here
    public IActionResult P2(string name)
    {
        return Content("Welcome " + name + " (query string)");
    }

    [HttpPost, ActionName("P2")]                       // the hidden field arrives here
    public IActionResult P2Post(string name)
    {
        return Content("Welcome " + name + " (hidden field)");
    }
}
```
- `name="name"` matches the parameter `string name`, so model binding fills it.
- Same URL, the HTTP **method** picks the action; `ActionName("P2")` keeps the URL.
- Write plain `href` / `action`. (Tag helper trap: `asp-route-id` gives a **route segment** `/P2/5`; only names not in the route pattern, like `asp-route-name`, become a query string.)

## 2. Query string (2078 B12) and hidden field (2081 B12, 2080 B8) 🔴

> *A **query string** is the part of a URL after `?` that carries data as key=value pairs, sent with GET. A **hidden field** is `<input type="hidden">`: not displayed, but sent to the server when the form is submitted.*

| | Query string | Hidden field |
|---|---|---|
| Where | URL after `?` | inside `<form>` |
| Method | GET (links too) | usually POST |
| Visible | in the address bar, history, logs | in the page source |
| Bookmark / share | ✅ | ❌ |
| Size | limited by URL length | no practical limit |
| Read | `Request.Query["name"]` / parameter | `Request.Form["name"]` / parameter |

**Creating hidden fields (2080 B8):**
```html
<input type="hidden" name="Id" value="@Model.Id" />     <!-- plain HTML -->
<input asp-for="Id" type="hidden" />                    <!-- tag helper -->
@Html.HiddenFor(m => m.Id)                              <!-- HTML helper -->
```
- **Query string** is the choice for search, filter, paging: anything the user should **bookmark or share**.
- **Hidden field** carries a value (such as the `Id` in an Edit form) to the next POST.
- **Neither is secure:** the user can see and edit both, so never put prices, roles or passwords in them.

---

## 3. Session state 🔴 (2082 B10, 2078 B9, 2079 B6)

> *Session stores user data **on the server**; the browser keeps only a **session ID** in a cookie and sends it with every request, so the server can find that user's data. It expires after 20 minutes idle by default.*

```csharp
// Program.cs: Store → Service → Use
builder.Services.AddDistributedMemoryCache();     // store (server memory)
builder.Services.AddSession(options => { options.IdleTimeout = TimeSpan.FromMinutes(20); });
app.UseSession();                                 // middleware

// controller
HttpContext.Session.SetString("user", "Ram");
string? user = HttpContext.Session.GetString("user");
HttpContext.Session.Remove("user");               // or Clear()
```
**How it works:**
```
1. SetString → UseSession saves the data on the server and adds Set-Cookie: .AspNetCore.Session=<encrypted ID>
2. Next request: Cookie: .AspNetCore.Session=… → server finds the data by ID → GetString returns "Ram"
```
- It's **not** an open connection: HTTP still closes after each request; only the ID travels.
- Uses: login state, shopping cart, multi-step forms.
- Laravel twin: `session(['user' => 'Ram'])`.

---

## 4. Define state management + client-side techniques 🟠 (2081 B6)

> *HTTP is stateless: each request is independent and the server forgets earlier requests. State management is the set of techniques used to keep user and page data across requests.*

| Client-side | Server-side |
|---|---|
| **Cookies** | Session |
| **Query string** | TempData |
| **Hidden field** | Cache |
| (localStorage via JS) | `HttpContext.Items` |

**Client-side techniques:**
- **Cookie:** small text (about 4 KB) stored by the browser and sent with every request. Set on **Response**: `Response.Cookies.Append("theme", "dark", options)` (add `options.Expires` for a persistent cookie); read from **Request**: `Request.Cookies["theme"]`.
- **Query string:** `?name=Ram` in the URL.
- **Hidden field:** `<input type="hidden">` in a form.
- All three are stored by the client, so they're visible and editable: no secrets.

## 5. Server-side strategies 🟠 (2079 B6)

| Technique | Lives | Shared by |
|---|---|---|
| **Session** | until idle timeout | one user |
| **TempData** | until read (survives one redirect) | one user |
| **Cache** (`IMemoryCache`) | until expiry | **all** users |
| **`HttpContext.Items`** | one request | one request |
| Database | permanent | everyone |

Server-side = data stays on the server (secure, can be large) but uses server memory.

---

## 6. TempData vs Session vs ViewData 🟢 (Model B9)

| | ViewData / ViewBag | TempData | Session |
|---|---|---|---|
| Lifetime | current request | until read (next request) | until timeout |
| Survives a redirect | ❌ | ✅ once | ✅ |
| Stored in | request memory | encrypted cookie (default) | server |
| Use | page title | "Saved!" after a redirect | login, cart |

```csharp
TempData["Message"] = "Student added!";
return RedirectToAction("Index");          // Index view shows @TempData["Message"]
```
ViewBag is lost after `RedirectToAction` because **a redirect starts a new request**. TempData is saved outside the request (a cookie) and read once; `Keep()` / `Peek()` retain it for longer.

## 7. Cache as server-side state 🟢 (Model B10)

> *Caching stores frequently used data in server memory so later requests reuse it instead of recomputing or re-querying it. The cache is shared by all users.*

```csharp
builder.Services.AddMemoryCache();
if (!_cache.TryGetValue("count", out int count))
{
    count = db.Students.Count();                          // slow work
    _cache.Set("count", count, TimeSpan.FromMinutes(5));  // expires after 5 minutes
}
```
**Benefits:** faster responses, less database load, better scalability, lower cost. Client-side caching: `[ResponseCache(Duration = 60)]` → `Cache-Control: max-age=60`.

---

## 8. Likely: cookies (uses) and cookie vs session 🟢

**Uses:** keeping a user logged in, holding the session ID, preferences (theme, language), remember me, guest shopping cart, tracking.

| | Cookie | Session |
|---|---|---|
| Stored in | browser | server |
| Size | about 4 KB | large |
| Security | user can read/edit | only the ID is exposed |
| Lifetime | until `Expires` / browser close | idle timeout |

## 9. Likely: advantages of stateless HTTP 🟢

Simple server · scales well (any server can answer any request) · fault tolerant · less memory · easy caching.

---

## 60-second card

- **Stateless** → state management: client (cookie, query string, hidden field) vs server (session, TempData, cache)
- **Session:** data on the server, ID in a cookie; `AddDistributedMemoryCache` → `AddSession` → `UseSession`; `SetString` / `GetString`
- **Cookie:** set on `Response.Cookies.Append`, read from `Request.Cookies[...]`; `Expires` = persistent
- **Query string** = bookmarkable/shareable (GET); **hidden field** = carried in a form (POST); neither is secure
- **TempData** survives one redirect (a redirect is a new request); ViewBag doesn't
- **Cache** = shared by all users, with expiry
