# Unit 6: State management (4 hrs)

This unit appears in every paper. Learn the client/server table, the session code and the two-page program.

## Why it is needed (2080 A2, 2081 B6)

HTTP is stateless: each request is independent, and the server remembers nothing between them. State management is the set of techniques that keep user data across requests, such as a login or a shopping cart.

**Advantages of stateless HTTP (2078 A3)**

- Simple server design, with no session data to keep.
- Scales well, because any server can answer any request.
- A failed request does not affect others.
- Less memory used per client.
- Responses are easier to cache.

| Client-side | Server-side |
| --- | --- |
| Cookies, query strings, hidden fields | Session, TempData, cache, `HttpContext.Items` |
| Stored in the browser or page | Stored on the server |
| Less secure, user can change it | More secure |
| Small size (about 4 KB per cookie) | Larger size |
| No server memory used | Uses server memory |

## Session state (2078 B9, 2082 B10)

Session stores data for one user on the server. The browser keeps only a session ID in a cookie. It ends after an idle timeout, 20 minutes by default.

```csharp
// Program.cs
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(o => o.IdleTimeout = TimeSpan.FromMinutes(20));
// ...
app.UseSession();            // before mapping the controllers

// Controller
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
    return Content($"{user} {age}");          // Ram 22
}
public IActionResult Logout()
{
    HttpContext.Session.Clear();
    return RedirectToAction("Index");
}
```

## TempData, Session, ViewData (Model B9)

| Point | TempData | Session | ViewData / ViewBag |
| --- | --- | --- | --- |
| Lifetime | Until it is read, usually the next request | Until timeout or clear | Current request only |
| Survives redirect | Yes | Yes | No |
| Stored in | Cookie by default, or session | Server | Memory for the request |
| Use for | One-time message after redirect | Login, cart | Data from controller to view |

Use TempData for a message such as "Saved successfully" after a redirect. `Keep()` holds it for another request, and `Peek()` reads it without removing it.

```csharp
TempData["msg"] = "Saved successfully";
return RedirectToAction("Index");
// In the view: @TempData["msg"]
```

## HttpContext and cache (2080 A1, Model B10)

- **HttpContext:** holds all data for the current request: `Request`, `Response`, `Session`, `User`. `HttpContext.Items` shares data within one request.
- **Cache:** keeps frequently used data in memory so it is not fetched again. It is shared by all users, unlike session.
- **Benefits:** faster response, fewer database calls, better scalability.
- **Types:** in-memory, distributed (Redis, SQL Server), response caching.

For "caching client information and its uses", also mention the browser cache, controlled with `[ResponseCache(Duration = 60, Location = ResponseCacheLocation.Client)]`.

```csharp
// Program.cs: builder.Services.AddMemoryCache();
public class TimeController : Controller
{
    private readonly IMemoryCache _cache;
    public TimeController(IMemoryCache cache) { _cache = cache; }

    public IActionResult Index()
    {
        if (!_cache.TryGetValue("time", out string? v))
        {
            v = DateTime.Now.ToString();                       // costly work
            _cache.Set("time", v, TimeSpan.FromMinutes(5));
        }
        return Content(v!);
    }
}
```

## Cookies (2079 A2)

A cookie is a small piece of text the server asks the browser to store. The browser sends it back with every request. Session cookies end when the browser closes, and persistent cookies last until an expiry date.

**Uses:** keeping users logged in, remembering preferences such as theme, shopping carts, tracking and analytics.

```csharp
// Write
Response.Cookies.Append("theme", "dark", new CookieOptions
{
    Expires = DateTimeOffset.Now.AddDays(7),
    HttpOnly = true,      // JavaScript cannot read it
    Secure = true         // HTTPS only
});
// Read
string? theme = Request.Cookies["theme"];
// Delete
Response.Cookies.Delete("theme");
```

## Query string (2078 B12) and hidden field (2080 B8, 2081 B12)

| Query string | Hidden field |
| --- | --- |
| Data in the URL after `?` | Data in `<input type="hidden">` |
| Sent with GET | Usually sent with POST |
| Visible, can be bookmarked | Not shown, but visible in page source |
| Limited by URL length | No URL limit |
| `/Page/P2?name=Ram` | `<input type="hidden" name="name" value="Ram" />` |

Neither is secure, so never put passwords in them.

## Two-page program (2082 B7)

P1 sends a name to P2 by query string and by hidden field.

```csharp
public class PageController : Controller
{
    public IActionResult P1() { return View(); }

    [HttpGet]                                   // query string
    public IActionResult P2(string name)
    {
        ViewBag.Name = name;
        ViewBag.Source = "query string";
        return View("P2");
    }

    [HttpPost, ActionName("P2")]                // hidden field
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
@{ var name = "Ram"; }
<a asp-controller="Page" asp-action="P2" asp-route-name="@name">Send by query string</a>

<form asp-controller="Page" asp-action="P2" method="post">
    <input type="hidden" name="name" value="@name" />
    <button type="submit">Send by hidden field</button>
</form>

@* Views/Page/P2.cshtml *@
<h3>Welcome @ViewBag.Name (from @ViewBag.Source)</h3>
```
