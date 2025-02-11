using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChefClient
{
    internal class User
    {
        [PrimaryKey, AutoIncrement]
        public int ID { get; set; } //Allow nullable for primary key when inserted into database

        public string Username { get; set; }
        public string Password { get; set; }

        public User() { } //Parameterless constructor to allow for table creation on first boot
    }
}
