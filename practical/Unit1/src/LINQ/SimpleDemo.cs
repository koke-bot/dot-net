using System.Collections;
namespace practical.Unit1.LINQ
{
    
       class SimpleDemo
    {
        

     public static void PrintResult(IEnumerable<int> nums)
        {
               
           foreach(int i in nums)
            {
                 Console.WriteLine(i + " ");
            }
        }

    public static  void Run(){
          int[] Nums = {90,12, 34,21};

          var LinqResult = from i in Nums select i; 
          PrintResult(LinqResult);

          LinqResult = from i in Nums where i > 30 select i; 
          PrintResult(LinqResult);

    }
    }

}