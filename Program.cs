using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Lifetime;
using System.Text;
using System.Threading.Tasks;

namespace Password_Checker_in_C_.pptx
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter Your Password: ");
            string password = Console.ReadLine();

            Console.WriteLine("Enter Your Password: ");
            string password2 = Console.ReadLine();

            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(password2))
            {
                Console.WriteLine("Please Enter A Password");              
            }
            else if (password.Length <= 5)
            {
                Console.WriteLine("Please Enter Longer Password");                
            }
            else if (password == password2)
            {
                Console.WriteLine("Password match");
            }
            else if (password != password2)
            {
                Console.WriteLine("Password Do Not Match");
            }
            else
            {
                Console.WriteLine();
            }
            Console.ReadLine();
        }
    }
}
