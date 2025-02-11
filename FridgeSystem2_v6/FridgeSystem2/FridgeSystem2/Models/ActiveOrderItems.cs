using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FridgeSystem2.Models
{
    public class ActiveOrderItems
    {
        [PrimaryKey, AutoIncrement]
        public int ActiveOrderItemID { get; set; }

        [NotNull]
        public int ActiveBuyOrderID { get; set; }  // Foreign key reference to ActiveBuyOrders table

        [NotNull]
        [MaxLength(50)]
        public string ItemName { get; set; }

        [NotNull]
        public int ItemQuantity { get; set; }
    }
}
