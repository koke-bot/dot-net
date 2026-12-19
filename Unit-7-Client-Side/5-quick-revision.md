# Unit 7: quick revision

Read this the night before and on exam morning.

- `$(selector).action()` is the basic jQuery form.
- **Validation skeleton:** `submit` handler → `ok = true` → clear errors → check each field → `if (!ok) e.preventDefault()`.
- **Read a value:** `$("#id").val().trim()`. **Show an error:** `$("#err").text("...")`.
- **Phone:** `/^\d{10}$/`. **Nepali mobile:** `/^9[78]\d{8}$/`. **Email:** `/^[^\s@]+@[^\s@]+\.[^\s@]+$/`.
- Client validation = speed. Server validation = safety. Always do both.
- **ASP.NET Core:** data annotations + `asp-validation-for` + `_ValidationScriptsPartial`.
- **SPA:** one page, updated by JavaScript, data from an API as JSON.
- **SPA drawbacks:** slow first load, SEO work, needs JavaScript.
- **Angular** = full framework, TypeScript, two-way binding. **React** = library, JSX, virtual DOM, one-way flow.
