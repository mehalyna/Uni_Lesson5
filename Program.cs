namespace Uni_Lesson5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("====================================");
            Console.WriteLine("   C# ADVANCED FEATURES DEMO");
            Console.WriteLine("====================================\n");

            while (true)
            {
                Console.WriteLine("Select a demo to run:");
                Console.WriteLine("1. Delegates");
                Console.WriteLine("2. Events");
                Console.WriteLine("3. Anonymous Types and Methods");
                Console.WriteLine("4. Extension Methods");
                Console.WriteLine("5. File Operations");
                Console.WriteLine("6. Run All Demos");
                Console.WriteLine("0. Exit");
                Console.Write("\nEnter your choice: ");

                string? choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        Delegates.DelegatesDemo.Run();
                        break;
                    case "2":
                        Events.EventsDemo.Run();
                        break;
                    case "3":
                        AnonymousTypes.AnonymousTypesAndMethodsDemo.Run();
                        break;
                    case "4":
                        ExtensionMethods.ExtensionMethodsDemo.Run();
                        break;
                    case "5":
                        FileOperations.FileOperationsDemo.Run();
                        break;
                    case "6":
                        RunAllDemos();
                        break;
                    case "0":
                        Console.WriteLine("Goodbye!");
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.\n");
                        break;
                }

                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                Console.Clear();
            }
        }

        static void RunAllDemos()
        {
            Delegates.DelegatesDemo.Run();
            Console.WriteLine("\n" + new string('=', 50) + "\n");

            Events.EventsDemo.Run();
            Console.WriteLine("\n" + new string('=', 50) + "\n");

            AnonymousTypes.AnonymousTypesAndMethodsDemo.Run();
            Console.WriteLine("\n" + new string('=', 50) + "\n");

            ExtensionMethods.ExtensionMethodsDemo.Run();
            Console.WriteLine("\n" + new string('=', 50) + "\n");

            FileOperations.FileOperationsDemo.Run();
        }
    }
}
