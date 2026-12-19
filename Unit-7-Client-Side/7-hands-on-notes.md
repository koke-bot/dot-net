# Unit 7: hands-on notes (client-side development)

This unit has not been built in the `learning` app yet, so every topic below is ⏳. The examples **extend your Student CRUD app** (`Student {Id, Name, Age}` with `[Required]`, `[StringLength(50, MinimumLength = 2)]`, `[Range(15, 20)]`). The C# and Razor parts were run in a scratch `dotnet new mvc` app on .NET 10 and checked with `curl`. JavaScript can't be run without a browser, so every script was syntax-checked with `node --check` (the JSX with esbuild), and the regular expressions were run in Node. The short theory is in [1-guide.md](1-guide.md).

**Marks:** ✅ must know · 👍 should know · 🙂 good to know · ⏭️ beyond the exam.

## Contents

1. [Client-side technologies](#1-client-side-technologies-) 👍
2. [Why validate forms: client vs server](#2-why-validate-forms-client-vs-server-) ✅
3. [jQuery form validation (and ASP.NET's unobtrusive validation)](#3-jquery-form-validation-and-aspnets-unobtrusive-validation-) ✅
4. [Validation in React](#4-validation-in-react-) 👍
5. [Single page applications (SPA)](#5-single-page-applications-spa-) ✅
6. [Angular vs React](#6-angular-vs-react-) 👍
7. [Past questions, year by year](#7-past-questions-year-by-year)

---

## 1. Client-side technologies ⏳

> **Exam:** 👍 Not asked on its own yet, but in the syllabus and the opening lines of every validation/SPA answer. Learn: what runs in the browser, where those files live in ASP.NET Core, and basic jQuery.

### Concepts

#### 1.1 Server side vs client side

| | Server side | Client side |
|---|---|---|
| Runs on | the web server | the user's browser |
| Your app | C# controllers, Razor views | the HTML/CSS/JS the browser receives |
| Can be trusted? | yes | **no**: the user controls the browser |
| Example | `ModelState.IsValid` | a jQuery check before submit |

Razor runs on the **server** and produces HTML. Once that HTML reaches the browser, only client-side code can change the page without a new request.

#### 1.2 The technologies

| Technology | Role |
|---|---|
| **HTML** | structure (forms, tables) |
| **CSS** / **Bootstrap** | look and layout (`dotnet new mvc` already includes Bootstrap) |
| **JavaScript** | behaviour: events, validation, changing the page |
| **jQuery** | a small JS library: easy selectors, events, AJAX |
| **AJAX / `fetch`** | send a request in the background and update part of the page |
| **JSON** | the data format between the browser and a Web API |
| **TypeScript** | JavaScript with types (used by Angular) |
| **Frameworks** | React, Angular, Vue (and .NET's own **Blazor** 🙂) for SPAs |

#### 1.3 Where they live in ASP.NET Core

```
wwwroot/
├── css/site.css
├── js/site.js
└── lib/ bootstrap, jquery, jquery-validation, jquery-validation-unobtrusive
```

- Only files in `wwwroot` are served to the browser. Your `Program.cs` has `app.MapStaticAssets()` (.NET 9+); older apps use `app.UseStaticFiles()`.
- `~/js/site.js` in a view means `wwwroot/js/site.js`.
- `_Layout.cshtml` loads jQuery at the bottom, then `@await RenderSectionAsync("Scripts", required: false)`, so a view's `@section Scripts { }` runs **after** jQuery is loaded.

**Laravel:** `public/` is like `wwwroot/`; `@vite(...)` / `asset('js/app.js')` is like `<script src="~/js/site.js">`; `@stack('scripts')` is like `RenderSectionAsync("Scripts")`.

#### 1.4 jQuery in five lines

Pattern: `$(selector).action()`.

| jQuery | Plain JavaScript |
|---|---|
| `$(document).ready(function () { ... })` | `document.addEventListener("DOMContentLoaded", ...)` |
| `$("#Name")` (id), `$(".error")` (class), `$("input")` (tag) | `document.getElementById("Name")`, `querySelectorAll(".error")` |
| `$("#Name").val()` | `.value` |
| `$("#eName").text("Required")` | `.textContent = "Required"` |
| `$("#frm").on("submit", function (e) { ... })` | `.addEventListener("submit", ...)` |
| `$("#box").hide()` / `.show()` / `.addClass("x")` | `style.display`, `classList.add` |

#### 1.5 AJAX: load students without reloading 👍

Your Student list as a Web API (tested: `GET /api/students` returned `[{"id":1,"name":"Ram","age":19}]`; note the C# `Name` becomes `name` in JSON):

```csharp
[ApiController]
[Route("api/students")]
public class StudentApiController : ControllerBase
{
    private StudentService StudentService;
    public StudentApiController(StudentService studentService)
    {
        StudentService = studentService;
    }

    [HttpGet]
    public List<Student> GetAll()
    {
        return StudentService.GetAll();
    }
}
```

```html
<button id="load">Load students</button>
<ul id="list"></ul>
<script>
$(document).ready(function () {
  $("#load").click(function () {
    $.get("/api/students", function (students) {
      $("#list").empty();
      $.each(students, function (i, s) {
        $("#list").append($("<li>").text(s.name + " (" + s.age + ")"));
      });
    });
  });
});
</script>
```
<!-- not run in a browser: script passed node --check; the API was tested with curl -->

**Exam definition:** *Client-side development means writing code (HTML, CSS, JavaScript and libraries such as jQuery) that runs in the user's browser to build the interface, react to user actions and validate input without a round trip to the server.*

### Questions on this topic

**Quick checks**

1. Does Razor code run on the client or the server?
   <details><summary>Answer</summary>The server. It produces HTML; the browser never sees the C#.</details>
2. Where must `site.js` be for the browser to load it?
   <details><summary>Answer</summary>Under `wwwroot` (e.g. `wwwroot/js/site.js`), served by `MapStaticAssets()` / `UseStaticFiles()`.</details>
3. What does `$("#Age").val()` return?
   <details><summary>Answer</summary>The current value of the element with id `Age`, as a string.</details>
4. What is AJAX?
   <details><summary>Answer</summary>Sending an HTTP request from JavaScript in the background and updating part of the page with the result, without a full reload.</details>

**Exam-style**

- **Not asked yet (likely as a short note):** What are client-side technologies? Explain jQuery briefly. (5)
  <details><summary>Model answer</summary>

  Client-side technologies run in the browser: **HTML** for structure, **CSS** for style, **JavaScript** for behaviour; plus libraries and frameworks such as **jQuery**, **Bootstrap**, **React** and **Angular**, and **AJAX/JSON** for talking to the server without reloading. In ASP.NET Core they are static files in `wwwroot`, served by the static files middleware.

  **jQuery** is a small JavaScript library that makes DOM work short and cross-browser. Syntax `$(selector).action()`:
  ```javascript
  $(document).ready(function () {
    $("#btn").click(function () {
      $("#msg").text("Hello " + $("#name").val());
    });
  });
  ```
  Uses: selecting elements, handling events, changing content and CSS, animation, AJAX (`$.get`, `$.post`), and form validation. ASP.NET Core MVC templates include jQuery and the jQuery Validation plugins.
  </details>

**Hard**

- A view has `<script>$("#frm").on("submit", ...)</script>` written directly in the middle of the page (not in `@section Scripts`). The browser console says `$ is not defined`. Why, using the layout's order?
  <details><summary>Answer</summary>`_Layout.cshtml` loads jQuery at the <b>bottom</b>, after `@RenderBody()`. A script inside the body runs before jQuery is loaded. Put it in `@section Scripts { }`, which the layout renders after the jQuery `<script>` tag.</details>

---

## 2. Why validate forms: client vs server ⏳

> **Exam:** ✅ 2078 B7 (with React). Learn four reasons and the client vs server table; the key sentence is "client validation is for speed, server validation is for safety".

### Concepts

#### 2.1 Why validate

1. **Correct, complete data** (no empty names, ages in range).
2. **Instant feedback** for the user.
3. **Fewer wasted requests** to the server.
4. **Protect the database and the app** from bad or malicious input (Unit 8: SQL injection, XSS).
5. **Business rules**: Age 15–20 in your Student app.

#### 2.2 Client vs server validation

| | Client-side | Server-side |
|---|---|---|
| Runs in | browser (JS/jQuery/React, HTML5 attributes) | server (`[Required]`, `ModelState.IsValid`) |
| Speed | instant, no request | needs a round trip |
| Can be bypassed? | **yes**: disable JS, dev tools, curl, Postman | **no** |
| Purpose | user experience | security and correctness |
| Your app today | none yet (see §3.4) | ✅ `if (!ModelState.IsValid) return View(student);` |

**Proof from the test app:** a `curl` POST of `Name=H&Age=50` skips every browser check, and only the server answered with "The field Age must be between 15 and 20." Client checks never reach curl.

**Rule: always validate on the server; add client validation for convenience.**

#### 2.3 HTML5 validation (the browser's own) 🙂

```html
<input name="Name" required minlength="2" maxlength="50" />
<input name="Age" type="number" min="15" max="20" required />
<input name="Phone" pattern="\d{10}" />
```

No JS needed, but limited messages and styling. `<form novalidate>` turns it off.

**Laravel:** `$request->validate([...])` is server-side. Laravel doesn't generate client checks from rules; ASP.NET does (§3.4).

**Exam definition:** *Form validation checks user input against rules before it is used; client-side validation gives quick feedback in the browser, and server-side validation is mandatory because client checks can be bypassed.*

### Questions on this topic

**Quick checks**

1. Why isn't client validation enough?
   <details><summary>Answer</summary>The user controls the browser: JS can be disabled, the page edited, or requests sent with curl/Postman.</details>
2. Why bother with client validation then?
   <details><summary>Answer</summary>Instant feedback and fewer wasted requests.</details>
3. What turns off the browser's HTML5 checks?
   <details><summary>Answer</summary>The `novalidate` attribute on the `<form>`.</details>

**Exam-style**

- **2078 B7:** Why do we need to validate forms? How can React be used for form validation? (5)
  <details><summary>Model answer</summary>

  **Why:** to collect correct and complete data; to give instant feedback; to avoid useless requests; to keep bad or malicious data out of the database; to enforce business rules. Client validation improves speed; server validation is still required because client code can be bypassed.

  **React:** inputs are *controlled components*: their values live in state (`useState`). On submit, the handler stops the default submit, checks the state, stores error messages in state, and React re-renders them.

  ```jsx
  import { useState } from "react";

  function LoginForm() {
    const [name, setName] = useState("");
    const [error, setError] = useState("");

    function handleSubmit(e) {
      e.preventDefault();
      if (name.trim() === "") {
        setError("Name is required");
        return;
      }
      setError("");
      alert("Submitted " + name);       // or fetch() to the ASP.NET Core API
    }

    return (
      <form onSubmit={handleSubmit}>
        <input value={name} onChange={function (e) { setName(e.target.value); }} />
        <span>{error}</span>
        <button type="submit">Submit</button>
      </form>
    );
  }
  export default LoginForm;
  ```
  The ASP.NET Core API validates again with data annotations (`[ApiController]` returns 400 automatically).
  </details>

**Hard**

- A developer removes `if (!ModelState.IsValid)` from `Create` "because jQuery already checks the age". Give two ways a user can still save Age 500.
  <details><summary>Answer</summary>(1) Disable JavaScript, or edit the input in dev tools, then submit. (2) Send the POST directly with curl/Postman (`Name=Hari&Age=500`). Note the attributes still mark `ModelState` invalid, but without the `if` nothing stops the save (you saw this in Unit 4 with Edit).</details>

---

## 3. jQuery form validation (and ASP.NET's unobtrusive validation) ⏳

> **Exam:** ✅ 2081 B7, 2082 B8, 2079 A3 (part), 2080 A2 (part): **every paper from 2079 to 2082**. Learn one skeleton and adapt the fields. Also know that ASP.NET Core can generate the client checks from your data annotations.

### Concepts

#### 3.1 The skeleton (memorise this)

```
on submit →  ok = true  →  clear old errors  →  check each field (set message, ok = false)  →  if (!ok) e.preventDefault()
```

| Step | Code |
|---|---|
| run after the page loads | `$(document).ready(function () { ... });` |
| catch the submit | `$("#frm").submit(function (e) { ... });` (or `.on("submit", ...)`) |
| read a value | `var phone = $("#phone").val().trim();` |
| show an error | `$("#ePhone").text("Phone is required");` |
| stop sending | `e.preventDefault();` |

Check **every** field before stopping, so the user sees **all** errors at once.

#### 3.2 Full program: user name, password, 10-digit phone (2081 B7)

```html
<!DOCTYPE html>
<html>
<head>
  <script src="https://code.jquery.com/jquery-3.7.1.min.js"></script>
  <style>.error { color: red; }</style>
</head>
<body>
<form id="frm" method="post">
  User name: <input type="text" id="user" name="user" />
  <span class="error" id="eUser"></span><br />
  Password: <input type="password" id="pass" name="pass" />
  <span class="error" id="ePass"></span><br />
  Phone: <input type="text" id="phone" name="phone" />
  <span class="error" id="ePhone"></span><br />
  <button type="submit">Submit</button>
</form>

<script>
$(document).ready(function () {
  $("#frm").submit(function (e) {
    var ok = true;
    $(".error").text("");                         // clear old errors

    var user = $("#user").val().trim();
    if (user === "") {
      $("#eUser").text("User name is required");
      ok = false;
    }

    var pass = $("#pass").val();
    if (pass === "") {
      $("#ePass").text("Password is required");
      ok = false;
    }

    var phone = $("#phone").val().trim();
    if (phone === "") {
      $("#ePhone").text("Phone is required");
      ok = false;
    } else if (!/^\d{10}$/.test(phone)) {
      $("#ePhone").text("Phone must be exactly 10 digits");
      ok = false;
    }

    if (!ok) {
      e.preventDefault();                         // stop the submit
    }
  });
});
</script>
</body>
</html>
```
<!-- not run in a browser: the script passed node --check -->

#### 3.3 Regular expressions you need

`^` = start, `$` = end, `\d` = digit, `{10}` = exactly 10. Results from running them in Node:

| Input | `/^\d{10}$/` | `/\d{10}/` (no anchors) | `length == 10` |
|---|---|---|---|
| `"9841234567"` | ✅ true | true | true |
| `"98412345678"` (11 digits) | ❌ false | **true** | false |
| `"98412a4567"` | ❌ false | false | **true** |
| `"abc9841234567xyz"` | ❌ false | **true** | false |

Only the anchored version is right. Others: email `/^[^\s@]+@[^\s@]+\.[^\s@]+$/` (`ram@gmail.com` true, `ram@gmail` false), Nepali mobile `/^9[78]\d{8}$/`.

#### 3.4 ASP.NET Core's unobtrusive validation (no custom script)

Your `Create.cshtml` uses `asp-for`. With your `Student` attributes, the test app generated:

```html
<input type="text" data-val="true"
       data-val-length="The field Name must be a string with a minimum length of 2 and a maximum length of 50."
       data-val-length-max="50" data-val-length-min="2"
       data-val-required="The Name field is required."
       id="Name" maxlength="50" name="Name" value="" />
<input type="number" data-val="true"
       data-val-range="The field Age must be between 15 and 20."
       data-val-range-max="20" data-val-range-min="15"
       data-val-required="The Age field is required."
       id="Age" name="Age" value="" />
```

The `data-val-*` attributes **describe** the rules. Nothing reads them until you add the scripts:

```html
@* at the bottom of Views/Student/Create.cshtml *@
@section Scripts { <partial name="_ValidationScriptsPartial" /> }
```

`_ValidationScriptsPartial.cshtml` contains two scripts (seen in the rendered page):

```html
<script src="~/lib/jquery-validation/dist/jquery.validate.min.js"></script>
<script src="~/lib/jquery-validation-unobtrusive/dist/jquery.validate.unobtrusive.min.js"></script>
```

| Piece | Job |
|---|---|
| Data annotations `[Required]`, `[Range]` | the rules (one place) |
| `asp-for` | writes `data-val-*` attributes from the rules |
| jQuery | base library (already in `_Layout`) |
| jQuery Validation | the engine that validates forms |
| Unobtrusive | reads `data-val-*` and configures jQuery Validation |
| `asp-validation-for` span | where messages appear (`data-valmsg-for="Age"`) |

Your `learning` app's Create view has no `@section Scripts`, so today every error needs a round trip to the server. Adding that one line makes the same messages appear instantly. "Unobtrusive" means no JavaScript written in the HTML: just attributes.

#### 3.5 The jQuery Validation plugin by hand 🙂

Without ASP.NET, the same plugin can be configured in code:

```javascript
$(document).ready(function () {
  $("#frm").validate({
    rules: {
      user:  { required: true, minlength: 3 },
      pass:  { required: true, minlength: 8 },
      phone: { required: true, digits: true, minlength: 10, maxlength: 10 }
    },
    messages: {
      user:  { required: "User name is required" },
      pass:  { required: "Password is required" },
      phone: { required: "Phone is required", digits: "Digits only",
               minlength: "Phone must be 10 digits", maxlength: "Phone must be 10 digits" }
    }
  });
});
```
<!-- not run in a browser: passed node --check; needs jquery.validate.js loaded -->

Rules use the input's `name`, not its `id`. In the exam, the hand-written skeleton (3.1) is safer, because you can't forget a plugin file.

**Exam definition:** *jQuery form validation uses a submit event handler to read each field's value, test it against rules (required, length, pattern), display messages, and call `preventDefault()` to stop submission when any rule fails.*

#### Shorter syntax

| Long | Short |
|---|---|
| `$(document).ready(function () { ... })` | `$(function () { ... })` |
| `if (!ok) { e.preventDefault(); }` | `if (!ok) e.preventDefault();` |
| `function (e) { ... }` | `(e) => { ... }` (but `this` differs; keep `function` in jQuery handlers) |

### Questions on this topic

**Quick checks**

1. What does `e.preventDefault()` do in a submit handler?
   <details><summary>Answer</summary>Stops the browser from sending the form.</details>
2. Why use `.trim()` on the value?
   <details><summary>Answer</summary>So input of only spaces counts as empty, and stray spaces don't fail a pattern.</details>
3. What do `^` and `$` do in `/^\d{10}$/`?
   <details><summary>Answer</summary>Anchor the start and end, so the whole value must be exactly 10 digits, not just contain 10.</details>
4. What generates `data-val-range-min="15"`, and what reads it?
   <details><summary>Answer</summary>`asp-for` generates it from `[Range(15, 20)]`; the jQuery Unobtrusive Validation script reads it.</details>
5. Why check all fields before stopping?
   <details><summary>Answer</summary>So the user sees every error at once instead of fixing them one submit at a time.</details>

**Exam-style**

- **2081 B7:** Write jQuery to validate a form with user name, password and phone: all required, phone exactly 10 digits. (5)
  <details><summary>Model answer</summary>

  Write the full program from §3.2 (form + error spans + script). Then one line each: `$(document).ready` waits for the page; the submit handler clears old messages; each field is checked with `.val().trim()`; the phone uses `/^\d{10}$/`; `e.preventDefault()` stops the submit if any check failed. Mention that the server must validate again.
  </details>

- **2082 B8:** How is jQuery used for client-side form validation? Explain with an example. (5)
  <details><summary>Model answer</summary>

  jQuery attaches a handler to the form's `submit` event. The handler reads each input with `$(selector).val()`, tests it (empty, length, regular expression), writes messages with `.text()`, and calls `e.preventDefault()` to cancel the submit when something is wrong. This gives instant feedback without a server request.

  Example (Student form, assume Name 2–50 characters and Age 15–20):
  ```html
  <form id="frm" method="post">
    Name: <input id="Name" name="Name" /><span class="error" id="eName"></span>
    Age: <input id="Age" name="Age" /><span class="error" id="eAge"></span>
    <button type="submit">Save</button>
  </form>
  <script>
  $(document).ready(function () {
    $("#frm").submit(function (e) {
      var ok = true;
      $(".error").text("");
      var name = $("#Name").val().trim();
      if (name.length < 2 || name.length > 50) {
        $("#eName").text("Name must be 2 to 50 characters");
        ok = false;
      }
      var age = Number($("#Age").val());
      if ($("#Age").val() === "" || isNaN(age) || age < 15 || age > 20) {
        $("#eAge").text("Age must be between 15 and 20");
        ok = false;
      }
      if (!ok) {
        e.preventDefault();
      }
    });
  });
  </script>
  ```
  In ASP.NET Core the same can be done without custom code: data annotations + `asp-for` (which writes `data-val-*` attributes) + `<partial name="_ValidationScriptsPartial" />` (jQuery Validation and Unobtrusive). Client checks can be bypassed, so the server still checks `ModelState.IsValid`.
  </details>
  <!-- not run in a browser: the script part passed node --check -->

- **2079 A3 (part):** Write jQuery validation for student input in a Library Management System. (≈5 of 10)
  <details><summary>Model answer</summary>

  Assumptions: Student ID, Name (at least 3 letters), Email and Book ID are required; email must be valid.

  ```html
  <form id="issueForm" method="post">
    Student ID: <input id="studentId" name="studentId" /><span class="error" id="eStudentId"></span><br />
    Name: <input id="name" name="name" /><span class="error" id="eName"></span><br />
    Email: <input id="email" name="email" /><span class="error" id="eEmail"></span><br />
    Book ID: <input id="bookId" name="bookId" /><span class="error" id="eBookId"></span><br />
    <button type="submit">Issue</button>
  </form>
  <script>
  $(document).ready(function () {
    $("#issueForm").submit(function (e) {
      var ok = true;
      $(".error").text("");

      var studentId = $("#studentId").val().trim();
      if (studentId === "") {
        $("#eStudentId").text("Student ID is required");
        ok = false;
      }

      var name = $("#name").val().trim();
      if (name === "") {
        $("#eName").text("Name is required");
        ok = false;
      } else if (name.length < 3) {
        $("#eName").text("Name must have at least 3 letters");
        ok = false;
      }

      var email = $("#email").val().trim();
      var emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
      if (email === "") {
        $("#eEmail").text("Email is required");
        ok = false;
      } else if (!emailPattern.test(email)) {
        $("#eEmail").text("Enter a valid email");
        ok = false;
      }

      var bookId = $("#bookId").val().trim();
      if (bookId === "") {
        $("#eBookId").text("Book ID is required");
        ok = false;
      }

      if (!ok) {
        e.preventDefault();
      }
    });
  });
  </script>
  ```
  State the assumptions first; examiners reward a clear scenario.
  </details>
  <!-- not run in a browser: the script passed node --check -->

- **2080 A2 (part):** Perform form validation with jQuery, using your own assumptions. (≈5 of 10)
  <details><summary>Model answer</summary>

  Same skeleton. State e.g. "Assume a registration form: name required, email valid, password at least 8 characters, confirm password equal to password." Then:
  ```javascript
  $(document).ready(function () {
    $("#reg").submit(function (e) {
      var ok = true;
      $(".error").text("");
      if ($("#name").val().trim() === "") { $("#eName").text("Name is required"); ok = false; }
      if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test($("#email").val().trim())) { $("#eEmail").text("Invalid email"); ok = false; }
      if ($("#pass").val().length < 8) { $("#ePass").text("At least 8 characters"); ok = false; }
      if ($("#conf").val() !== $("#pass").val()) { $("#eConf").text("Passwords do not match"); ok = false; }
      if (!ok) { e.preventDefault(); }
    });
  });
  ```
  plus the matching form with one error `<span>` per field, and one line on why the server validates again.
  </details>
  <!-- not run in a browser -->

**Hard**

- This passes a quick test with `9841234567` and fails with `98412345`. A tester says it's still wrong. Find two problems.
  ```javascript
  $("#frm").on("submit", function (e) {
    var phone = $("#phone").val();
    if (phone.length != 10) {
      $("#ePhone").text("10 digits");
      return false;
    }
  });
  ```
  <details><summary>Answer</summary>(1) Length isn't content: `"98412a4567"` has length 10 and passes (Node: `length == 10` → true). Use `/^\d{10}$/`. (2) No `.trim()`, so `" 9841234567"` fails though it's a valid number typed with a space. Also: the old error is never cleared, so after fixing, "10 digits" stays on screen. (`return false` itself is fine: in jQuery it means `preventDefault()` + `stopPropagation()`.)</details>
- With `_ValidationScriptsPartial` added to your Create view, a user types Name `H` and Age `50`. What appears, where do the messages come from, and does the POST reach the server?
  <details><summary>Answer</summary>"The field Name must be a string with a minimum length of 2 and a maximum length of 50." and "The field Age must be between 15 and 20." appear in the `asp-validation-for` spans, without a request: the text comes from the `data-val-length` / `data-val-range` attributes generated from your annotations (the same text the server produced in the test). The form is not posted. With JavaScript off, the POST is sent and the server shows the same messages through `ModelState`.</details>

---

## 4. Validation in React ⏳

> **Exam:** 👍 2078 B7's second half (answered in §2). Learn: controlled inputs with `useState`, `onSubmit` with `preventDefault`, errors kept in state.

### Concepts

#### 4.1 Controlled components

In jQuery you **read** the DOM (`$("#Name").val()`). In React, the value lives in **state**, and the input shows the state.

```
type "R" → onChange → setName("R") → React re-renders → <input value="R">
```

An input with `value={name}` but **no** `onChange` can't be typed into (React warns it is read-only).

#### 4.2 Student form with two fields

```jsx
import { useState } from "react";

function StudentForm() {
  const [name, setName] = useState("");
  const [age, setAge] = useState("");
  const [errors, setErrors] = useState({});

  function handleSubmit(e) {
    e.preventDefault();                       // stop the browser's normal submit
    const newErrors = {};

    if (name.trim() === "") {
      newErrors.name = "Name is required";
    } else if (name.trim().length < 2) {
      newErrors.name = "Name must have at least 2 letters";
    }

    const ageNumber = Number(age);
    if (age === "") {
      newErrors.age = "Age is required";
    } else if (ageNumber < 15 || ageNumber > 20) {
      newErrors.age = "Age must be between 15 and 20";
    }

    setErrors(newErrors);
    if (Object.keys(newErrors).length === 0) {
      fetch("/api/students", {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ name: name, age: ageNumber })
      });
    }
  }

  return (
    <form onSubmit={handleSubmit}>
      <input value={name} onChange={function (e) { setName(e.target.value); }} />
      <span className="error">{errors.name}</span>

      <input type="number" value={age} onChange={function (e) { setAge(e.target.value); }} />
      <span className="error">{errors.age}</span>

      <button type="submit">Save</button>
    </form>
  );
}

export default StudentForm;
```
<!-- not run in a browser: compiled with esbuild (JSX) and passed node --check -->

#### 4.3 The server still checks

The API from §1.5 with `[ApiController]` validates automatically. In the test, POSTing `{"name":"H","age":50}` returned **400 Bad Request** with:

```json
"errors": { "Age": ["The field Age must be between 15 and 20."],
            "Name": ["The field Name must be a string with a minimum length of 2 and a maximum length of 50."] }
```

#### 4.4 jQuery vs React validation

| | jQuery | React |
|---|---|---|
| Value from | the DOM (`.val()`) | state (`useState`) |
| Show error | `$("#e").text(...)` | set error state; JSX shows `{errors.name}` |
| Stop submit | `e.preventDefault()` | `e.preventDefault()` (always, then send with `fetch`) |
| Page | server-rendered (MVC view) | SPA component calling a Web API |
| `class` attribute | `class` | `className` |

🙂 Libraries such as React Hook Form, Formik and Yup reduce this code.

**Exam definition:** *In React, form inputs are controlled components whose values are kept in state; validation runs in the submit handler, which prevents the default submit, stores error messages in state for display, and sends valid data to the API.*

#### Shorter syntax

| Long | Short |
|---|---|
| `function handleSubmit(e) { ... }` | `const handleSubmit = (e) => { ... };` |
| `onChange={function (e) { setName(e.target.value); }}` | `onChange={(e) => setName(e.target.value)}` |
| `{ name: name, age: ageNumber }` | `{ name, age: ageNumber }` |

### Questions on this topic

**Quick checks**

1. What is a controlled component?
   <details><summary>Answer</summary>An input whose value comes from React state and is updated through `onChange`.</details>
2. Why call `e.preventDefault()` in React's submit handler even when the data is valid?
   <details><summary>Answer</summary>Otherwise the browser does a normal full-page submit and reload; in an SPA you send the data yourself with `fetch`.</details>
3. Where are error messages kept?
   <details><summary>Answer</summary>In state (e.g. an `errors` object); changing it re-renders the messages.</details>

**Exam-style**

- **Not asked yet in this form (2078 B7 is answered in §2):** Write a React component that validates a student registration form. (5)
  <details><summary>Model answer</summary>Write the §4.2 component. Explain: `useState` holds each value and the errors; `onChange` updates state; `handleSubmit` calls `preventDefault`, builds an errors object, saves it with `setErrors`, and only sends to the API when there are no errors; the ASP.NET Core API validates again (400 with errors).</details>

**Hard**

- A student writes `<input value={name} />` and `if (name === "") errors.name = "Required";` (where `errors` is the state object). Two bugs?
  <details><summary>Answer</summary>(1) No `onChange`: the input is read-only and `name` never changes. (2) It changes the state object directly instead of calling `setErrors(...)` with a new object, so React doesn't know to re-render and the message never appears.</details>

---

## 5. Single page applications (SPA) ⏳

> **Exam:** ✅ 2079 B6 (part), 2080 B12, 2082 B12 (part). Learn the definition, how it works with an ASP.NET Core Web API, the SPA vs MPA table, and pros/cons.

### Concepts

#### 5.1 MPA: what your app is now

Your Student app is a **multi-page application (MPA)**: every click (Index → Edit → Save) asks the server for a **whole new HTML page**, built by Razor.

#### 5.2 SPA

```
First visit:   GET /            → index.html + app.js (one time)
Click "List":  JS: fetch("/api/students")  → JSON [{"id":1,"name":"Ram","age":19}]
               JS builds the table in the same page; URL changes to /students (client-side routing)
Click "Add":   JS shows the form; fetch POST /api/students → JSON → JS adds a row
```

The page is loaded **once**; after that only **data (JSON)** travels, and JavaScript redraws parts of the page. Examples: Gmail, Google Maps, Facebook, Trello.

**Analogy:** an MPA is a book: every page is printed and handed to you. An SPA is a whiteboard: you get the board once, and only the words change.

#### 5.3 SPA with ASP.NET Core

| Part | Built with |
|---|---|
| Front end | React, Angular, Vue, or **Blazor WebAssembly** (C# in the browser 🙂) |
| Back end | ASP.NET Core **Web API** (`[ApiController]`, returns JSON) |
| Link | `fetch` / `HttpClient` (Angular) calls over HTTP |

Two hosting setups (both compiled in the scratch app):

```csharp
// (a) SPA on another origin (e.g. a dev server at localhost:5173) → allow it with CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("spa", policy =>
    {
        policy.WithOrigins("http://localhost:5173").AllowAnyHeader().AllowAnyMethod();
    });
});
app.UseCors("spa");

// (b) SPA's built files in wwwroot → any unknown URL returns index.html
app.MapFallbackToFile("index.html");
```

(b) matters because a refresh on `/students/5` asks the **server** for that path; without the fallback the server has no such page and returns 404. With it, `index.html` loads and the SPA's router shows student 5.

#### 5.4 SPA vs MPA

| | MPA (your Razor app) | SPA |
|---|---|---|
| Pages | new HTML from the server on each click | one HTML page, updated by JS |
| Server sends | HTML | JSON (after the first load) |
| Speed | reload every click | slower first load, then fast |
| Rendering | server (Razor) | browser (JS) |
| SEO | easy | needs extra work (server-side rendering) |
| Without JS | works | doesn't work |
| Back end reuse | tied to the views | the same API serves web and mobile |
| Laravel | Blade | Inertia + Vue/React, or an API + SPA |

#### 5.5 Advantages and disadvantages

| Advantages | Disadvantages |
|---|---|
| fast, smooth after load; feels like a desktop app | slow first load (big JS bundle) |
| less data per request (JSON only) | SEO is harder |
| clear split: front end vs API | needs JavaScript; more complex |
| one API for web and mobile | browser history/back button must be handled by a router |
| can cache data and work partly offline | XSS risk if HTML is inserted carelessly; tokens kept in the browser |

**Exam definition:** *A single page application is a web application that loads one HTML page once and then updates its content dynamically with JavaScript, fetching data (usually JSON from a Web API) without full page reloads.*

### Questions on this topic

**Quick checks**

1. Is your Student app an SPA? Why?
   <details><summary>Answer</summary>No. Each action returns a full Razor-rendered page; it's an MPA.</details>
2. What does the server send after the first SPA load?
   <details><summary>Answer</summary>Data, usually JSON, from a Web API.</details>
3. Why is SEO harder for SPAs?
   <details><summary>Answer</summary>The first HTML is almost empty; content appears only after JavaScript runs, which crawlers may not wait for.</details>
4. What is `MapFallbackToFile("index.html")` for?
   <details><summary>Answer</summary>Returning the SPA's page for client-side routes such as `/students/5`, so a refresh or direct link doesn't 404.</details>

**Exam-style**

- **2080 B12:** Write a short note on single page applications. (2.5)
  <details><summary>Model answer</summary>

  An SPA loads a single HTML page once and then updates it with JavaScript without full reloads. User actions trigger AJAX/`fetch` calls to a Web API (e.g. ASP.NET Core `[ApiController]`), which returns JSON; the front end (React, Angular, Vue, Blazor) re-renders only the changed part and uses client-side routing to change the URL. Examples: Gmail, Google Maps.
  **Pros:** fast after load, app-like feel, less data per request, same API for mobile. **Cons:** slow first load, SEO needs extra work, depends on JavaScript, more complex security.
  </details>

- **2082 B12 (part):** What is an SPA? (≈2.5)
  <details><summary>Model answer</summary>A single page application loads one HTML page and updates it dynamically with JavaScript instead of loading new pages from the server. After the first load, only data (JSON) is exchanged with a Web API. Examples: Gmail, Facebook. Frameworks: React, Angular, Vue, Blazor. It is faster and smoother after the first load, but has a slower first load and harder SEO.</details>

- **2079 B6 (part):** What is meant by a single page application? (≈2.5)
  <details><summary>Model answer</summary>

  An SPA is a web app in which the browser loads one page, and JavaScript rewrites parts of it as the user works, fetching data from the server as JSON. Compare with a traditional (multi-page) app, where every click loads a new HTML page:

  ```
  MPA: click → GET /Student/Edit/1 → full HTML page → reload
  SPA: click → fetch /api/students/1 → JSON → JS updates the form
  ```
  In ASP.NET Core, the back end is a Web API and the front end is React/Angular/Blazor.
  </details>

**Hard**

- You turn your Student app into an SPA. The list works, but pressing F5 on `/students/2` gives a 404, and the React dev server on port 5173 gets "blocked by CORS policy" when calling `/api/students`. Explain both and fix them.
  <details><summary>Answer</summary>(1) F5 sends `GET /students/2` to ASP.NET, which has no such route; add `app.MapFallbackToFile("index.html")` so the SPA loads and its router handles the path. (2) The page (localhost:5173) and the API (another port) are different origins; the browser blocks the response unless the API allows that origin: `AddCors` with `WithOrigins("http://localhost:5173")` and `app.UseCors(...)`.</details>

---

## 6. Angular vs React ⏳

> **Exam:** 👍 Model B11. Learn a 6–8 row table and one line on how each talks to an ASP.NET Core back end.

### Concepts

#### 6.1 Binding: the key difference

```
Angular two-way:  <input [(ngModel)]="name">        type → name changes; name changes → input changes
React one-way:    <input value={name} onChange={e => setName(e.target.value)} />
                  state → input; typing → you call setName → state → input
```
<!-- not run: template fragments for comparison -->

**Laravel analogy:** Angular is like Laravel itself (a full framework with routing, forms, HTTP, DI built in); React is like a single package you combine with others.

#### 6.2 The table

| Point | Angular | React |
|---|---|---|
| What | full **framework** | UI **library** |
| By | Google | Meta (Facebook) |
| Language | TypeScript | JavaScript (or TS) with **JSX** |
| Data binding | **two-way** (`[(ngModel)]`) | **one-way** (state → UI) |
| DOM | real DOM with change detection | **virtual DOM**, diffed then patched |
| Built in | routing, forms, `HttpClient`, DI | only the view; add React Router etc. |
| Structure | modules/components, services, DI | components and hooks |
| Learning curve | steeper | easier start |
| Good for | large, structured enterprise apps | flexible, highly interactive UIs |

#### 6.3 With an ASP.NET Core back end

Both are **front ends only**. The ASP.NET Core side is the same Web API for either:

| | Angular | React |
|---|---|---|
| Call the API | `HttpClient` service (`this.http.get<Student[]>("/api/students")`) | `fetch("/api/students")` or axios |
| Validation | Angular reactive/template forms | state + handler (§4) |
| Server | `[ApiController]` + CORS or `MapFallbackToFile`, validates again | same |

**Exam definition:** *Angular is a full TypeScript framework from Google with two-way binding and built-in routing, forms and HTTP; React is a JavaScript library from Meta for building UIs from components with one-way data flow and a virtual DOM.*

### Questions on this topic

**Quick checks**

1. Framework vs library: which is which?
   <details><summary>Answer</summary>Angular is a framework; React is a library.</details>
2. What is the virtual DOM?
   <details><summary>Answer</summary>An in-memory copy of the UI; React compares the new copy with the old one and updates only the changed real DOM nodes.</details>
3. Does choosing Angular or React change the ASP.NET Core API?
   <details><summary>Answer</summary>No. Both call the same JSON Web API.</details>

**Exam-style**

- **Model B11:** Compare Angular and React for building the front end of an application with an ASP.NET Core back end. (5)
  <details><summary>Model answer</summary>

  Both build SPAs that call an ASP.NET Core Web API returning JSON; the API (controllers with `[ApiController]`, CORS, validation) is the same for either.

  Write the table from 6.2 (at least six rows), then:
  - **Angular** fits large teams wanting one opinionated structure: TypeScript, DI and `HttpClient` feel close to ASP.NET Core's own style.
  - **React** fits teams wanting flexibility and a fast start; choose your own router and HTTP library.
  - In both, client validation is for UX; the ASP.NET Core API validates again with data annotations.
  </details>

**Hard**

- In Angular, a "Name" input and a heading `{{ name }}` both use `name`. In React, `<h1>{name}</h1>` and `<input value={name} />`. A user types "Ram" in each. What does each heading show, and why?
  <details><summary>Answer</summary>Angular with `[(ngModel)]="name"`: the heading shows "Ram"; two-way binding copies the input back to `name`. React without `onChange`: the input is read-only (React warns), nothing changes, and the heading stays empty. React needs `onChange` → `setName` for the data to flow back.</details>

---

## 7. Past questions, year by year

Full answers: [1-guide.md](1-guide.md). The last column says where it's covered **in this file**.

| Year | Q | Type | Question | Here |
|---|---|---|---|---|
| **2082** | B8 | Short | Using jQuery for client-side form validation. | §3 |
| 2082 | B12 (part) | Short | What is an SPA. | §5 |
| **2081** | B7 | Short | Validate user name, password and phone: all filled, phone exactly 10 digits. | §3 |
| **2080** | A2 (part) | Long | Form validation with jQuery, with own assumptions. | §3 |
| 2080 | B12 | Short note | Single page application. | §5 |
| **2079** | A3 (part) | Long | jQuery validation for student input in a Library Management System. | §3 |
| 2079 | B6 (part) | Short | Meaning of single page application. | §5 |
| **2078** | B7 | Short | Why validate forms. Using React for this. | §2 (React code in §4) |
| **Model** | B11 | Short | Angular vs React with an ASP.NET Core backend. | §6 |

**Most repeated:** jQuery form validation (every year: 2079, 2080, 2081, 2082) → SPA (3 years: 2079, 2080, 2082) → why validate / React (2078) → Angular vs React (model).
