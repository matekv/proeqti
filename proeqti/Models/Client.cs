using System;
using System.Collections.Generic;
using System.Text;


namespace ATM.Models
{
    internal class Client : User
    {
        internal Client(int id, string fullname, string email,
            string passwordHash, decimal balance = 100m)
            : base(id, fullname, email, passwordHash, balance)
        {
        }

        public override string GetRole()
        {
            return "Client";
        }

        public bool Deposit(decimal amount)
        {
            if (amount <= 0)
                return false;

            Balance += amount;
            return true;
        }

        public bool Withdraw(decimal amount)
        {
            if (amount <= 0 || amount > Balance)
                return false;

            Balance -= amount;
            return true;
        }
    }
}
