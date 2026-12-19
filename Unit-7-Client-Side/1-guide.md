# Unit 7: Client-side development (4 hrs)

Form validation is asked in every paper, usually with jQuery. Memorise the one program below and change the fields to fit the question.

## Client-side technologies

- **HTML** gives structure, **CSS** gives style and **JavaScript** gives behaviour.
- **jQuery** is a small JavaScript library for selecting elements, handling events, animation and AJAX. Basic form: `$(selector).action()`.
- Static files live in `wwwroot` and are served by `app.UseStaticFiles()`.

## Why validate forms (2078 B7)

- Correct and complete data is collected.
- Users get instant feedback.
- Fewer wasted requests reach the server.
- Bad data stays out of the database.

Client-side checks can be bypassed, so always validate again on the server with `ModelState.IsValid`.

## jQuery form validation (2079 A3, 2080 A2, 2081 B7, 2082 B8)

User name, password and phone must be filled, and the phone must have exactly 10 digits.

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

    if ($("#user").val().trim() === "") {
      $("#eUser").text("User name is required"); ok = false;
    }
    if ($("#pass").val() === "") {
      $("#ePass").text("Password is required"); ok = false;
    }
    var phone = $("#phone").val().trim();
    if (phone === "") {
      $("#ePhone").text("Phone is required"); ok = false;
    } else if (!/^\d{10}$/.test(phone)) {
      $("#ePhone").text("Phone must be 10 digits"); ok = false;
    }
    if (!ok) e.preventDefault();                  // stop the submit
  });
});
</script>
</body>
</html>
```

**For the library question (2079 A3):** use student ID, name, email and book ID. Check that each is filled, and test the email with `/^[^\s@]+@[^\s@]+\.[^\s@]+$/`.

**With ASP.NET Core:** data annotations plus the jQuery Validation and Unobtrusive scripts do this without custom code. Include `_ValidationScriptsPartial` in the view:

```html
@section Scripts { <partial name="_ValidationScriptsPartial" /> }
```

## Validation in React (2078 B7)

React keeps input values in state and checks them on submit.

```jsx
import { useState } from "react";

function LoginForm() {
  const [name, setName] = useState("");
  const [error, setError] = useState("");

  const handleSubmit = (e) => {
    e.preventDefault();
    if (name.trim() === "") { setError("Name is required"); return; }
    setError("");
    alert("Submitted " + name);
  };

  return (
    <form onSubmit={handleSubmit}>
      <input value={name} onChange={(e) => setName(e.target.value)} />
      <span>{error}</span>
      <button type="submit">Submit</button>
    </form>
  );
}
export default LoginForm;
```

## Single page applications (2079 B6, 2080 B12, 2082 B12)

A single page application (SPA) loads one HTML page and then updates it with JavaScript, without full page reloads. Data comes from a Web API as JSON. Examples: Gmail, Facebook.

| Advantages | Disadvantages |
| --- | --- |
| Fast after first load | Slow first load |
| Feels like a desktop app | SEO needs extra work |
| Less server load | Needs JavaScript enabled |
| Same API can serve mobile apps | More exposed to XSS if careless |

## Angular vs React (Model B11)

| Angular | React |
| --- | --- |
| Full framework by Google | UI library by Meta |
| TypeScript | JavaScript with JSX |
| Two-way binding | One-way data flow |
| Works on the real DOM | Uses a virtual DOM |
| Routing, forms, HTTP built in | Extra libraries needed |
| Steeper learning curve | Easier to start |
| Suits large enterprise apps | Suits flexible, interactive UIs |

Both call the ASP.NET Core backend through a Web API.
