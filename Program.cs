﻿
namespace ussd
{
    class BankUssd
    {
        public static void Main(string[] args)
        {
            string be = """
                        Welcome to Bank USSD Service
                        1. Check Balance
                        2. Transfer Money
                        3. Exit
                        """;

            bool running = true;
            while (running)
            {
                DisplayMenu(be);
                string choice = Console.ReadLine();
                running = HandleChoice(choice);
            }
        }

        static void DisplayMenu(string menu)
        {
            Console.Clear();
            Console.WriteLine(menu);
            Console.Write("Enter your choice: ");
        }

        static bool HandleChoice(string choice)
        {
            switch (choice)
            {
                case "1":
                    Console.WriteLine("Your balance is $1000.00");
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                    return true;
                case "2":
                    Console.WriteLine("Enter recipient account number: ");
                    string recipient = Console.ReadLine() ?? string.Empty;
                    Console.WriteLine("Enter amount to transfer: ");
                    string amount = Console.ReadLine() ?? string.Empty;
                    Console.WriteLine($"Transfer of {amount} to {recipient} successful.");
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                    return true;
                case "3":
                    Console.WriteLine("Thank you for using Bank USSD. Goodbye!");
                    return false;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    Console.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                    return true;
            }
        }
    }
}
