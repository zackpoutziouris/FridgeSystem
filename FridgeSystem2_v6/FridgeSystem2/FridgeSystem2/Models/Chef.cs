using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FridgeSystem2.Models
{
    public class Chef
    {
        [PrimaryKey]
        [MaxLength(50)]
        public string ChefID { get; set; }

        [NotNull]
        [MaxLength(50)]
        public string ChefPass { get; set; }

        [NotNull]
        public int ChefRearDoorOTP { get; set; }

        [NotNull]
        [MaxLength(50)]
        public string RestaurantAddress { get; set; }
    }
}
