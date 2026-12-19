# Unit 8: quick revision

Read this the night before and on exam morning.

- **Authentication** = who you are (401). **Authorization** = what you may do (403).
- **Identity:** `AddIdentity<IdentityUser, IdentityRole>()`, `AddEntityFrameworkStores`, `UserManager`, `SignInManager`, `RoleManager`.
- **Role** = group. **Claim** = fact about the user. **Policy** = named rule.
- `[Authorize(Roles = "A,B")]` = A **or** B. Two attributes = A **and** B. `[AllowAnonymous]` opens an action.

| Attack | Cause | Defence |
| --- | --- | --- |
| SQL injection | Joining input into SQL | Parameters, EF Core |
| XSS | Showing input without encoding | Razor encoding, avoid `Html.Raw` |
| CSRF | Cookies sent automatically | `[ValidateAntiForgeryToken]`, `SameSite` |
| Open redirect | Trusting `returnUrl` | `Url.IsLocalUrl`, `LocalRedirect` |

- Classic injection input: `' OR '1'='1`.
- `<` is encoded to `&lt;`.
