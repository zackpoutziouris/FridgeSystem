using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FridgeSystem2.Models
{
    public class Notifications
    {
        [PrimaryKey, AutoIncrement]
        public int NotificationID { get; set; }

        [NotNull]
        public string DateOfNotification { get; set; }  // Stored as TEXT (SQLite uses TEXT for dates)

        [NotNull, MaxLength(100)]
        public string NotificationMessage { get; set; }

        [NotNull]
        public string ChefID { get; set; }  // Foreign key referencing the Chef table
    }
}
