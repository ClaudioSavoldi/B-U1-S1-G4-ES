using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace B_U1_S1_G4_ES
{
    public  class Utente
    {


        Account account1 = new Account("claudio", "sdadasas@sdadasdas.com", "userclaudio", "sdadsdffsdf", false, "");
        Account account2 = new Account("dfsf", "sdfsfsdf@sdadasdas.com", "userdfdfdfd", "ghjghjghj", false, "");
        Account account3 = new Account("clausfdsfdo", "sdfgbfgb@sdadasdas.com", "userdfdfdf", "ujujuju", false,"");

     

        public void elencoDati()
        {
           
List<Account> ListaPersone = new List<Account>() { account1, account2, account3 };
            

            foreach (Account user in ListaPersone)
            {
                Console.WriteLine($"""
                     Username: {user.Username}
                    Email {user.Email} 
                    Name  {user.Name} 
                    Password{user.Password}
                    loggato{user.statoAccount}
                    """);
            }
        }



        public void MenuIniziale()
        {


            


           

            Console.WriteLine("""
                 ===============OPERAZIONI==============
                
                Scegli l'operazione da effettuare:
                
                1.: Login
                
                2.: Logout
                
                3.: Verifica ora e data di login
                
                4.: Lista degli accessi
                
                5.: Esci
                
                ======================================== 
                """);

            int scelta = int.Parse(Console.ReadLine());
            switch (scelta)
            {
               case 1:
                   Login();
                   break;
               case 2:
                   Logout();
                    break;
               case 3:
                    VerificaOra();
                   break;
                case 4:
                    ListaAccessi();
                   break;
               case 5:
                  Console.WriteLine("Esco...");
                   Environment.Exit(0);
                   break;
               default:
                   Console.WriteLine("Funzione non presente");
                   MenuIniziale();
                   break;
            }
        }

        private void Login()
        {
            Console.WriteLine("inserisci username");
            string usernameInserito = Console.ReadLine();
            string passwordInserito = "";



            List<Account> ListaPersone = new List<Account>() { account1, account2, account3 };

            foreach (Account user in ListaPersone)
            {
                if (usernameInserito == user.Username)
                {
                    Console.WriteLine("username accettato");
                         Console.WriteLine("inserisci password");
                     passwordInserito = Console.ReadLine();
                    if (passwordInserito == user.Password)
                    {
                        Console.WriteLine("password corretta, ti sei loggato!");
                        user.statoAccount = true;
                        DateTime localDate =  DateTime.Now;
                        user.Date = localDate.ToString();

                       

                        MenuIniziale();
                    }
                    else
                    {
                        Console.WriteLine("password  errata, riprova");
                        Login();

                    }
                }
                else { Login(); }
            }

            





        }
        private void Logout()
        {
            List<Account> ListaPersone = new List<Account>() { account1, account2, account3 };
            foreach (Account user in ListaPersone)
            {
                if (user.statoAccount)
                {
                    Console.WriteLine($"log out effettuato da : {user.Username}");
                    user.statoAccount = false;
                    MenuIniziale();
                }
                else
                {
                    Console.WriteLine($"non sei loggato");
                    MenuIniziale();
                }
            }
        }
       
        private void VerificaOra()
        {
            List<Account> ListaPersone = new List<Account>() { account1, account2, account3 };
            foreach (Account user in ListaPersone)
            {
                if (user.statoAccount)
                {

                    Console.WriteLine($"log in effettuato: {user.Date}");
                    MenuIniziale();
                }
                else
                {
                    Console.WriteLine($"non sei loggato");
                    MenuIniziale();
                }
            }
        }
        private void ListaAccessi()
        {

        }

    }
}
