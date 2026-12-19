using System; 

namespace practical.Unit1
{
    public delegate string StringOperation(string name);
    public class AnonymousDelegate
    {
        

        public static void Main(string[] args)
        {
            StringOperation Operation = delegate(string name)
            {
                return $"Hello, {name}!";
            };
            Operation("Saugat");
        
        }
    }
}