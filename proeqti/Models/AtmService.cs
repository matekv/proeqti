
using ATM.Models;
using ATM.Models;
using System;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.IO;
using System.IO;
using System.Linq;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography;
using System.Text;


using System.Text;

namespace ATM.Models
{
    internal class ATMService
    {
        private readonly string usersFile = "users.txt";
        private readonly string loansFile = "loans.txt";

        private List<User> users = new List<User>();
        private List<LoanRequest> loans = new List<LoanRequest>();

        public ATMService()
        {
            LoadUsers();
            LoadLoans();

            if (!users.Any(u => u.GetRole() == "Admin"))
            {
                users.Add(new Admin(1, "Administrator",
                    "admin@atm.com", HashPassword("Admin123")));

                SaveUsers();
            }
        }

        private string HashPassword(string password)
        {
            byte[] bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes);
        }

        private void LoadUsers()
        {
            if (!File.Exists(usersFile))
                return;

            foreach (string line in File.ReadAllLines(usersFile))
            {
                string[] p = line.Split('|');

                if (p.Length != 6)
                    continue;

                if (!int.TryParse(p[0], out int id) ||
                    !decimal.TryParse(p[5], out decimal balance))
                    continue;

                if (p[4] == "Admin")
                    users.Add(new Admin(id, p[1], p[2], p[3], balance));
                else if (p[4] == "Client")
                    users.Add(new Client(id, p[1], p[2], p[3], balance));
            }
        }

        private void SaveUsers()
        {
            var lines = users.Select(u =>
                $"{u.Id}|{u.Fullname}|{u.Email}|{u.PasswordHash}|{u.GetRole()}|{u.Balance}");

            File.WriteAllLines(usersFile, lines);
        }

        private void LoadLoans()
        {
            if (!File.Exists(loansFile))
                return;

            foreach (string line in File.ReadAllLines(loansFile))
            {
                string[] p = line.Split('|');

                if (p.Length != 4)
                    continue;

                if (int.TryParse(p[0], out int id) &&
                    int.TryParse(p[1], out int userId) &&
                    decimal.TryParse(p[2], out decimal amount))
                {
                    loans.Add(new LoanRequest(id, userId, amount, p[3]));
                }
            }
        }

        private void SaveLoans()
        {
            var lines = loans.Select(l =>
                $"{l.Id}|{l.UserId}|{l.Amount}|{l.Status}");

            File.WriteAllLines(loansFile, lines);
        }

        public bool Register(string fullname, string email, string password)
        {
            fullname = fullname.Trim();
            email = email.Trim();

            if (fullname.Length < 2 ||
                !email.Contains('@') ||
                email.Contains('|') ||
                fullname.Contains('|') ||
                password.Length < 6 ||
                password.Contains('|'))
                return false;

            if (users.Any(u =>
                u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
                return false;

            int id = users.Count == 0 ? 1 : users.Max(u => u.Id) + 1;

            users.Add(new Client(id, fullname, email,
                HashPassword(password), 0));

            SaveUsers();
            return true;
        }

        public User Login(string email, string password)
        {
            string hash = HashPassword(password);

            return users.FirstOrDefault(u =>
                u.Email.Equals(email.Trim(), StringComparison.OrdinalIgnoreCase) &&
                u.PasswordHash == hash);
        }

        public Client GetClient(int id)
        {
            return users.OfType<Client>().FirstOrDefault(u => u.Id == id);
        }

        public bool RequestLoan(Client client, decimal amount)
        {
            if (amount <= 0 || amount > 100000)
                return false;

            int id = loans.Count == 0 ? 1 : loans.Max(l => l.Id) + 1;

            loans.Add(new LoanRequest(id, client.Id, amount));
            SaveLoans();
            return true;
        }

        public List<LoanRequest> GetLoans()
        {
            return loans;
        }

        public bool ProcessLoan(int loanId, bool approve)
        {
            LoanRequest loan = loans.FirstOrDefault(l => l.Id == loanId);

            if (loan == null || loan.Status != "Pending")
                return false;

            if (approve)
            {
                Client client = GetClient(loan.UserId);

                if (client == null)
                    return false;

                client.Deposit(loan.Amount);
                loan.Status = "Approved";
                SaveUsers();
            }
            else
            {
                loan.Status = "Rejected";
            }

            SaveLoans();
            return true;
        }

        public string GetUserName(int id)
        {
            return users.FirstOrDefault(u => u.Id == id)?.Fullname
                ?? "Unknown";
        }

        public void SaveChanges()
        {
            SaveUsers();
        }

    }
}
