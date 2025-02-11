using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FridgeSystem2.Models
{
    public class HealthDocReport
    {
        [PrimaryKey, AutoIncrement]
        public int HealthDocReportID { get; set; }

        [NotNull]
        public int HealthDocID { get; set; }  // Foreign key referencing the HealthDocSetup table

        [NotNull]
        [MaxLength(50)]
        public string ChefID { get; set; }  // Foreign key referencing the Chef table

        [NotNull]
        [MaxLength(55)]
        public string ItemName { get; set; }

        [NotNull]
        public int Quantity { get; set; }

        [NotNull]
        public string ExpirationDate { get; set; }  // Stored as TEXT (SQLite uses TEXT for dates)
    }
}
