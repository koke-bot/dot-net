# Unit 4: hard mock questions

8 questions, 50 marks, suggested time 150 minutes. These are original questions, harder than the usual paper. Write each answer by hand, then check [4-mock-answers.md](4-mock-answers.md).

## Q1. Which lifetime prints what? (5 marks)

`IdService` creates a `Guid` in its constructor. A controller receives two instances, `a` and `b`, and prints `a.Id == b.Id`. The page is then refreshed. Complete the table for transient, scoped and singleton. Then explain the "captive dependency" bug.

---

## Q2. Custom validation attribute (5 marks)

Write a model for exam registration where the date of birth must make the student at least 16, and `ConfirmEmail` must match `Email`.

---

## Q3. Route matching (5 marks)

Given the routes below, state which action runs, or the status code, for: (a) `GET /api/books/5` (b) `GET /api/books/abc` (c) `GET /api/books/search?title=net` (d) `GET /api/books/0` (e) `DELETE /api/books/5`.

```csharp
[ApiController]
[Route("api/books")]
public class BooksController : ControllerBase
{
    [HttpGet("{id:int:min(1)}")]
    public IActionResult Get(int id) => Ok("Get " + id);

    [HttpGet("search")]
    public IActionResult Search(string title) => Ok("Search " + title);
}
```

---

## Q4. Over-posting attack (5 marks)

A `User` model has `Name`, `Email` and `IsAdmin`. The form shows only name and email, yet a user became an admin. Explain how, and give the fix in code.

---

## Q5. Write a custom tag helper (5 marks)

Create `<email to="info@college.edu.np">Contact</email>` that renders a mail link. Show registration and compare it with a partial view.

---

## Q6. Parse nested JSON (5 marks)

From the JSON below, print the name of every movie with the genre "Sci-Fi", and the average rating of all movies.

```json
{"cinema":"QFX","movies":[
 {"name":"Inception","genres":["Sci-Fi","Action"],"rating":8.8},
 {"name":"Loot","genres":["Crime"],"rating":8.2},
 {"name":"Interstellar","genres":["Sci-Fi"],"rating":8.5}]}
```

---

## Q7. Complete MVC module (10 marks)

Build a Course module (`Id`, `Title`, `CreditHours` from 1 to 6) with list and create pages. Use an interface-based service, DI, validation, tag helpers and a success message that survives the redirect. Explain why the redirect is needed.

---

## Q8. Design a REST API (10 marks)

Design endpoints for students and their enrolments. Give method, URL, success code and failure code. Implement the enrol endpoint so that it returns 404 for a missing student, 409 for a duplicate and 201 on success.
