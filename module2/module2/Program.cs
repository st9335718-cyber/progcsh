using System;
using System.IO;

namespace Module2
{
    class MessagePublisher
    {
        public event Action<string> OnMessageSent;

        public void Send(string message)
        {
            OnMessageSent?.Invoke(message);
        }
    }

    class FileLogger
    {
        private string logFile = "logPD24.txt";

        public void Subscribe(MessagePublisher publisher)
        {
            publisher.OnMessageSent += LogMessage;
        }

        private void LogMessage(string message)
        {
            string time = DateTime.Now.ToString("HH:mm:ss");
            string logEntry = $"[{time}] {message}{Environment.NewLine}";
            File.AppendAllText(logFile, logEntry);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            MessagePublisher publisher = new MessagePublisher();
            FileLogger logger = new FileLogger();

            logger.Subscribe(publisher);

            Console.WriteLine("Введіть 4 повідомлення:");

            for (int i = 0; i < 4; i++)
            {
                string input = Console.ReadLine();
                publisher.Send(input);
            }

            Console.WriteLine("Готово! Перевірте файл logPD24.txt у папці з програмою.");
            Console.ReadLine();
        }
    }
}