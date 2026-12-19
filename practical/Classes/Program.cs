// The program starts here. It runs the lesson whose number you type:
//   dotnet run -- 1
string choice = args.Length > 0 ? args[0] : "";

switch (choice)
{
    case "1": Classes.Lesson01.Demo.Run(); break;
    case "2": Classes.Lesson02.Demo.Run(); break;
    case "3": Classes.Lesson03.Demo.Run(); break;
    case "4": Classes.Lesson04.Demo.Run(); break;
    case "5": Classes.Lesson05.Demo.Run(); break;
    case "6": Classes.Lesson06.Demo.Run(); break;
    case "7": Classes.Lesson07.Demo.Run(); break;
    case "8": Classes.Lesson08.Demo.Run(); break;
    case "9": Classes.Lesson09.Demo.Run(); break;
    case "10": Classes.Lesson10.Demo.Run(); break;
    default: Console.WriteLine("Type a lesson number from 1 to 10, e.g. dotnet run -- 1"); break;
}
