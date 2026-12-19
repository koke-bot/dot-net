## LINQ: Language Integrated Query 
  Using LINQ We can Write Queries on a wide variety of data sources like Arrays, Collections, DB Tables, Data Set's, XML Data. 
  - Syntax: FROM <alias> in <coll | arr> [<clauses>] SELECT <alias>
  ``` csharp
  // Example:
   int arr[] ={1,2,3,4,5,6};
   var brr = from i in arr select i;
      brr = from i in arr where i > 40 select i;
      brr = from i in arr where i > 40 orderby i select i; 
      brr = from i in arr where i > 40 orderby i descending select i;  

   ```

## Usage of LINQ: 
   - LINQ -> Object, 
   - LINQ -> Databases, 
   - LINQ -> XML, 

## LINQ --> Database: SQL One: 
 - Query to work with relational db i.e SQL Server, 
 - Not query the data but also perform CRUD operations, 
  {Not knowing about ADO.NET}

  Runtime Syntax Checking of SQL stmt ---> Done by DB Server in ADO.NET, {type safe}
                                      ----> Done by C# Compiler Itself 