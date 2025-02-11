using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FridgeSystem2.Models
{
    public class OTPRequests
    {
        [PrimaryKey, AutoIncrement]
        public int OttpRequestID { get; set; }

        [NotNull]
        public string ChefID { get; set; }  // Foreign key to Chef table

        [NotNull]
        public string DriverID { get; set; }  // Foreign key to Driver table

        [NotNull, MaxLength(50)]
        public string DriverFullName { get; set; }

        // Set default value for Accepted in the constructor
        public int Accepted { get; set; } = 0;  // Default value of 0

        [NotNull]
        public int ActiveBuyOrderID { get; set; }  // Foreign key to ActiveBuyOrders table
    }
}
