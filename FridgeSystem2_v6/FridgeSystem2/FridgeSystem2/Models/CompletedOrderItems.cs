using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FridgeSystem2.Models
{
    public class CompletedOrderItems
    {
        [PrimaryKey]
        public int CompletedOrderItemID { get; set; }

        [NotNull]
        public int CompletedBuyOrderID { get; set; }  // Foreign key referencing the CompletedBuyOrders table

        [NotNull]
        [MaxLength(50)]
        public string ItemName { get; set; }

        [NotNull]
        [MaxLength(50)]
        public string ItemQuantity { get; set; }

        [NotNull]
        [MaxLength(50)]
        public string QuantityDelivered { get; set; }
    }
}
