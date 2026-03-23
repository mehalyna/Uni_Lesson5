namespace Uni_Lesson5.FileOperations
{
    internal class FileOperationsDemo
    {
        private const string DemoDirectory = "DemoFiles";
        private const string TextFile = "sample.txt";
        private const string CsvFile = "data.csv";
        private const string LogFile = "log.txt";

        public static void Run()
        {
            Console.WriteLine("=== FILE OPERATIONS DEMO ===\n");

            try
            {
                // Create demo directory
                SetupDemoDirectory();

                // 1. Writing to files
                WriteTextFile();

                // 2. Reading from files
                ReadTextFile();

                // 3. Appending to files
                AppendToFile();

                // 4. Working with CSV files
                WorkWithCsvFile();

                // 5. File and Directory information
                DisplayFileInfo();

                // 6. File operations (copy, move, delete)
                FileOperations();

                // 7. Working with streams
                WorkWithStreams();

                // 8. Reading and writing lines
                WorkWithLines();

                Console.WriteLine("\nDemo completed successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        private static void SetupDemoDirectory()
        {
            if (!Directory.Exists(DemoDirectory))
            {
                Directory.CreateDirectory(DemoDirectory);
                Console.WriteLine($"Created directory: {DemoDirectory}\n");
            }
        }

        private static void WriteTextFile()
        {
            Console.WriteLine("1. Writing to text file:");
            string path = Path.Combine(DemoDirectory, TextFile);
            
            string content = "Hello, this is a demo file!\nThis is the second line.\nThis is the third line.";
            File.WriteAllText(path, content);
            
            Console.WriteLine($"   Written to: {path}\n");
        }

        private static void ReadTextFile()
        {
            Console.WriteLine("2. Reading from text file:");
            string path = Path.Combine(DemoDirectory, TextFile);
            
            string content = File.ReadAllText(path);
            Console.WriteLine($"   Content:\n{content}\n");
        }

        private static void AppendToFile()
        {
            Console.WriteLine("3. Appending to file:");
            string path = Path.Combine(DemoDirectory, TextFile);
            
            File.AppendAllText(path, "\nThis line was appended!");
            
            string content = File.ReadAllText(path);
            Console.WriteLine($"   Updated content:\n{content}\n");
        }

        private static void WorkWithCsvFile()
        {
            Console.WriteLine("4. Working with CSV file:");
            string path = Path.Combine(DemoDirectory, CsvFile);
            
            // Write CSV
            List<string> csvLines = new List<string>
            {
                "Id,Name,Age,City",
                "1,Alice,25,New York",
                "2,Bob,30,Los Angeles",
                "3,Charlie,28,Chicago",
                "4,Diana,32,Houston"
            };
            
            File.WriteAllLines(path, csvLines);
            Console.WriteLine($"   CSV file created: {path}");
            
            // Read and parse CSV
            string[] lines = File.ReadAllLines(path);
            Console.WriteLine("   CSV Contents:");
            foreach (string line in lines)
            {
                Console.WriteLine($"   {line}");
            }
            Console.WriteLine();
        }

        private static void DisplayFileInfo()
        {
            Console.WriteLine("5. File and Directory Information:");
            string path = Path.Combine(DemoDirectory, TextFile);
            
            FileInfo fileInfo = new FileInfo(path);
            Console.WriteLine($"   File: {fileInfo.Name}");
            Console.WriteLine($"   Full Path: {fileInfo.FullName}");
            Console.WriteLine($"   Size: {fileInfo.Length} bytes");
            Console.WriteLine($"   Created: {fileInfo.CreationTime}");
            Console.WriteLine($"   Last Modified: {fileInfo.LastWriteTime}");
            Console.WriteLine($"   Extension: {fileInfo.Extension}");
            
            DirectoryInfo dirInfo = new DirectoryInfo(DemoDirectory);
            Console.WriteLine($"\n   Directory: {dirInfo.Name}");
            Console.WriteLine($"   Files in directory:");
            foreach (FileInfo file in dirInfo.GetFiles())
            {
                Console.WriteLine($"     - {file.Name} ({file.Length} bytes)");
            }
            Console.WriteLine();
        }

        private static void FileOperations()
        {
            Console.WriteLine("6. File Operations (Copy, Delete):");
            
            string sourcePath = Path.Combine(DemoDirectory, TextFile);
            string copyPath = Path.Combine(DemoDirectory, "copy_" + TextFile);
            
            // Copy file
            File.Copy(sourcePath, copyPath, true);
            Console.WriteLine($"   Copied {TextFile} to copy_{TextFile}");
            
            // Check if file exists
            Console.WriteLine($"   Does copy exist? {File.Exists(copyPath)}");
            
            // Delete copied file
            File.Delete(copyPath);
            Console.WriteLine($"   Deleted copy_{TextFile}");
            Console.WriteLine($"   Does copy exist now? {File.Exists(copyPath)}\n");
        }

        private static void WorkWithStreams()
        {
            Console.WriteLine("7. Working with Streams:");
            string path = Path.Combine(DemoDirectory, LogFile);
            
            // Writing with StreamWriter
            using (StreamWriter writer = new StreamWriter(path))
            {
                writer.WriteLine($"Log Entry: {DateTime.Now}");
                writer.WriteLine("Application started");
                writer.WriteLine("Processing data...");
                writer.WriteLine("Application finished");
            }
            
            Console.WriteLine($"   Log file created: {path}");
            
            // Reading with StreamReader
            using (StreamReader reader = new StreamReader(path))
            {
                Console.WriteLine("   Log contents:");
                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    Console.WriteLine($"   {line}");
                }
            }
            Console.WriteLine();
        }

        private static void WorkWithLines()
        {
            Console.WriteLine("8. Reading and Writing Lines:");
            string path = Path.Combine(DemoDirectory, "numbers.txt");
            
            // Write lines
            List<string> lines = new List<string>();
            for (int i = 1; i <= 5; i++)
            {
                lines.Add($"Line {i}: Number {i * 10}");
            }
            File.WriteAllLines(path, lines);
            
            Console.WriteLine($"   Written {lines.Count} lines to {path}");
            
            // Read lines
            string[] readLines = File.ReadAllLines(path);
            Console.WriteLine("   Reading lines:");
            foreach (string line in readLines)
            {
                Console.WriteLine($"   {line}");
            }
            Console.WriteLine();
        }
    }
}