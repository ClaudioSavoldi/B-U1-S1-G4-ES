using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace B_U1_S1_G4_ES
{
    public class Account
    {



        public Account(string name, string email, string username, string password, bool statoaccount, string date)
        {
            
            Name = name;
            Email = email;
            Username = username;
            Password = password;
            statoAccount = statoaccount;

            Date = date;
        } 
        public string Name { get; }
        public string Email { get;  } 
        public string Username { get;  }
        public string Password { get; }
        public bool statoAccount { get; set; }
        public string Date { get; set;}
       
    }
}
