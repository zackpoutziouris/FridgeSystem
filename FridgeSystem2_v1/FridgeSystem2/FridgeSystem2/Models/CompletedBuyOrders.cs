using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FridgeSystem2.Models
{
    public class CompletedBuyOrders
    {
        [PrimaryKey]
        public int CompletedBuyOrderID { get; set; }

        [NotNull]
        public string ChefID { get; set; }  // Foreign key referencing the Chef table

        [NotNull]
        public string OrderDate { get; set; }

        [NotNull]
        [MaxLength(50)]
        public string SupplierName { get; set; }

        [NotNull]
        [MaxLength(50)]
        public string RestaurantAddress { get; set; }
    }
}
