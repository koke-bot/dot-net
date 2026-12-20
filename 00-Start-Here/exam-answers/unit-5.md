# Unit 5 (Databases): exam answers only

No concepts here, only **what to write**. Every Unit 5 question from 2078–2082 plus the model paper, with the answer ready to reproduce. For explanations, see [Unit 5 notes](../../Unit-5-Databases/7-hands-on-notes.md).

---

## How to score from this unit

Unit 5 appears **every year**: about 5–12 marks a paper, 10+ in 2081 and 2082 (the long question A3).

**The trick:** the examiners repeat **the same two programs** with new table names (BOOK, MOVIE, FACULTY, BAG, Employee). Learn:

1. **Template A: one ADO.NET program** (SELECT with WHERE, INSERT, fetch one value)
2. **Template B: one EF Core program** (model + DbContext + Add / Where / Remove / SaveChanges)
3. **Four short theory answers:** ADO.NET components, the DataAdapter's role, ORM (why + tasks), ADO.NET vs EF table

Then, in the exam, **rename the table and columns** and write.

**Marks come from:** `using` lines, connection string, `Open()` / `Close()`, **parameters** (`@price`), the loop that prints rows, and a comment on each key line. Add the expected output at the end.

**MySQL is allowed:** no question names a database. If you use MySQL, write `using MySql.Data.MySqlClient;` and `MySql…` everywhere, and **never mix** `Sql…` with `MySql…`.

---

## Template A: ADO.NET (learn this one by heart)

```csharp
using System;
using Microsoft.Data.SqlClient;

class Program
{
    static string cs = "Server=.;Database=College;Trusted_Connection=True;TrustServerCertificate=True;";

    static void Main()
    {
        SqlConnection con = new SqlConnection(cs);
        con.Open();                                                       // 1. open

        // ---- READ with a condition ----
        SqlCommand cmd = new SqlCommand("SELECT * FROM TABLE WHERE COLUMN > @value", con);   // 2. command
        cmd.Parameters.AddWithValue("@value", 1000);                      //    parameter (prevents SQL injection)
        SqlDataReader dr = cmd.ExecuteReader();                           // 3. execute
        while (dr.Read())                                                 // 4. read row by row
        {
            Console.WriteLine(dr["COL1"] + " " + dr["COL2"]);
        }
        dr.Close();

        // ---- INSERT ----
        SqlCommand ins = new SqlCommand("INSERT INTO TABLE (COL1, COL2) VALUES (@a, @b)", con);
        ins.Parameters.AddWithValue("@a", "value1");
        ins.Parameters.AddWithValue("@b", 100);
        int rows = ins.ExecuteNonQuery();                                 // returns the number of rows inserted
        Console.WriteLine(rows + " row(s) inserted");

        // ---- FETCH ONE VALUE ----
        SqlCommand one = new SqlCommand("SELECT COL2 FROM TABLE WHERE COL1 = @a", con);
        one.Parameters.AddWithValue("@a", "value1");
        object result = one.ExecuteScalar();                              // first column of the first row
        Console.WriteLine("Value: " + result);

        con.Close();                                                      // 5. close
    }
}
```

**Remember:** `ExecuteReader` = many rows · `ExecuteNonQuery` = INSERT/UPDATE/DELETE · `ExecuteScalar` = one value.

---

## Template B: EF Core (learn this one by heart)

```csharp
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;

// 1. DATA MODEL: one class = one table, one property = one column
public class Item
{
    public int Id { get; set; }                          // primary key ("Id" or "<Class>Id" is found automatically)
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
}

// 2. DATA CONTEXT: the session with the database
public class AppDbContext : DbContext
{
    public DbSet<Item> Items { get; set; }               // one DbSet = one table

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlServer("Server=.;Database=Shop;Trusted_Connection=True;TrustServerCertificate=True;");
    }
}

// 3. OPERATIONS
class Program
{
    static void Main()
    {
        using (AppDbContext db = new AppDbContext())
        {
            // INSERT
            Item it = new Item();
            it.Name = "Pen";
            it.Price = 50;
            db.Items.Add(it);
            db.SaveChanges();

            // UPDATE many (by condition)
            List<Item> cheap = db.Items.Where(i => i.Price < 100).ToList();
            foreach (Item i in cheap)
            {
                i.Price = 100;
            }
            db.SaveChanges();

            // DELETE many (by condition)
            List<Item> old = db.Items.Where(i => i.Name == "Old").ToList();
            db.Items.RemoveRange(old);
            db.SaveChanges();

            // SHOW with a condition
            List<Item> costly = db.Items.Where(i => i.Price > 500).ToList();
            foreach (Item i in costly)
            {
                Console.WriteLine(i.Name + " " + i.Price);
            }
        }
    }
}
```

**Remember:** change objects → `SaveChanges()`. Nothing reaches the database until `SaveChanges()`.
**MySQL version:** `options.UseMySQL("Server=localhost;Database=Shop;User=root;Password=1234;");` (package `MySql.EntityFrameworkCore`).
**Setup line** (add it to any long answer): *Install `Microsoft.EntityFrameworkCore.SqlServer`, create the model and DbContext, then run `dotnet ef migrations add Init` and `dotnet ef database update` to create the table.*

---

## The past questions, with answers

### 2082 A3 (long, 10 marks): *Why is ORM needed? Explain the ADO.NET components. Write a function to fetch books with price over 1000 from BOOK(ID, NAME, PRICE).*

**(a) Why ORM is needed (3 marks)**

> *An ORM (Object-Relational Mapper) maps database tables to classes and rows to objects, so developers work with objects and LINQ instead of writing SQL. Entity Framework Core is the ORM for .NET.*

It's needed because:
1. **Object-relational mismatch:** C# works with objects, databases with tables; without an ORM, every query needs manual conversion (`dr["NAME"]` → object)
2. **Less code:** no SQL strings, no manual mapping
3. **Compile-time checking:** LINQ errors are caught by the compiler, SQL typos only at run time
4. **Security:** queries are parameterised automatically (no SQL injection)
5. **Change tracking + `SaveChanges()`**, plus **migrations** for the schema
6. **Database independence:** change the provider in one line

**(b) ADO.NET components (3 marks)**

| Component | Role |
|---|---|
| `SqlConnection` | opens/closes the link to the database using a connection string |
| `SqlCommand` | holds a SQL statement + parameters and executes it (`ExecuteReader`, `ExecuteNonQuery`, `ExecuteScalar`) |
| `SqlDataReader` | reads rows **forward-only, read-only**, connection open (connected model) |
| `SqlDataAdapter` | bridge between the database and a DataSet: `Fill()` loads, `Update()` saves (disconnected) |
| `DataSet` | an in-memory copy of tables; works without a connection |

```
Connection → Command → ExecuteReader → DataReader          (connected)
Connection → DataAdapter.Fill → DataSet → Update            (disconnected)
```

**(c) Function (4 marks)**

```csharp
using Microsoft.Data.SqlClient;

public static void GetCostlyBooks()
{
    string cs = "Server=.;Database=Library;Trusted_Connection=True;TrustServerCertificate=True;";
    SqlConnection con = new SqlConnection(cs);
    con.Open();

    SqlCommand cmd = new SqlCommand("SELECT ID, NAME, PRICE FROM BOOK WHERE PRICE > @price", con);
    cmd.Parameters.AddWithValue("@price", 1000);

    SqlDataReader dr = cmd.ExecuteReader();
    while (dr.Read())
    {
        Console.WriteLine(dr["ID"] + "  " + dr["NAME"] + "  " + dr["PRICE"]);
    }

    dr.Close();
    con.Close();
}
```
Output (example): `2  C# in Depth  1500`

---

### 2081 A3 (long, 10 marks): *Advantages of EF over ADO.NET. Database IOST, table FACULTY(Course_Name, CourseID, No_of_Semester, fee): insert records, then show the fee of CSIT.*

**(a) Advantages of EF over ADO.NET (4 marks)**

| ADO.NET | Entity Framework Core |
|---|---|
| SQL written by hand as strings | LINQ in C#; EF generates the SQL |
| rows copied into objects by hand (`dr["fee"]`) | rows become objects automatically |
| more repeated code | less code, faster development |
| SQL typos found at run time | LINQ checked by the compiler |
| parameters added by hand | parameterised automatically |
| schema changed by hand | **migrations** from the classes |
| no change tracking | tracks changes; one `SaveChanges()` |
| tied to one database's SQL | switch the provider with one line |

(ADO.NET is still faster and gives full control.)

**(b) Program (6 marks)**

```csharp
using System;
using Microsoft.Data.SqlClient;

class Program
{
    static void Main()
    {
        string cs = "Server=.;Database=IOST;Trusted_Connection=True;TrustServerCertificate=True;";
        SqlConnection con = new SqlConnection(cs);
        con.Open();

        // insert records
        SqlCommand ins = new SqlCommand(
            "INSERT INTO FACULTY (Course_Name, CourseID, No_of_Semester, fee) VALUES (@name, @id, @sem, @fee)", con);
        ins.Parameters.AddWithValue("@name", "CSIT");
        ins.Parameters.AddWithValue("@id", 1);
        ins.Parameters.AddWithValue("@sem", 8);
        ins.Parameters.AddWithValue("@fee", 500000);
        int rows = ins.ExecuteNonQuery();
        Console.WriteLine(rows + " record inserted");

        // show the fee of CSIT
        SqlCommand sel = new SqlCommand("SELECT fee FROM FACULTY WHERE Course_Name = @name", con);
        sel.Parameters.AddWithValue("@name", "CSIT");
        object fee = sel.ExecuteScalar();
        Console.WriteLine("Fee of CSIT: " + fee);

        con.Close();
    }
}
```
Output: `1 record inserted` / `Fee of CSIT: 500000`

(To insert several records, repeat the insert block with new values, or call it in a loop.)

---

### 2080 A1 (part, about 5 marks): *Using EF Core on BAG(ID, Brand, Price, Date): set price 2000 for bags of 2022, delete bags of 1981, show brands with price over 500.*

```csharp
using Microsoft.EntityFrameworkCore;

public class Bag
{
    public int ID { get; set; }
    public string Brand { get; set; } = "";
    public decimal Price { get; set; }
    public DateTime Date { get; set; }
}

public class AppDbContext : DbContext
{
    public DbSet<Bag> Bags { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlServer("Server=.;Database=Shop;Trusted_Connection=True;TrustServerCertificate=True;");
    }
}

public static void ManageBags()
{
    using (AppDbContext db = new AppDbContext())
    {
        // (i) set price 2000 for bags of 2022
        List<Bag> bags2022 = db.Bags.Where(b => b.Date.Year == 2022).ToList();
        foreach (Bag b in bags2022)
        {
            b.Price = 2000;
        }

        // (ii) delete bags of 1981
        List<Bag> bags1981 = db.Bags.Where(b => b.Date.Year == 1981).ToList();
        db.Bags.RemoveRange(bags1981);

        db.SaveChanges();                                  // runs all the UPDATEs and DELETEs

        // (iii) show brands with price over 500
        List<string> brands = db.Bags.Where(b => b.Price > 500).Select(b => b.Brand).ToList();
        foreach (string brand in brands)
        {
            Console.WriteLine(brand);
        }
    }
}
```

---

### 2078 A3 (part, about 5 marks): *EF method to insert (3, "John", 12000) into Employee.*

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

public class Employee
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]   // we supply the Id (3) ourselves
    public int EmployeeId { get; set; }
    public string Name { get; set; } = "";
    public decimal Salary { get; set; }
}

public class AppDbContext : DbContext
{
    public DbSet<Employee> Employees { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlServer("Server=.;Database=Company;Trusted_Connection=True;TrustServerCertificate=True;");
    }
}

public static void InsertEmployee()
{
    using (AppDbContext db = new AppDbContext())
    {
        Employee e = new Employee();
        e.EmployeeId = 3;
        e.Name = "John";
        e.Salary = 12000;
        db.Employees.Add(e);
        db.SaveChanges();                                  // INSERT INTO Employees ...
        Console.WriteLine("Employee inserted");
    }
}
```

---

### 2079 B7 (short, 5 marks): *ADO.NET app to read MOVIE(id, name, genre) where genre is "comedy".*

```csharp
using Microsoft.Data.SqlClient;

string cs = "Server=.;Database=Cinema;Trusted_Connection=True;TrustServerCertificate=True;";
SqlConnection con = new SqlConnection(cs);
con.Open();

SqlCommand cmd = new SqlCommand("SELECT id, name, genre FROM MOVIE WHERE genre = @genre", con);
cmd.Parameters.AddWithValue("@genre", "comedy");

SqlDataReader dr = cmd.ExecuteReader();
while (dr.Read())
{
    Console.WriteLine(dr["id"] + "  " + dr["name"] + "  " + dr["genre"]);
}

dr.Close();
con.Close();
```
Add one line: *the parameter `@genre` keeps the value as data, preventing SQL injection.*

---

### Model B8 (short, 5 marks): *Connection, Command, DataReader and DataAdapter: how they work together.*

Write the **components table** from 2082 A3 (b), then:

> *The Connection opens the database. A Command runs a SQL statement on that connection. For fast reading, `ExecuteReader()` returns a DataReader that reads rows one by one while the connection is open (connected). Alternatively, a DataAdapter uses its SelectCommand to `Fill()` a DataSet and closes the connection; the data is used offline and `Update()` writes changes back (disconnected).*

```
Connected:     SqlConnection → SqlCommand → ExecuteReader() → SqlDataReader → Close
Disconnected:  SqlConnection → SqlDataAdapter → Fill() → DataSet → Update()
```

| Connected (DataReader) | Disconnected (DataAdapter + DataSet) |
|---|---|
| connection open while reading | open only during Fill/Update |
| forward-only, read-only | any row, editable |
| fast, little memory | all rows in memory |

---

### 2080 B6 (part, about 2–3 marks): *Role of the adapter class in ADO.NET.*

> *The DataAdapter acts as a bridge between the database and a DataSet. Its `Fill()` method opens the connection, runs the SELECT command, loads the result into the DataSet and closes the connection, so the data can be used offline. Its `Update()` method sends the changes made in the DataSet (added, modified, deleted rows) back to the database. It enables ADO.NET's disconnected model.*

```csharp
SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Students", con);
DataSet ds = new DataSet();
da.Fill(ds, "Students");
foreach (DataRow row in ds.Tables["Students"].Rows)
{
    Console.WriteLine(row["Name"]);
}
```
```
Database ──Fill()──► DataSet (in memory) ──Update()──► Database
```

---

### 2081 B11 (part, about 2–3 marks): *Tasks of an ORM.*

> *An ORM maps tables to classes and rows to objects.*

Tasks:
1. **Mapping:** tables ↔ classes, rows ↔ objects, columns ↔ properties
2. **Query generation:** converts LINQ to SQL
3. **CRUD:** `Add`, `Remove`, update + `SaveChanges()`
4. **Change tracking:** saves only what changed
5. **Relationships:** foreign keys as navigation properties
6. **Migrations:** creates and updates the schema from the classes
7. **Security:** parameterised queries

---

### 2078 B8 (part, about 2–3 marks): *Data model and data context.*

> *A **data model** (entity) is a C# class whose properties map to the columns of a table; each object represents one row.*
>
> *A **data context** (`DbContext`) represents a session with the database. It contains a `DbSet<T>` for each table, is used to query and save data, and tracks changes until `SaveChanges()` is called.*

```csharp
public class Student                        // data model
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}

public class AppDbContext : DbContext       // data context
{
    public DbSet<Student> Students { get; set; }
}
```

---

## If they ask something new: the rename recipe

| They ask | Use | Change |
|---|---|---|
| "read X where …" in **ADO.NET** | Template A, READ block | table, columns, condition |
| "insert into X" in **ADO.NET** | Template A, INSERT block | columns, values |
| "show one value / count" | Template A, FETCH ONE block | the SELECT |
| "update / delete in ADO.NET" | INSERT block with `UPDATE … SET … WHERE …` or `DELETE FROM … WHERE …` + `ExecuteNonQuery()` | the SQL |
| anything "using **EF** / Entity Framework" | Template B | class name, properties, `Where` conditions |
| "why ORM / tasks of ORM / EF vs ADO.NET" | the lists and table above | nothing |

**ADO.NET update and delete**, for completeness:
```csharp
SqlCommand up = new SqlCommand("UPDATE BOOK SET PRICE = @p WHERE ID = @id", con);
up.Parameters.AddWithValue("@p", 900);
up.Parameters.AddWithValue("@id", 2);
up.ExecuteNonQuery();

SqlCommand del = new SqlCommand("DELETE FROM BOOK WHERE ID = @id", con);
del.Parameters.AddWithValue("@id", 5);
del.ExecuteNonQuery();
```

---

## Last-minute card

- **ADO.NET 5 steps:** connection → `Open()` → command + **parameters** → execute → read → `Close()`
- **Execute:** Reader = rows · NonQuery = insert/update/delete (row count) · Scalar = one value
- **Reader:** forward-only, read-only, connected. **Adapter:** `Fill()` / `Update()`, DataSet, disconnected
- **EF Core:** model class + `DbContext` with `DbSet<T>` + `UseSqlServer(...)` → `Add` / `Where` / `RemoveRange` → **`SaveChanges()`**
- **ORM:** tables ↔ classes, rows ↔ objects; LINQ → SQL; change tracking; migrations; no SQL injection
- **Own Id given?** `[Key]` + `[DatabaseGenerated(DatabaseGeneratedOption.None)]`
- **Always:** parameters (`@x`), `Close()`, a comment per key line, the expected output
