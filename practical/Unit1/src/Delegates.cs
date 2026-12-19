using System; 

namespace practical.Unit1
{

    //  Defn of delegates: 
    public delegate void MathOperation(int num1, int num2);
    public class Delegates
    {
        
           public void AddNumbers(int num1, int num2)
        {
            Console.WriteLine($"Sum of {num1} and {num2} is: {num1 + num2}");
        }


         public static void PerformMathOperation(int num1,int num2, MathOperation operation)
        {
             Console.WriteLine("Perform Your Operation");
             operation.Invoke(num1, num2);
        }
         
         public static void Main()
        {
              PerformMathOperation(10,20, new Delegates().AddNumbers);
        }

    }
}