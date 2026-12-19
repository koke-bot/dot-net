# Full mock exam 1

**NET Centric Computing (CSC367)** | Full marks: 60 | Pass marks: 24 | Time: 3 hours

The 10 and 5 mark split is assumed, because the question bank does not print marks per question.

## Section A

Attempt any TWO questions. (2 × 10 = 20)

### 1. Bank account with event and custom exception

Design a `BankAccount` class. Withdrawing more than the balance throws `InsufficientFundsException` carrying the shortage. Any balance below 1000 after a withdrawal raises a `LowBalance` event that passes the balance to subscribers. Use the standard event pattern. Explain why an event is used instead of a public delegate.

### 2. Same task in ADO.NET and EF Core

For `BOOK(ID, NAME, PRICE, STOCK)`: (a) sell one copy of a book, failing when stock is 0, in ADO.NET; (b) do the same in EF Core; (c) compare the two, and explain what happens if two users buy the last copy together.

### 3. Audit and repair this login

Find at least six security faults and rewrite the action safely.

```csharp
[HttpGet]
public IActionResult Login(string user, string pass, string returnUrl)
{
    var sql = "SELECT * FROM Users WHERE Name='" + user + "' AND Pass='" + pass + "'";
    var u = _db.Users.FromSqlRaw(sql).FirstOrDefault();
    if (u == null)
        return Content("<p>No user " + user + "</p>", "text/html");
    Response.Cookies.Append("role", u.Role);
    return Redirect(returnUrl);
}
```

## Section B

Attempt any EIGHT questions. (8 × 5 = 40)

### 4. One DLL, two operating systems

The same framework-dependent `App.dll` built on Windows runs on Linux without recompiling, but a C++ `.exe` does not. Explain, using MSIL, CLR and JIT. When would the .NET app also fail on Linux?

### 5. Middleware order bug

Users who are logged in still get redirected to the login page, and images load even for logged-out users. Explain both.

```csharp
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.UseAuthentication();
app.MapDefaultControllerRoute();
```

### 6. Custom validation attribute

Write a model for exam registration where the date of birth must make the student at least 16, and `ConfirmEmail` must match `Email`.

### 7. Which lifetime prints what?

`IdService` creates a `Guid` in its constructor. A controller receives two instances, `a` and `b`, and prints `a.Id == b.Id`. The page is then refreshed. Complete the table for transient, scoped and singleton. Then explain the "captive dependency" bug.

### 8. Find the N+1 problem

This page is slow with 500 departments. Explain and fix it.

```csharp
foreach (var d in db.Departments.ToList())
{
    int count = db.Teachers.Count(t => t.DepartmentId == d.Id);
    Console.WriteLine(d.Name + " " + count);
}
```

### 9. Trace TempData and ViewData

A user calls `First`. What does `Second` show? What does it show after a refresh? How does `Keep` change this?

```csharp
public IActionResult First()
{
    TempData["a"] = "T"; ViewData["b"] = "V"; HttpContext.Session.SetString("c", "S");
    return RedirectToAction("Second");
}
public IActionResult Second()
{
    return Content($"[{TempData["a"]}] [{ViewData["b"]}] [{HttpContext.Session.GetString("c")}]");
}
```

### 10. Strong form validation

Write jQuery validation where the password has at least 8 characters with an uppercase letter, a digit and a symbol; confirm password matches; the phone is a Nepali mobile number (starts with 97 or 98); and errors disappear as the user corrects each field.

### 11. CSRF step by step

A bank uses cookie login and `GET /transfer?to=ram&amount=5000`. Show an attack page. Then show how tokens, `SameSite` and correct HTTP methods each help. Why is a token-based API (Authorization header) mostly immune?

### 12. VM, container or both?

Choose for: (a) running a Windows-only app and a Linux app on one server (b) 20 microservices that scale quickly (c) hosting customers who do not trust each other. Explain using the kernel.
