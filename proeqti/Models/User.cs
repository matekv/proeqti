using System;
using System.Collections.Generic;
using System.Text;


namespace ATM.Models
{
    internal abstract class User
    {
        public int Id { get; private set; }
        public string Fullname { get; private set; }
        public string Email { get; private set; }
        public string PasswordHash { get; private set; }
        public decimal Balance { get; protected set; }

        protected User(int id, string fullname, string email,
            string passwordHash, decimal balance)
        {
            Id = id;
            Fullname = fullname;
            Email = email;
            PasswordHash = passwordHash;
            Balance = balance;
        }

        public abstract string GetRole();
    }
}
