# Unit 3: hard mock questions

6 questions, 35 marks, suggested time 105 minutes. These are original questions, harder than the usual paper. Write each answer by hand, then check [4-mock-answers.md](4-mock-answers.md).

## Q1. Find the errors in an HTTP exchange (5 marks)

A client creates a product. Find and correct the faults below.

```http
GET /api/products HTTP/1.1
Content-Type: text/html

{"name":"Pen","price":20}
```

```http
HTTP/1.1 200 OK
Content-Type: application/json

{"error":"name already exists"}
```

---

## Q2. PUT vs POST vs PATCH, and idempotency (5 marks)

A payment request times out and the client sends it again. Explain the risk with each method, and how to make the retry safe.

---

## Q3. Middleware order bug (5 marks)

Users who are logged in still get redirected to the login page, and images load even for logged-out users. Explain both.

```csharp
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();
app.UseAuthentication();
app.MapDefaultControllerRoute();
```

---

## Q4. Write custom middleware (5 marks)

Write middleware that measures the time of each request and blocks any request without an `X-Api-Key` header with 401. Show the order of execution.

---

## Q5. Refactor a fat controller (5 marks)

This action breaks the MVC idea. List the problems and rewrite it.

```csharp
public IActionResult Total(int id)
{
    var db = new AppDbContext();
    var s = db.Students.Find(id);
    return Content("<h1>" + s.Name + " fee: " + (s.Fee * 1.13m) + "</h1>", "text/html");
}
```

---

## Q6. Trace a request from end to end (10 marks)

A user opens `https://college.edu.np/Student/Details/5`. Explain every step until the page appears, naming DNS, reverse proxy, Kestrel, middleware, routing, DI, model binding, model, view and response. Draw the diagram, and give the HTTP messages. State what changes if student 5 does not exist.
