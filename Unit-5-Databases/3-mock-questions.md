# Unit 5: hard mock questions

7 questions, 45 marks, suggested time 135 minutes. These are original questions, harder than the usual paper. Write each answer by hand, then check [4-mock-answers.md](4-mock-answers.md).

## Q1. Money transfer with a transaction (5 marks)

Using ADO.NET on `ACCOUNT(Id, Balance)`, transfer an amount between two accounts. Either both updates happen or neither. Reject the transfer when funds are low.

---

## Q2. Connected vs disconnected choice (5 marks)

Choose DataReader or DataAdapter for: (a) exporting 5 million rows to a file (b) an editable grid used offline (c) showing one total. Justify each, then write code that raises every price by 10% using an adapter.

---

## Q3. EF Core entity states (5 marks)

State the entity state after each numbered line, and the SQL sent at the end.

```csharp
var s1 = new Student { Name = "Ram" };   // 1
db.Students.Add(s1);                     // 2
var s2 = db.Students.Find(2);            // 3
s2.Name = "Sita";                        // 4
var s3 = db.Students.Find(3);
db.Students.Remove(s3);                  // 5
db.SaveChanges();                        // 6
```

---

## Q4. Find the N+1 problem (5 marks)

This page is slow with 500 departments. Explain and fix it.

```csharp
foreach (var d in db.Departments.ToList())
{
    int count = db.Teachers.Count(t => t.DepartmentId == d.Id);
    Console.WriteLine(d.Name + " " + count);
}
```

---

## Q5. IQueryable vs IEnumerable (5 marks)

What is the difference between these two lines on a table with a million rows?

```csharp
var a = db.Products.Where(p => p.Price > 500).ToList();
var b = db.Products.AsEnumerable().Where(p => p.Price > 500).ToList();
```

---

## Q6. Same task in ADO.NET and EF Core (10 marks)

For `BOOK(ID, NAME, PRICE, STOCK)`: (a) sell one copy of a book, failing when stock is 0, in ADO.NET; (b) do the same in EF Core; (c) compare the two, and explain what happens if two users buy the last copy together.

---

## Q7. Full EF Core module with a relationship (10 marks)

Model authors and books (one author, many books). Write the context with a required title of at most 100 characters and a delete rule that stops deleting an author who has books. Then write methods to add an author with two books, list books with author names, and find authors whose books average over 1000.
