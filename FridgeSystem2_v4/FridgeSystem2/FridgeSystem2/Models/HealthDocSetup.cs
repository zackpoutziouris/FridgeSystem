using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FridgeSystem2.Models
{
    public class HealthDocSetup
    {
        [PrimaryKey, AutoIncrement]
        public int HealthDocID { get; set; }

        [NotNull]
        public string ChefID { get; set; }  // Foreign key referencing the Chef table

        [NotNull]
        public string StartDate { get; set; }  // Stored as TEXT (SQLite uses TEXT for dates)

        [NotNull]
        public string EndDate { get; set; }  // Stored as TEXT (SQLite uses TEXT for dates)
    }
}
