# Unit 5: hands-on notes (databases, step by step)

Unit 4 ended with `StudentService` keeping students in a `List<Student>` inside a singleton. That list is lost when the app restarts. This unit moves the same Student data into a real database, first with **ADO.NET** (you write the SQL, like PDO) and then with **EF Core** (an ORM, like Eloquent). Nothing here is built in `learning/` yet, so every topic is marked ⏳. The full theory is in [1-guide.md](1-guide.md); this file explains it with your Student app and gives questions at the end of each topic.

Every paper since 2078 has a database program. Learn **one ADO.NET program** and **one EF Core program** well, then change only the table and column names.

**Marks:** ✅ must know · 👍 should know · 🙂 good to know · ⏭️ beyond the exam.

**About the code:** exam answers use **SQL Server** (`SqlConnection`, `UseSqlServer`), as the course does. There is no SQL Server on this machine, so each SQL Server snippet was compiled but not run (marked with an HTML comment). The same code was run against **SQLite** (same classes with a `Sqlite` prefix, same EF Core API), and the outputs shown come from those runs.

## Contents

0. [From a list to a database](#0-from-a-list-to-a-database)
1. [ADO.NET components; connected vs disconnected](#1-adonet-components-connected-vs-disconnected-) ✅
2. [ADO.NET: read with a condition](#2-adonet-read-with-a-condition-) ✅
3. [ADO.NET: insert and retrieve, with parameters](#3-adonet-insert-and-retrieve-with-parameters-) ✅
4. [ORM and Entity Framework Core](#4-orm-and-entity-framework-core-) ✅
5. [Data model and DbContext](#5-data-model-and-dbcontext-) 👍
6. [Adding EF Core to a project (packages, connection string, scoped, migrations)](#6-adding-ef-core-to-a-project-) ✅
7. [EF Core CRUD](#7-ef-core-crud-) ✅
8. [EF Core queries with conditions (LINQ)](#8-ef-core-queries-with-conditions-linq-) ✅
9. [ADO.NET vs EF Core](#9-adonet-vs-ef-core-) ✅
10. [Past questions, year by year](#10-past-questions-year-by-year)

---

## 0. From a list to a database

| Storage | Lives for | Where you saw it |
|---|---|---|
| Controller field | one request | Unit 4, first try: edits vanished |
| Singleton `StudentService` with a `List<Student>` | until the app stops | Unit 4, final app |
| **Database table `Students`** | **permanently** | this unit |

Two ways to talk to the database from C#:

| | ADO.NET | EF Core |
|---|---|---|
| You write | SQL strings | C# (LINQ) |
| You get back | rows (`dr["Name"]`) | `Student` objects |
| PHP/Laravel twin | **PDO** (`prepare`, `bindValue`, `fetch`) | **Eloquent** + migrations |

The table used throughout (same shape as your `Student {Id, Name, Age}`):

```sql
CREATE TABLE Students (
    Id   INT IDENTITY(1,1) PRIMARY KEY,   -- IDENTITY = auto-increment in SQL Server
    Name NVARCHAR(50) NOT NULL,
    Age  INT NOT NULL
);
```

---

## 1. ADO.NET components; connected vs disconnected ⏳

> **Exam:** ✅ Model B8, 2080 B6 (role of the adapter), and part of 2082 A3. Learn the five classes, what each does, the three Execute methods, and the connected vs disconnected table.

### Concepts

#### What ADO.NET is

ADO.NET is the set of .NET classes for connecting to a database, sending SQL and reading the results. Each database has a **provider** with its own class names:

| Provider | Package / namespace | Connection class |
|---|---|---|
| SQL Server (course) | `Microsoft.Data.SqlClient` (older books: `System.Data.SqlClient`) | `SqlConnection` |
| SQLite (used for testing here) | `Microsoft.Data.Sqlite` | `SqliteConnection` |
| MySQL (third-party) | `MySql.Data` | `MySqlConnection` |

The names change by prefix only; the steps are the same. **PHP twin:** PDO, where `new PDO($dsn)` works for every database.

**Definition to write:** *ADO.NET is a data access technology in .NET that provides classes such as Connection, Command, DataReader, DataAdapter and DataSet to connect to a data source, execute commands and retrieve or update data.*

#### The five components

| Component | Role | Laravel/PHP twin |
|---|---|---|
| `SqlConnection` | Opens and closes the link to one database, using a connection string | `new PDO($dsn, $user, $pass)` |
| `SqlCommand` | Holds one SQL statement (or stored procedure) and its parameters, and runs it | `$pdo->prepare($sql)` + `bindValue` |
| `SqlDataReader` | Reads the result **row by row, forward-only, read-only**, while the connection stays open | `while ($row = $stmt->fetch())` |
| `SqlDataAdapter` | Bridge between the database and a `DataSet`: `Fill()` loads, `Update()` saves changes back | no real twin |
| `DataSet` / `DataTable` | In-memory copy of tables. Works with **no** open connection. Tracks which rows were added, changed or deleted | `fetchAll()` into an array (but an array can't save itself back) |

A `DataSet` holds one or more `DataTable`s (and the relations between them). A `DataTable` holds `DataRow`s.

#### The three Execute methods of a command

| Method | Use for | Returns | PDO twin |
|---|---|---|---|
| `ExecuteReader()` | `SELECT` returning rows | a `SqlDataReader` | `execute()` then `fetch()` |
| `ExecuteNonQuery()` | `INSERT`, `UPDATE`, `DELETE`, `CREATE` | `int`: rows affected | `execute()` then `rowCount()` |
| `ExecuteScalar()` | one value (`COUNT(*)`, one fee, one age) | `object`: first column of first row, or `null` if no row | `fetchColumn()` |

Seen in the SQLite run: a `DELETE ... WHERE Id = 999` (no such row) made `ExecuteNonQuery()` return `0`, not an error.

#### How they work together

```
CONNECTED (DataReader)
  App ─► SqlConnection.Open() ─► SqlCommand.ExecuteReader() ─► SqlDataReader
                                                                 │  Read() → row 1
                                                                 │  Read() → row 2  (connection open all this time)
  App ◄──────────────────────────── close (end of using) ◄──────┘

DISCONNECTED (DataAdapter + DataSet)
  adapter.Fill(ds)   : opens connection → SELECT → copies rows into DataSet → closes connection
  ... app edits/adds/deletes rows in the DataSet, no connection ...
  adapter.Update(ds) : opens connection → INSERT/UPDATE/DELETE for each changed row → closes
```

#### Role of the DataAdapter (2080 B6)

The adapter has four commands: `SelectCommand`, `InsertCommand`, `UpdateCommand`, `DeleteCommand`.

- `Fill(dataSet, "Students")` runs the `SelectCommand` and copies the rows into a `DataTable`. If the connection was closed, `Fill` **opens it and closes it again** itself.
- `Update(dataSet, "Students")` looks at each row's `RowState` and runs the matching command: `Added` → INSERT, `Modified` → UPDATE, `Deleted` → DELETE.
- `SqlCommandBuilder` can generate the INSERT/UPDATE/DELETE commands from the SELECT (the table needs a primary key).

```csharp
// long form, SQL Server
using System;
using System.Data;
using Microsoft.Data.SqlClient;

string cs = "Server=.;Database=College;Trusted_Connection=True;TrustServerCertificate=True";

using (SqlConnection con = new SqlConnection(cs))
{
    SqlDataAdapter da = new SqlDataAdapter("SELECT Id, Name, Age FROM Students", con);
    SqlCommandBuilder cb = new SqlCommandBuilder(da);    // builds INSERT/UPDATE/DELETE for us
    DataSet ds = new DataSet();

    da.Fill(ds, "Students");                             // opens, SELECTs, closes

    foreach (DataRow row in ds.Tables["Students"].Rows)  // edit offline
    {
        row["Age"] = Convert.ToInt32(row["Age"]) + 1;
    }

    da.Update(ds, "Students");                           // opens, sends UPDATEs, closes
}
```
<!-- not run: needs SQL Server. The same steps were run on SQLite with System.Data.SQLite's SQLiteDataAdapter/SQLiteCommandBuilder (Microsoft.Data.Sqlite has no adapter). -->

What the SQLite run printed (4 rows, then: edit row 2, add one row, delete row 1):

```
before Fill: Closed
Fill returned 4, state after Fill: Closed
states: Deleted Modified Added
Update sent 3 change(s), state after Update: Closed
```

So the connection really is closed before and after; the DataSet remembered each change until `Update`.

#### Connected vs disconnected

| | Connected (`DataReader`) | Disconnected (`DataAdapter` + `DataSet`) |
|---|---|---|
| Connection | open while reading | open only during `Fill` and `Update` |
| Direction | forward-only | any row, any order |
| Editing | read-only | add, edit, delete rows in memory, then `Update` |
| Memory | one row at a time, low | whole result in memory |
| Speed | fastest | slower |
| Use when | showing a list once, a report, a large export | editing a grid, working offline, caching a small table |

**Analogy:** the DataReader is a phone call: you hear the data line by line and must stay on the line. The DataSet is a downloaded copy: you hang up, work on the copy, then call back once to send your changes.

### Questions on this topic

**Quick checks**

1. Which class actually holds the SQL text?
<details><summary>Answer</summary>`SqlCommand` (its `CommandText`). The connection only knows where the database is.</details>

2. Which Execute method for `SELECT COUNT(*) FROM Students`? What type does it return?
<details><summary>Answer</summary>`ExecuteScalar()`. It returns `object`, so convert it: `Convert.ToInt32(cmd.ExecuteScalar())`.</details>

3. Can a `SqlDataReader` go back to the previous row?
<details><summary>Answer</summary>No. It is forward-only and read-only. Use a `DataTable` if you need to move around.</details>

4. You call `adapter.Fill(ds)` without calling `con.Open()`. Error?
<details><summary>Answer</summary>No. `Fill` opens the connection itself and closes it afterwards (if it was closed before).</details>

5. How does `Update()` know which SQL to send for each row?
<details><summary>Answer</summary>From each row's `RowState`: `Added` → INSERT, `Modified` → UPDATE, `Deleted` → DELETE. Unchanged rows send nothing.</details>

**Exam-style**

- **Model B8 (5 marks):** Explain Connection, Command, DataReader and DataAdapter, and how they work together.
<details><summary>Model answer</summary>

ADO.NET is the .NET data access technology. Its main components are:

1. **Connection (`SqlConnection`)**: opens a link to the database using a connection string (server, database, login). `Open()` and `Close()`.
2. **Command (`SqlCommand`)**: holds a SQL statement or stored procedure and its parameters, and runs it on a connection. `ExecuteReader()` for SELECT, `ExecuteNonQuery()` for INSERT/UPDATE/DELETE, `ExecuteScalar()` for a single value.
3. **DataReader (`SqlDataReader`)**: returned by `ExecuteReader()`. Reads rows one at a time, forward-only and read-only, while the connection stays open. Fast and light.
4. **DataAdapter (`SqlDataAdapter`)**: bridge between the database and a `DataSet`. `Fill()` opens the connection, runs the SELECT, copies rows into the DataSet and closes the connection. `Update()` sends changes back using its Insert, Update and Delete commands.

**How they work together:**

```
Connected:    Connection ─► Command ─► DataReader ─► application (row by row)
Disconnected: Connection ─► DataAdapter ─Fill()─► DataSet ─► application
              application edits DataSet ─► DataAdapter.Update() ─► database
```

```csharp
using (SqlConnection con = new SqlConnection(cs))
{
    SqlCommand cmd = new SqlCommand("SELECT Name FROM Students", con);
    con.Open();
    SqlDataReader dr = cmd.ExecuteReader();
    while (dr.Read())
    {
        Console.WriteLine(dr["Name"]);
    }
}
```
</details>

- **2080 B6 (part, about 3 marks):** What is the role of the adapter class in ADO.NET?
<details><summary>Model answer</summary>

`SqlDataAdapter` is the bridge between a database and a `DataSet` in the **disconnected** model.

- It holds four commands: `SelectCommand`, `InsertCommand`, `UpdateCommand`, `DeleteCommand`.
- `Fill(ds)`: opens the connection, runs the SELECT, loads the rows into a `DataTable` in the `DataSet`, and closes the connection.
- The application works on the DataSet offline; each row records its state (Added, Modified, Deleted).
- `Update(ds)`: opens the connection and runs INSERT, UPDATE or DELETE for each changed row, then closes it.
- `SqlCommandBuilder` can generate the three change commands automatically.

```csharp
SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Students", con);
SqlCommandBuilder cb = new SqlCommandBuilder(da);
DataSet ds = new DataSet();
da.Fill(ds, "Students");
ds.Tables["Students"].Rows[0]["Age"] = 20;
da.Update(ds, "Students");
```

So the adapter keeps the connection open only for a short time, and lets the program edit data without a live connection.
</details>

**Hard**

- A table of 4 students is filled into a DataSet. Then: row 2's Age is changed, a new row is added, and row 1 is deleted. (a) What is each row's `RowState`? (b) What does `Update()` return? (c) What if the database server is down when `Update()` is called?
<details><summary>Answer</summary>

(a) Row 1 `Deleted`, row 2 `Modified`, rows 3 and 4 `Unchanged`, new row `Added`. (b) `3`: one DELETE, one UPDATE, one INSERT (seen in the SQLite run). (c) The edits themselves worked, because the DataSet is offline. `Update()` throws an exception when it tries to open the connection. The rows keep their states, so the program can retry later. This is the point of the disconnected model.
</details>

- For each, choose DataReader or DataSet and say why: (a) print 1 million log rows to a file, (b) a desktop form where a clerk edits a 50-row price list and saves once, (c) a dropdown of 10 departments loaded at app start and reused.
<details><summary>Answer</summary>

(a) **DataReader**: one row in memory at a time, fastest, no editing needed. A DataSet would hold a million rows in memory. (b) **DataSet + adapter**: edit offline, save all changes with one `Update()`. (c) **DataSet/DataTable**: small, read many times, so keep a disconnected copy instead of querying every time.
</details>

---

## 2. ADO.NET: read with a condition ⏳

> **Exam:** ✅ 2079 B7 (MOVIE, genre "comedy"), 2082 A3 (BOOK, price over 1000). Learn the 6-step skeleton by heart; only the SQL and column names change.

### Concepts

#### The six steps

| Step | Code | PDO twin |
|---|---|---|
| 1. Connection | `new SqlConnection(cs)` | `new PDO($dsn)` |
| 2. Command | `new SqlCommand(sql, con)` | `$pdo->prepare($sql)` |
| 3. Parameter | `cmd.Parameters.AddWithValue("@age", 18)` | `$stmt->bindValue(':age', 18)` |
| 4. Open | `con.Open()` | (PDO connects in the constructor) |
| 5. Execute | `cmd.ExecuteReader()` | `$stmt->execute()` |
| 6. Read | `while (dr.Read()) { ... dr["Name"] ... }` | `while ($row = $stmt->fetch()) { $row['name'] }` |

Closing is done by `using`: when the block ends, the reader, command and connection are disposed (closed) even if an exception happened. **Laravel twin:** PHP closes the PDO connection at the end of the script for you; in C# you must say so with `using`.

#### Long form: students older than 18

```csharp
using System;
using Microsoft.Data.SqlClient;

public static void ShowAdults()
{
    string cs = "Server=.;Database=College;Trusted_Connection=True;TrustServerCertificate=True";

    using (SqlConnection con = new SqlConnection(cs))                                        // 1
    {
        using (SqlCommand cmd = new SqlCommand("SELECT Id, Name, Age FROM Students WHERE Age > @age", con))  // 2
        {
            cmd.Parameters.AddWithValue("@age", 18);                                         // 3
            con.Open();                                                                      // 4
            using (SqlDataReader dr = cmd.ExecuteReader())                                   // 5
            {
                while (dr.Read())                                                            // 6
                {
                    Console.WriteLine(dr["Id"] + " " + dr["Name"] + " " + dr["Age"]);
                }
            }
        }
    }
}
```
<!-- not run: needs SQL Server; compiled. The SQLite twin (SqliteConnection/SqliteCommand/SqliteDataReader) was run. -->

**Trace** (SQLite run, table Ram 19, Sita 17, Hari 20):

```
before Open: Closed
after Open: Open
1 Ram 19          ← Read() returned true, row 1
3 Hari 20         ← Read() returned true, row 2   (Sita 17 filtered out by WHERE)
                  ← Read() returned false, loop ends
inside using, after reader: Open    ← the connection closes only when its using block ends
```

#### Reading a column: three ways

| Code | Gives | Note |
|---|---|---|
| `dr["Name"]` | `object` | by column name; fine for printing |
| `dr.GetString(1)` | `string` | by column **position** (0-based), typed |
| `Convert.ToInt32(dr["Age"])` | `int` | name + convert; safe and readable |

`dr.Read()` must be called **before** the first column read: the reader starts *before* row 1.

#### Stored procedure (👍, listed in the syllabus angles)

```csharp
using (SqlCommand cmd = new SqlCommand("GetStudentsOlderThan", con))
{
    cmd.CommandType = CommandType.StoredProcedure;    // System.Data
    cmd.Parameters.AddWithValue("@age", 18);
    con.Open();
    using (SqlDataReader dr = cmd.ExecuteReader())
    {
        while (dr.Read()) Console.WriteLine(dr["Name"]);
    }
}
```
<!-- not run: needs SQL Server and the procedure; compiled. -->

Only two differences: the command text is the procedure name, and `CommandType.StoredProcedure`.

#### Shorter syntax

| Long form | Short form (C# 8+) |
|---|---|
| `using (SqlConnection con = new SqlConnection(cs)) { ... }` | `using SqlConnection con = new SqlConnection(cs);` (disposed at the end of the method) |
| `SqlConnection con = new SqlConnection(cs);` | `var con = new SqlConnection(cs);` |
| `dr["Id"] + " " + dr["Name"]` | `$"{dr["Id"]} {dr["Name"]}"` |

```csharp
using var con = new SqlConnection(cs);
using var cmd = new SqlCommand("SELECT Id, Name, Age FROM Students WHERE Age > @age", con);
cmd.Parameters.AddWithValue("@age", 18);
con.Open();
using var dr = cmd.ExecuteReader();
while (dr.Read()) Console.WriteLine($"{dr["Id"]} {dr["Name"]} {dr["Age"]}");
```
<!-- not run: needs SQL Server; compiled. -->

### Questions on this topic

**Quick checks**

1. What does `dr.Read()` return, and when does the loop stop?
<details><summary>Answer</summary>`bool`: `true` and moves to the next row if there is one; `false` when there are no more rows, which ends the `while`.</details>

2. Which step does `using` replace?
<details><summary>Answer</summary>Closing: `dr.Close()`, `con.Close()`. Dispose runs even if an exception is thrown.</details>

3. What two lines change for a stored procedure?
<details><summary>Answer</summary>The command text becomes the procedure name, and `cmd.CommandType = CommandType.StoredProcedure;`.</details>

**Exam-style**

- **2079 B7 (5 marks):** Write an ADO.NET program to read all records from `MOVIE(id, name, genre)` where the genre is "comedy".
<details><summary>Model answer</summary>

```csharp
using System;
using Microsoft.Data.SqlClient;

class Program
{
    static void Main()
    {
        string cs = "Server=.;Database=MovieDb;Trusted_Connection=True;TrustServerCertificate=True";
        string sql = "SELECT id, name, genre FROM MOVIE WHERE genre = @genre";

        using (SqlConnection con = new SqlConnection(cs))
        {
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@genre", "comedy");
                con.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    Console.WriteLine("ID  Name  Genre");
                    while (dr.Read())
                    {
                        Console.WriteLine(dr["id"] + "  " + dr["name"] + "  " + dr["genre"]);
                    }
                }
            }
        }
    }
}
```
<!-- not run: needs SQL Server; compiled. -->

Explain in 3 lines: `SqlConnection` connects to `MovieDb`; `SqlCommand` holds the SELECT with the parameter `@genre` (prevents SQL injection); `ExecuteReader` returns a `SqlDataReader`, and `Read()` moves through the comedy rows one by one. `using` closes everything.
</details>

- **2082 A3 (10 marks):** Why is an ORM needed? Explain the components of ADO.NET. Write a function to fetch books with price over 1000 from `BOOK(ID, NAME, PRICE)`.
<details><summary>Model answer</summary>

**Why an ORM is needed (3 marks).** C# works with **objects** (classes, properties, lists); a relational database works with **tables, rows and columns**. This gap is the *object-relational mismatch*. Without an ORM the programmer writes SQL by hand, reads each column and copies it into an object, and repeats this for every table. An ORM (such as EF Core):
- maps classes to tables, objects to rows, properties to columns;
- generates SQL from C# (LINQ), parameterised, so it is safe from SQL injection;
- tracks changes and saves them with one `SaveChanges()`;
- manages relationships and migrations (schema changes from code);
- reduces repeated code and lets you change the database provider easily.

**Components of ADO.NET (3 marks).** `SqlConnection` (opens the link), `SqlCommand` (runs SQL: `ExecuteReader`, `ExecuteNonQuery`, `ExecuteScalar`), `SqlDataReader` (connected, forward-only, read-only rows), `SqlDataAdapter` (fills a `DataSet` and updates changes back), `DataSet`/`DataTable` (disconnected in-memory data). Draw the connected and disconnected flows from §1.

**Function (4 marks).**

```csharp
using System;
using System.Data;
using Microsoft.Data.SqlClient;

public static void GetBooks()
{
    string cs = "Server=.;Database=Library;Trusted_Connection=True;TrustServerCertificate=True";

    using (SqlConnection con = new SqlConnection(cs))
    {
        using (SqlCommand cmd = new SqlCommand("SELECT ID, NAME, PRICE FROM BOOK WHERE PRICE > @price", con))
        {
            cmd.Parameters.Add("@price", SqlDbType.Decimal).Value = 1000m;
            con.Open();
            using (SqlDataReader dr = cmd.ExecuteReader())
            {
                while (dr.Read())
                {
                    int id = Convert.ToInt32(dr["ID"]);
                    string name = dr["NAME"].ToString();
                    decimal price = Convert.ToDecimal(dr["PRICE"]);
                    Console.WriteLine(id + "  " + name + "  " + price);
                }
            }
        }
    }
}
```
<!-- not run: needs SQL Server; compiled. -->

`Parameters.Add(name, type).Value = ...` states the SQL type exactly; `AddWithValue("@price", 1000)` is also accepted.
</details>

**Hard**

- Spot the bugs (there are four):

```csharp
string genre = Console.ReadLine();
SqlConnection con = new SqlConnection(cs);
SqlCommand cmd = new SqlCommand("SELECT * FROM MOVIE WHERE genre = '" + genre + "'", con);
SqlDataReader dr = cmd.ExecuteReader();
Console.WriteLine(dr["name"]);
int rows = cmd.ExecuteNonQuery();
```
<details><summary>Answer</summary>

1. Input is joined into the SQL string: SQL injection (§3). Use `@genre` and `Parameters.AddWithValue`.
2. `con.Open()` is missing: `ExecuteReader` throws an `InvalidOperationException` on a closed connection.
3. `dr["name"]` is read before `dr.Read()`: the reader starts before the first row, so this throws. Use `while (dr.Read())`.
4. `ExecuteNonQuery()` on a SELECT doesn't count rows (SQL Server returns -1 for SELECT); and there's no `using`, so nothing is closed. Count with `SELECT COUNT(*)` + `ExecuteScalar()`, and wrap everything in `using`.
</details>

---

## 3. ADO.NET: insert and retrieve, with parameters ⏳

> **Exam:** ✅ 2081 A3. Learn `ExecuteNonQuery` for INSERT, `ExecuteScalar` to fetch one value, and **why parameters matter** (the same answer scores in Unit 8, SQL injection: 2078 A2, 2078 B10, 2079 B5, 2080 B7).

### Concepts

#### Insert: `ExecuteNonQuery`

```csharp
public static void AddStudent(string name, int age)
{
    string sql = "INSERT INTO Students (Name, Age) VALUES (@name, @age)";   // no Id: the database creates it

    using (SqlConnection con = new SqlConnection(cs))
    {
        using (SqlCommand cmd = new SqlCommand(sql, con))
        {
            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@age", age);
            con.Open();
            int rows = cmd.ExecuteNonQuery();        // rows affected
            Console.WriteLine(rows + " row(s) inserted");
        }
    }
}
```
<!-- not run: needs SQL Server; compiled. SQLite twin printed "1 row(s) inserted". -->

This replaces `students.Add(student)` and the `++Counter` from your Unit 4 `StudentService`: the `IDENTITY` column gives the next Id, so two students can never share one (a bug you hit in Unit 4).

#### Retrieve one value: `ExecuteScalar`

```csharp
public static void ShowAge(string name)
{
    using (SqlConnection con = new SqlConnection(cs))
    {
        using (SqlCommand cmd = new SqlCommand("SELECT Age FROM Students WHERE Name = @name", con))
        {
            cmd.Parameters.AddWithValue("@name", name);
            con.Open();
            object result = cmd.ExecuteScalar();      // first column of first row, or null
            if (result != null)
                Console.WriteLine(name + " is " + result);
            else
                Console.WriteLine(name + " not found");
        }
    }
}
```
<!-- not run: needs SQL Server; compiled. SQLite twin printed "Gita's age: 18". -->

#### Parameterised queries and SQL injection

**Definition to write:** *A parameterised query keeps the SQL text fixed and sends user input separately as parameter values, so the input is always treated as data and never as SQL code.*

What happened in the SQLite run with 4 students and the input `x' OR '1'='1`:

```csharp
// joined (unsafe)
"SELECT COUNT(*) FROM Students WHERE Name = '" + input + "'"
// becomes: ... WHERE Name = 'x' OR '1'='1'   → condition always true
```

| Query | Result |
|---|---|
| joined string | `4` (every row: injection worked) |
| `WHERE Name = @name` + parameter | `0` (no student is literally called `x' OR '1'='1`) |

| | C# | PHP |
|---|---|---|
| Unsafe | `"... WHERE Name = '" + name + "'"` | `"... WHERE name = '$name'"` |
| Safe | `@name` + `cmd.Parameters.AddWithValue("@name", name)` | `:name` + `$stmt->bindValue(':name', $name)` |
| ORM | EF Core LINQ (parameters automatic) | Eloquent `where('name', $name)` |

Two ways to add a parameter:

| Way | Code | Note |
|---|---|---|
| Simple | `cmd.Parameters.AddWithValue("@age", 18);` | type guessed from the C# value |
| Exact type | `cmd.Parameters.Add("@age", SqlDbType.Int).Value = 18;` | you state the SQL type |

Both are fine in the exam.

#### 🙂 Transaction (two commands, all or nothing)

```csharp
con.Open();
SqlTransaction tx = con.BeginTransaction();
try
{
    SqlCommand c1 = new SqlCommand("UPDATE ...", con, tx);
    SqlCommand c2 = new SqlCommand("UPDATE ...", con, tx);
    c1.ExecuteNonQuery();
    c2.ExecuteNonQuery();
    tx.Commit();
}
catch
{
    tx.Rollback();
}
```
<!-- not run: fragment, needs SQL Server. -->

Laravel twin: `DB::transaction(function () { ... })`.

### Questions on this topic

**Quick checks**

1. What does `ExecuteNonQuery()` return after an UPDATE that matches no rows?
<details><summary>Answer</summary>`0`. It is not an error (the SQLite run's `DELETE ... WHERE Id = 999` returned 0).</details>

2. `ExecuteScalar()` on a SELECT that finds no row returns what?
<details><summary>Answer</summary>`null`, so check `if (result != null)` before using it.</details>

3. Why is the `Id` not in the INSERT?
<details><summary>Answer</summary>It's an `IDENTITY` (auto-increment) column; the database generates it. SQL Server refuses an explicit value unless `IDENTITY_INSERT` is on.</details>

4. In one line, why do parameters stop SQL injection?
<details><summary>Answer</summary>The SQL text is fixed before the input arrives; the input is sent as a value, so quotes or `OR '1'='1'` inside it are just characters, not SQL.</details>

**Exam-style**

- **2081 A3 (10 marks):** What are the advantages of Entity Framework over ADO.NET? Database `IOST` has table `FACULTY(Course_Name, CourseID, No_of_Semester, fee)`. Write a program to insert records and then show the fee of CSIT.
<details><summary>Model answer</summary>

**Advantages of EF over ADO.NET (4 marks)**

| ADO.NET | Entity Framework Core |
|---|---|
| SQL written by hand as strings | LINQ in C#; EF generates the SQL |
| Rows copied into objects by hand (`dr["fee"]`) | rows become objects automatically |
| More repeated code | less code, faster development |
| SQL typos found only at run time | LINQ checked by the compiler |
| Parameters must be added by hand | queries are parameterised automatically |
| Schema changed by hand | migrations create/update tables from classes |
| No change tracking | tracks changes; one `SaveChanges()` saves all |
| Tied to one database's SQL | change provider (SQL Server, SQLite, ...) with one line |

(ADO.NET is still faster and gives full control; EF is preferred for most business apps.)

**Program (6 marks)**

```csharp
// Table: CREATE TABLE FACULTY (Course_Name VARCHAR(50), CourseID INT PRIMARY KEY,
//                              No_of_Semester INT, fee DECIMAL(10,2));
using System;
using Microsoft.Data.SqlClient;

class Program
{
    static string cs = "Server=.;Database=IOST;Trusted_Connection=True;TrustServerCertificate=True";

    static void Insert(string name, int id, int sem, decimal fee)
    {
        string sql = "INSERT INTO FACULTY (Course_Name, CourseID, No_of_Semester, fee) " +
                     "VALUES (@name, @id, @sem, @fee)";
        using (SqlConnection con = new SqlConnection(cs))
        {
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.Parameters.AddWithValue("@sem", sem);
                cmd.Parameters.AddWithValue("@fee", fee);
                con.Open();
                int rows = cmd.ExecuteNonQuery();
                Console.WriteLine(rows + " row(s) inserted");
            }
        }
    }

    static void ShowFee(string name)
    {
        using (SqlConnection con = new SqlConnection(cs))
        {
            using (SqlCommand cmd = new SqlCommand("SELECT fee FROM FACULTY WHERE Course_Name = @name", con))
            {
                cmd.Parameters.AddWithValue("@name", name);
                con.Open();
                object fee = cmd.ExecuteScalar();
                if (fee != null)
                    Console.WriteLine("Fee of " + name + ": " + fee);
                else
                    Console.WriteLine(name + " not found");
            }
        }
    }

    static void Main()
    {
        Insert("CSIT", 1, 8, 900000);
        Insert("BCA", 2, 8, 600000);
        Insert("BIT", 3, 8, 700000);
        ShowFee("CSIT");
    }
}
```
<!-- not run: needs SQL Server; compiled. -->

A `SqlDataReader` loop is also correct for the "show" part; `ExecuteScalar` is shorter because only one value is needed.
</details>

**Hard**

- Predict the output. The table has 4 students and none is named `x' OR '1'='1`.

```csharp
string input = "x' OR '1'='1";
SqlCommand a = new SqlCommand("SELECT COUNT(*) FROM Students WHERE Name = '" + input + "'", con);
SqlCommand b = new SqlCommand("SELECT COUNT(*) FROM Students WHERE Name = @n", con);
b.Parameters.AddWithValue("@n", input);
Console.WriteLine(a.ExecuteScalar() + " " + b.ExecuteScalar());
```
<details><summary>Answer</summary>

`4 0`. In `a` the SQL becomes `WHERE Name = 'x' OR '1'='1'`, which is true for every row. In `b` the whole input is one value, and no name matches it. (Seen in the SQLite run.)
</details>

- A form lets a user change a student's name. The programmer escapes quotes with `name.Replace("'", "''")` and joins the string. Is this as good as a parameter? Give two reasons.
<details><summary>Answer</summary>

No. (1) It's easy to forget in one place, and one missed field is enough for an attack; with parameters the SQL never contains the input at all. (2) Escaping only handles string values in quotes; numeric inputs (`WHERE Id = " + id`) have no quotes to escape, so `1 OR 1=1` still works. Parameters also handle types and dates correctly, and let SQL Server reuse the query plan.
</details>

---

## 4. ORM and Entity Framework Core ⏳

> **Exam:** ✅ 2081 B11 (task of an ORM); also the first part of 2082 A3 and 2081 A3 (answered in §2 and §3). Learn the definition, the mapping table, and 5 tasks.

### Concepts

#### What an ORM is

**Definition to write:** *An ORM (Object-Relational Mapper) is a library that maps classes to database tables, objects to rows and properties to columns, so the program can read and save data as objects without writing SQL by hand. Entity Framework Core is Microsoft's open-source, cross-platform ORM for .NET.*

| C# side | Database side | Your example |
|---|---|---|
| class `Student` | table `Students` | |
| object `new Student { Name = "Ram", Age = 19 }` | one row | `1, Ram, 19` |
| property `Age` | column `Age` | |
| `List<Student>` | result of a SELECT | |

**Laravel twin:** Eloquent. You already think in ORM terms: `Student::where('age', '>', 18)->get()` is `db.Students.Where(s => s.Age > 18).ToList()`.

#### Tasks of an ORM (2081 B11)

1. **Mapping** classes ↔ tables, properties ↔ columns, types ↔ SQL types.
2. **Generating SQL** from C# queries (LINQ) for SELECT, INSERT, UPDATE, DELETE, always parameterised.
3. **Materialising** results: turning rows into objects.
4. **Change tracking**: remembering which objects were added, modified or deleted, then saving them all with `SaveChanges()` (in a transaction).
5. **Relationships**: foreign keys become navigation properties (`student.Department`).
6. **Migrations**: creating and updating the schema from the classes.
7. **Provider independence**: the same code works with SQL Server, SQLite, PostgreSQL by changing one line.

#### Eloquent vs EF Core (the one real difference)

| | Eloquent (Laravel) | EF Core |
|---|---|---|
| Pattern | **Active Record**: the model saves itself | **Data Mapper + Unit of Work**: a separate context saves |
| Save one | `$s->save();` | `db.SaveChanges();` (saves **every** tracked change) |
| Query entry | `Student::query()` (static) | `db.Students` (property of a context object) |
| Model class | extends `Model` | plain class, inherits nothing |
| Migrations | you write them (`make:migration`) | **generated** from your classes (`migrations add`) |

So in EF Core, `Student` stays a plain class like your Unit 4 model; all database work goes through the `DbContext` (§5).

#### Two approaches 🙂

- **Code first:** write classes, generate the database with migrations (what this file uses; the usual exam answer).
- **Database first:** the database exists; generate classes from it with `dotnet ef dbcontext scaffold`.

### Questions on this topic

**Quick checks**

1. What does an ORM map a property to?
<details><summary>Answer</summary>A column of the table that the class maps to.</details>

2. Name the ORM task that lets you change two students and save once.
<details><summary>Answer</summary>Change tracking (the context remembers the changes; `SaveChanges()` sends them together).</details>

3. Is EF Core Active Record like Eloquent?
<details><summary>Answer</summary>No. The model is a plain class; a separate `DbContext` queries and saves (Data Mapper / Unit of Work).</details>

**Exam-style**

- **2081 B11 (part, about 3 marks):** What are the tasks of an ORM?
<details><summary>Model answer</summary>

An ORM (Object-Relational Mapper) bridges the object-oriented program and the relational database. Its tasks:

1. **Mapping:** class → table, object → row, property → column.
2. **Query generation:** converts LINQ such as `db.Students.Where(s => s.Age > 18)` into SQL.
3. **Materialisation:** converts result rows into objects.
4. **Change tracking and saving:** records added/modified/deleted objects and saves them with `SaveChanges()` in one transaction.
5. **Relationships:** loads related data through navigation properties.
6. **Migrations:** creates and updates tables from the model.
7. **Security and portability:** parameterised SQL (no injection), and the database provider can be changed easily.

Example: EF Core in .NET, Eloquent in Laravel, Hibernate in Java.
</details>

**Hard**

- In Laravel you write `$a->age = 20; $a->save(); $b->age = 21; $b->save();`. In EF Core you change `a.Age` and `b.Age`, then call `db.SaveChanges()` once. How many UPDATE statements are sent, and what happens if the second one fails?
<details><summary>Answer</summary>

Two UPDATEs (EF may send them in one round trip). `SaveChanges()` wraps them in a **transaction** by default, so if the second fails, the first is rolled back too: both or neither. In the Laravel code each `save()` is separate, so `$a` stays saved unless you wrap it in `DB::transaction`.
</details>

---

## 5. Data model and DbContext ⏳

> **Exam:** 👍 2078 B8 (part). Learn what an entity class, `DbContext` and `DbSet<T>` are, with the code.

### Concepts

#### Data model (entity)

A plain class whose objects are rows. Your Unit 4 `Student` already is one:

```csharp
using System.ComponentModel.DataAnnotations;

public class Student
{
    public int Id { get; set; }                         // primary key by convention ("Id" or "StudentId")

    [Required]
    [StringLength(50, MinimumLength = 2)]               // also becomes the column's max length
    public string Name { get; set; } = "";

    [Range(15, 20)]                                     // validation only, no effect on the column
    public int Age { get; set; }
}
```

Conventions EF Core uses (no attributes needed):

| Convention | Result |
|---|---|
| property `Id` or `<Class>Id` (any case, e.g. `ID`) | primary key; an `int` key becomes auto-increment (IDENTITY) |
| `DbSet<Student> Students` | table name `Students` |
| `string` (non-nullable) | `NOT NULL` column |
| `int?` / `string?` | nullable column |

Override with attributes: `[Key]`, `[Table("tbl_student")]`, `[Column("full_name")]`, `[MaxLength(50)]`, `[DatabaseGenerated(DatabaseGeneratedOption.None)]`.

#### Data context (`DbContext`)

```csharp
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    // options (which database, which connection string) come from Program.cs through DI
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Student> Students { get; set; }    // one DbSet per table
}
```
<!-- run on SQLite (same class, provider chosen in Program.cs). -->

| Part | What it is | Laravel twin |
|---|---|---|
| `DbContext` | a **session** with the database: holds the connection, runs queries, **tracks changes**, saves them | `DB` facade + the unit of work Laravel doesn't have |
| `DbSet<Student>` | the `Students` table as a queryable collection | `Student::query()` |
| `SaveChanges()` | sends all pending INSERT/UPDATE/DELETE in one transaction | many `->save()` calls |

#### Entity states (how change tracking works)

Every object the context knows has a state. Seen in the SQLite run:

| Line | State printed |
|---|---|
| `Student n = new Student { Name = "Gita", Age = 16 };` | `Detached` (context doesn't know it) |
| `db.Students.Add(n);` | `Added` |
| `Student h = db.Students.Find(2);` | `Unchanged` |
| `h.Age = 19;` | `Modified` |
| `db.SaveChanges();` → returned `2` | both `Unchanged`; Gita got `Id = 3` |
| `db.Students.Remove(n);` | `Deleted` |
| `db.SaveChanges();` | `Detached` (row gone) |

`SaveChanges()` turns `Added` → INSERT, `Modified` → UPDATE, `Deleted` → DELETE. It's the same idea as the DataSet's `RowState` in §1, but on your own objects.

**Definitions to write:**
- *Data model: a set of entity classes that represent the tables of the database; each object is a row and each property is a column.*
- *Data context: a class derived from `DbContext` that represents a session with the database. It exposes a `DbSet<T>` for each entity, translates LINQ queries into SQL, tracks changes to entities and saves them with `SaveChanges()`.*

### Questions on this topic

**Quick checks**

1. Which property becomes the primary key of `Bag { ID, Brand, Price, Date }`?
<details><summary>Answer</summary>`ID`. The convention is case-insensitive (the migration in the test created `PK_Bags` on `ID`).</details>

2. What is `DbSet<Student>`?
<details><summary>Answer</summary>The `Students` table as a collection you can query (LINQ), add to and remove from.</details>

3. Why does `AppDbContext` take `DbContextOptions<AppDbContext>` in its constructor?
<details><summary>Answer</summary>So `Program.cs` can decide the provider and connection string, and DI can create it (same constructor injection as your `StudentController`).</details>

**Exam-style**

- **2078 B8 (part, about 3 marks):** Explain the data model and the data context in Entity Framework.
<details><summary>Model answer</summary>

**Data model:** entity classes that represent the database tables. Each class maps to a table, each object to a row and each property to a column. A property named `Id` or `<Class>Id` is the primary key.

```csharp
public class Student
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int Age { get; set; }
}
```

**Data context:** a class that inherits `DbContext`. It represents a session with the database. It holds a `DbSet<T>` property for each table, converts LINQ queries to SQL, tracks changes to the loaded objects (Added, Modified, Deleted) and saves them with `SaveChanges()`.

```csharp
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Student> Students { get; set; }
}
```

The context is registered in `Program.cs` with `AddDbContext` and injected into controllers or services.
</details>

**Hard**

- After these lines, how many rows does `SaveChanges()` affect, and why?

```csharp
Student s = new Student { Id = 2, Name = "Hari", Age = 15 };   // Hari (Id 2) exists, age 19
int n = db.SaveChanges();
```
<details><summary>Answer</summary>

`0`; Hari is still 19 (seen in the SQLite run). `s` is a new object the context never saw (`Detached`), so there is nothing to save. To update, load the tracked object (`db.Students.Find(2)`) and change it, or call `db.Students.Update(s)` to attach it as `Modified`.
</details>

---

## 6. Adding EF Core to a project ⏳

> **Exam:** ✅ not asked on its own yet, but every EF program answer needs these steps, and the syllabus lists them. Learn the 6 steps, the two migration commands, and **why the context is scoped**.

### Concepts

#### The six steps

| Step | ASP.NET Core | Laravel twin |
|---|---|---|
| 1. Packages | `dotnet add package Microsoft.EntityFrameworkCore.SqlServer` and `...Design` | Eloquent comes with Laravel |
| 2. Model | `Models/Student.cs` | `app/Models/Student.php` |
| 3. Context | `Data/AppDbContext.cs` | (none) |
| 4. Connection string | `appsettings.json` → `ConnectionStrings` | `.env` → `DB_DATABASE=...` |
| 5. Register | `builder.Services.AddDbContext<AppDbContext>(...)` | `config/database.php` |
| 6. Migrate | `dotnet ef migrations add Init` + `dotnet ef database update` | `php artisan make:migration` + `php artisan migrate` |

#### 1. Packages

```bash
dotnet add package Microsoft.EntityFrameworkCore.SqlServer   # provider (brings EF Core itself)
dotnet add package Microsoft.EntityFrameworkCore.Design      # needed by the migration commands
dotnet tool install --global dotnet-ef                       # the "dotnet ef" command, once per machine
```

In Visual Studio you can instead add `Microsoft.EntityFrameworkCore.Tools` and use the Package Manager Console: `Add-Migration Init`, `Update-Database`.

#### 4. Connection string in `appsettings.json`

```json
{
  "ConnectionStrings": {
    "Default": "Server=.;Database=College;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

| Part | Meaning |
|---|---|
| `Server=.` | SQL Server on this machine (`(localdb)\\mssqllocaldb` for LocalDB) |
| `Database=College` | database name |
| `Trusted_Connection=True` | log in with your Windows account (else `User Id=...;Password=...`) |
| `TrustServerCertificate=True` | accept the local server's self-signed certificate |

#### 5. Register in `Program.cs`, as **scoped**

```csharp
using Microsoft.EntityFrameworkCore;

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddScoped<DbStudentService>();     // anything that uses the context: scoped too
```
<!-- not run with SQL Server; the same file with UseSqlite ran, and printed "AppDbContext lifetime: Scoped". -->

`AddDbContext` registers the context with the **Scoped** lifetime (checked: the service descriptor says `Scoped`). Connect this to your Unit 4 lesson:

| Lifetime | What you saw in Unit 4 | For a `DbContext` |
|---|---|---|
| Singleton | one `StudentService` for the whole app, so the list survived | ❌ one context shared by every user at once; it's not thread-safe and its change tracker would grow forever |
| **Scoped** | one per request | ✅ each request gets its own context; it's disposed (connection returned) when the request ends |
| Transient | new every time it's asked for, so your list did not survive | ❌ two services in the same request would get two contexts, and couldn't save together |

Checked in the test run: inside one scope (one request) asking twice gave the **same** context; a second scope gave a **different** one.

**Your Unit 4 question, revisited.** With the list, Transient lost the student because the data lived *inside the object*. Now the data lives in the **database**, so a new context per request is fine:

```
Request 1 (POST Create): context #1 → INSERT Hari → SaveChanges → context #1 disposed
Request 2 (GET Index):   context #2 → SELECT * FROM Students → Hari is there ✅ (read from the table)
```

**The service that replaces your in-memory `StudentService`** (same method names, so the controller barely changes):

```csharp
public class DbStudentService
{
    private readonly AppDbContext _db;

    public DbStudentService(AppDbContext db)     // injected, scoped
    {
        _db = db;
    }

    public List<Student> GetAll()
    {
        return _db.Students.ToList();
    }

    public Student? GetById(int id)
    {
        return _db.Students.Find(id);
    }

    public void Add(Student student)
    {
        _db.Students.Add(student);               // no ++Counter: the database gives the Id
        _db.SaveChanges();
    }

    public void Update(Student student)
    {
        Student? existing = _db.Students.Find(student.Id);
        if (existing != null)
        {
            existing.Name = student.Name;
            existing.Age = student.Age;
            _db.SaveChanges();
        }
    }

    public void Remove(Student student)
    {
        _db.Students.Remove(student);
        _db.SaveChanges();
    }
}
```
<!-- run on SQLite inside two scopes: Add/GetAll/Update/Remove worked; Hari got Id 2 after SaveChanges. -->

With the interface from your Unit 4 "next step": `builder.Services.AddScoped<IStudentService, DbStudentService>();` and `StudentController` doesn't change at all.

**Captive dependency (the trap):** if you keep `AddSingleton` for a service that takes `AppDbContext`, the app refuses to start in Development. The test printed:

```
Cannot consume scoped service 'EfTest.Data.AppDbContext' from singleton 'EfTest.Services.BadSingleton'.
```

(ASP.NET Core runs this check automatically in the Development environment.)

#### 6. Migrations

```bash
dotnet ef migrations add Init      # compares your classes with the last snapshot, writes Migrations/<time>_Init.cs
dotnet ef database update          # runs pending migrations: creates the database and tables
```

Both were run in the test project. `migrations add` created three files: `<timestamp>_Init.cs` (with `CreateTable(name: "Students", ...)` in `Up()` and `DropTable` in `Down()`), its `.Designer.cs`, and `AppDbContextModelSnapshot.cs`.

| Task | EF Core | Laravel |
|---|---|---|
| Create a migration | `dotnet ef migrations add AddEmail` (**generated** from the model change) | `php artisan make:migration add_email` (you write the columns) |
| Apply | `dotnet ef database update` | `php artisan migrate` |
| Undo the last unapplied one | `dotnet ef migrations remove` | delete the file |
| Go back | `dotnet ef database update <EarlierMigration>` | `php artisan migrate:rollback` |

**Definition to write:** *A migration is a code file that records a change to the data model (create table, add column) so the database schema can be created or updated from the model and kept in version control.*

### Questions on this topic

**Quick checks**

1. Which file holds the connection string, and how does `Program.cs` read it?
<details><summary>Answer</summary>`appsettings.json` under `ConnectionStrings`; `builder.Configuration.GetConnectionString("Default")`.</details>

2. What lifetime does `AddDbContext` use?
<details><summary>Answer</summary>Scoped: one context per HTTP request.</details>

3. You added a `Email` property to `Student`. What two commands update the table?
<details><summary>Answer</summary>`dotnet ef migrations add AddEmail` then `dotnet ef database update`.</details>

4. Which package do the `dotnet ef` commands need in the project?
<details><summary>Answer</summary>`Microsoft.EntityFrameworkCore.Design` (plus the `dotnet-ef` tool installed).</details>

**Exam-style** (not asked yet; typical wording)

- **Typical (5 marks):** List the steps to use Entity Framework Core in an ASP.NET Core MVC application, with code.
<details><summary>Model answer</summary>

1. **Install packages:** `Microsoft.EntityFrameworkCore.SqlServer`, `Microsoft.EntityFrameworkCore.Design`; install the `dotnet-ef` tool.
2. **Create the model:**
```csharp
public class Student { public int Id { get; set; } public string Name { get; set; } = ""; public int Age { get; set; } }
```
3. **Create the context:**
```csharp
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Student> Students { get; set; }
}
```
4. **Connection string** in `appsettings.json`:
```json
"ConnectionStrings": { "Default": "Server=.;Database=College;Trusted_Connection=True;TrustServerCertificate=True" }
```
5. **Register** in `Program.cs` (scoped, one context per request):
```csharp
builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("Default")));
```
6. **Migrate:** `dotnet ef migrations add Init`, `dotnet ef database update`.
7. **Use it** by constructor injection: `public StudentController(AppDbContext db) { _db = db; }`.
</details>

**Hard**

- A student changes `builder.Services.AddScoped<DbStudentService>()` to `AddSingleton<DbStudentService>()` "so the data survives, like in Unit 4". What happens, and why is the reasoning wrong?
<details><summary>Answer</summary>

In Development the app fails at startup: *Cannot consume scoped service 'AppDbContext' from singleton 'DbStudentService'* (scope validation). If the check were off, the singleton would capture the **first** request's context forever: shared by all users at once (not thread-safe), tracking every object ever loaded, and possibly already disposed. The reasoning is wrong because survival no longer depends on the object's lifetime: the data is in the database, so a new scoped service each request still sees it.
</details>

---

## 7. EF Core CRUD ⏳

> **Exam:** ✅ 2078 A3 (insert an Employee). Learn the four operations and the rule: **nothing reaches the database until `SaveChanges()`**.

### Concepts

#### The four operations

| Operation | EF Core | SQL sent | Eloquent |
|---|---|---|---|
| Create | `_db.Students.Add(s); _db.SaveChanges();` | INSERT | `Student::create([...])` / `$s->save()` |
| Read all | `_db.Students.ToList()` | SELECT | `Student::all()` |
| Read one | `_db.Students.Find(id)` | SELECT ... WHERE Id = @id | `Student::find($id)` |
| Update | `s.Age = 19; _db.SaveChanges();` | UPDATE (changed columns only) | `$s->age = 19; $s->save();` |
| Delete | `_db.Students.Remove(s); _db.SaveChanges();` | DELETE | `$s->delete()` |

The full service is in §6 (`DbStudentService`). In the test run, every method worked across two separate scopes (requests).

#### Facts from the test run

| Fact | Seen |
|---|---|
| After `Add` + `SaveChanges`, the object's `Id` is filled in by the database | `Hari's Id after SaveChanges: 2` |
| `SaveChanges()` returns the number of rows written | `SaveChanges returned 2` (one insert + one update) |
| `Find` with a missing id returns `null` | `GetById(99) null: True`, so always check `if (x != null)` |
| Forgetting `SaveChanges()` loses the change | `Lost saved? False` |
| `Find` twice in the same context gives the **same object** | `same object: True` (the context keeps one object per row) |

#### Your Unit 4 Edit action, with a database

Unit 4's Edit loaded the stored student and copied the posted values onto it. That was enough for a list (the object *was* the data). With EF, the copy changes a tracked object, and you still need `SaveChanges()`:

```csharp
[HttpPost]
public IActionResult Edit(Student student)              // model binding: a NEW object (Unit 4 §6)
{
    if (!ModelState.IsValid)
    {
        return View(student);
    }
    _service.Update(student);                           // Find → copy → SaveChanges (see §6)
    return RedirectToAction("Index");
}
```
<!-- not run as a controller; the Update method it calls was run on SQLite. -->

#### Explicit key values (the 2078 A3 trap)

The question inserts `(3, "John", 12000)`, giving the Id itself. With an `int` key, EF Core makes the column `IDENTITY`, and SQL Server refuses an explicit value. Tell EF the key is **not** generated:

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Employee
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]   // you supply the id
    public int EmployeeId { get; set; }
    public string Name { get; set; } = "";
    public decimal Salary { get; set; }
}
```
<!-- run on SQLite: the migration created EmployeeId without autoincrement; insert with id 3 printed "employee: 3 John 12000". -->

#### Shorter syntax

| Long form | Short form |
|---|---|
| `Student s = new Student(); s.Name = "Ram"; s.Age = 19;` | `var s = new Student { Name = "Ram", Age = 19 };` |
| `public List<Student> GetAll() { return _db.Students.ToList(); }` | `public List<Student> GetAll() => _db.Students.ToList();` |
| `Student? s = _db.Students.Find(id); if (s != null) { ... }` | same (no shorter safe form; keep the check) |
| `SaveChanges()` | `await SaveChangesAsync()` (in real apps, with `async Task<IActionResult>`) |

### Questions on this topic

**Quick checks**

1. You call `_db.Students.Add(s)` and return. Is the row in the table?
<details><summary>Answer</summary>No. `Add` only marks it `Added`; `SaveChanges()` sends the INSERT.</details>

2. How do you update a student with EF Core without writing an Update method on the DbSet?
<details><summary>Answer</summary>Load it (`Find`), change its properties, call `SaveChanges()`. Change tracking notices the change.</details>

3. What does `Find(99)` return if there is no such row?
<details><summary>Answer</summary>`null`.</details>

**Exam-style**

- **2078 A3 (part, about 5 marks):** Write a method using Entity Framework to insert the record (3, "John", 12000) into the `Employee` table (EmployeeId, Name, Salary).
<details><summary>Model answer</summary>

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

// 1. Model
public class Employee
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]    // id 3 is given by us, not IDENTITY
    public int EmployeeId { get; set; }
    public string Name { get; set; } = "";
    public decimal Salary { get; set; }
}

// 2. Context
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Employee> Employees { get; set; }
}

// 3. Method (context injected; registered with AddDbContext in Program.cs)
public class EmployeeService
{
    private readonly AppDbContext _db;

    public EmployeeService(AppDbContext db)
    {
        _db = db;
    }

    public void InsertEmployee()
    {
        Employee e = new Employee();
        e.EmployeeId = 3;
        e.Name = "John";
        e.Salary = 12000;

        _db.Employees.Add(e);       // state: Added
        _db.SaveChanges();          // INSERT INTO Employees (EmployeeId, Name, Salary) VALUES (...)
        Console.WriteLine("Employee inserted");
    }
}
```
<!-- not run with SQL Server; the same model/context/insert ran on SQLite. -->

Mention: `Add` marks the object as Added; `SaveChanges` generates and runs a parameterised INSERT. Without `[DatabaseGenerated(None)]`, SQL Server rejects the explicit id on an IDENTITY column.
</details>

**Hard**

- Your Delete action does this. What happens for `/Student/Delete/99` (no such student), and how do you fix it?

```csharp
Student? s = _db.Students.Find(id);
_db.Students.Remove(s);
_db.SaveChanges();
```
<details><summary>Answer</summary>

`Find(99)` returns `null`, and `Remove(null)` throws an `ArgumentNullException` (checked in the test), so the user gets a 500 error. Fix: `if (s == null) { return NotFound(); }` before removing, the same "doesn't exist" check you wrote in Unit 4.
</details>

- In one request: `a = Find(2)` and `b = Find(2)`; then `a.Age = 18; b.Age = 20; SaveChanges();`. What age is saved?
<details><summary>Answer</summary>

`20`. The context keeps one object per row, so `a` and `b` are the **same** object (seen: `same object: True`); the last assignment wins, and one UPDATE is sent.
</details>

---

## 8. EF Core queries with conditions (LINQ) ⏳

> **Exam:** ✅ 2080 A1 (BAG: update by year, delete by year, show by price). Learn `Where`, `Select`, `OrderBy`, `FirstOrDefault`, `Count`, and "update/delete many" with a loop or `RemoveRange`.

### Concepts

#### LINQ to Entities

LINQ methods on a `DbSet` don't run in C#; EF **translates them to SQL**. The test printed the SQL with `ToQueryString()`:

```csharp
IQueryable<Student> q = db.Students.Where(s => s.Age >= 18).OrderBy(s => s.Name);
```
```sql
SELECT "s"."Id", "s"."Age", "s"."Name"
FROM "Students" AS "s"
WHERE "s"."Age" >= 18
ORDER BY "s"."Name"
```

With SQL Server, a C# variable becomes a real parameter (printed by `ToQueryString()` with the SQL Server provider):

```csharp
int min = 18;
db.Students.Where(s => s.Age > min)
```
```sql
DECLARE @min int = 18;
SELECT [s].[Id], [s].[Age], [s].[Name] FROM [Students] AS [s] WHERE [s].[Age] > @min
```

That is why EF Core is safe from SQL injection by default.

#### The methods you need

| LINQ | SQL | Eloquent / query builder | Test result (students Hari 19, Sita 17, Shyam 20, Ramesh 18) |
|---|---|---|---|
| `.Where(s => s.Age >= 18)` | `WHERE Age >= 18` | `->where('age', '>=', 18)` | Hari, Ramesh, Shyam |
| `.OrderBy(s => s.Name)` | `ORDER BY Name` | `->orderBy('name')` | |
| `.Select(s => s.Name)` | `SELECT Name` | `->pluck('name')` | |
| `.Where(s => s.Name.StartsWith("R"))` | `LIKE 'R%'` | `->where('name', 'like', 'R%')` | Ramesh |
| `.FirstOrDefault(s => s.Age > 30)` | `SELECT TOP(1) ...` | `->first()` | `null` |
| `.Count(s => s.Age == 17)` | `COUNT(*)` | `->count()` | 1 |
| `.Average(s => s.Age)` | `AVG(Age)` | `->avg('age')` | 18.5 |
| `.ToList()` | runs the query | `->get()` | |

`s => s.Age >= 18` is a **lambda**: "for each student `s`, keep it if `s.Age >= 18`". Long form for understanding only (EF needs the lambda to build SQL):

```csharp
List<Student> adults = new List<Student>();
foreach (Student s in db.Students.ToList())     // would load EVERY row first: don't do this on a real table
{
    if (s.Age >= 18)
    {
        adults.Add(s);
    }
}
```

#### Deferred execution

A query **runs when you enumerate it** (`ToList()`, `foreach`, `Count()`, `First...`), not when you write it. Test:

```csharp
IQueryable<Student> lazy = db.Students.Where(s => s.Age == 15);   // nothing sent yet
db.Students.Add(new Student { Name = "Kiran", Age = 15 });
db.SaveChanges();
Console.WriteLine(lazy.Count());     // printed 1: Kiran, added after the query was written
```

#### Update and delete with a condition

```csharp
// update many: load, change, save
List<Student> teens = db.Students.Where(s => s.Age < 18).ToList();
foreach (Student s in teens)
{
    s.Age = 18;
}
db.SaveChanges();

// delete many
List<Student> old = db.Students.Where(s => s.Age > 20).ToList();
db.Students.RemoveRange(old);
db.SaveChanges();
```

🙂 EF Core 7+ can do it in one SQL statement without loading (like Laravel's `->where(...)->update([...])`):

```csharp
db.Students.Where(s => s.Age < 18).ExecuteUpdate(u => u.SetProperty(s => s.Age, 18));
db.Students.Where(s => s.Age > 20).ExecuteDelete();
```
<!-- run on SQLite: ExecuteUpdate returned 1, ExecuteDelete returned 0 for the test data. -->

These skip change tracking and run immediately (no `SaveChanges()`). The loop form is the safe exam answer.

#### Dates

`b.Date.Year == 2022` is translated: SQL Server `DATEPART(year, [b].[Date]) = 2022` (printed by `ToQueryString()`), SQLite `strftime('%Y', ...)`.

### Questions on this topic

**Quick checks**

1. When is the SQL for `db.Students.Where(s => s.Age > 18)` sent?
<details><summary>Answer</summary>Only when it's enumerated: `ToList()`, `foreach`, `Count()`, `First()` and so on.</details>

2. LINQ for "names of students aged 17"?
<details><summary>Answer</summary>`db.Students.Where(s => s.Age == 17).Select(s => s.Name).ToList()`</details>

3. `FirstOrDefault` finds nothing. Result?
<details><summary>Answer</summary>`null` (for a class); `First` would throw instead.</details>

**Exam-style**

- **2080 A1 (part, about 5–6 marks):** Using EF Core on `BAG(ID, Brand, Price, Date)`: (i) set the price to 2000 for bags of year 2022, (ii) delete bags of year 1981, (iii) show brands with price over 500.
<details><summary>Model answer</summary>

```csharp
using Microsoft.EntityFrameworkCore;

public class Bag
{
    public int ID { get; set; }                  // primary key by convention
    public string Brand { get; set; } = "";
    public decimal Price { get; set; }
    public DateTime Date { get; set; }
}

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    public DbSet<Bag> Bags { get; set; }
}

public class BagService
{
    private readonly AppDbContext _db;

    public BagService(AppDbContext db)
    {
        _db = db;
    }

    // (i) price 2000 for 2022
    public void UpdatePrice2022()
    {
        List<Bag> bags = _db.Bags.Where(b => b.Date.Year == 2022).ToList();
        foreach (Bag b in bags)
        {
            b.Price = 2000;
        }
        _db.SaveChanges();
    }

    // (ii) delete 1981
    public void Delete1981()
    {
        List<Bag> bags = _db.Bags.Where(b => b.Date.Year == 1981).ToList();
        _db.Bags.RemoveRange(bags);
        _db.SaveChanges();
    }

    // (iii) brands over 500
    public void ShowBrands()
    {
        List<string> brands = _db.Bags.Where(b => b.Price > 500).Select(b => b.Brand).ToList();
        foreach (string brand in brands)
        {
            Console.WriteLine(brand);
        }
    }
}
```
<!-- not run with SQL Server; the same code ran on SQLite with Gucci 800 (2022), Nike 300 (2022), Puma 450 (1981), Prada 1200 (2019): updated 2, deleted 1, brands Gucci, Nike, Prada. -->

Register with `AddDbContext` (scoped) in `Program.cs`, and mention that `Where` becomes `WHERE DATEPART(year, Date) = 2022`.
</details>

**Hard**

- Predict the brands printed, using the 4 bags above: Gucci 800 (2022), Nike 300 (2022), Puma 450 (1981), Prada 1200 (2019), after running (i), (ii), (iii) in that order. Then: what changes if (iii) runs first?
<details><summary>Answer</summary>

In order: (i) makes Gucci and Nike 2000, (ii) deletes Puma, (iii) prints **Gucci, Nike, Prada** (seen in the run). If (iii) runs first: Gucci and Prada only (Nike is still 300, Puma 450). Order matters because Nike crosses the 500 line only after the update.
</details>

- What does this print, and why?

```csharp
IQueryable<Student> q = db.Students.Where(s => s.Age > 18);
db.Students.Add(new Student { Name = "New", Age = 19 });
int before = q.Count();
db.SaveChanges();
int after = q.Count();
Console.WriteLine(before + " " + after);
```
<details><summary>Answer</summary>

`after` is `before + 1` (the test printed `2 3`). Each `Count()` sends a new SQL query to the database (deferred execution). The first runs before `SaveChanges()`, so the added student isn't in the table yet (a query reads the database, not the pending `Added` objects); the second runs after the INSERT.
</details>

---

## 9. ADO.NET vs EF Core ⏳

> **Exam:** ✅ asked inside 2081 A3 (advantages of EF; full answer in §3) and 2082 A3 (why ORM; §2). Learn the table and when to choose each.

### Concepts

#### The same task both ways: students older than 18

| | ADO.NET | EF Core |
|---|---|---|
| Code | connection + command + parameter + open + reader loop + `dr["Name"]` (about 10 lines) | `db.Students.Where(s => s.Age > 18).ToList()` (1 line) |
| Result | rows; you copy values out | `List<Student>` |

#### Comparison table (memorise 6 rows)

| Point | ADO.NET | EF Core |
|---|---|---|
| Level | low-level data access | ORM on top of ADO.NET |
| Queries | SQL strings | LINQ, translated to SQL |
| Mapping | manual (`dr["Age"]` → `s.Age`) | automatic |
| Errors in queries | at run time | many at compile time |
| SQL injection | safe only if you add parameters | parameterised by default |
| Change tracking | none (DataSet has row states) | automatic; one `SaveChanges()` |
| Schema | written by hand | migrations from classes |
| Database change | rewrite provider-specific SQL | change `UseSqlServer` to another provider |
| Performance | fastest, full control | small overhead |
| Code size | more | less |
| PHP twin | PDO | Eloquent |

EF Core uses ADO.NET underneath: `UseSqlServer` runs on `Microsoft.Data.SqlClient`.

#### When to choose which

| Choose ADO.NET | Choose EF Core |
|---|---|
| bulk exports, hot paths where every millisecond counts | normal CRUD apps (most exam programs) |
| complex hand-tuned SQL, existing stored procedures | many tables with relationships |
| a tiny tool with one or two queries | teams wanting migrations and compile-time checks |

### Questions on this topic

**Quick checks**

1. Does EF Core replace ADO.NET?
<details><summary>Answer</summary>No, it is built on top of it; the SQL Server provider uses `SqlConnection`/`SqlCommand` internally.</details>

2. Which of the two finds a misspelt column name at compile time?
<details><summary>Answer</summary>EF Core: `s.Agee` doesn't compile. In ADO.NET `"SELECT Agee ..."` fails only when run.</details>

**Exam-style** (not asked as a separate question yet; typical wording)

- **Typical (5 marks):** Compare ADO.NET and Entity Framework Core. When would you prefer ADO.NET?
<details><summary>Model answer</summary>

Write the 6–8 most important rows of the comparison table above, then: *ADO.NET is preferred when maximum performance and full control of SQL are needed, for example bulk data export, complex reports or existing stored procedures. EF Core is preferred for typical business applications because it reduces code, maps rows to objects, tracks changes, prevents SQL injection by default and manages the schema with migrations.* Add the 1-line vs 10-line Student example.
</details>

**Hard**

- A teammate says "EF Core is immune to SQL injection, so we're safe". Is this always true?
<details><summary>Answer</summary>

Only for LINQ queries and properly used raw SQL. If someone builds raw SQL by joining strings, e.g. `db.Students.FromSqlRaw("SELECT * FROM Students WHERE Name = '" + name + "'")`, it is just as vulnerable as ADO.NET. Use LINQ, or `FromSqlInterpolated` / parameters, which turn the values into parameters.
</details>

---

## 10. Past questions, year by year

Short answers are in [1-guide.md](1-guide.md). The last column says where each is answered **in this file** (as an Exam-style question).

| Year | Q | Type | Question | Here |
|---|---|---|---|---|
| **2082** | A3 | Long | Why ORM is needed. ADO.NET components. Function to fetch books with price over 1000 from BOOK(ID, NAME, PRICE). | §2 (uses §1, §4) |
| **2081** | A3 | Long | Advantages of EF over ADO.NET. IOST database, FACULTY table: insert records, then show the fee of CSIT. | §3 (uses §9) |
| 2081 | B11 (part) | Short | Task of an ORM. | §4 |
| **2080** | A1 (part) | Long | EF Core on BAG(ID, Brand, Price, Date): set price 2000 for 2022, delete 1981, show brands over 500. | §8 |
| 2080 | B6 (part) | Short | Role of the adapter class in ADO.NET. | §1 |
| **2079** | B7 | Short | ADO.NET app to read MOVIE(id, name, genre) where genre is "comedy". | §2 |
| **2078** | A3 (part) | Long | EF method to insert (3, "John", 12000) into Employee. | §7 |
| 2078 | B8 (part) | Short | Data model and data context. | §5 |
| **Model** | B8 | Short | Connection, Command, Reader and Adapter, and how they work together. | §1 |

**Most repeated:** an ADO.NET program with a parameter (2082, 2081, 2079) and an EF Core program (2081 via comparison, 2080, 2078) → ADO.NET components / adapter (2082, 2080, Model) → ORM: why needed, tasks, EF vs ADO.NET (2082, 2081 twice).
