using System;
namespace ice_Task3
{
    internal class Program
    {
        private delegate void MessageDelegate(string message);

        private static void DisplayMessage(string message)
        {
            Console.WriteLine(message);
        }

        private static void Main(string[] args)
        {
            MessageDelegate del = DisplayMessage;

            del("System Message: Update complete");

            MessageDelegate lambdaDel = (message) => Console.WriteLine(message);
            lambdaDel("Lambda Message: Welcome User");
        }
    }
}
