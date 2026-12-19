# Unit 6: quick revision

Read this the night before and on exam morning.

- **Stateless** = the server forgets you after each request.
- **Client side:** cookies, query strings, hidden fields. **Server side:** session, TempData, cache, `HttpContext.Items`.
- **Session:** data on the server, only the ID in a cookie. Needs `AddDistributedMemoryCache()`, `AddSession()`, `UseSession()`.
- **Session API:** `SetString`, `GetString`, `SetInt32`, `GetInt32`, `Remove`, `Clear`.
- **TempData:** survives one redirect. `Keep()` and `Peek()` extend it.
- **ViewData/ViewBag:** current request only.
- **Cache:** shared by all users. **Session:** one user.
- **Cookie flags:** `HttpOnly` (no JavaScript), `Secure` (HTTPS), `SameSite` (CSRF), `Expires`.
- **Query string:** in the URL, GET. **Hidden field:** in the form, usually POST. Neither is secure.
