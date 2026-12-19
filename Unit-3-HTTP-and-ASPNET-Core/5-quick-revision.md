# Unit 3: quick revision

Read this the night before and on exam morning.

- **Request** = request line, headers, blank line, body. **Response** = status line, headers, blank line, body.
- **Codes:** 2xx success, 3xx redirect, 4xx client error, 5xx server error.
- **401** = not logged in. **403** = logged in but not allowed.
- **Idempotent:** GET, PUT, DELETE. **Not idempotent:** POST.
- **Read a response:** string, byte array, stream, JSON.
- **MVC:** controller handles input, model holds data and rules, view shows output.
- **MVC benefits:** separation of concerns, testing, parallel work, reuse, clean URLs.
- **Pipeline order:** exception handler → static files → routing → authentication → authorization → session → endpoints.
- **ASP.NET Core:** cross-platform, Kestrel, built-in DI, middleware, `appsettings.json`.
- **Conventions:** `Controllers/XController.cs`, `Views/X/Action.cshtml`, `wwwroot/`.
