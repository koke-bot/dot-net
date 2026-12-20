# Unit 7 (Client-side development): must-see short questions

Section B only (about 5 marks, about 13 minutes each). Full answers: [exam answers, Unit 7](../exam-answers/unit-7.md) · long questions: [9-long-questions.md](../9-long-questions.md).

---

## Must-see list

| Rank | Question | Papers | Times asked |
|---|---|---|---|
| 🔴 1 | **jQuery form validation** (program) | 2081 B7, 2082 B8 (+ long 2080 A2, 2079 A3) | 4 |
| 🔴 2 | **Single page application (SPA)** | 2080 B12, 2082 B12 (part), 2079 B6 (part) | 3 |
| 🟠 3 | **Why validate forms** (client vs server) + React | 2078 B7 | 1 |
| 🟢 4 | Angular vs React with an ASP.NET Core back end | Model B11 | model |
| 🟢 5 | *Likely:* AJAX with jQuery (call an API without reloading) | not asked yet | 0 |
| 🟢 6 | *Likely:* client-side technologies (HTML, CSS, JS, jQuery, Bootstrap) | not asked yet | 0 |
| 🟢 7 | *Likely:* ASP.NET Core unobtrusive validation | not asked yet | 0 |

---

## 1. jQuery form validation 🔴 (2081 B7, 2082 B8)

> *Client-side validation checks form input in the browser before it is sent, giving instant feedback. jQuery handles the form's `submit` event, checks each field, shows messages, and cancels the submit with `e.preventDefault()` if anything is wrong.*

**Skeleton:** `ready` → `submit(e)` → `ok = true` + clear errors → check each field (message + `ok = false`) → `if (!ok) e.preventDefault()`

**2081 B7: user name, password, phone (all required, phone exactly 10 digits):**
```html
<form id="frm" method="post">
    User name: <input type="text" id="user" /> <span class="error" id="eUser"></span><br />
    Password: <input type="password" id="pass" /> <span class="error" id="ePass"></span><br />
    Phone: <input type="text" id="phone" /> <span class="error" id="ePhone"></span><br />
    <button type="submit">Submit</button>
</form>

<script src="https://code.jquery.com/jquery-3.7.1.min.js"></script>
<script>
$(document).ready(function () {
    $("#frm").submit(function (e) {
        var ok = true;
        $(".error").text("");                                   // clear old messages

        if ($("#user").val().trim() === "") {
            $("#eUser").text("User name is required");
            ok = false;
        }

        if ($("#pass").val() === "") {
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
            e.preventDefault();                                 // stop the form from submitting
        }
    });
});
</script>
```

**Checklist before you hand it in:** `#` on every id · `!` before every `.test()` · `.ready` (not `.read`) · `e.preventDefault()` · `.val().trim()` (not `.textContent`) · `var`, not C# types.

**Regex you need (always anchored with `^ … $`):**

| Field | Regex |
|---|---|
| exactly 10 digits | `/^\d{10}$/` |
| Nepali mobile | `/^9[78]\d{8}$/` |
| email | `/^[^\s@]+@[^\s@]+\.[^\s@]+$/` |
| letters only | `/^[A-Za-z ]+$/` |
| at least 8 characters | `/^.{8,}$/` (or `password.length < 8`) |

Without `^` and `$`, `98412345678` (11 digits) would pass `/\d{10}/`.

**Points to add:** instant feedback · fewer wasted requests · **the server must validate again**, because client checks can be bypassed.

---

## 2. Single page application (SPA) 🔴 (2080 B12, 2082 B12, 2079 B6)

> *An SPA is a web application that loads one HTML page once and then updates parts of it with JavaScript, using JSON data from an API, without reloading the whole page. Examples: Gmail, Facebook, Google Maps.*

| | MPA (traditional, Razor MVC) | SPA |
|---|---|---|
| On each click | the **whole page reloads** | only **part** of the page changes |
| Server returns | full **HTML** | **JSON** (Web API) |
| HTML built by | the server | JavaScript in the browser |
| First load | fast | slower (downloads the JS bundle) |
| Later navigation | slower | fast |
| SEO | easy | harder |
| Tech | ASP.NET Core MVC + Razor | React / Angular / Vue + ASP.NET Core Web API |

```
Browser (one page) ──fetch /api/students──► ASP.NET Core Web API ──► JSON ──► JS updates the DOM
```

- ✅ **Advantages:** fast, app-like; less data per request; front end and back end separate; the same API serves mobile apps
- ❌ **Disadvantages:** slow first load; SEO harder; needs JavaScript; back button/history need extra work

---

## 3. Why validate forms? Client vs server (2078 B7)

> *Form validation checks that user input is complete and correct before it is processed.*

**Why:** correct, complete data · instant feedback · fewer wasted requests · protects the database and app (SQL injection, XSS) · enforces business rules.

| | Client-side | Server-side |
|---|---|---|
| Runs in | browser (jQuery, HTML5, React) | server (`[Required]`, `ModelState.IsValid`) |
| Speed | instant | round trip |
| Can be bypassed? | **yes**: disable JS, DevTools, curl/Postman | **no** |
| Purpose | user experience | security and correctness |

**Rule:** *always validate on the server; client validation is for convenience.*

**With React (the second half of 2078 B7):** a controlled component keeps each input in state, validates in `handleSubmit`, and shows errors from state.
```jsx
const [name, setName] = useState("");
const [error, setError] = useState("");
function handleSubmit(e) {
    e.preventDefault();
    if (name.trim() === "") { setError("Name is required"); return; }
    // send to the API
}
<input value={name} onChange={e => setName(e.target.value)} /> <span>{error}</span>
```

---

## 4. Angular vs React (Model B11) 🟢

| | Angular | React |
|---|---|---|
| Type | full **framework** (Google) | UI **library** (Meta) |
| Language | **TypeScript** | JavaScript/JSX (TypeScript optional) |
| Data binding | **two-way** | **one-way** (state → UI) |
| DOM | real DOM + change detection | **virtual DOM** |
| Built in | routing, forms, HTTP, DI | add libraries (React Router, etc.) |
| Learning curve | steeper | easier start |

**With ASP.NET Core:** both run in the browser and call an ASP.NET Core **Web API** that returns JSON (`[ApiController]`, `return Ok(data)`); enable **CORS** if they're served from another origin.

---

## 5. Likely: AJAX with jQuery 🟢

> *AJAX (Asynchronous JavaScript and XML) sends HTTP requests from JavaScript in the background and updates part of the page without reloading it. Today the data is usually JSON.*

```javascript
$("#load").click(function () {
    $.get("/api/students", function (students) {        // GET, JSON parsed for you
        $("#list").empty();
        $.each(students, function (i, s) {
            $("#list").append("<li>" + s.name + "</li>");
        });
    });
});
```
Benefits: no full reload, faster, less data, a better user experience. It's the building block of SPAs.

---

## 6. Likely: client-side technologies 🟢

| Technology | Role |
|---|---|
| **HTML** | structure of the page |
| **CSS** | presentation (layout, colours) |
| **JavaScript** | behaviour in the browser |
| **jQuery** | short syntax for DOM, events, AJAX: `$(selector).action()` |
| **Bootstrap** | ready CSS grid and components (`container`, `row`, `col-md-6`, `btn btn-primary`) |
| **React / Angular** | building SPAs |

In ASP.NET Core they live in **`wwwroot/`** (`css/`, `js/`, `lib/`) and are linked from `_Layout.cshtml`.

---

## 7. Likely: unobtrusive validation in ASP.NET Core 🟢

Data annotations (`[Required]`, `[Range(15, 20)]`) + tag helpers (`asp-for`, `asp-validation-for`) generate `data-val-*` attributes. Adding `<partial name="_ValidationScriptsPartial" />` (jQuery Validation + Unobtrusive) makes the **same rules** run in the browser, without writing any script. The server still checks `ModelState.IsValid`.

---

## 60-second card

- **Validation skeleton:** ready → submit(e) → ok = true → clear → check fields → `if (!ok) e.preventDefault()`
- **Checklist:** `#` ids · `!` before `.test()` · `.ready` · `.val().trim()`
- **Regex:** `^ $` anchors · `\d{10}` · `^9[78]\d{8}$` · email `^[^\s@]+@[^\s@]+\.[^\s@]+$`
- **Client = speed, server = safety.** Client checks can be bypassed (curl, DevTools), so always validate on the server
- **SPA:** one page, JS updates it, JSON from an API (Gmail); MPA reloads full HTML
- **SPA cons:** slow first load, SEO, needs JS
- **Angular** = framework, TypeScript, two-way · **React** = library, JSX, virtual DOM, one-way
