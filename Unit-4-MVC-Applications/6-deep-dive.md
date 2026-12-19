# Unit 4: ASP.NET Core MVC applications, deep dive

Read the parts in order. Each one uses the one before it. Read the [Unit 3 deep dive](../Unit-3-HTTP-and-ASPNET-Core/6-deep-dive.md) first: it explains HTTP, MVC, `Program.cs` and middleware, which this unit builds on.

**Marks:** ✅ must know · 👍 should know · 🙂 good to know · ⏭️ beyond the exam. Each section also starts with an **Exam:** line saying exactly what to learn from it.

0. [How much you need for the exam](#0-how-much-you-need-for-the-exam)
1. [Creating a controller](#1-creating-a-controller) ✅
2. [Action results](#2-action-results) ✅
3. [Razor syntax](#3-razor-syntax) ✅
4. [Tag helpers](#4-tag-helpers) ✅
5. [Model binding and validation](#5-model-binding-and-validation) 👍
6. [URL routing](#6-url-routing) ✅
7. [Dependency injection and the IoC container](#7-dependency-injection-and-the-ioc-container) ✅
8. [Web API returning JSON](#8-web-api-returning-json) ✅
9. [Extracting values from JSON](#9-extracting-values-from-json) ✅
10. [Capturing Razor output](#10-capturing-razor-output) ✅
11. [Common traps](#11-common-traps) 🙂
12. [Exam answers](#12-exam-answers) ✅
13. [Practice](#13-practice)

**Coming from Laravel?** Almost everything here has a Laravel twin: controllers, Blade → Razor, Blade components → tag helpers, `$request->validate()` → data annotations, `routes/web.php` → routing, the service container → DI, API resources → Web API. Each section has a comparison table.

**Every output in this guide is real.** All the code was built into one ASP.NET Core 10 MVC app (a small "College" app with students and products) and tested with `curl`. The HTML and JSON shown are what it returned.

## 0. How much you need for the exam

Unit 4 is the **largest unit** (10 hours), and it's asked every year:

| Paper | Question | Section |
|---|---|---|
| **2082 A2** (long) | Process to capture Razor output; features that generate HTML dynamically and separate concerns | 10, 12 |
| **2081 A2** (long) | How to create a controller, with example; rendering HTML with Razor, with a scenario | 1, 3, 12 |
| **Model A2** (long) | Action result types; API controller returning JSON for Product with GET/POST/PUT/DELETE | 2, 8, 12 |
| **2082 B4** | Extract movie name and genre from a JSON string | 9 |
| **2081 B9** | Life cycle of the DI container | 7 |
| **2080 B5** | Creating a controller; requirements for rendering HTML | 1, 12 |
| **2080 B6** | Features of URL routing | 6 |
| **2080 B9** | Two service types managed by the IoC container and how to register them | 7 |
| **2080 B11** | Tag helpers and what they provide | 4 |
| **2079 B10** | Dependency injection and IoC container | 7 |
| **2079 B11** | Tag helper; Razor syntax with example | 3, 4 |
| **2078 B8** | Meaning of URL routing | 6 |
| Model B7 | Model binding; server-side validation with data annotations | 5 |

**The big four:** controllers + Razor (asked 4 years), **dependency injection** (3 years in a row), **tag helpers** (2 years), **routing** (2 years).

| Priority | Topics | Sections |
|---|---|---|
| ✅ **Must know** | Creating a controller (steps + example), action result types, Razor syntax, tag helpers, routing (conventional vs attribute + features), DI/IoC + lifetimes + service types, Web API CRUD, JSON deserializing, capturing Razor output | 1–4, 6–10, 12 |
| 👍 **Should know** | Model binding sources, data annotations, `ModelState`, Post/Redirect/Get, `TempData` | 5 |
| 🙂 **Good to know** | Custom tag helper, over-posting, captive dependency, traps | 4, 5, 7, 11 |
| ⏭️ **Beyond the exam** | View components, filters in depth, custom model binders | — |

**If you're short on time:** sections 1, 3, 4, 7 and 12. That covers most of the past questions.

### The example app

One small app is used throughout, so every section builds on the same code:

```
College/
├── Program.cs
├── Controllers/
│   ├── StudentController.cs      ← MVC: pages and forms
│   ├── ProductsController.cs     ← Web API: JSON
│   └── ReportController.cs       ← capturing Razor output
├── Models/
│   ├── Student.cs
│   └── Product.cs
├── Services/
│   └── StudentService.cs         ← injected with DI
└── Views/
    ├── _ViewImports.cshtml
    ├── _ViewStart.cshtml
    ├── Shared/_Layout.cshtml
    └── Student/
        ├── Index.cshtml
        ├── Details.cshtml
        └── Create.cshtml
```

## 1. Creating a controller

> **Exam:** ✅ **Must know.** Asked in 2080 B5 and 2081 A2. Learn the **steps**, the **three rules**, the example, and the **requirements for rendering HTML**.

A **controller** is a class that handles requests. Its public methods are called **actions**: each action handles one URL and returns a result.

### The three rules

1. Put it in the **`Controllers/`** folder.
2. The class name **ends with `Controller`**: `StudentController`. The URL uses the name without the suffix: `/Student`.
3. It **inherits from `Controller`** (for pages) or `ControllerBase` (for APIs, section 8).

### Steps (for the exam answer)

1. Create the project: `dotnet new mvc -n College`.
2. Add a model class in `Models/` (e.g. `Student`).
3. Add a controller class in `Controllers/` (e.g. `StudentController : Controller`).
4. Write an action that gets data and returns `View(model)`.
5. Add the matching view at `Views/Student/Index.cshtml`.
6. Run with `dotnet run` and open `/Student/Index`.

### The model

```csharp
// Models/Student.cs
using System.ComponentModel.DataAnnotations;

namespace College.Models;

public class Student
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required")]
    [StringLength(50, MinimumLength = 3)]
    public string Name { get; set; } = "";

    [Required]
    [EmailAddress]
    public string Email { get; set; } = "";

    [Range(16, 60)]
    public int Age { get; set; }
}
```

(The attributes are used for validation in section 5.)

### The controller

```csharp
// Controllers/StudentController.cs
using College.Models;
using College.Services;
using Microsoft.AspNetCore.Mvc;

namespace College.Controllers;

public class StudentController : Controller
{
    private readonly IStudentService _service;

    public StudentController(IStudentService service)      // injected by the container (section 7)
    {
        _service = service;
    }

    // GET /Student or /Student/Index
    public IActionResult Index()
    {
        List<Student> students = _service.GetAll();
        return View(students);                              // → Views/Student/Index.cshtml
    }

    // GET /Student/Details/5
    public IActionResult Details(int id)
    {
        Student? student = _service.GetById(id);
        if (student == null)
        {
            return NotFound();                              // 404
        }
        return View(student);                               // → Views/Student/Details.cshtml
    }
}
```

`View(students)` finds the view **by convention**: controller name `Student` + action name `Index` → `Views/Student/Index.cshtml`. You can also name it: `View("List", students)`.

### The view

```cshtml
@* Views/Student/Index.cshtml *@
@model List<Student>
@{
    ViewData["Title"] = "Students";
}

<h1>Students (@Model.Count)</h1>

<table>
    @foreach (Student s in Model)
    {
        <tr>
            <td>@s.Id</td>
            <td>@s.Name</td>
            <td>@(s.Age >= 18 ? "Adult" : "Minor")</td>
            <td><a asp-action="Details" asp-route-id="@s.Id">View</a></td>
        </tr>
    }
</table>
```

The HTML it produced for `GET /Student`:

```html
<h1>Students (2)</h1>
<table>
        <tr>
            <td>1</td>
            <td>Ram</td>
            <td>Adult</td>
            <td><a href="/Student/Details/1">View</a></td>
        </tr>
        <tr>
            <td>2</td>
            <td>Sita</td>
            <td>Adult</td>
            <td><a href="/Student/Details/2">View</a></td>
        </tr>
</table>
```

And `GET /Student/Details/99` (no such student) returned **`404`**.

### Requirements for rendering HTML (2080 B5)

For an action to show an HTML page, you need:
1. **`AddControllersWithViews()`** registered in `Program.cs` (it adds MVC and the Razor view engine).
2. A **route** that maps the URL to the action (`MapControllerRoute`, section 6).
3. A **controller action** that returns `View(...)`.
4. A **Razor view** (`.cshtml`) at the conventional path `Views/<Controller>/<Action>.cshtml`.
5. Optionally a **model** passed to the view (`@model`), a **layout** (`_Layout.cshtml`), and `_ViewImports.cshtml` for tag helpers and namespaces.

### Passing data to a view

| Way | Example | Typed? | Lives for |
|---|---|---|---|
| **Model** (strongly typed) | `return View(student);` + `@model Student` | ✅ yes, best | this request |
| `ViewData` | `ViewData["Title"] = "Students";` | ❌ dictionary | this request |
| `ViewBag` | `ViewBag.Title = "Students";` | ❌ dynamic | this request |
| `TempData` | `TempData["Message"] = "Saved";` | ❌ dictionary | **until the next request** (survives a redirect) |

Use the **model** for the page's main data, `ViewData` for small extras like the title, and `TempData` for "saved successfully" messages after a redirect (section 5).

| Laravel | ASP.NET Core |
|---|---|
| `php artisan make:controller StudentController` | create `Controllers/StudentController.cs` |
| `return view('student.index', ['students' => $students]);` | `return View(students);` |
| `abort(404)` | `return NotFound();` |
| `session()->flash('message', 'Saved')` | `TempData["Message"] = "Saved";` |
| constructor injection | constructor injection (same idea) |

## 2. Action results

> **Exam:** ✅ **Must know.** The result-type table is Model A2 part (a).

An action returns **`IActionResult`**, an interface that every result type implements. That's why one action can return a page **or** a 404 **or** a redirect, as `Details` does above.

| Result type | Helper method | Sends |
|---|---|---|
| `ViewResult` | `View()` | an HTML page from a Razor view |
| `PartialViewResult` | `PartialView()` | a piece of HTML (for AJAX) |
| `JsonResult` | `Json(obj)` | JSON |
| `ContentResult` | `Content("text")` | plain text |
| `RedirectResult` | `Redirect(url)` | `302` to any URL |
| `RedirectToActionResult` | `RedirectToAction("Index")` | `302` to another action |
| `FileResult` | `File(bytes, type, name)` | a file download |
| `OkObjectResult` | `Ok(obj)` | `200` with data (APIs) |
| `CreatedAtActionResult` | `CreatedAtAction(...)` | `201` + `Location` header (APIs) |
| `NoContentResult` | `NoContent()` | `204`, empty |
| `BadRequestResult` | `BadRequest()` | `400` |
| `NotFoundResult` | `NotFound()` | `404` |

```csharp
public class ResultsController : Controller
{
    public IActionResult Text()     { return Content("Plain text"); }
    public IActionResult Data()     { return Json(new { name = "Ram", age = 21 }); }
    public IActionResult Go()       { return RedirectToAction("Index", "Student"); }
    public IActionResult Google()   { return Redirect("https://www.google.com"); }
    public IActionResult Missing()  { return NotFound(); }
    public IActionResult Bad()      { return BadRequest("Invalid id"); }
    public IActionResult Download()
    {
        byte[] bytes = System.Text.Encoding.UTF8.GetBytes("Name,Age\nRam,21\n");
        return File(bytes, "text/csv", "students.csv");
    }
}
```

What each one actually sent:

```
Text      HTTP/1.1 200 OK            Content-Type: text/plain; charset=utf-8
Data      HTTP/1.1 200 OK            Content-Type: application/json; charset=utf-8
Go        HTTP/1.1 302 Found         Location: /Student
Google    HTTP/1.1 302 Found         Location: https://www.google.com
Missing   HTTP/1.1 404 Not Found
Bad       HTTP/1.1 400 Bad Request   Content-Type: text/plain; charset=utf-8
Download  HTTP/1.1 200 OK            Content-Type: text/csv
                                     Content-Disposition: attachment; filename=students.csv
```

Notice how each helper just sets the **status code and headers** from the Unit 3 guide. `File(...)` adds `Content-Disposition: attachment`, which makes the browser download instead of display.

| Laravel | ASP.NET Core |
|---|---|
| `return view(...)` | `View(...)` |
| `return response()->json($data)` | `Json(data)` / `Ok(data)` |
| `return redirect()->route('students.index')` | `RedirectToAction("Index", "Student")` |
| `return response()->download(...)` | `File(...)` |
| `abort(404)` | `NotFound()` |

## 3. Razor syntax

> **Exam:** ✅ **Must know.** Asked in 2079 B11 and 2081 A2. Learn what Razor is, the `@` rules, and one example with an `if` and a loop.

**Razor** is ASP.NET Core's **view engine**: it mixes **C# with HTML** in `.cshtml` files. The C# runs **on the server**; the browser only receives the finished HTML. It's ASP.NET's version of **Blade**.

The single rule: **`@` switches from HTML to C#.**

```cshtml
@{
    string name = "Ram";
    int marks = 55;
    string script = "<script>alert('hi')</script>";
}
<p>Hello @name, total: @(marks + 5)</p>
@if (marks >= 40)
{
    <p>Pass</p>
}
else
{
    <p>Fail</p>
}
@for (int i = 1; i <= 3; i++)
{
    <span>@i</span>
}
<p>Encoded: @script</p>
<p>Email: ram@college.edu.np</p>
```

The HTML the browser received:

```html
<p>Hello Ram, total: 60</p>
    <p>Pass</p>
    <span>1</span>
    <span>2</span>
    <span>3</span>
<p>Encoded: &lt;script&gt;alert(&#x27;hi&#x27;)&lt;/script&gt;</p>
<p>Email: ram@college.edu.np</p>
```

Points to notice:
- **No C# reaches the browser**: the `if` and `for` ran on the server; only their output is sent.
- **`@(marks + 5)`** needs brackets for an expression; `@name` alone is fine for a simple variable.
- **Output is HTML-encoded automatically.** The `<script>` became `&lt;script&gt;`, so it's shown as text, not run. This protects against XSS (Unit 8), exactly like Blade's `{{ }}`.
- Razor is smart about emails: `ram@college.edu.np` is **not** treated as C#.

### Razor syntax reference

| Razor | Meaning | Blade equivalent |
|---|---|---|
| `@name` | output a value (encoded) | `{{ $name }}` |
| `@(a + b)` | output an expression | `{{ $a + $b }}` |
| `@Html.Raw(html)` | output **without** encoding (dangerous) | `{!! $html !!}` |
| `@{ ... }` | a C# code block | `@php ... @endphp` |
| `@if (...) { } else { }` | condition | `@if ... @else ... @endif` |
| `@foreach (var s in Model) { }` | loop | `@foreach ... @endforeach` |
| `@* comment *@` | comment (not sent to browser) | `{{-- comment --}}` |
| `@model Student` | the view's model type | (none: Blade is untyped) |
| `@using College.Models` | import a namespace | — |
| `@inject IStudentService Service` | inject a service into the view | `@inject` |

### Layouts: the shared page frame

```cshtml
@* Views/Shared/_Layout.cshtml *@
<!DOCTYPE html>
<html>
<head>
    <title>@ViewData["Title"] - College</title>
</head>
<body>
    <nav>
        <a asp-controller="Student" asp-action="Index">Students</a>
        <a asp-controller="Student" asp-action="Create">Add student</a>
    </nav>

    <main>
        @RenderBody()
    </main>

    @RenderSection("Scripts", required: false)
</body>
</html>
```

```cshtml
@* Views/_ViewStart.cshtml: runs before every view *@
@{
    Layout = "_Layout";
}
```

```cshtml
@* Views/_ViewImports.cshtml: namespaces and tag helpers for all views *@
@using College.Models
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
```

| Razor | Purpose | Blade equivalent |
|---|---|---|
| `_Layout.cshtml` | the page frame | `layouts/app.blade.php` |
| `@RenderBody()` | where each view's content goes | `@yield('content')` |
| `@RenderSection("Scripts", required: false)` | optional extra block | `@yield('scripts')` / `@stack` |
| `@section Scripts { ... }` (in a view) | fills that block | `@section('scripts') ... @endsection` |
| `_ViewStart.cshtml` | sets the layout for every view | `@extends` in each view |
| `_ViewImports.cshtml` | shared `@using` and `@addTagHelper` | — |
| `<partial name="_StudentCard" model="s" />` | reuse a piece of a view | `@include('student-card')` |

### A rendering scenario (2081 A2)

"A college wants a page listing students, marking adults and minors, with a link to each student's details": that's exactly `StudentController.Index` + `Views/Student/Index.cshtml` from section 1. Walk through it: the controller gets the list from the service, passes it as the model, the view loops with `@foreach`, uses `@(...)` for the condition, and the layout wraps it in the shared page.

## 4. Tag helpers

> **Exam:** ✅ **Must know.** Asked in 2079 B11 and 2080 B11. Learn the definition, the "what they provide" list, and one form example.

A **tag helper** is server-side code that **creates or changes HTML elements** in Razor views, using normal-looking HTML attributes that start with **`asp-`**. Laravel's closest equivalent is **Blade components** (`<x-input />`), but tag helpers attach to ordinary HTML tags.

They're enabled by one line in `_ViewImports.cshtml`:

```cshtml
@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers
```

### A form with tag helpers

```cshtml
@* Views/Student/Create.cshtml *@
@model Student

<form asp-controller="Student" asp-action="Create" method="post">
    <div asp-validation-summary="ModelOnly"></div>

    <label asp-for="Name"></label>
    <input asp-for="Name" />
    <span asp-validation-for="Name"></span>

    <label asp-for="Email"></label>
    <input asp-for="Email" />
    <span asp-validation-for="Email"></span>

    <label asp-for="Age"></label>
    <input asp-for="Age" />
    <span asp-validation-for="Age"></span>

    <button type="submit">Save</button>
</form>
```

What the browser actually received (shortened only where marked `…`):

```html
<form method="post" action="/Student/Create">

    <label for="Name">Name</label>
    <input type="text" data-val="true"
           data-val-length="The field Name must be a string with a minimum length of 3 and a maximum length of 50."
           data-val-length-max="50" data-val-length-min="3"
           data-val-required="Name is required"
           id="Name" maxlength="50" name="Name" value="" />
    <span class="field-validation-valid" data-valmsg-for="Name" data-valmsg-replace="true"></span>

    <label for="Email">Email</label>
    <input type="email" data-val="true"
           data-val-email="The Email field is not a valid e-mail address."
           data-val-required="The Email field is required."
           id="Email" name="Email" value="" />
    …

    <label for="Age">Age</label>
    <input type="number" data-val="true"
           data-val-range="The field Age must be between 16 and 60."
           data-val-range-max="60" data-val-range-min="16" … id="Age" name="Age" value="" />
    …

    <button type="submit">Save</button>
<input name="__RequestVerificationToken" type="hidden" value="CfDJ8FI3rbp-sSJOt8cSw…" /></form>
```

Look at how much `<input asp-for="Name" />` generated **from the model**:
- `id="Name"` and `name="Name"` matching the property, so model binding works (section 5)
- **`type`** chosen from the property: `text` for `string`, **`email`** for `[EmailAddress]`, **`number`** for `int`
- `maxlength="50"` from `[StringLength(50)]`
- `data-val-*` attributes from the validation attributes, which jQuery Unobtrusive Validation reads for **client-side validation** (Unit 7)
- `asp-controller`/`asp-action` became `action="/Student/Create"`, built from the routes
- a **hidden anti-forgery token** added automatically to the form (CSRF protection, Unit 8), like Laravel's `@csrf`

### Common tag helpers

| Tag helper | Generates |
|---|---|
| `<form asp-controller="X" asp-action="Y">` | `action` URL from routing + anti-forgery token |
| `<input asp-for="Name" />` | `id`, `name`, `type`, `value`, validation attributes |
| `<label asp-for="Name"></label>` | `<label for="Name">Name</label>` (uses `[Display(Name=...)]` if set) |
| `<span asp-validation-for="Name">` | the error message for that field |
| `<div asp-validation-summary="All">` | a list of all errors |
| `<select asp-for="Faculty" asp-items="...">` | a dropdown with the selected value |
| `<a asp-controller="Student" asp-action="Details" asp-route-id="5">` | `<a href="/Student/Details/5">` |
| `<environment include="Development">` | content shown only in that environment |
| `<partial name="_Card" />` | renders a partial view |

### What tag helpers provide (2080 B11)

1. **HTML-friendly syntax:** they look like normal HTML attributes, so designers can read and edit views.
2. **IntelliSense and compile-time checking:** `asp-for="Nmae"` is an error, not a silent bug.
3. **Correct, generated HTML:** `id`, `name`, `type` and `value` come from the model; URLs come from the routes, so they stay correct when routes change.
4. **Validation integration:** server and client validation attributes are generated from data annotations.
5. **Security:** forms get an anti-forgery token automatically.
6. **Reusable custom tags:** you can write your own.

### Tag helper vs HTML helper

Before tag helpers, views used **HTML helpers**, which are C# method calls:

| Tag helper | HTML helper |
|---|---|
| `<input asp-for="Name" />` | `@Html.TextBoxFor(m => m.Name)` |
| `<a asp-action="Details" asp-route-id="5">View</a>` | `@Html.ActionLink("View", "Details", new { id = 5 })` |
| Looks like HTML | Looks like C# |
| Attribute-based | Method-based |
| Easy to add CSS classes and other attributes | Extra attributes need an anonymous object |

Both produce the same HTML. Tag helpers are the modern default.

### A custom tag helper

> 🙂 **Good to know.** In the mock questions only.

Goal: write `<email to="info@college.edu.np">Contact us</email>` and get a mail link.

```csharp
// TagHelpers/EmailTagHelper.cs
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace College.TagHelpers;

public class EmailTagHelper : TagHelper            // "Email" + TagHelper → targets <email>
{
    public string To { get; set; } = "";           // the to="..." attribute

    public override void Process(TagHelperContext context, TagHelperOutput output)
    {
        output.TagName = "a";                                  // <email> becomes <a>
        output.Attributes.SetAttribute("href", "mailto:" + To);
    }
}
```

Register it in `_ViewImports.cshtml` with `@addTagHelper *, College` (the project's assembly name). The view line `<email to="info@college.edu.np">Contact us</email>` rendered as:

```html
<a href="mailto:info@college.edu.np">Contact us</a>
```

## 5. Model binding and validation

> **Exam:** 👍 **Should know.** Model B7. Learn the binding sources, five validation attributes, and the GET/POST pattern with `ModelState.IsValid`.

### Model binding

**Model binding** automatically fills an action's parameters from the request, **matching by name**. You never read `Request.Form["Name"]` yourself.

```csharp
public IActionResult Details(int id)          // id comes from the route: /Student/Details/5
public IActionResult Search(string title)     // title comes from the query: ?title=net
public IActionResult Create(Student student)  // Name, Email, Age come from the form fields
```

**Where it looks**, in order: form fields → route values → query string. You can force a source with an attribute:

| Attribute | Reads from | Example |
|---|---|---|
| `[FromForm]` | form fields | HTML forms |
| `[FromRoute]` | URL segments | `/Student/Details/{id}` |
| `[FromQuery]` | query string | `?page=2` |
| `[FromBody]` | the JSON request body | APIs (automatic with `[ApiController]`) |
| `[FromHeader]` | a request header | `X-Api-Key` |
| `[FromServices]` | the DI container | method injection |

This is the job Laravel does with `$request->input('name')` and route model binding, but here it's automatic and **typed**: `"abc"` can't be bound into `int id`.

### Validation with data annotations

The validation rules live **on the model** as attributes (the Unit 1 attributes, in real use):

| Attribute | Rule | Laravel rule |
|---|---|---|
| `[Required]` | must have a value | `required` |
| `[StringLength(50, MinimumLength = 3)]` | length 3–50 | `min:3\|max:50` |
| `[Range(16, 60)]` | number between 16 and 60 | `between:16,60` |
| `[EmailAddress]` | valid email format | `email` |
| `[Compare("Password")]` | must equal another property | `confirmed` |
| `[RegularExpression(@"^\d{10}$")]` | must match a pattern | `regex:/^\d{10}$/` |
| `[Phone]`, `[Url]`, `[CreditCard]` | format checks | `url` etc. |

Every attribute accepts `ErrorMessage = "..."` (a **named** parameter).

### The GET/POST pair

A form needs **two actions with the same name**: one to show the form, one to receive it.

```csharp
// GET /Student/Create : show the empty form
[HttpGet]
public IActionResult Create()
{
    return View();
}

// POST /Student/Create : the form is submitted here
[HttpPost]
[ValidateAntiForgeryToken]
public IActionResult Create(Student student)            // model binding fills this
{
    if (!ModelState.IsValid)
    {
        return View(student);                           // show the form again with errors
    }

    _service.Add(student);
    TempData["Message"] = student.Name + " was added";
    return RedirectToAction("Index");                   // Post/Redirect/Get
}
```

**`ModelState`** holds the binding and validation results. **`ModelState.IsValid`** is `false` if any rule failed. It's the equivalent of `$request->validate()`, except **it doesn't redirect for you**: you check it and return the view yourself.

**Tested.** Submitting `Name=Ha`, `Email=notanemail`, `Age=10` returned the form again with:

```html
<input type="text" class="input-validation-error" id="Name" maxlength="50" name="Name" value="Ha" />
<span class="field-validation-error">The field Name must be a string with a minimum length of 3 and a maximum length of 50.</span>
<input type="email" class="input-validation-error" id="Email" name="Email" value="notanemail" />
<span class="field-validation-error">The Email field is not a valid e-mail address.</span>
<input type="number" class="input-validation-error" id="Age" name="Age" value="10" />
<span class="field-validation-error">The field Age must be between 16 and 60.</span>
```

The values the user typed are kept (`value="Ha"`), and each `asp-validation-for` span now shows its error.

**Without the anti-forgery token** (e.g. a POST from another website), the response was **`400 Bad Request`**: `[ValidateAntiForgeryToken]` rejected it before the action ran.

**With valid data**, the response was:

```http
HTTP/1.1 302 Found
Location: /Student
```

and the list page then showed `Hari was added` and three students.

### Why redirect after a successful POST? (Post/Redirect/Get)

If the POST action returned the list page directly, pressing **refresh** would **re-submit the form** and add Hari twice (POST isn't idempotent, Unit 3). Redirecting makes the browser do a fresh **GET**, so refreshing is harmless. `TempData` carries the success message across that redirect, like Laravel's `session()->flash()`.

### Over-posting

> 🙂 **Good to know.** In the mock questions only.

If a `User` model has `Name`, `Email` **and `IsAdmin`**, and the action binds the whole `User`, an attacker can add `IsAdmin=true` to the POST, even though the form has no such field. Model binding fills **every** matching property. Fixes:
- bind to a **view model** that contains only `Name` and `Email` (best), or
- whitelist fields: `Create([Bind("Name,Email")] User user)`.

It's the same problem as Laravel's mass assignment, which `$fillable` protects against.

## 6. URL routing

> **Exam:** ✅ **Must know.** 2078 B8 (meaning) and 2080 B6 (features). Learn the default route pattern, conventional vs attribute routing, and the features list.

**Routing** matches an incoming URL to a **controller action** (and extracts values like `id`). It's what `routes/web.php` does in Laravel.

### Conventional routing

Defined **once** in `Program.cs`, as a pattern that applies to all controllers:

```csharp
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
```

| Part | Meaning |
|---|---|
| `{controller=Home}` | first segment = controller name; **default** `Home` |
| `{action=Index}` | second segment = action name; **default** `Index` |
| `{id?}` | third segment = a parameter named `id`; **`?` = optional** |

| URL | Controller | Action | id |
|---|---|---|---|
| `/` | `HomeController` | `Index()` | — |
| `/Student` | `StudentController` | `Index()` | — |
| `/Student/Details/5` | `StudentController` | `Details(5)` | 5 |
| `/Student/Create` | `StudentController` | `Create()` | — |

### Attribute routing

Written **on** the controller or action with `[Route]` and `[HttpGet]`, `[HttpPost]` and so on. This is the normal choice for **APIs**:

```csharp
[ApiController]
[Route("api/books")]
public class BooksController : ControllerBase
{
    [HttpGet("{id:int:min(1)}")]
    public IActionResult Get(int id) { return Ok("Get " + id); }

    [HttpGet("search")]
    public IActionResult Search(string title) { return Ok("Search " + title); }
}
```

`{id:int:min(1)}` is a **route constraint**: `id` must be an integer, at least 1. Tested:

| Request | Result | Why |
|---|---|---|
| `GET /api/books/5` | `Get 5` **[200]** | `5` is an int ≥ 1 |
| `GET /api/books/abc` | **[404]** | `abc` isn't an int, so no route matches |
| `GET /api/books/search?title=net` | `Search net` **[200]** | literal segment `search`; `title` bound from the query |
| `GET /api/books/0` | **[404]** | `0` fails `min(1)` |
| `DELETE /api/books/5` | **[405]** Method Not Allowed | the URL exists, but not for DELETE |

### Conventional vs attribute routing

| Conventional | Attribute |
|---|---|
| Defined once in `Program.cs` | Written on each controller/action |
| One pattern for all controllers | Each action has its own URL |
| Best for MVC page apps | Best for **Web APIs** |
| `{controller=Home}/{action=Index}/{id?}` | `[Route("api/[controller]")]`, `[HttpGet("{id}")]` |

`[controller]` inside a route is a **token** replaced by the controller's name: `[Route("api/[controller]")]` on `ProductsController` gives `api/Products`.

### Common constraints

| Constraint | Matches |
|---|---|
| `{id:int}` | whole numbers |
| `{id:min(1)}` / `{id:max(100)}` / `{id:range(1,100)}` | number limits |
| `{name:alpha}` | letters only |
| `{name:length(3,20)}` | string length |
| `{date:datetime}` | a date |
| `{active:bool}` | `true`/`false` |
| `{code:regex(^CSIT-\\d{{3}}$)}` | a pattern |

### Features of URL routing (2080 B6)

1. **Clean, readable, SEO-friendly URLs** (`/Student/Details/5` instead of `student.aspx?id=5`).
2. **URLs independent of files:** a URL maps to an action, not a physical file.
3. **Default values** (`controller=Home`) and **optional parameters** (`{id?}`).
4. **Route constraints** (`{id:int}`) to validate URL segments.
5. **Two styles:** conventional and attribute routing, usable together.
6. **URL generation:** `asp-action`, `Url.Action()` and `RedirectToAction()` build URLs **from** routes, so links don't break when routes change.
7. **HTTP method matching:** `[HttpGet]` / `[HttpPost]` send the same URL to different actions.

| Laravel | ASP.NET Core |
|---|---|
| `Route::get('/students/{id}', [StudentController::class, 'show'])` | `[HttpGet("students/{id}")]` on the action, or the conventional route |
| `->where('id', '[0-9]+')` | `{id:int}` |
| `{id?}` | `{id?}` (same!) |
| `route('students.show', 5)` | `Url.Action("Details", "Student", new { id = 5 })` / `asp-route-id` |
| `Route::resource(...)` | (no single equivalent; write the actions or use attribute routes) |

## 7. Dependency injection and the IoC container

> **Exam:** ✅ **Must know.** Asked three years running (2079 B10, 2080 B9, 2081 B9). Learn DI vs IoC vs container, the three lifetimes, the two service types, and the container's life cycle.

### The problem

```csharp
public class StudentController : Controller
{
    private readonly StudentService _service = new StudentService();   // ❌ creates its own dependency
}
```

The controller is **tightly coupled** to one concrete class. To switch to a database-backed service, or to give it a fake one in a unit test, you have to edit the controller.

### The fix: ask for it, don't create it

```csharp
public class StudentController : Controller
{
    private readonly IStudentService _service;

    public StudentController(IStudentService service)    // ✅ "give me something that does IStudentService"
    {
        _service = service;
    }
}
```

and tell the container, **once**, which class to use:

```csharp
// Program.cs
builder.Services.AddSingleton<IStudentService, StudentService>();
```

The service itself:

```csharp
public interface IStudentService
{
    List<Student> GetAll();
    Student? GetById(int id);
    void Add(Student student);
}

public class StudentService : IStudentService
{
    private readonly List<Student> _students = new List<Student>
    {
        new Student { Id = 1, Name = "Ram", Email = "ram@college.edu.np", Age = 21 },
        new Student { Id = 2, Name = "Sita", Email = "sita@college.edu.np", Age = 22 }
    };

    public List<Student> GetAll()
    {
        return _students;
    }

    public Student? GetById(int id)
    {
        return _students.FirstOrDefault(s => s.Id == id);
    }

    public void Add(Student student)
    {
        student.Id = _students.Max(s => s.Id) + 1;
        _students.Add(student);
    }
}
```

When a request for `/Student` arrives, ASP.NET Core needs a `StudentController`. It sees that the constructor wants an `IStudentService`, looks it up in the container, finds `StudentService`, creates (or reuses) one, and passes it in. The controller never uses `new`.

### The three terms

| Term | Meaning |
|---|---|
| **Dependency** | an object a class needs to work (`IStudentService` for the controller) |
| **Dependency injection (DI)** | a technique: the class **receives** its dependencies from outside (usually through the constructor) instead of creating them |
| **Inversion of Control (IoC)** | the principle: control over **creating** objects moves **from the class to the framework** |
| **IoC container** | the component that does it: it **registers** services, **creates** them, **injects** them, and **disposes** them. In ASP.NET Core it's built in, as `builder.Services` |

It's the same idea as **Laravel's service container**: `$this->app->bind(...)` / `singleton(...)` in a service provider, and type-hinted constructor injection.

**Benefits:** loose coupling, easy unit testing (inject a fake), one place to change an implementation, and the container manages object lifetimes for you.

**Types of injection:** constructor injection (the standard), method injection (`[FromServices]` on an action parameter), and `@inject` in views. Property injection isn't built in.

### Service lifetimes (2081 B9)

When you register a service, you choose **how long one instance lives**:

| Lifetime | One instance per… | Register with | Use for | Laravel |
|---|---|---|---|---|
| **Transient** | **every injection**: always new | `AddTransient<I, C>()` | light, stateless helpers | `bind()` |
| **Scoped** | **HTTP request**: shared within one request | `AddScoped<I, C>()` | `DbContext`, repositories | `scoped()` |
| **Singleton** | **whole application**: created once | `AddSingleton<I, C>()` | caches, configuration | `singleton()` |

### Seeing the lifetimes

Three tiny classes, each creating a new random `Guid` when constructed:

```csharp
public class TransientCounter { public Guid Id { get; } = Guid.NewGuid(); }
public class ScopedCounter    { public Guid Id { get; } = Guid.NewGuid(); }
public class SingletonCounter { public Guid Id { get; } = Guid.NewGuid(); }

// Program.cs
builder.Services.AddTransient<TransientCounter>();
builder.Services.AddScoped<ScopedCounter>();
builder.Services.AddSingleton<SingletonCounter>();
```

A controller asks for **two** of each and prints the first 4 characters of each `Id`:

```csharp
public class LifetimeController : Controller
{
    private readonly TransientCounter _t1, _t2;
    private readonly ScopedCounter _s1, _s2;
    private readonly SingletonCounter _g1, _g2;

    public LifetimeController(TransientCounter t1, TransientCounter t2,
                              ScopedCounter s1, ScopedCounter s2,
                              SingletonCounter g1, SingletonCounter g2)
    {
        _t1 = t1; _t2 = t2;
        _s1 = s1; _s2 = s2;
        _g1 = g1; _g2 = g2;
    }

    public IActionResult Index()
    {
        return Content(
            "Transient: " + Short(_t1.Id) + " " + Short(_t2.Id) + "\n" +
            "Scoped:    " + Short(_s1.Id) + " " + Short(_s2.Id) + "\n" +
            "Singleton: " + Short(_g1.Id) + " " + Short(_g2.Id));
    }

    private static string Short(Guid id)
    {
        return id.ToString().Substring(0, 4);
    }
}
```

First request, then a refresh:

```
Transient: 1334 7b58          ← two different objects, even in one request
Scoped:    31cb 31cb          ← same object within this request
Singleton: 9f41 9f41          ← same object

--- refresh (a new request) ---
Transient: 22e7 7f53          ← new again
Scoped:    7f18 7f18          ← new for the new request, shared within it
Singleton: 9f41 9f41          ← still the same object since the app started
```

That's the whole lifetime table, proven.

### Two service types (2080 B9)

| Type | What | How registered |
|---|---|---|
| **Framework services** | provided by ASP.NET Core: `ILogger<T>`, `IConfiguration`, `IWebHostEnvironment`, `IHttpClientFactory`, the view engine… | many are registered **automatically**; others by calls like `AddControllersWithViews()`, `AddDbContext()`, `AddHttpClient()` |
| **Application services** | **your own** classes: `IStudentService`, repositories, email senders | **you** register them with `AddTransient` / `AddScoped` / `AddSingleton` |

Both are injected the same way: just ask for them in the constructor.

### The container's life cycle (2081 B9)

1. **Register:** at startup, services are added to `builder.Services` with a lifetime.
2. **Build:** `builder.Build()` creates the container (the service provider).
3. **Resolve:** when a class (e.g. a controller) is needed, the container reads its constructor, creates or reuses each dependency according to its lifetime, and injects them, recursively for their own dependencies.
4. **Dispose:** when a lifetime ends, the container disposes the objects it created (if they implement `IDisposable`): transient and scoped ones **at the end of the request**, singletons **when the app shuts down**.

### Captive dependency

> 🙂 **Good to know.** In the mock questions only.

A **singleton** that injects a **scoped** service keeps that one scoped object forever, so it "captures" it beyond its request. With a `DbContext`, that means one database context shared across all users. ASP.NET Core detects this in development and throws an error. **Rule:** a service may only depend on services that live **as long or longer** than itself.

## 8. Web API returning JSON

> **Exam:** ✅ **Must know.** Model A2 part (b): an API controller for Product with GET, POST, PUT, DELETE.

A **Web API** returns **data** (JSON) instead of HTML pages, for mobile apps, JavaScript front ends or other servers. It's Laravel's `routes/api.php` + `Route::apiResource`.

Differences from an MVC controller:
- inherits **`ControllerBase`** (no view support needed)
- marked **`[ApiController]`**
- uses **attribute routing**
- returns `Ok(...)`, `NotFound()`, `CreatedAtAction(...)` and so on, which become JSON with the right status codes

```csharp
// Models/Product.cs
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
}
```

```csharp
// Controllers/ProductsController.cs
using College.Models;
using Microsoft.AspNetCore.Mvc;

[Route("api/[controller]")]
[ApiController]
public class ProductsController : ControllerBase
{
    private static readonly List<Product> _products = new List<Product>
    {
        new Product { Id = 1, Name = "Pen", Price = 20 },
        new Product { Id = 2, Name = "Notebook", Price = 120 }
    };

    // GET api/products
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_products);
    }

    // GET api/products/1
    [HttpGet("{id}")]
    public IActionResult Get(int id)
    {
        Product? product = _products.FirstOrDefault(p => p.Id == id);
        if (product == null)
        {
            return NotFound();
        }
        return Ok(product);
    }

    // POST api/products
    [HttpPost]
    public IActionResult Create(Product product)
    {
        product.Id = _products.Max(p => p.Id) + 1;
        _products.Add(product);
        return CreatedAtAction(nameof(Get), new { id = product.Id }, product);
    }

    // PUT api/products/1
    [HttpPut("{id}")]
    public IActionResult Update(int id, Product product)
    {
        Product? existing = _products.FirstOrDefault(p => p.Id == id);
        if (existing == null)
        {
            return NotFound();
        }
        existing.Name = product.Name;
        existing.Price = product.Price;
        return NoContent();
    }

    // DELETE api/products/1
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        Product? existing = _products.FirstOrDefault(p => p.Id == id);
        if (existing == null)
        {
            return NotFound();
        }
        _products.Remove(existing);
        return NoContent();
    }
}
```

(A static list keeps the example self-contained. In Unit 5 the same controller uses an injected EF Core `DbContext`: `_db.Products.ToListAsync()`, `FindAsync(id)`, `Add`, `Remove`, `SaveChangesAsync()`.)

### Tested with curl

```
GET    /api/products        → [{"id":1,"name":"Pen","price":20},{"id":2,"name":"Notebook","price":120}]   200
GET    /api/products/1      → {"id":1,"name":"Pen","price":20}                                            200
GET    /api/products/99     →                                                                             404
POST   /api/products        {"name":"Bag","price":1500}
                            → HTTP/1.1 201 Created
                              Location: http://localhost:5099/api/Products/3
                              {"id":3,"name":"Bag","price":1500}
PUT    /api/products/1      {"id":1,"name":"Blue pen","price":25}                                        204
DELETE /api/products/2                                                                                    204
GET    /api/products        → [{"id":1,"name":"Blue pen","price":25},{"id":3,"name":"Bag","price":1500}]  200
```

Notes:
- **JSON is camelCase automatically** (`"name"`, not `"Name"`), the JavaScript convention.
- **`CreatedAtAction`** returns `201` **and** a `Location` header pointing to the new item: the REST convention for "created".
- **`NoContent()`** returns `204` with an empty body after a successful update or delete.

### What `[ApiController]` adds

1. **Automatic `400` on invalid input:** you don't need `if (!ModelState.IsValid)`. Sending `{"name":"Bag","price":"abc"}` returned, without any code of ours:
   ```json
   HTTP/1.1 400 Bad Request
   {"type":"https://tools.ietf.org/html/rfc9110#section-15.5.1",
    "title":"One or more validation errors occurred.","status":400,
    "errors":{"$.price":["The JSON value could not be converted to System.Decimal. ..."], ...}}
   ```
2. **`[FromBody]` is assumed** for complex parameters like `Product`, so JSON bodies bind automatically.
3. **Attribute routing is required.**
4. Error responses use the standard **ProblemDetails** format shown above.

| Laravel | ASP.NET Core |
|---|---|
| `routes/api.php` + `Route::apiResource('products', ...)` | `[Route("api/[controller]")]` + `[HttpGet]`, `[HttpPost]`... |
| `return response()->json($product)` | `return Ok(product);` |
| `return response()->json($p, 201)` | `return CreatedAtAction(...)` |
| `return response()->noContent()` | `return NoContent();` |
| failed `$request->validate()` → 422 JSON | `[ApiController]` → automatic 400 JSON |

## 9. Extracting values from JSON

> **Exam:** ✅ **Must know.** 2082 B4. Learn `JsonSerializer.Deserialize<T>` with case-insensitive options, and `JsonDocument` for nested JSON.

.NET's built-in JSON library is **`System.Text.Json`**. The equivalent of PHP's `json_decode` is `JsonSerializer.Deserialize<T>()`, and of `json_encode` is `JsonSerializer.Serialize()`.

```csharp
using System.Text.Json;

public class Movie
{
    public string Name { get; set; } = "";
    public string Genre { get; set; } = "";
}

// 1. Flat JSON into an object
string json = "{\"name\":\"Inception\",\"genre\":\"Sci-Fi\"}";

JsonSerializerOptions options = new JsonSerializerOptions();
options.PropertyNameCaseInsensitive = true;              // "name" in JSON matches Name in C#

Movie? movie = JsonSerializer.Deserialize<Movie>(json, options);
if (movie != null)
{
    Console.WriteLine("Name: " + movie.Name + ", Genre: " + movie.Genre);
}

// 2. Nested JSON without writing a class
string nested = "{\"cinema\":\"QFX\",\"movie\":{\"name\":\"Loot\",\"genre\":\"Crime\"}}";

using JsonDocument doc = JsonDocument.Parse(nested);
JsonElement root = doc.RootElement;
string? cinema = root.GetProperty("cinema").GetString();
string? name = root.GetProperty("movie").GetProperty("name").GetString();
string? genre = root.GetProperty("movie").GetProperty("genre").GetString();
Console.WriteLine(cinema + ": " + name + " (" + genre + ")");

// 3. Object back to JSON
string back = JsonSerializer.Serialize(movie);
Console.WriteLine(back);
```

Output:

```
Name: Inception, Genre: Sci-Fi
QFX: Loot (Crime)
{"Name":"Inception","Genre":"Sci-Fi"}
```

Notes:
- **Case matters by default.** The JSON says `"name"`, the class says `Name`. Without `PropertyNameCaseInsensitive = true`, they **don't match** and you get empty strings. That's the most common mistake in this question.
- **`Serialize` keeps PascalCase** (`"Name"`) by default. The Web API in section 8 produced camelCase because ASP.NET Core configures that for you.
- **`JsonDocument`** reads JSON like a tree, without a class: `GetProperty("...")` to go down, `GetString()` / `GetInt32()` / `GetDouble()` to read a value, `EnumerateArray()` to loop over an array. It's the equivalent of `json_decode($json, true)` and walking the array.

## 10. Capturing Razor output

> **Exam:** ✅ **Must know.** 2082 A2 (long question). Learn the **four-step process** and the **features list**.

Normally `return View(model)` sends the rendered HTML **straight into the response**. Sometimes you want the HTML **as a string** instead: to send it in an **email**, save it to a file, or convert it to a **PDF**. Laravel does this with `view('emails.card', $data)->render()`. In ASP.NET Core you render the view yourself into a **`StringWriter`**.

### The process

1. **Set the model** on `ViewData`.
2. **Find the view** with the view engine (`ICompositeViewEngine.FindView`).
3. **Render it into a `StringWriter`**: create a `ViewContext` whose output writer is the `StringWriter`, then call `view.RenderAsync(viewContext)`.
4. **Read the string** with `writer.ToString()`.

### The code

```csharp
using College.Models;
using College.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewEngines;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

public class ReportController : Controller
{
    private readonly ICompositeViewEngine _viewEngine;
    private readonly IStudentService _service;

    public ReportController(ICompositeViewEngine viewEngine, IStudentService service)
    {
        _viewEngine = viewEngine;                  // framework service, injected
        _service = service;
    }

    public async Task<IActionResult> Card(int id)
    {
        Student? student = _service.GetById(id);
        if (student == null)
        {
            return NotFound();
        }

        string html = await RenderViewToStringAsync("StudentCard", student);

        // here you could email the html, save it, or turn it into a PDF
        return Content("Captured " + html.Length + " characters:\n" + html);
    }

    private async Task<string> RenderViewToStringAsync(string viewName, object model)
    {
        // 1. Give the view its model
        ViewData.Model = model;

        // 2. Find the view
        ViewEngineResult result = _viewEngine.FindView(ControllerContext, viewName, false);
        if (result.View == null)
        {
            throw new InvalidOperationException("View " + viewName + " not found");
        }

        // 3. Render it into a StringWriter instead of the response
        using StringWriter writer = new StringWriter();
        ViewContext viewContext = new ViewContext(
            ControllerContext, result.View, ViewData, TempData, writer, new HtmlHelperOptions());

        await result.View.RenderAsync(viewContext);

        // 4. Read the captured HTML
        return writer.ToString();
    }
}
```

The view:

```cshtml
@* Views/Report/StudentCard.cshtml *@
@model Student
@{
    Layout = null;
}
<div class="card">
    <h2>@Model.Name</h2>
    <p>@Model.Email</p>
</div>
```

`GET /Report/Card/1` returned:

```
Captured 73 characters:
<div class="card">
    <h2>Ram</h2>
    <p>ram@college.edu.np</p>
</div>
```

The HTML is now an ordinary `string` in C#. `Layout = null` keeps the shared layout out of it, which you want for an email body.

### Features that generate HTML dynamically and separate concerns (2082 A2, second part)

| Feature | What it does |
|---|---|
| **MVC pattern** | controllers handle requests, models hold data, views render HTML |
| **Razor views** | C# + HTML; HTML is generated on the server from the model |
| **Strongly typed views** (`@model`) | compile-time checked access to model properties |
| **Layouts** and `_ViewStart` | one shared page frame |
| **Partial views** | reusable pieces of a view |
| **View components** | reusable widgets with their own logic (like a mini controller + view) |
| **Tag helpers** | generate correct HTML elements from the model and routes |
| **HTML helpers** | the older, method-based way to generate elements |
| **Sections** (`@section`, `@RenderSection`) | let a view add content to specific layout areas |

## 11. Common traps

> **Exam:** 🙂 **Good to know.** Saves time in labs and in "find the error" questions.

### View not found
`InvalidOperationException: The view 'Index' was not found`: check the folder name matches the controller (`Views/Student/`, not `Views/Students/`) and the file name matches the action.

### Controller name without the suffix
`public class Student : Controller` won't be found by routing. It must be `StudentController`.

### Tag helpers do nothing
`<input asp-for="Name" />` is sent to the browser unchanged → `_ViewImports.cshtml` is missing `@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers`, or the view isn't under `Views/`.

### Forgetting to check `ModelState.IsValid`
In an MVC controller, invalid data still reaches your action. Unlike Laravel's `validate()`, nothing stops it automatically (only `[ApiController]` does that).

### Returning a view after a successful POST
Refresh re-submits the form. Redirect instead (Post/Redirect/Get).

### Service not registered
`InvalidOperationException: Unable to resolve service for type 'IStudentService'`: you forgot `builder.Services.Add...<IStudentService, StudentService>()`.

### Case-sensitive JSON
`Deserialize<Movie>` returns empty values → add `PropertyNameCaseInsensitive = true`.

### `@Html.Raw` with user input
It skips encoding, so user-supplied `<script>` would run (XSS). Only use it for HTML you control.

## 12. Exam answers

> **Exam:** ✅ **Must know.** Learn these by heart.

### How to create a controller, with example (2080 B5, 2081 A2)

> A **controller** is a class that handles incoming HTTP requests; its public methods are **actions**. A controller is placed in the `Controllers/` folder, its name ends with `Controller`, and it inherits from `Controller` (or `ControllerBase` for APIs).
>
> **Steps:** (1) create a project with `dotnet new mvc`; (2) add a model in `Models/`; (3) add `StudentController : Controller` in `Controllers/`; (4) write an action that returns `View(model)`; (5) add the view `Views/Student/Index.cshtml`; (6) run and open `/Student/Index`.
>
> *(write the Student model, StudentController with Index, and Index.cshtml from section 1)*
>
> **Requirements for rendering HTML:** `AddControllersWithViews()` in `Program.cs`, a route, an action returning `View()`, a Razor view at `Views/<Controller>/<Action>.cshtml`, and optionally a model, layout and `_ViewImports.cshtml`.

### Razor syntax, with example (2079 B11, 2081 A2)

> **Razor** is the view engine of ASP.NET Core that combines C# and HTML in `.cshtml` files. C# code runs on the server and produces HTML sent to the browser. The `@` symbol switches from HTML to C#: `@variable` outputs a value (HTML-encoded), `@(expression)` outputs an expression, `@{ }` contains a code block, and `@if`, `@foreach`, `@for` are control structures. `@model` declares the view's model type. Layouts use `@RenderBody()` and `@RenderSection()`.
>
> *(write the example from section 3: the code block, the if/else, the for loop, and the encoded output)*

### Tag helpers (2079 B11, 2080 B11)

> **Tag helpers** let server-side code participate in creating and rendering HTML elements in Razor files, using HTML attributes prefixed with `asp-`. They are enabled with `@addTagHelper *, Microsoft.AspNetCore.Mvc.TagHelpers` in `_ViewImports.cshtml`.
>
> **They provide:** HTML-friendly syntax, IntelliSense and compile-time checking, automatically generated `id`/`name`/`type`/`value` from the model, URLs generated from routes, validation attributes for client-side validation, automatic anti-forgery tokens in forms, and reusable custom tags.
>
> *(write the form from section 4, and the tag helper vs HTML helper table)*

### Action result types (Model A2)

> *(write the table from section 2, with `IActionResult` as the common return type)*

### URL routing: meaning and features (2078 B8, 2080 B6)

> **Routing** maps incoming request URLs to controller actions and extracts parameters from the URL.
> **Conventional routing** defines a pattern in `Program.cs`: `{controller=Home}/{action=Index}/{id?}`, so `/Student/Details/5` calls `StudentController.Details(5)`.
> **Attribute routing** places routes on controllers/actions: `[Route("api/products")]`, `[HttpGet("{id:int}")]`.
>
> **Features:** clean SEO-friendly URLs, independence from physical files, default values and optional parameters, route constraints, conventional and attribute styles, URL generation from routes, and matching by HTTP method.

### Dependency injection and the IoC container (2079 B10, 2080 B9, 2081 B9)

> **Dependency injection** is a design technique in which a class receives the objects it depends on from outside (through its constructor) instead of creating them with `new`. It follows the **Inversion of Control** principle: control of object creation is moved from the class to the framework. The **IoC container** (built into ASP.NET Core as `builder.Services`) registers services, creates them, injects them into constructors, and disposes them.
>
> **Benefits:** loose coupling, testability, maintainability, central configuration.
>
> *(write the IStudentService example: interface, class, registration, constructor injection)*
>
> **Service lifetimes:** Transient (`AddTransient`, new instance every time), Scoped (`AddScoped`, one per HTTP request), Singleton (`AddSingleton`, one for the application).
>
> **Two service types:** framework services (provided by ASP.NET Core, e.g. `ILogger`, `IConfiguration`, registered automatically or by `AddControllersWithViews()`) and application services (the developer's own classes, registered with `AddTransient`/`AddScoped`/`AddSingleton`).
>
> **Life cycle:** register → build the container → resolve and inject when requested (according to lifetime) → dispose when the lifetime ends (end of request for transient and scoped, application shutdown for singletons).

### API controller for Product with GET, POST, PUT, DELETE (Model A2)

> *(write the ProductsController from section 8, and mention `[ApiController]`, `ControllerBase`, attribute routing and the status codes 200, 201, 204, 404)*

### Extract name and genre from JSON (2082 B4)

> *(write part 1 of the code in section 9, with `PropertyNameCaseInsensitive = true`)*

### Capturing Razor output (2082 A2)

> *(write the four-step process, the `RenderViewToStringAsync` method from section 10, and the features table)*

## 13. Practice

1. Create a `BookController` with `Index` (list of books) and `Details(int id)` (one book, or 404). Write both views. (Section 1)
2. Which result type and status code would you return for: a login page; a successful login; a CSV export; an API product that doesn't exist; an API product just created? (Sections 2, 8)
3. Write a Razor view that shows a list of students in a table, highlights marks below 40 in red, and shows "No students" if the list is empty. (Section 3)
4. Write a registration form with tag helpers for `Name`, `Email`, `Password` and `ConfirmPassword`, with validation messages. Which attribute makes `ConfirmPassword` match `Password`? (Sections 4, 5)
5. Write the GET and POST `Create` actions for `Book`, with validation and Post/Redirect/Get. Why must the success path redirect? (Section 5)
6. For the default route, which action handles `/`, `/Book`, `/Book/Edit/3`? Write an attribute route so that `/books/2024/nepali` calls `ByYear(int year, string language)`, accepting only a 4-digit year. (Section 6)
7. Explain, with the Guid example, what would print for transient, scoped and singleton if the controller asked for **three** of each. (Section 7)
8. Turn `ProductsController` into a `BooksController` API with all five endpoints. Test it with `curl` and note the status code of each. (Section 8)
9. Given `{"movie":{"title":"Loot","year":2012,"cast":["Saugat Malla","Dayahang Rai"]}}`, print the title, the year as an `int`, and every cast member. (Section 9: use `EnumerateArray()`)
10. Write the 2082 A2 answer from memory: the process to capture Razor output, plus the features list. (Section 10)
