namespace Uni_Lesson5.ExtensionMethods
{
    // Extension methods must be in a static class
    public static class StringExtensions
    {
        // Extension method for string
        public static string Reverse(this string str)
        {
            char[] array = str.ToCharArray();
            Array.Reverse(array);
            return new string(array);
        }

        public static int WordCount(this string str)
        {
            return str.Split(new[] { ' ', '\t', '\n' }, StringSplitOptions.RemoveEmptyEntries).Length;
        }

        public static string ToTitleCase(this string str)
        {
            if (string.IsNullOrEmpty(str))
                return str;

            var words = str.Split(' ');
            for (int i = 0; i < words.Length; i++)
            {
                if (words[i].Length > 0)
                {
                    words[i] = char.ToUpper(words[i][0]) + words[i].Substring(1).ToLower();
                }
            }
            return string.Join(' ', words);
        }
    }

    public static class IntExtensions
    {
        public static bool IsEven(this int number)
        {
            return number % 2 == 0;
        }

        public static bool IsPrime(this int number)
        {
            if (number <= 1) return false;
            if (number == 2) return true;
            if (number % 2 == 0) return false;

            for (int i = 3; i * i <= number; i += 2)
            {
                if (number % i == 0)
                    return false;
            }
            return true;
        }

        public static int Factorial(this int number)
        {
            if (number < 0)
                throw new ArgumentException("Factorial is not defined for negative numbers");
            if (number == 0 || number == 1)
                return 1;

            int result = 1;
            for (int i = 2; i <= number; i++)
            {
                result *= i;
            }
            return result;
        }
    }

    public static class ListExtensions
    {
        public static void PrintAll<T>(this List<T> list)
        {
            Console.WriteLine($"List contents ({list.Count} items):");
            foreach (var item in list)
            {
                Console.WriteLine($"  - {item}");
            }
        }

        public static List<T> Shuffle<T>(this List<T> list)
        {
            Random rng = new Random();
            List<T> shuffled = new List<T>(list);
            int n = shuffled.Count;
            while (n > 1)
            {
                n--;
                int k = rng.Next(n + 1);
                T value = shuffled[k];
                shuffled[k] = shuffled[n];
                shuffled[n] = value;
            }
            return shuffled;
        }
    }

    internal class ExtensionMethodsDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== EXTENSION METHODS DEMO ===\n");

            // 1. String extensions
            Console.WriteLine("1. String Extensions:");
            string text = "Hello, World!";
            Console.WriteLine($"Original: {text}");
            Console.WriteLine($"Reversed: {text.Reverse()}");
            
            string sentence = "This is a sample sentence for testing";
            Console.WriteLine($"\nSentence: {sentence}");
            Console.WriteLine($"Word count: {sentence.WordCount()}");
            
            string title = "the quick BROWN fox";
            Console.WriteLine($"\nOriginal: {title}");
            Console.WriteLine($"Title Case: {title.ToTitleCase()}");

            // 2. Int extensions
            Console.WriteLine("\n2. Integer Extensions:");
            int number = 7;
            Console.WriteLine($"{number} is even: {number.IsEven()}");
            Console.WriteLine($"{number} is prime: {number.IsPrime()}");
            
            number = 5;
            Console.WriteLine($"\nFactorial of {number}: {number.Factorial()}");

            Console.WriteLine("\nPrime numbers from 1 to 20:");
            for (int i = 1; i <= 20; i++)
            {
                if (i.IsPrime())
                    Console.Write($"{i} ");
            }
            Console.WriteLine();

            // 3. List extensions
            Console.WriteLine("\n3. List Extensions:");
            List<string> fruits = new List<string> { "Apple", "Banana", "Cherry", "Date", "Elderberry" };
            fruits.PrintAll();

            Console.WriteLine("\nShuffled list:");
            var shuffled = fruits.Shuffle();
            shuffled.PrintAll();

            Console.WriteLine();
        }
    }
}