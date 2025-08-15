using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace thatsusuapp.Models
{
    public class Payment
    {
        [PrimaryKey, AutoIncrement]
        public int PaymentID { get; set; }
        public int UserID { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; } // "Cash", "Mobile Money", or "Bank"
        public DateTime PaymentDate { get; set; }
        public bool IsCompanyShare { get; set; } // True for 31st payment
    }
}
