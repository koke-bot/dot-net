# Unit 5: mock answers

Try [3-mock-questions.md](3-mock-questions.md) first.

## Q1. Money transfer with a transaction (5 marks)

```csharp
public class BankDb
{
    private readonly string _cs;
    public BankDb(string cs) { _cs = cs; }

    public bool Transfer(int from, int to, decimal amount)
    {
        using SqlConnection con = new SqlConnection(_cs);
        con.Open();
        using SqlTransaction tx = con.BeginTransaction();
        try
        {
            using SqlCommand debit = new SqlCommand(
                "UPDATE ACCOUNT SET Balance = Balance - @a WHERE Id = @id AND Balance >= @a", con, tx);
            debit.Parameters.AddWithValue("@a", amount);
            debit.Parameters.AddWithValue("@id", from);

            using SqlCommand credit = new SqlCommand(
                "UPDATE ACCOUNT SET Balance = Balance + @a WHERE Id = @id", con, tx);
            credit.Parameters.AddWithValue("@a", amount);
            credit.Parameters.AddWithValue("@id", to);

            if (debit.ExecuteNonQuery() != 1 || credit.ExecuteNonQuery() != 1)
            {
                tx.Rollback();          // low funds or unknown account
                return false;
            }
            tx.Commit();
            return true;
        }
        catch
        {
            tx.Rollback();
            throw;
        }
    }
}
```

- The condition `Balance >= @a` inside the UPDATE checks and changes in one step, so two users cannot overspend together.
- `ExecuteNonQuery()` returns the number of rows changed, which shows whether the update worked.
- Both commands must be given the transaction object.

---

## Q2. Connected vs disconnected choice (5 marks)

- (a) **DataReader:** keeps one row in memory at a time.
- (b) **DataAdapter:** fills a `DataTable`, works without a connection, then sends changes back.
- (c) Neither: use `ExecuteScalar()` for a single value.

```csharp
public class PriceUpdater
{
    public void Raise(string cs)
    {
        using SqlConnection con = new SqlConnection(cs);
        SqlDataAdapter da = new SqlDataAdapter("SELECT ID, NAME, PRICE FROM BOOK", con);
        SqlCommandBuilder builder = new SqlCommandBuilder(da);   // makes UPDATE command
        DataTable dt = new DataTable();
        da.Fill(dt);
        foreach (DataRow row in dt.Rows)
            row["PRICE"] = (decimal)row["PRICE"] * 1.10m;
        da.Update(dt);
    }
}
```

The command builder needs a primary key on the table. For a change this simple, one SQL `UPDATE` is faster; the adapter suits user edits.

---

## Q3. EF Core entity states (5 marks)

| Line | Entity | State |
| --- | --- | --- |
| 1 | s1 | Detached |
| 2 | s1 | Added |
| 3 | s2 | Unchanged |
| 4 | s2 | Modified |
| 5 | s3 | Deleted |
| 6 | s1, s2 | Unchanged |
| 6 | s3 | Detached |

`SaveChanges()` sends one INSERT for s1, one UPDATE of only the `Name` column for s2, and one DELETE for s3. All run in a single transaction, so if one fails, none is saved.

For read-only lists, `AsNoTracking()` skips this tracking and is faster.

---

## Q4. Find the N+1 problem (5 marks)

One query loads the departments, then one more runs for each department: 1 + 500 = 501 queries. This is the **N+1 problem**. Each query adds a network round trip.

**Fix:** ask for everything in one query.

```csharp
public class Department
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public List<Teacher> Teachers { get; set; } = new();
}
public class Teacher
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int DepartmentId { get; set; }
    public Department? Department { get; set; }
}
public class CollegeContext : DbContext
{
    public CollegeContext(DbContextOptions<CollegeContext> o) : base(o) { }
    public DbSet<Department> Departments { get; set; }
    public DbSet<Teacher> Teachers { get; set; }
}
public class DeptReport
{
    public void Print(CollegeContext db)
    {
        var rows = db.Departments
            .Select(d => new { d.Name, Count = d.Teachers.Count })
            .ToList();                                   // one query
        foreach (var r in rows) Console.WriteLine($"{r.Name} {r.Count}");
    }
}
```

When the related objects themselves are needed, use `db.Departments.Include(d => d.Teachers)`.

---

## Q5. IQueryable vs IEnumerable (5 marks)

| `IQueryable` (a) | `IEnumerable` (b) |
| --- | --- |
| Filter becomes SQL `WHERE` | Filter runs in C# |
| Only matching rows are sent | All rows are sent |
| Can use an index | Cannot |
| Low memory | High memory use and slow |
| Built from expression trees | Built from delegates |

Both give the same answer. Line (b) reads a million rows over the network. Keep the query as `IQueryable` until the last step, then call `ToList()`.

---

## Q6. Same task in ADO.NET and EF Core (10 marks)

**(a) ADO.NET**

```csharp
public class BookAdo
{
    public bool Sell(string cs, int id)
    {
        using SqlConnection con = new SqlConnection(cs);
        using SqlCommand cmd = new SqlCommand(
            "UPDATE BOOK SET STOCK = STOCK - 1 WHERE ID = @id AND STOCK > 0", con);
        cmd.Parameters.AddWithValue("@id", id);
        con.Open();
        return cmd.ExecuteNonQuery() == 1;
    }
}
```

**(b) EF Core**

```csharp
public class Book
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public int Stock { get; set; }
    [Timestamp]
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
}
public class ShopContext : DbContext
{
    public ShopContext(DbContextOptions<ShopContext> o) : base(o) { }
    public DbSet<Book> Books { get; set; }
}
public class BookEf
{
    private readonly ShopContext _db;
    public BookEf(ShopContext db) { _db = db; }

    public bool Sell(int id)
    {
        var book = _db.Books.Find(id);
        if (book == null || book.Stock == 0) return false;
        book.Stock--;
        try { _db.SaveChanges(); return true; }
        catch (DbUpdateConcurrencyException) { return false; }
    }
}
```

`RowVersion` needs a `rowversion` column, added by a migration.

**(c)**

| ADO.NET | EF Core |
| --- | --- |
| One SQL statement | Read, change, save |
| You write SQL | LINQ and change tracking |
| Faster | Easier to maintain |

**Two buyers, one copy:**

- **ADO.NET:** the check and the change are one statement. The second update finds `STOCK > 0` false, changes 0 rows and returns false.
- **EF Core without `RowVersion`:** both users read stock 1 and both save 0, so one copy is sold twice (a *lost update*).
- **EF Core with `RowVersion`:** the UPDATE also checks the old version. The second save matches no row and throws `DbUpdateConcurrencyException`. This is optimistic concurrency.

**Marking guide:** (a) 3, (b) 4, (c) 3.

---

## Q7. Full EF Core module with a relationship (10 marks)

```csharp
public class Author
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public List<Book> Books { get; set; } = new();     // navigation
}
public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public decimal Price { get; set; }
    public int AuthorId { get; set; }                  // foreign key
    public Author? Author { get; set; }                // navigation
}

public class LibraryContext : DbContext
{
    public LibraryContext(DbContextOptions<LibraryContext> o) : base(o) { }
    public DbSet<Author> Authors { get; set; }
    public DbSet<Book> Books { get; set; }

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.Entity<Book>().Property(b => b.Title).IsRequired().HasMaxLength(100);
        mb.Entity<Book>().Property(b => b.Price).HasPrecision(10, 2);
        mb.Entity<Book>().HasOne(b => b.Author).WithMany(a => a.Books)
            .HasForeignKey(b => b.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class LibraryService
{
    private readonly LibraryContext _db;
    public LibraryService(LibraryContext db) { _db = db; }

    public void AddAuthor()
    {
        _db.Authors.Add(new Author
        {
            Name = "Parijat",
            Books =
            {
                new Book { Title = "Shirish Ko Phool", Price = 500 },
                new Book { Title = "Mahattahin", Price = 450 }
            }
        });
        _db.SaveChanges();          // inserts author, then books with AuthorId
    }

    public void ListBooks()
    {
        var rows = _db.Books.Select(b => new { b.Title, Author = b.Author!.Name }).ToList();
        foreach (var r in rows) Console.WriteLine($"{r.Title} by {r.Author}");
    }

    public List<string> ExpensiveAuthors()
    {
        return _db.Authors
            .Where(a => a.Books.Any() && a.Books.Average(b => b.Price) > 1000)
            .Select(a => a.Name)
            .ToList();
    }
}
```

`Any()` is checked first, because an average of no books is not defined. The rules in `OnModelCreating` are called the **Fluent API**. They reach the database through a migration.

**Marking guide:** entities 2, context and rules 3, add 2, list 1, average 2.
