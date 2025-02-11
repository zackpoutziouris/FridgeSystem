using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FridgeSystem2.Models
{
    public class ActiveBuyOrders
    {
        [PrimaryKey, AutoIncrement]
        public int ActiveBuyOrderID { get; set; }

        [NotNull]
        [MaxLength(50)]
        public string ChefID { get; set; }

        [NotNull]
        public string OrderDate { get; set; }  // Text data type (you may want to convert it to DateTime later if needed)

        [NotNull]
        [MaxLength(50)]
        public string SupplierName { get; set; }

        [NotNull]
        [MaxLength(50)]
        public string RestaurantAddress { get; set; }
    }
}
