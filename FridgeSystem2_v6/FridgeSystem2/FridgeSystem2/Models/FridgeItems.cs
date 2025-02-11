using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FridgeSystem2.Models
{
    public class FridgeItems
    {
        [PrimaryKey]
        [MaxLength(50)]
        public string ItemName { get; set; }

        [PrimaryKey]
        public string ExpirationDate { get; set; }  // Composite primary key part

        [PrimaryKey]
        [MaxLength(50)]
        public string ChefID { get; set; }  // Foreign key referencing the Chef table

        [NotNull]
        public int ItemQuantity { get; set; }

        [NotNull]
        public int HasBeenAddedToHealthDocument { get; set; }

        [NotNull]
        public int Threshold { get; set; }
    }
}
