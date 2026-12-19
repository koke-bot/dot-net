# Full mock exam 2

**NET Centric Computing (CSC367)** | Full marks: 60 | Pass marks: 24 | Time: 3 hours

The 10 and 5 mark split is assumed, because the question bank does not print marks per question.

## Section A

Attempt any TWO questions. (2 × 10 = 20)

### 1. Complete MVC module

Build a Course module (`Id`, `Title`, `CreditHours` from 1 to 6) with list and create pages. Use an interface-based service, DI, validation, tag helpers and a success message that survives the redirect. Explain why the redirect is needed.

### 2. Login with session and remember-me

Build login, dashboard and logout. The dashboard counts visits in the session. "Remember me" stores only the user name for 7 days in a safe cookie. Unauthenticated users go to the login page. Then list the security risks of session and cookies with one defence each.

### 3. Complete deployment plan

Deploy an MVC app with SQL Server for a college on a Linux server with HTTPS. Give (a) the architecture diagram, (b) every step with commands and the service file, (c) how to update without long downtime, (d) how this would differ with Docker.

## Section B

Attempt any EIGHT questions. (8 × 5 = 40)

### 4. Predict the output

Write the output and explain each line.

```csharp
A o = new B();
o.Show();
o.Hi();
((B)o).Hi();

class A
{
    public A() { Console.WriteLine("A ctor"); Show(); }
    public virtual void Show() { Console.WriteLine("A.Show"); }
    public void Hi() { Console.WriteLine("A.Hi"); }
}
class B : A
{
    int x = 5, y;
    public B() { y = 9; Console.WriteLine("B ctor"); }
    public override void Show() { Console.WriteLine($"B.Show {x} {y}"); }
    public new void Hi() { Console.WriteLine("B.Hi"); }
}
```

### 5. Unit test with many cases

Write xUnit tests for `Grade(int marks)`, which returns "Pass" for 24 to 60, "Fail" for 0 to 23, and throws `ArgumentOutOfRangeException` otherwise. Cover the boundaries.

### 6. Find the errors in an HTTP exchange

A client creates a product. Find and correct the faults below.

```http
GET /api/products HTTP/1.1
Content-Type: text/html

{"name":"Pen","price":20}
```

```http
HTTP/1.1 200 OK
Content-Type: application/json

{"error":"name already exists"}
```

### 7. Parse nested JSON

From the JSON below, print the name of every movie with the genre "Sci-Fi", and the average rating of all movies.

```json
{"cinema":"QFX","movies":[
 {"name":"Inception","genres":["Sci-Fi","Action"],"rating":8.8},
 {"name":"Loot","genres":["Crime"],"rating":8.2},
 {"name":"Interstellar","genres":["Sci-Fi"],"rating":8.5}]}
```

### 8. Money transfer with a transaction

Using ADO.NET on `ACCOUNT(Id, Balance)`, transfer an amount between two accounts. Either both updates happen or neither. Reject the transfer when funds are low.

### 9. Session on two servers

After a site moves to two servers behind a load balancer, users are logged out at random. Explain the cause and give three solutions. Which is best?

### 10. Find the bugs

This script never stops an invalid form. Find four faults.

```html
<script>
$("#frm").submit(function () {
  if ($("#phone").value == "") alert("Phone required");
  if (!/\d{10}/.test($("#phone").val())) alert("10 digits");
});
</script>
<script src="jquery.js"></script>
<form id="frm">...</form>
```

### 11. Is EF Core always safe?

Which of these are injectable? Explain.

```csharp
var a = db.Students.Where(s => s.Name == name);
var b = db.Students.FromSqlRaw("SELECT * FROM Students WHERE Name = '" + name + "'");
var c = db.Students.FromSqlInterpolated($"SELECT * FROM Students WHERE Name = {name}");
var d = db.Students.FromSqlRaw("SELECT * FROM Students WHERE Name = {0}", name);
```
How would you let users choose the sort column safely?

### 12. Optimise a Dockerfile

This image is close to 1 GB and rebuilds slowly. Explain and improve it.

```dockerfile
FROM mcr.microsoft.com/dotnet/sdk:8.0
COPY . .
RUN dotnet publish -c Release -o /app
ENTRYPOINT ["dotnet", "/app/MyApp.dll"]
```
