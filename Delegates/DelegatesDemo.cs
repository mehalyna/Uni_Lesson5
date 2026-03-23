namespace Uni_Lesson5.Delegates
{
    // Delegate declarations
    public delegate void NotifyDelegate(string message);
    public delegate int MathOperationDelegate(int a, int b);
    public delegate bool FilterDelegate<T>(T item);

    internal class DelegatesDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== DELEGATES DEMO ===\n");

            // 1. Simple delegate
            NotifyDelegate notify = DisplayMessage;
            notify("Hello from delegate!");

            // 2. Multicast delegates
            NotifyDelegate multicast = DisplayMessage;
            multicast += LogMessage;
            multicast += SendAlert;
            Console.WriteLine("\nMulticast delegate:");
            multicast("Important notification");

            // 3. Delegate with return value
            MathOperationDelegate add = Add;
            MathOperationDelegate multiply = Multiply;
            Console.WriteLine($"\n5 + 3 = {add(5, 3)}");
            Console.WriteLine($"5 * 3 = {multiply(5, 3)}");

            // 4. Generic delegate
            FilterDelegate<int> isEven = IsEven;
            int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            Console.WriteLine("\nFiltering even numbers:");
            foreach (int num in numbers)
            {
                if (isEven(num))
                    Console.Write($"{num} ");
            }
            Console.WriteLine("\n");

            // 5. Built-in delegates (Func, Action, Predicate)
            Func<int, int, int> subtract = (a, b) => a - b;
            Action<string> print = msg => Console.WriteLine($"Action: {msg}");
            Predicate<int> isPositive = x => x > 0;

            Console.WriteLine($"10 - 3 = {subtract(10, 3)}");
            print("Using built-in Action delegate");
            Console.WriteLine($"Is 5 positive? {isPositive(5)}");
        }

        static void DisplayMessage(string message)
        {
            Console.WriteLine($"Display: {message}");
        }

        static void LogMessage(string message)
        {
            Console.WriteLine($"Log: {message}");
        }

        static void SendAlert(string message)
        {
            Console.WriteLine($"Alert: {message}");
        }

        static int Add(int a, int b) => a + b;
        static int Multiply(int a, int b) => a * b;
        static bool IsEven(int number) => number % 2 == 0;
    }
}