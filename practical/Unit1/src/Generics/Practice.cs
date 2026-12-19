using System.Collections;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Security.Permissions;

namespace practical.Unit1
{
    
      class GenericUsage
    {
        
          public Dictionary<string, int> ContactInfo = new Dictionary<string, int>();

          public void AddContactInfo(string Name, int Num)
        {
              ContactInfo.Add(Name, Num);
        }

        public void UpdateContactInfo(string Name, int Num)
        {
              ContactInfo[Name] = Num;  
        }

        public void Run()
        {
              AddContactInfo("Ram", 12334);
              AddContactInfo("Ram", 12334);
              AddContactInfo("Ram", 12904);

              if(ContactInfo.TryGetValue("Ram", out int value))
            {
                  Console.WriteLine(value);
            }
        }


    }

     class Box<T>
    {
        
          private T item; 

          public T Item{set { item = value;} get {return item;}}

          public Box(T val)
        {
              item = val;
        }

        public void Show()
        {
              Console.WriteLine($"Item is  of type {item.GetType} and value is {item}");
        }

        public static void Main()
        {
              Box<int> box1 = new Box<int>(10);
              Console.WriteLine(box1.Item);
              box1.Show();

              Box<string> box2 = new Box<string>("Saugat");
              Console.WriteLine(box2.Item);
              box2.Show();
        }

    }


    //  Self Exception Handling: 

    class InvalidSubjectException : Exception
    {
         public InvalidSubjectException(string message) : base(message){}

    }


    public class Subject
    {
        
         public static void CheckSubject(string subject)
        {

              if(subject == "C#")
            {
                 Console.WriteLine("Correct Subject");
            }
            else
            {
                  throw new InvalidSubjectException("Only C# is allowed");
            }
            
        }


    public static void Main()
        {
            try
            {
                 CheckSubject("C");
            }catch(InvalidSubjectException e)
            {
                  Console.WriteLine(e.Message);
            }

        }
    }


     class DeveloperAttribute : Attribute
    {
        
          public string Name{get; private set;}

          private string? TeamName;
          public string Team{get {return TeamName ?? "Default Team";} set{ TeamName = value ;}}

          public DeveloperAttribute(string name)
        {
              Name = name; 
        }

    }

    class DeveloperCode
    {

     [DeveloperAttribute("Saugat", Team ="Bravo")]
      private string? CodeTour;

    }


}
