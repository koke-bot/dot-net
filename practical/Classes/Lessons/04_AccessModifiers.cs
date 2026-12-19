// using System; 

namespace Classes.Lesson04
{
    
    public  class AccessModifiers
    {
         public string name = "Public Access MOdifier";

          protected string name1 = "Protected Access Modifier";

            internal string name3 = "Internal Access Modifier";

            protected internal string name4 = "Protected Internal Access Modifier";


}

//  class Demo
//     {
//           public static void Run()
//         {
//             // Simple Access Modifier that can be accessed from anywhere from the project or different assembly
//             AccessModifiers acc1 = new AccessModifiers();
//             Console.WriteLine(acc1.name);

//         }
//     }

 class Demo : AccessModifiers
    {
           public  static void Run()
        {
                //  Accessing the protected one: 
                // Console.WriteLine(this.name1);
        }
    }

}