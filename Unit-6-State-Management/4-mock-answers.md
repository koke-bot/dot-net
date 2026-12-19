# Unit 6: mock answers

Try [3-mock-questions.md](3-mock-questions.md) first.

## Q1. Pick the right technique (5 marks)

| Case | Technique | Reason |
| --- | --- | --- |
| (a) Message | TempData | Survives exactly one redirect |
| (b) Keyword | Query string | Part of the URL, so it can be shared |
| (c) Dark mode | Persistent cookie | Stays after the browser closes, not sensitive |
| (d) Cart | Session or database | Per user, not editable by the client |
| (e) Districts | Memory cache | Same for all, rarely changes |
| (f) Record ID | Hidden field or route value | Posted with the form; check ownership on the server |
| (g) Middleware value | `HttpContext.Items` | Lives for one request |

---

## Q2. Store an object in session (5 marks)

```csharp
public static class SessionExtensions2
{
    public static void SetObject<T>(this ISession s, string key, T value)
    {
        s.SetString(key, JsonSerializer.Serialize(value));
    }
    public static T? GetObject<T>(this ISession s, string key)
    {
        string? json = s.GetString(key);
        return json == null ? default : JsonSerializer.Deserialize<T>(json);
    }
}

public class CartItem
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
}

public class CartController : Controller
{
    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Add(int productId)
    {
        var cart = HttpContext.Session.GetObject<List<CartItem>>("cart") ?? new();
        var item = cart.FirstOrDefault(c => c.ProductId == productId);
        if (item == null) cart.Add(new CartItem { ProductId = productId, Quantity = 1 });
        else item.Quantity++;
        HttpContext.Session.SetObject("cart", cart);   // must save again
        return RedirectToAction("Index");
    }
}
```

The cart is a copy made from JSON. Changing it does not change the session until `SetObject` is called. Store product IDs, not prices, and read the price from the database at checkout.

---

## Q3. Trace TempData and ViewData (5 marks)

| Moment | Output |
| --- | --- |
| After redirect | `[T] [] [S]` |
| After refresh | `[] [] [S]` |

- The redirect makes a **new request**, so ViewData is lost.
- TempData is read in `Second` and is then marked for deletion, so it is gone on refresh.
- Session remains until it times out.

Calling `TempData.Keep("a")` after reading, or reading with `TempData.Peek("a")`, keeps "T" for the next request. The refresh then also shows `[T] [] [S]`.

---

## Q4. Session on two servers (5 marks)

**Cause:** `AddDistributedMemoryCache()` keeps session in the memory of one server, despite its name. When the balancer sends the next request to the other server, that server has no such session. A restart also loses all sessions.

| Solution | Advantage | Drawback |
| --- | --- | --- |
| Sticky sessions | No code change | Uneven load, lost if a server fails |
| Shared store: Redis or SQL Server | Any server can answer, survives restarts | Extra system to run |
| Client-side state: signed token or encrypted cookie | No server storage | Size limit, hard to cancel |

**Best:** a shared store such as Redis.

```csharp
builder.Services.AddStackExchangeRedisCache(o => o.Configuration = "localhost:6379");
builder.Services.AddSession();
```

The servers must also share their **data protection keys**. Otherwise one server cannot decrypt cookies created by the other, including the login cookie.

---

## Q5. Cache-aside with invalidation (5 marks)

```csharp
public class ProductService
{
    private const string Key = "products";
    private readonly IMemoryCache _cache;
    private readonly AppDbContext _db;
    public ProductService(IMemoryCache cache, AppDbContext db) { _cache = cache; _db = db; }

    public async Task<List<Product>> GetAllAsync()
    {
        var list = await _cache.GetOrCreateAsync(Key, entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10);
            return _db.Products.AsNoTracking().ToListAsync();
        });
        return list!;
    }

    public async Task AddAsync(Product p)
    {
        _db.Products.Add(p);
        await _db.SaveChangesAsync();
        _cache.Remove(Key);                // next read loads fresh data
    }
}
```

| Absolute | Sliding |
| --- | --- |
| Ends after a fixed time | Ends after a period with no use |
| Limits how old data can be | Popular data may never expire |

Combine both when data is popular but must not become too old.

---

## Q6. Tampered hidden field (5 marks)

A hidden field is hidden only from view. The user can edit it in browser tools, or send their own POST request. The server trusted a value that the client controls.

**Fix:** send only the product ID, and read the price on the server.

```csharp
public class OrderController : Controller
{
    private readonly AppDbContext _db;
    public OrderController(AppDbContext db) { _db = db; }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Buy(int productId, int quantity)
    {
        if (quantity < 1 || quantity > 10) return BadRequest();
        var p = _db.Products.Find(productId);
        if (p == null) return NotFound();
        decimal total = p.Price * quantity;      // price from the database
        return Content($"Total: {total}");
    }
}
```

If a value must travel through the client, protect it with a signature, for example using `IDataProtector`. An anti-forgery token does not help here, because the user is the attacker.

---

## Q7. Login with session and remember-me (10 marks)

```csharp
public class AccountController : Controller
{
    [HttpGet]
    public IActionResult Login()
    {
        ViewBag.User = Request.Cookies["remember"];
        return View();
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Login(string user, string password, bool remember)
    {
        if (!IsValidUser(user, password))
        {
            ModelState.AddModelError("", "Invalid login");
            return View();
        }
        HttpContext.Session.SetString("user", user);
        HttpContext.Session.SetInt32("visits", 0);
        if (remember)
            Response.Cookies.Append("remember", user, new CookieOptions
            {
                Expires = DateTimeOffset.Now.AddDays(7),
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax
            });
        return RedirectToAction("Dashboard");
    }

    public IActionResult Dashboard()
    {
        string? user = HttpContext.Session.GetString("user");
        if (user == null) return RedirectToAction("Login");
        int visits = (HttpContext.Session.GetInt32("visits") ?? 0) + 1;
        HttpContext.Session.SetInt32("visits", visits);
        return Content($"Welcome {user}, visit {visits}");
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        Response.Cookies.Delete("remember");
        return RedirectToAction("Login");
    }

    private bool IsValidUser(string u, string p)
    {
        return u == "ram" && p == "Ram@123";   // demo only: check a hash in the database
    }
}
```

```csharp
// Program.cs
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(o =>
{
    o.IdleTimeout = TimeSpan.FromMinutes(20);
    o.Cookie.HttpOnly = true;
    o.Cookie.IsEssential = true;
});
// ...
app.UseSession();
```

| Risk | Defence |
| --- | --- |
| Session ID stolen by a script | `HttpOnly` |
| Session ID read on the network | HTTPS and `Secure` |
| Request forged from another site | Anti-forgery token, `SameSite` |
| User edits a cookie | Never store roles or prices in plain cookies |
| Shared computer | Idle timeout and logout |

Real apps should use ASP.NET Core Identity for login. Session is shown because the question asks for it.

**Marking guide:** login 3, dashboard 2, logout 1, configuration 1, risks 3.
