# Unit 7 (Client-side development): exam answers only

No concepts, only **what to write**. Every Unit 7 question from 2078–2082 plus the model paper, with the answer ready to reproduce. For explanations, see [Unit 7 notes](../../Unit-7-Client-Side/7-hands-on-notes.md).

**Priority:** 🔴 asked almost every year · 🟠 asked 2–3 times · 🟢 asked once or only in the model paper.

---

## How to score from this unit

Unit 7 has appeared **every year** (2078–2082). It asks only **two things**:

1. **jQuery form validation:** 5 times (2079 A3, 2080 A2, 2081 B7, 2082 B8, plus 2078 B7 on why validate)
2. **Single page applications:** 3 times (2079 B6, 2080 B12, 2082 B12)

**The trick:** learn **one validation script** (the skeleton below) and change the field names and rules to fit the question. Learn the **SPA definition + MPA vs SPA table**. That covers almost every Unit 7 mark.

**Before you hand in any jQuery answer, check four things** (the slips from tonight's quiz):
1. **`#`** on every id selector: `$("#phone")`, not `$("phone")` or `$("$phone")`
2. **`!`** before every `.test()`: show the error when the input does **NOT** match
3. **`$(document).ready(...)`**: no quotes around `document`, and `.ready`, not `.read`
4. **`e.preventDefault()`** inside `if (!ok)`: without it, the form submits anyway

Also: JavaScript uses **`var`**, not C# types like `bool` or `string`; read inputs with **`.val()`**, not `.textContent`; catch the form's **`submit`**, not a button click.

---

## The validation skeleton 🔴 (learn this by heart)

```
ready → submit(e) → ok = true + clear errors → check each field (message + ok = false) → if (!ok) e.preventDefault()
```

| Step | Code |
|---|---|
| run after the page loads | `$(document).ready(function () { ... });` |
| catch the submit | `$("#frm").submit(function (e) { ... });` |
| read a value | `var phone = $("#phone").val().trim();` |
| show an error | `$("#ePhone").text("Phone is required");` |
| stop sending | `e.preventDefault();` |

Check **every** field before stopping, so the user sees all the errors at once.

## Regex you need

| Symbol | Means | Example |
|---|---|---|
| `^` | start of the text | |
| `$` | end of the text | |
| `\d` | one digit | |
| `{n}` | exactly n times | `\d{10}` = 10 digits |
| `{n,}` | n or more | `.{8,}` = at least 8 characters |
| `+` | one or more | `\d+` |
| `[abc]` / `[a-z]` | one of / a range | `9[78]` = 97 or 98 |
| `[^@]` | any character except @ | |
| `\.` | a real dot | |
| `.` | any character | |

**Always wrap validation regexes in `^ … $`.** Without the anchors, `/\d{10}/` also accepts 11 digits or `abc9841234567`.

| Field | Regex |
|---|---|
| Phone, exactly 10 digits | `/^\d{10}$/` |
| Nepali mobile | `/^9[78]\d{8}$/` |
| Email | `/^[^\s@]+@[^\s@]+\.[^\s@]+$/` |
| Letters and spaces only | `/^[A-Za-z ]+$/` |
| 4-digit PIN | `/^\d{4}$/` |

Use it as `if (!/^\d{10}$/.test(phone)) { ...error... }`. In C# (server side) the same pattern goes in `[RegularExpression(@"^\d{10}$")]`.

---

## The past questions, with answers

### 2081 B7 (short, 5 marks) 🔴: *Validate user name, password and phone: all filled, phone exactly 10 digits.*

```html
<!DOCTYPE html>
<html>
<head>
    <script src="https://code.jquery.com/jquery-3.7.1.min.js"></script>
    <style> .error { color: red; } </style>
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
        $(".error").text("");                           // clear old messages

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
            e.preventDefault();                         // stop the form from submitting
        }
    });
});
</script>
</body>
</html>
```

Use `type="text"` for the phone, not `number`: `number` drops a leading 0 and accepts `e`, `-` and `.`.

---

### 2079 A3 (long, part, about 5 marks) 🔴: *jQuery validation for student input in a Library Management System.*

State your assumptions first: *"Assume the form has Student ID, Name, Email, Phone and Semester. All are required; ID is 4 digits; email must be valid; phone must be 10 digits; semester must be 1–8."*

```html
<form id="frmStudent" method="post">
    Student ID: <input type="text" id="sid" /> <span class="error" id="eSid"></span><br />
    Name:       <input type="text" id="name" /> <span class="error" id="eName"></span><br />
    Email:      <input type="text" id="email" /> <span class="error" id="eEmail"></span><br />
    Phone:      <input type="text" id="phone" /> <span class="error" id="ePhone"></span><br />
    Semester:   <input type="text" id="sem" /> <span class="error" id="eSem"></span><br />
    <button type="submit">Register</button>
</form>

<script src="https://code.jquery.com/jquery-3.7.1.min.js"></script>
<script>
$(document).ready(function () {
    $("#frmStudent").submit(function (e) {
        var ok = true;
        $(".error").text("");

        var sid = $("#sid").val().trim();
        if (!/^\d{4}$/.test(sid)) {
            $("#eSid").text("Student ID must be 4 digits");
            ok = false;
        }

        var name = $("#name").val().trim();
        if (name === "") {
            $("#eName").text("Name is required");
            ok = false;
        } else if (!/^[A-Za-z ]+$/.test(name)) {
            $("#eName").text("Name can contain letters only");
            ok = false;
        }

        var email = $("#email").val().trim();
        if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email)) {
            $("#eEmail").text("Enter a valid email");
            ok = false;
        }

        var phone = $("#phone").val().trim();
        if (!/^\d{10}$/.test(phone)) {
            $("#ePhone").text("Phone must be 10 digits");
            ok = false;
        }

        var sem = parseInt($("#sem").val());
        if (isNaN(sem) || sem < 1 || sem > 8) {
            $("#eSem").text("Semester must be between 1 and 8");
            ok = false;
        }

        if (!ok) {
            e.preventDefault();
        }
    });
});
</script>
```

An empty field also fails these regex checks, so "required" is covered without a separate `=== ""` test. `parseInt` turns the text into a number; `isNaN` catches empty or non-numeric input.

---

### 2080 A2 (long, part, about 5 marks) 🔴: *Form validation with jQuery, with your own assumptions.*

Write **one line of assumptions**, then **either** the 2081 B7 script **or** the 2079 A3 script above. Add one closing line: *"Client-side validation gives instant feedback; the server must still validate with data annotations and `ModelState.IsValid`, because client checks can be bypassed."*

---

### 2082 B8 (short, 5 marks) 🔴: *Using jQuery for client-side form validation.*

> *jQuery form validation uses a submit event handler to read each field's value, test it against rules (required, length, pattern), display messages next to the fields, and call `preventDefault()` to stop the submission when any rule fails.*

1. **Steps:** the 5-step skeleton (above)
2. **Code:** the 2081 B7 script, or a shorter one with 2 fields
3. **Advantages:** instant feedback, fewer requests to the server, better user experience
4. **Limitation:** it can be bypassed, so the server must validate as well

🙂 Optional extra line: ASP.NET Core can generate client validation automatically. `[Required]` / `[Range]` on the model + `asp-for` write `data-val-*` attributes, and `<partial name="_ValidationScriptsPartial" />` loads the jQuery Validation scripts that read them ("unobtrusive validation").

---

### 2078 B7 (short, 5 marks) 🟠: *Why validate forms? How to do it with React.*

**Why validate (2 marks):**
1. **Correct, complete data** (no empty names, values in range)
2. **Instant feedback** for the user
3. **Fewer wasted requests** to the server
4. **Protects the database and app** from bad or malicious input (SQL injection, XSS)
5. **Business rules** (e.g. age 15–20)

**Client vs server:**

| | Client-side | Server-side |
|---|---|---|
| Runs in | browser (jQuery, React, HTML5) | server (`[Required]`, `ModelState.IsValid`) |
| Speed | instant | needs a round trip |
| Can be bypassed? | **yes**: disable JS, DevTools, curl/Postman | **no** |
| Purpose | user experience | security and correctness |

> *Client-side validation is for convenience, server-side validation is for safety, so always validate on the server too.*

**With React (3 marks):** the input values live in **state** (`useState`) as "controlled components"; validation runs in the submit handler, which calls `preventDefault()`, stores error messages in state, and sends valid data to the API.

```jsx
function StudentForm() {
    const [name, setName] = useState("");
    const [error, setError] = useState("");

    function handleSubmit(e) {
        e.preventDefault();
        if (name.trim() === "") {
            setError("Name is required");
            return;
        }
        setError("");
        fetch("/api/students", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ name: name })
        });
    }

    return (
        <form onSubmit={handleSubmit}>
            <input value={name} onChange={function (e) { setName(e.target.value); }} />
            <span className="error">{error}</span>
            <button type="submit">Save</button>
        </form>
    );
}
```

---

### 2080 B12 (short note) + 2082 B12 (part) + 2079 B6 (part) 🔴: *Single page application.*

> *A single page application (SPA) is a web application that loads **one HTML page** once and then updates parts of it **with JavaScript**, using **JSON data from a Web API**, without reloading the whole page. Examples: Gmail, Google Maps, Facebook.*

```
MPA: click → GET /Student/Edit/1     → full HTML page from the server → whole page reloads
SPA: click → fetch /api/students/1   → JSON → JavaScript updates only part of the page
```

| | MPA (traditional, e.g. ASP.NET Core MVC + Razor) | SPA |
|---|---|---|
| On each click | the **whole page reloads** | only **part** of the page changes |
| Server returns | full HTML | JSON (after the first load) |
| HTML built by | the server (Razor) | JavaScript in the browser |
| First load | fast | slower (downloads the JS bundle) |
| Later navigation | slower | fast |
| SEO | easy | harder |
| Without JavaScript | works | doesn't work |
| Built with | MVC + Razor | React / Angular / Vue / Blazor + ASP.NET Core **Web API** |

**Advantages:** fast and app-like after the first load; less data per request (JSON only); front end and back end separated; the same API can serve a mobile app.
**Disadvantages:** slow first load; SEO is harder; needs JavaScript; browser history/back button need a client-side router.

---

### Model B11 (short, 5 marks) 🟢: *Angular vs React with an ASP.NET Core back end.*

| Point | Angular | React |
|---|---|---|
| What | full **framework** | UI **library** |
| By | Google | Meta (Facebook) |
| Language | **TypeScript** | JavaScript with **JSX** |
| Data binding | **two-way** (`[(ngModel)]`) | **one-way** (state → UI) |
| DOM | real DOM + change detection | **virtual DOM** |
| Built in | routing, forms, `HttpClient`, DI | only the view; add a router and others |
| Learning curve | steeper | easier start |
| Good for | large, structured enterprise apps | flexible, highly interactive UIs |

**With ASP.NET Core:** both are front ends only. The back end is the same ASP.NET Core **Web API** (`[ApiController]`, returns JSON). Angular calls it with its `HttpClient` service; React with `fetch` or axios. If the front end runs on another port, enable **CORS** in `Program.cs`; the API validates the data again on the server.

---

## If they ask something new

**AJAX with jQuery (load data without reloading):**
> *AJAX sends an HTTP request from JavaScript in the background and updates part of the page with the result, without a full reload.*
```javascript
$("#load").click(function () {
    $.get("/api/students", function (students) {        // GET → JSON array
        $("#list").empty();
        $.each(students, function (i, s) {
            $("#list").append("<li>" + s.name + "</li>");
        });
    });
});
```
(`$.post(url, data, callback)` sends data the same way.)

**Client-side technologies (short note):** HTML (structure), CSS / **Bootstrap** (style and responsive layout with a 12-column grid and ready classes such as `btn`, `form-control`), JavaScript (behaviour), **jQuery** (`$(selector).action()`: selectors, events, AJAX), AJAX/JSON, frameworks (React, Angular, Vue, Blazor). In ASP.NET Core they live in `wwwroot/` and are served as static files.

**HTML5 validation:** attributes the browser checks by itself: `required`, `minlength`, `maxlength`, `min`, `max`, `pattern`, `type="email"`. Quick, but limited and easy to bypass.

**jQuery Validation plugin:** `$("#frm").validate({ rules: { phone: { required: true, digits: true, minlength: 10, maxlength: 10 } } });`

---

## Last-minute card

- **Skeleton:** `ready` → `submit(e)` → `ok = true` + clear errors → check each field → `if (!ok) e.preventDefault()`
- **Read** `$("#x").val().trim()` · **show** `$("#eX").text("...")` · **number** `parseInt(...)`
- **Checklist:** `#` on ids · `!` before `.test()` · `.ready` · `preventDefault`
- **Regex:** `^` start, `$` end, `\d{10}` ten digits · phone `/^\d{10}$/` · email `/^[^\s@]+@[^\s@]+\.[^\s@]+$/`
- **Why server validation too:** client checks can be bypassed (disable JS, DevTools, curl/Postman). Client = convenience, server = safety
- **React:** controlled inputs (`useState`), `onSubmit` + `preventDefault`, errors in state
- **SPA:** one page, JS updates parts, JSON from a Web API, no full reloads (Gmail) · pros: fast, app-like · cons: first load, SEO, needs JS
- **Angular** = framework, TypeScript, two-way binding · **React** = library, JSX, virtual DOM, one-way
