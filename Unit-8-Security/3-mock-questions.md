# Unit 8: hard mock questions

8 questions, 50 marks, suggested time 150 minutes. These are original questions, harder than the usual paper. Write each answer by hand, then check [4-mock-answers.md](4-mock-answers.md).

## Q1. Work out the injected query (5 marks)

The code is `"SELECT * FROM Users WHERE Name='" + n + "' AND Pass='" + p + "'"`. Write the final SQL and effect for: (a) `n = admin'--` (b) `p = ' OR '1'='1` with `n = x` (c) `n = '; DROP TABLE Users;--`. Is replacing `'` with `''` enough?

---

## Q2. Is EF Core always safe? (5 marks)

Which of these are injectable? Explain.

```csharp
var a = db.Students.Where(s => s.Name == name);
var b = db.Students.FromSqlRaw("SELECT * FROM Students WHERE Name = '" + name + "'");
var c = db.Students.FromSqlInterpolated($"SELECT * FROM Students WHERE Name = {name}");
var d = db.Students.FromSqlRaw("SELECT * FROM Students WHERE Name = {0}", name);
```
How would you let users choose the sort column safely?

---

## Q3. XSS by context (5 marks)

Which lines are unsafe when `Model.Input` comes from a user?

```html
1. <p>@Model.Input</p>
2. <p>@Html.Raw(Model.Input)</p>
3. <script>var x = '@Model.Input';</script>
4. <a href="@Model.Input">Visit</a>
```
Name the three XSS types.

---

## Q4. Custom policy: minimum age (5 marks)

Create a policy that allows only users aged 18 or more, using their `DateOfBirth` claim. Why can a role not do this well?

---

## Q5. Users can edit others' posts (5 marks)

`[Authorize]` is on the action, yet a user changed the URL from `/Post/Edit/5` to `/Post/Edit/6` and edited another person's post. Name the flaw and fix it. Admins may edit any post.

---

## Q6. CSRF step by step (5 marks)

A bank uses cookie login and `GET /transfer?to=ram&amount=5000`. Show an attack page. Then show how tokens, `SameSite` and correct HTTP methods each help. Why is a token-based API (Authorization header) mostly immune?

---

## Q7. Audit and repair this login (10 marks)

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

---

## Q8. Role, claim and policy in one system (10 marks)

In a college system: teachers add marks only for their own department, admins do everything, and students only view. Configure Identity, seed the roles, assign a claim, define policies and protect a controller.
