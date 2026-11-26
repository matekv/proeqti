using ATM.Models;
using System;
using System.Collections.Generic;
using System.Text;


namespace ATM.Models
{
    internal class Admin : User
    {
        internal Admin(int id, string fullname, string email,
            string passwordHash, decimal balance = 0)
            : base(id, fullname, email, passwordHash, balance)
        {
        }

        public override string GetRole()
        {
            return "Admin";
        }
        //    Email: admin@atm.com
        //    Password: Admin123
    }
}

