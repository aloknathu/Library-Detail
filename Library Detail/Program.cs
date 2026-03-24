using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Detail
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter the Book :");
            string book = Console.ReadLine();

            Console.Write("Enter number of Copies Sold :");
            int copies = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter price of one book : ");
            double price = Convert.ToDouble(Console.ReadLine());

            Console.Write("Is there any discount? (yes/no) :");
            string discountInput = Console.ReadLine().ToLower();

            double total = price * copies;
            bool discountApplied = false;   

            if (discountInput == "yes") {
                total = total - (total * .10);
                discountApplied = true;
            }

            Console.WriteLine("\nYou Sold " + copies + "copies of '" + book + "'.");
            Console.WriteLine("Discount applied: " + discountApplied);
            Console.WriteLine("Total: ₹" + total);



        }
    }
}
