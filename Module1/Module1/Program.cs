using System;
using System.IO;

namespace Module1
{
    class Program
    {
        public delegate string TextOperation(string text);

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            string inputFile = "textPD24.txt";
            string outputFile = "resultPD24.txt";

            File.WriteAllText(outputFile, "--- Результати виконання операцій ---\n\n");

            TextOperation toUpperCase = text => text.ToUpper();
            TextOperation countChars = text => $"Кількість символів у тексті: {text.Length}";
            TextOperation countWords = text =>
            {
                string[] words = text.Split(new char[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                return $"Кількість слів у тексті: {words.Length}";
            };

            ProcessFile(inputFile, outputFile, toUpperCase);
            ProcessFile(inputFile, outputFile, countChars);
            ProcessFile(inputFile, outputFile, countWords);

            Console.WriteLine($"Усі операції виконано! Перевірте файл {outputFile} у папці з програмою.");
            Console.ReadLine();
        }

        static void ProcessFile(string inputFilePath, string outputFilePath, TextOperation operation)
        {
            try
            {
                string text = File.ReadAllText(inputFilePath);
                string result = operation(text);
                File.AppendAllText(outputFilePath, result + Environment.NewLine + "------------------------" + Environment.NewLine);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }
        }
    }
}