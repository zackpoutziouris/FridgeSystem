using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace FridgeSystem2.Models
{
    public class Admin
    {
        [PrimaryKey]
        public int AdminID { get; set; }

        [SQLite.MaxLength(50), SQLite.NotNull]
        public string AdminPass { get; set; }
    }
}
