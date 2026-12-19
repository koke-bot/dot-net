# Unit 5: quick revision

Read this the night before and on exam morning.

- **ADO.NET steps:** connection → command → parameters → open → execute → read → close (`using`).
- `ExecuteReader` = SELECT. `ExecuteNonQuery` = INSERT, UPDATE, DELETE. `ExecuteScalar` = one value.
- **Reader** = connected, fast, forward-only. **Adapter** = disconnected, `Fill()` and `Update()`.
- **ORM** = class to table, object to row, property to column.
- **EF Core wins on:** less code, LINQ, change tracking, migrations, safe parameters. **ADO.NET wins on:** speed and control.
- **EF steps:** package → model → `DbContext` → connection string → register → migration.
- **CRUD:** `Add`, `ToList`/`Find`, change the property, `Remove`, then always `SaveChanges()`.
- **Commands:** `dotnet ef migrations add Init`, `dotnet ef database update`.
- Primary key by convention: `Id` or `<Class>Id`.

**ADO.NET skeleton to memorise**

```csharp
using SqlConnection con = new SqlConnection(cs);
using SqlCommand cmd = new SqlCommand("SELECT * FROM T WHERE C = @c", con);
cmd.Parameters.AddWithValue("@c", value);
con.Open();
using SqlDataReader dr = cmd.ExecuteReader();
while (dr.Read()) Console.WriteLine(dr["C"]);
```
