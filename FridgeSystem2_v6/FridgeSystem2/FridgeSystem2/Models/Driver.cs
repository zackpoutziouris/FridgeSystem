using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FridgeSystem2.Models
{
    public class Driver
    {
        [PrimaryKey]
        [MaxLength(50)]
        public string DriverID { get; set; }

        [NotNull]
        [MaxLength(50)]
        public string DriverFullName { get; set; }

        [NotNull]
        [MaxLength(50)]
        public string DriverPass { get; set; }
    }
}
