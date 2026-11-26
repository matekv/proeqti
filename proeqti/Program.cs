

using ATM.Models;
using System;
using System.Globalization;
using System.Linq;

namespace ATM
{
    class Program
    {
        static ATMService service = new ATMService();

        static void Main()
        {
            while (true)
            {
                Console.WriteLine("\n=== ATM ===");
                Console.WriteLine("1. Register");
                Console.WriteLine("2. Login");
                Console.WriteLine("0. Exit");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Register();
                        break;
                    case "2":
                        Login();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }

        static void Register()
        {
            Console.Write("Full name: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("Email: ");
            string email = Console.ReadLine() ?? "";

            Console.Write("Password (minimum 6 characters): ");
            string password = Console.ReadLine() ?? "";

            try
            {
                if (service.Register(name, email, password))
                    Console.WriteLine("Registration successful.");
                else
                    Console.WriteLine("Invalid information or email already exists.");
            }
            catch (Exception)
            {
                Console.WriteLine("Registration failed.");
            }
        }

        static void Login()
        {
            Console.Write("Email: ");
            string email = Console.ReadLine() ?? "";

            Console.Write("Password: ");
            string password = Console.ReadLine() ?? "";

            User user = service.Login(email, password);

            if (user == null)
            {
                Console.WriteLine("Incorrect email or password.");
                return;
            }

            if (user is Admin admin)
                AdminMenu(admin);
            else if (user is Client client)
                ClientMenu(client);
        }

        static void ClientMenu(Client client)
        {
            while (true)
            {
                Console.WriteLine($"\nWelcome, {client.Fullname}");
                Console.WriteLine("1. Check balance");
                Console.WriteLine("2. Deposit money");
                Console.WriteLine("3. Withdraw money");
                Console.WriteLine("4. Request a loan");
                Console.WriteLine("5. View loan requests");
                Console.WriteLine("0. Logout");

                switch (Console.ReadLine())
                {
                    case "1":
                        Console.WriteLine($"Balance: {client.Balance:F2} GEL");
                        break;

                    case "2":
                        decimal deposit = ReadAmount("Amount to deposit: ");

                        if (client.Deposit(deposit))
                        {
                            SaveClientChanges();
                            Console.WriteLine("Deposit successful.");
                        }
                        else
                            Console.WriteLine("Amount must be greater than zero.");

                        break;

                    case "3":
                        decimal withdraw = ReadAmount("Amount to withdraw: ");

                        if (client.Withdraw(withdraw))
                        {
                            SaveClientChanges();
                            Console.WriteLine("Withdrawal successful.");
                        }
                        else
                            Console.WriteLine("Invalid amount or insufficient funds.");

                        break;

                    case "4":
                        decimal loanAmount = ReadAmount("Loan amount: ");

                        if (service.RequestLoan(client, loanAmount))
                            Console.WriteLine("Loan request submitted.");
                        else
                            Console.WriteLine("Invalid loan amount. Maximum: 100000 GEL.");

                        break;

                    case "5":
                        var requests = service.GetLoans()
                            .Where(l => l.UserId == client.Id);

                        foreach (var loan in requests)
                            Console.WriteLine(
                                $"ID: {loan.Id} | Amount: {loan.Amount:F2} GEL | Status: {loan.Status}");

                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }

        static void AdminMenu(Admin admin)
        {
            while (true)
            {
                Console.WriteLine($"\nWelcome, {admin.Fullname}");
                Console.WriteLine("1. View loan requests");
                Console.WriteLine("2. Process loan request");
                Console.WriteLine("0. Logout");

                switch (Console.ReadLine())
                {
                    case "1":
                        foreach (var loan in service.GetLoans())
                        {
                            Console.WriteLine(
                                $"ID: {loan.Id} | Client: {service.GetUserName(loan.UserId)} | Amount: {loan.Amount:F2} GEL | Status: {loan.Status}");
                        }

                        break;

                    case "2":
                        int id = ReadInteger("Loan request ID: ");

                        var request = service.GetLoans()
                            .FirstOrDefault(l => l.Id == id);

                        if (request == null || request.Status != "Pending")
                        {
                            Console.WriteLine("Pending request not found.");
                            break;
                        }

                        Console.WriteLine("1. Approve");
                        Console.WriteLine("2. Reject");

                        string choice = Console.ReadLine();

                        if (choice == "1" || choice == "2")
                        {
                            bool success = service.ProcessLoan(
                                id, choice == "1");

                            Console.WriteLine(success
                                ? "Request processed."
                                : "Could not process request.");
                        }
                        else
                        {
                            Console.WriteLine("Invalid choice.");
                        }

                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }

        static decimal ReadAmount(string message)
        {
            while (true)
            {
                Console.Write(message);
                string input = Console.ReadLine() ?? "";

                if (decimal.TryParse(
                    input,
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out decimal amount) && amount > 0)
                {
                    return amount;
                }

                Console.WriteLine("Enter a valid positive amount.");
            }
        }

        static int ReadInteger(string message)
        {
            while (true)
            {
                Console.Write(message);

                if (int.TryParse(Console.ReadLine(), out int number) &&
                    number > 0)
                {
                    return number;
                }

                Console.WriteLine("Enter a valid positive number.");
            }
        }
        
        static void SaveClientChanges()
        {
            service.SaveChanges();
        }
    }
}
