# Unit 6: hard mock questions

7 questions, 40 marks, suggested time 120 minutes. These are original questions, harder than the usual paper. Write each answer by hand, then check [4-mock-answers.md](4-mock-answers.md).

## Q1. Pick the right technique (5 marks)

Choose a state technique for each, with one reason: (a) "Saved" message after a redirect (b) search keyword that users can share (c) dark mode for a year (d) logged-in user's cart (e) list of districts used by every user (f) record ID in an edit form (g) sharing a value between middleware and controller.

---

## Q2. Store an object in session (5 marks)

Session supports only bytes, strings and ints. Write extension methods to store any object, and use them for a shopping cart that increases the quantity when an item is added again.

---

## Q3. Trace TempData and ViewData (5 marks)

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

---

## Q4. Session on two servers (5 marks)

After a site moves to two servers behind a load balancer, users are logged out at random. Explain the cause and give three solutions. Which is best?

---

## Q5. Cache-aside with invalidation (5 marks)

Cache a product list for 10 minutes, but show a new product at once. Write the code, and explain absolute and sliding expiration.

---

## Q6. Tampered hidden field (5 marks)

A shop posts `<input type="hidden" name="price" value="5000" />`. A customer pays 5. Explain how, and fix it without relying on the client.

---

## Q7. Login with session and remember-me (10 marks)

Build login, dashboard and logout. The dashboard counts visits in the session. "Remember me" stores only the user name for 7 days in a safe cookie. Unauthenticated users go to the login page. Then list the security risks of session and cookies with one defence each.
