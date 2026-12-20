# Unit 5 (Working with databases): must-see short questions

Section B only (about 5 marks, about 13 minutes each). Full answers: [exam-answers/unit-5.md](../exam-answers/unit-5.md) · Long questions: [9-long-questions.md](../9-long-questions.md)

## Must-see list

| Rank | Question | Asked | Times |
|---|---|---|---|
| 🔴 | ADO.NET program: read MOVIE where genre = "comedy" | 2079 B7 | 1 (+ the same program in longs 2082, 2081) |
| 🟠 | ADO.NET components and how they work together | Model B8 (+ long 2082 A3) | model + long |
| 🟠 | Role of the DataAdapter | 2080 B6 | 1 |
| 🟠 | Tasks of an ORM | 2081 B11 (+ long 2082 A3) | 1 + long |
| 🟠 | Data model and data context | 2078 B8 | 1 |
| 🟢 *likely* | Connected vs disconnected architecture | — | 0 |
| 🟢 *likely* | `ExecuteReader` vs `ExecuteNonQuery` vs `ExecuteScalar` | — | 0 |
| 🟢 *likely* | ADO.NET vs EF Core | (long 2081 A3) | 0 |
| 🟢 *likely* | Migrations in EF Core | — | 0 |

**MySQL is allowed** (no question names a database): use `using MySql.Data.MySqlClient;` and `MySql…` everywhere, and never mix `Sql…` with `MySql…`.

---

## 1. ADO.NET program: MOVIE where genre is "comedy" 🔴 (2079 B7)

```csharp
using Microsoft.Data.SqlClient;

string cs = "Server=.;Database=Cinema;Trusted_Connection=True;TrustServerCertificate=True;";
SqlConnection con = new SqlConnection(cs);
con.Open();                                                           // 1. open

SqlCommand cmd = new SqlCommand("SELECT id, name, genre FROM MOVIE WHERE genre = @genre", con);
cmd.Parameters.AddWithValue("@genre", "comedy");                      // 2. parameter (no SQL injection)

SqlDataReader dr = cmd.ExecuteReader();                               // 3. execute
while (dr.Read())                                                     // 4. read row by row
{
    Console.WriteLine(dr["id"] + "  " + dr["name"] + "  " + dr["genre"]);
}

dr.Close();
con.Close();                                                          // 5. close
```
Output (example): `3  Hera Pheri  comedy`

- The steps: connection → open → command + parameter → `ExecuteReader` → `Read()` loop → close.
- The parameter `@genre` keeps the value as **data**, preventing SQL injection.
- The DataReader is forward-only and read-only, and the connection must stay open while reading.

---

## 2. ADO.NET components + how they work together 🟠 (Model B8)

> *ADO.NET is the .NET data access technology providing Connection, Command, DataReader, DataAdapter and DataSet classes to connect to a data source, execute commands and retrieve or update data.*

| Component | Role |
|---|---|
| `SqlConnection` | opens/closes the link to the database using a connection string |
| `SqlCommand` | holds a SQL statement + parameters and executes it |
| `SqlDataReader` | reads rows **forward-only, read-only**, connection open (**connected**) |
| `SqlDataAdapter` | bridge between the DB and a DataSet: `Fill()` / `Update()` (**disconnected**) |
| `DataSet` | in-memory copy of tables (`DataTable`s); works without a connection |

```
Connected:     Connection → Command → ExecuteReader() → DataReader → Close
Disconnected:  Connection → DataAdapter → Fill() → DataSet (offline) → Update()
```

Each database has its own **provider** with the same classes under a different prefix: `Sql…` (SQL Server), `MySql…` (MySQL), `Sqlite…`.

---

## 3. Role of the DataAdapter 🟠 (2080 B6)

> *The DataAdapter is a bridge between a data source and a DataSet. `Fill()` opens the connection, runs the SELECT, loads the rows into the DataSet and closes the connection; `Update()` sends the changed rows back to the database.*

```csharp
SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Students", con);
DataSet ds = new DataSet();
da.Fill(ds, "Students");                       // no Open()/Close() needed: Fill does it
foreach (DataRow row in ds.Tables["Students"].Rows)
{
    Console.WriteLine(row["Name"]);
}
```
```
Database ──Fill()──► DataSet (in memory) ──Update()──► Database
```
- It holds four commands: Select (used by `Fill`), Insert, Update, Delete (used by `Update`).
- `Fill()` **leaves the connection the way it found it**: it opens and closes it only if it was closed.
- Rows remember their state (Added / Modified / Deleted), so `Update()` sends only the changes.
- Enables the **disconnected** model: the connection is open only during Fill and Update.

---

## 4. Tasks of an ORM 🟠 (2081 B11)

> *An ORM (Object-Relational Mapper) maps database tables to classes and rows to objects, so developers use objects and LINQ instead of SQL. EF Core is the ORM for .NET.*

| Database | C# (EF Core) |
|---|---|
| table `Students` | class `Student` + `DbSet<Student>` |
| row | object |
| column | property |
| `SELECT … WHERE Age > 18` | `db.Students.Where(s => s.Age > 18)` |

**Tasks:**
1. **Mapping:** tables ↔ classes, rows ↔ objects
2. **Query generation:** LINQ → SQL
3. **CRUD:** `Add`, `Remove`, update + `SaveChanges()`
4. **Change tracking:** saves only what changed
5. **Relationships:** foreign keys as navigation properties
6. **Migrations:** schema created and updated from the classes
7. **Security:** parameterised queries (no SQL injection)

---

## 5. Data model and data context 🟠 (2078 B8)

> *A **data model** (entity) is a C# class whose properties map to the columns of a table; each object is one row. A **data context** (`DbContext`) represents a session with the database: it has a `DbSet<T>` per table, runs queries, and tracks changes until `SaveChanges()`.*

```csharp
public class Student                                   // data model
{
    public int Id { get; set; }                        // primary key by convention
    public string Name { get; set; } = "";
}

public class AppDbContext : DbContext                  // data context
{
    public DbSet<Student> Students { get; set; }       // the table
    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlServer("Server=.;Database=College;Trusted_Connection=True;TrustServerCertificate=True;");
    }
}
```
- `DbSet<Student> Students`: `Students` is the **table**, `Student` is the **row type**.
- In ASP.NET Core the context is registered with `AddDbContext` (**scoped**: one per request).

---

## 6. Likely: connected vs disconnected 🟢

| Connected (DataReader) | Disconnected (DataAdapter + DataSet) |
|---|---|
| connection open the whole time you read | open only during `Fill` / `Update` |
| forward-only, read-only | any row, editable |
| one row in memory at a time | all rows in memory |
| fast, for large results | for small data you edit or reuse |

## 7. Likely: the three Execute methods 🟢

| Method | For | Returns |
|---|---|---|
| `ExecuteReader()` | SELECT many rows | a DataReader |
| `ExecuteNonQuery()` | INSERT / UPDATE / DELETE | `int`: rows affected |
| `ExecuteScalar()` | one value (COUNT, SUM, one column) | `object`: the **top-left cell** (first column of the first row; `null` if no rows) |

## 8. Likely: ADO.NET vs EF Core 🟢

| ADO.NET | EF Core |
|---|---|
| SQL by hand | LINQ; SQL generated |
| rows (`dr["Name"]`) | objects (`s.Name`) |
| more code, full control, fastest | less code, faster development |
| errors at run time | checked by the compiler |
| no change tracking | `SaveChanges()` |
| schema by hand | migrations |

## 9. Likely: migrations 🟢

> *A migration is a code file that records a change to the model (create table, add column) so the database schema can be created or updated from the classes and kept in version control.*

`dotnet ef migrations add Init` (generate) → `dotnet ef database update` (apply). Laravel twin: `php artisan migrate`.

---

## 60-second card

- **ADO.NET steps:** connection → `Open()` → command + `@parameter` → execute → `Read()` loop → `Close()`
- **Execute:** Reader = rows · NonQuery = row count · Scalar = top-left cell
- **Reader:** connected, forward-only. **Adapter:** `Fill()` / `Update()` into a DataSet, disconnected, opens/closes itself
- **ORM:** tables ↔ classes, rows ↔ objects; LINQ → SQL; change tracking; migrations
- **EF:** model class + `DbContext` with `DbSet<T>` + `SaveChanges()`
- **Never mix** `Sql…` and `MySql…`
