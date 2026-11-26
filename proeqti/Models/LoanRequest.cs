using System;
using System.Collections.Generic;
using System.Text;


namespace ATM.Models
{
    internal class LoanRequest
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; }

        public LoanRequest(int id, int userId, decimal amount,
            string status = "Pending")
        {
            Id = id;
            UserId = userId;
            Amount = amount;
            Status = status;
        }
    }
}
