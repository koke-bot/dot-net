# Unit 7: mock answers

Try [3-mock-questions.md](3-mock-questions.md) first.

## Q1. Strong form validation (5 marks)

```html
<form id="reg">
  Password: <input type="password" id="pass" /><span class="err" id="ePass"></span><br />
  Confirm: <input type="password" id="conf" /><span class="err" id="eConf"></span><br />
  Phone: <input type="text" id="phone" /><span class="err" id="ePhone"></span><br />
  <button type="submit">Register</button>
</form>
```

```javascript
$(function () {
  function check(test, box, msg) {
    $(box).text(test ? "" : msg);
    return test;
  }
  function vPass() {
    return check(/^(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z0-9]).{8,}$/.test($("#pass").val()),
      "#ePass", "8+ characters with uppercase, digit and symbol");
  }
  function vConf() {
    return check($("#conf").val() !== "" && $("#conf").val() === $("#pass").val(),
      "#eConf", "Passwords do not match");
  }
  function vPhone() {
    return check(/^9[78]\d{8}$/.test($("#phone").val().trim()),
      "#ePhone", "Enter a valid mobile number");
  }
  $("#pass").on("input", vPass);
  $("#conf").on("input", vConf);
  $("#phone").on("input", vPhone);

  $("#reg").submit(function (e) {
    var a = vPass(), b = vConf(), c = vPhone();   // run all, show all errors
    if (!(a && b && c)) e.preventDefault();
  });
});
```

Each `(?=...)` is a lookahead that checks one rule without moving forward. Writing `vPass() && vConf() && vPhone()` directly would stop at the first error and hide the others.

---

## Q2. AJAX check for an existing user name (5 marks)

```csharp
[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _db;
    public UsersController(AppDbContext db) { _db = db; }

    [HttpGet("exists")]
    public async Task<IActionResult> Exists(string name)
    {
        bool taken = await _db.Students.AnyAsync(s => s.Name == name);
        return Ok(new { taken });
    }
}
```

```javascript
$("#user").on("blur", function () {
  var name = $(this).val().trim();
  if (name === "") return;
  $.getJSON("/api/users/exists", { name: name })
    .done(function (res) {
      $("#eUser").text(res.taken ? "Name already taken" : "");
    })
    .fail(function () { $("#eUser").text("Could not check the name"); });
});
```

**Check again on submit because:** another user may take the name between the check and the submit, and a client can skip the script. A unique index in the database is the final guard. In MVC, the `[Remote]` attribute gives the same feature.

---

## Q3. Find the bugs (5 marks)

| Fault | Effect | Fix |
| --- | --- | --- |
| Script runs before jQuery loads | `$ is not defined` | Load jQuery first |
| Form does not exist yet when the script runs | Handler is never attached | Wrap in `$(document).ready()` |
| `.value` on a jQuery object | Always `undefined`, never equals `""` | Use `.val()` |
| Regex has no `^` and `$` | Accepts 12 digits or letters around them | `/^\d{10}$/` |
| No `e.preventDefault()` | Form is sent anyway | Accept `e` and call it |

```javascript
$(function () {
  $("#frm").submit(function (e) {
    var phone = $("#phone").val().trim();
    if (!/^\d{10}$/.test(phone)) {
      $("#ePhone").text("Phone must be 10 digits");
      e.preventDefault();
    }
  });
});
```

---

## Q4. SPA or server-rendered? (5 marks)

- (a) **Server-rendered MVC:** search engines get full HTML and the first page loads fast.
- (b) **SPA:** data changes constantly, and only parts of the page need updating.
- (c) **Server-rendered MVC:** simple, with less code and no separate front end.

| Server-rendered (MVC) | SPA |
| --- | --- |
| Full page for each action | One page, parts updated |
| Server builds HTML | Browser builds HTML from JSON |
| Fast first load | Fast after the first load |
| Good SEO by default | Needs server-side rendering for SEO |
| Simple to build | API and front end are separate |
| Works without JavaScript | Needs JavaScript |

---

## Q5. React form with a list (5 marks)

```jsx
import { useState } from "react";

function Students() {
  const [form, setForm] = useState({ name: "", age: "" });
  const [errors, setErrors] = useState({});
  const [list, setList] = useState([]);

  const change = (e) => setForm({ ...form, [e.target.name]: e.target.value });

  const submit = (e) => {
    e.preventDefault();
    const err = {};
    if (form.name.trim() === "") err.name = "Name is required";
    const age = Number(form.age);
    if (!Number.isInteger(age) || age < 16 || age > 60) err.age = "Age must be 16 to 60";
    setErrors(err);
    if (Object.keys(err).length > 0) return;

    setList([...list, { id: Date.now(), name: form.name, age }]);
    setForm({ name: "", age: "" });
  };

  return (
    <form onSubmit={submit}>
      <input name="name" value={form.name} onChange={change} />
      <span>{errors.name}</span>
      <input name="age" value={form.age} onChange={change} />
      <span>{errors.age}</span>
      <button type="submit">Add</button>
      <ul>{list.map((s) => <li key={s.id}>{s.name} ({s.age})</li>)}</ul>
    </form>
  );
}
export default Students;
```

React compares the old and new references to decide whether to render. `list.push(...)` keeps the same reference, so the screen may not update. `[...list, item]` creates a new array. An input whose value comes from state is called a **controlled component**.

---

## Q6. Library form with client and server validation (10 marks)

**Server side**

```csharp
public class IssueBook : IValidatableObject
{
    [Required, RegularExpression(@"^CSIT-\d{3}$", ErrorMessage = "Format: CSIT-001")]
    public string StudentId { get; set; } = "";

    [Required, EmailAddress]
    public string Email { get; set; } = "";

    [Range(1, int.MaxValue, ErrorMessage = "Book ID is required")]
    public int BookId { get; set; }

    [DataType(DataType.Date)]
    public DateTime IssueDate { get; set; }

    [Range(1, 15)]
    public int Days { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        if (IssueDate.Date < DateTime.Today)
            yield return new ValidationResult("Date cannot be in the past",
                                              new[] { nameof(IssueDate) });
    }
}

public class LibraryController : Controller
{
    [HttpGet]
    public IActionResult Issue() { return View(); }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Issue(IssueBook m)
    {
        if (!ModelState.IsValid) return View(m);
        TempData["msg"] = "Book issued";
        return RedirectToAction("Issue");
    }
}
```

**View**

```html
@model IssueBook
<p>@TempData["msg"]</p>
<form id="frm" asp-action="Issue" method="post">
  Student ID: <input asp-for="StudentId" /> <span class="err" asp-validation-for="StudentId"></span><br />
  Email: <input asp-for="Email" /> <span class="err" asp-validation-for="Email"></span><br />
  Book ID: <input asp-for="BookId" /> <span class="err" asp-validation-for="BookId"></span><br />
  Issue date: <input asp-for="IssueDate" /> <span class="err" asp-validation-for="IssueDate"></span><br />
  Days: <input asp-for="Days" /> <span class="err" asp-validation-for="Days"></span><br />
  <button type="submit">Issue</button>
</form>
```

**Client side with jQuery**

```javascript
$(function () {
  $("#frm").submit(function (e) {
    var ok = true;
    function need(test, name, msg) {
      $("[data-valmsg-for='" + name + "']").text(test ? "" : msg);
      if (!test) ok = false;
    }
    var days = Number($("#Days").val());
    var d = new Date();
    var today = d.getFullYear() + "-" + String(d.getMonth() + 1).padStart(2, "0")
              + "-" + String(d.getDate()).padStart(2, "0");

    need(/^CSIT-\d{3}$/.test($("#StudentId").val()), "StudentId", "Format: CSIT-001");
    need(/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test($("#Email").val()), "Email", "Invalid email");
    need(Number($("#BookId").val()) > 0, "BookId", "Book ID is required");
    need($("#IssueDate").val() >= today, "IssueDate", "Date cannot be in the past");
    need(Number.isInteger(days) && days >= 1 && days <= 15, "Days", "1 to 15 days");

    if (!ok) e.preventDefault();
  });
});
```

**Without custom script:** tag helpers turn annotations into `data-val-*` attributes on the inputs. The jQuery Unobtrusive Validation script reads them and applies the rules. Add `_ValidationScriptsPartial` to the view. Rules in `IValidatableObject`, such as the date rule, still run only on the server.

**Marking guide:** model 3, controller 2, view 1, jQuery 3, explanation 1.
