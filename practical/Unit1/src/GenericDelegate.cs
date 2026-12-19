// Function i.e FUNC delegate, 
// Action delegate, Predicate delegate, Event delegate, Anonymous delegate, Lambda expression
namespace practical.Unit1
{
    

     public class GenericDelegate
    {

         public static void Run()
        {

            // You can define the num of args for the function using a template called Func that holds delegate parameters acc to the types you defined.
             Func<int, int, float> AddResult = (a, b) => a + b;

             float resultValue =  AddResult(1,2);

             Console.WriteLine($"Result of addition is: {resultValue}");

             Action<string, string> ConcatStrings = (word1, word2) => Console.WriteLine(word1 + " " + word2);
             ConcatStrings("Saugat", "Gurung");

             Predicate<int> IsAdult = (age) => age > 18; 
             Console.WriteLine(IsAdult(21));
        }

    }

}

