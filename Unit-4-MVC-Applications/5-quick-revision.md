# Unit 4: quick revision

Read this the night before and on exam morning.

- **Controller rules:** in `Controllers/`, name ends with `Controller`, inherits `Controller`. Public methods = actions.
- **Results:** `View()`, `Json()`, `Content()`, `RedirectToAction()`, `File()`, `NotFound()`.
- **Razor:** `@` switches to C#; output is encoded automatically.
- **Tag helpers:** `asp-controller`, `asp-action`, `asp-for`, `asp-validation-for`, `asp-route-id`.
- **Binding order:** form → route → query string. `[FromBody]` for JSON.
- **Validation:** `[Required]`, `[StringLength]`, `[Range]`, `[EmailAddress]`, `[RegularExpression]`, then `ModelState.IsValid`.
- **Default route:** `{controller=Home}/{action=Index}/{id?}`.
- **API controller:** `[ApiController]`, `[Route("api/[controller]")]`, inherits `ControllerBase`.
- **API codes:** GET 200, POST 201, PUT 204, DELETE 204, missing 404, invalid 400.
- **Lifetimes:** Transient = every time. Scoped = per request. Singleton = once.
- **Service types:** framework services and application services.
- **Capture Razor:** find view → `ViewContext` with `StringWriter` → `RenderAsync` → `ToString()`.
