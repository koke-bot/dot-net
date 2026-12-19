# Unit 5: Working with databases (6 hrs)

Every paper since 2078 asks for a database program, often as a long question. Memorise one ADO.NET program and one EF Core program, then change only the table and column names.

## ADO.NET components (Model B8, 2080 B6, 2082 A3)

ADO.NET is a set of classes for connecting to a database, running commands and reading results.

| Component | Role |
| --- | --- |
| `SqlConnection` | Opens the link to the database |
| `SqlCommand` | Runs SQL or a stored procedure |
| `SqlDataReader` | Reads rows forward-only, read-only, while connected |
| `SqlDataAdapter` | Bridge between the database and a `DataSet` |
| `DataSet` / `DataTable` | In-memory copy of data, works disconnected |

**Command methods:** `ExecuteReader()` for SELECT, `ExecuteNonQuery()` for INSERT, UPDATE and DELETE, `ExecuteScalar()` for one value.

**Role of the adapter (2080 B6):** `Fill()` opens the connection, loads rows into a `DataSet` and closes it. `Update()` sends changes back, using its Select, Insert, Update and Delete commands.

| Connected (DataReader) | Disconnected (DataAdapter) |
| --- | --- |
| Connection stays open | Opens only for fill and update |
| Fast, low memory | Uses more memory |
| Forward-only, read-only | Move in any direction, editable |

## ADO.NET: read with a condition (2079 B7, 2082 A3)

Books priced over 1000 from `BOOK(ID, NAME, PRICE)`:

```csharp
using Microsoft.Data.SqlClient;

public static void GetBooks()
{
    string cs = "Server=.;Database=Library;Trusted_Connection=True;TrustServerCertificate=True";
    string sql = "SELECT ID, NAME, PRICE FROM BOOK WHERE PRICE > @price";

    using SqlConnection con = new SqlConnection(cs);       // 1. connection
    using SqlCommand cmd = new SqlCommand(sql, con);       // 2. command
    cmd.Parameters.AddWithValue("@price", 1000);           // 3. parameter
    con.Open();                                            // 4. open
    using SqlDataReader dr = cmd.ExecuteReader();          // 5. run
    while (dr.Read())                                      // 6. read rows
        Console.WriteLine($"{dr["ID"]} {dr["NAME"]} {dr["PRICE"]}");
}
```

For 2079 B7, change the query to `SELECT * FROM MOVIE WHERE genre = @g` and the parameter to `"comedy"`.

## ADO.NET: insert and retrieve (2081 A3)

Table `FACULTY(Course_Name, CourseID, No_of_Semester, fee)` in database `IOST`:

```csharp
using Microsoft.Data.SqlClient;

class Program
{
    static string cs = "Server=.;Database=IOST;Trusted_Connection=True;TrustServerCertificate=True";

    static void Insert(string name, int id, int sem, decimal fee)
    {
        string sql = "INSERT INTO FACULTY (Course_Name, CourseID, No_of_Semester, fee) " +
                     "VALUES (@n, @id, @s, @f)";
        using SqlConnection con = new SqlConnection(cs);
        using SqlCommand cmd = new SqlCommand(sql, con);
        cmd.Parameters.AddWithValue("@n", name);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@s", sem);
        cmd.Parameters.AddWithValue("@f", fee);
        con.Open();
        int rows = cmd.ExecuteNonQuery();
        Console.WriteLine($"{rows} row inserted");
    }

    static void ShowFee(string name)
    {
        using SqlConnection con = new SqlConnection(cs);
        using SqlCommand cmd = new SqlCommand("SELECT fee FROM FACULTY WHERE Course_Name = @n", con);
        cmd.Parameters.AddWithValue("@n", name);
        con.Open();
        using SqlDataReader dr = cmd.ExecuteReader();
        while (dr.Read()) Console.WriteLine($"Fee: {dr["fee"]}");
    }

    static void Main()
    {
        Insert("CSIT", 1, 8, 900000);
        Insert("BCA", 2, 8, 600000);
        ShowFee("CSIT");
    }
}
```

## ORM and Entity Framework Core (2081 A3, 2081 B11, 2082 A3)

An ORM (Object Relational Mapper) maps classes to tables, objects to rows and properties to columns. EF Core is Microsoft's ORM for .NET.

**Tasks of an ORM:** mapping, generating SQL, tracking changes, managing relationships, transactions and migrations.

**Why it is needed:** C# works with objects and the database works with tables. An ORM bridges this mismatch and removes repeated SQL code.

| ADO.NET | Entity Framework Core |
| --- | --- |
| Write SQL by hand | LINQ generates SQL |
| Map rows to objects yourself | Automatic mapping |
| More code | Less code, faster development |
| SQL errors found at run time | LINQ checked at compile time |
| Faster execution | Slightly slower |
| Tied to one database's SQL | Change provider easily |
| Parameters must be added by hand | Parameterized by default |

## Data model and data context (2078 B8)

- **Data model (entity):** a class that represents a table.
- **Data context:** a class inheriting `DbContext`. It represents a session with the database, holds a `DbSet<T>` per table, tracks changes and saves them.

## Adding EF Core to a project

1. Install the provider and tools.
2. Create the model class.
3. Create the `DbContext` class.
4. Put the connection string in `appsettings.json`.
5. Register the context in `Program.cs`.
6. Run the migration.

```bash
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet tool install --global dotnet-ef
dotnet ef migrations add Init
dotnet ef database update
```

```csharp
// Model
public class Employee
{
    public int EmployeeId { get; set; }          // primary key by convention
    public string Name { get; set; } = "";
    public decimal Salary { get; set; }
}

// Data context
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Employee> Employees { get; set; }
}

// Program.cs
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("Default")));
```

## EF Core CRUD (2078 A3)

```csharp
public class EmployeeService
{
    private readonly AppDbContext _db;
    public EmployeeService(AppDbContext db) { _db = db; }

    public void Create()
    {
        _db.Employees.Add(new Employee { EmployeeId = 3, Name = "John", Salary = 12000 });
        _db.SaveChanges();
    }
    public List<Employee> Read() { return _db.Employees.ToList(); }
    public void Update(int id, decimal salary)
    {
        var e = _db.Employees.Find(id);
        if (e != null) { e.Salary = salary; _db.SaveChanges(); }
    }
    public void Delete(int id)
    {
        var e = _db.Employees.Find(id);
        if (e != null) { _db.Employees.Remove(e); _db.SaveChanges(); }
    }
}
```

**Note for 2078 A3:** the question inserts `EmployeeId = 3` itself. SQL Server rejects that on an identity column, so add `[DatabaseGenerated(DatabaseGeneratedOption.None)]` above `EmployeeId`.

## EF Core with conditions (2080 A1)

Table `BAG(ID, Brand, Price, Date)`:

```csharp
public class Bag
{
    public int ID { get; set; }
    public string Brand { get; set; } = "";
    public decimal Price { get; set; }
    public DateTime Date { get; set; }
}
// the context has: public DbSet<Bag> Bags { get; set; }

// 1. Set price to 2000 for year 2022
foreach (var b in db.Bags.Where(b => b.Date.Year == 2022))
    b.Price = 2000;
db.SaveChanges();

// 2. Delete year 1981
db.Bags.RemoveRange(db.Bags.Where(b => b.Date.Year == 1981));
db.SaveChanges();

// 3. Brands with price over 500
var brands = db.Bags.Where(b => b.Price > 500).Select(b => b.Brand).ToList();
foreach (var x in brands) Console.WriteLine(x);
```
