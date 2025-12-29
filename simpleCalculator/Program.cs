using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace simpleCalculator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num1;
            int num2;
            int result = 0;
            string logic;
            bool isValid = false;


            Console.WriteLine("Welcome To My Simple Calculator");
            Console.WriteLine("Enter Your First Number");

            num1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter Your Second Number");

            num2 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("What Type of Operation would you like to do ?");
            Console.WriteLine("Enter A for Addition");
            Console.WriteLine("Enter S for Substraction");
            Console.WriteLine("Enter M for Multiplication");
            Console.WriteLine("Enter D for Division");

            logic = Console.ReadLine();

            if (logic == "A" || logic == "a")
            {
                result = num1 + num2;
            }
            else if (logic == "S" || logic == "s")
            {
                result = num1 - num2;
            }
            else if (logic == "M" || logic == "m")
            {
                result = num1 * num2;
            }
            else if (logic == "D" || logic == "d")
            {
                result = num1 / num2;
            }
            else 
            {
                Console.WriteLine("Invalid Operation. Please Try Again......");
                isValid = false;
            }

            if (isValid) 
            {
                Console.WriteLine("The Answer is: " + result);
                Console.WriteLine("Thank You for Using The Calculator");
            }
              
        }
    }
}
