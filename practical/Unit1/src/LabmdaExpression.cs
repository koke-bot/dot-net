namespace parctical.Unit1
{

    //   Short hand of writing anonymous methods is Lambda Expression. It is a more concise way to represent anonymous methods using some special syntax. Lambda expressions are particularly useful for writing inline code that can be passed as arguments to methods or assigned to delegates.
    
           public delegate void WriteMessage(string message);
      class LambdaExpression
    {
 
          public static void Main()
        {
            WriteMessage msg = (message) => Console.WriteLine($"Message: {message}");
            
        }
            
    }

}