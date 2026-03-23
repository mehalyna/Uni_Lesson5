namespace Uni_Lesson5.AnonymousTypes
{
    internal class AnonymousTypesAndMethodsDemo
    {
        public static void Run()
        {
            Console.WriteLine("=== ANONYMOUS TYPES AND METHODS DEMO ===\n");

            // 1. Anonymous Types
            Console.WriteLine("1. Anonymous Types:");
            var student = new { Name = "John Doe", Age = 21, Major = "Computer Science" };
            Console.WriteLine($"Student: {student.Name}, Age: {student.Age}, Major: {student.Major}");

            var product = new { Id = 101, Name = "Laptop", Price = 999.99, InStock = true };
            Console.WriteLine($"Product: {product.Name}, Price: ${product.Price}, In Stock: {product.InStock}");

            // Array of anonymous types
            var students = new[]
            {
                new { Name = "Alice", Grade = 95 },
                new { Name = "Bob", Grade = 87 },
                new { Name = "Charlie", Grade = 92 }
            };

            Console.WriteLine("\nStudents:");
            foreach (var s in students)
            {
                Console.WriteLine($"  {s.Name}: {s.Grade}");
            }

            // 2. Anonymous Methods (using delegate keyword)
            Console.WriteLine("\n2. Anonymous Methods:");
            
            Func<int, int, int> add = delegate (int a, int b)
            {
                return a + b;
            };
            Console.WriteLine($"5 + 3 = {add(5, 3)}");

            Action<string> greet = delegate (string name)
            {
                Console.WriteLine($"Hello, {name}!");
            };
            greet("Anonymous Method");

            // 3. Lambda Expressions (modern anonymous methods)
            Console.WriteLine("\n3. Lambda Expressions:");
            
            Func<int, int, int> multiply = (a, b) => a * b;
            Console.WriteLine($"5 * 3 = {multiply(5, 3)}");

            Func<int, bool> isEven = num => num % 2 == 0;
            Console.WriteLine($"Is 4 even? {isEven(4)}");
            Console.WriteLine($"Is 7 even? {isEven(7)}");

            // 4. Using with LINQ
            Console.WriteLine("\n4. Anonymous Types with LINQ:");
            int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            
            var evenNumbers = numbers.Where(n => n % 2 == 0).ToList();
            Console.WriteLine($"Even numbers: {string.Join(", ", evenNumbers)}");

            var numberInfo = numbers
                .Where(n => n > 5)
                .Select(n => new { Number = n, Square = n * n, IsEven = n % 2 == 0 });

            Console.WriteLine("\nNumber Information (for numbers > 5):");
            foreach (var info in numberInfo)
            {
                Console.WriteLine($"  Number: {info.Number}, Square: {info.Square}, Even: {info.IsEven}");
            }

            // 5. Complex anonymous method example
            Console.WriteLine("\n5. Complex Anonymous Method:");
            List<int> scores = new List<int> { 45, 78, 92, 34, 88, 67, 95 };
            
            int passingScore = 60;
            var result = scores.FindAll(delegate (int score)
            {
                return score >= passingScore;
            });

            Console.WriteLine($"Passing scores (>= {passingScore}): {string.Join(", ", result)}");

            // Same using lambda
            var result2 = scores.FindAll(score => score >= passingScore);
            Console.WriteLine($"Using lambda: {string.Join(", ", result2)}");

            Console.WriteLine();
        }
    }
}