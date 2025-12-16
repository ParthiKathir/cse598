using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ServiceModel;

//***********************************
//Primary Name: Parthipan Kathiresan
//ASU ID(emplid):1214662163
//ASURITE User ID:pkathire
//E-mail id: pkathire @asu.edu
//Course: CSE598 / SW Integration & Engr (2021 Spring)
//Graduate Program: MSE
//* ***********************************

namespace WcfClientConsole
{
    class Program
    {
        static void Main(string[] args)
        {
          
            

            //(1) Create a proxy to the WCF service.
            myInterfaceClient myPxy = new myInterfaceClient();

            //(2) Call the service operations through the proxy
            int low, high, userNum;
            
            // Input validation for lower limit
            Console.WriteLine("Please enter the Lower Limit");
            while (!int.TryParse(Console.ReadLine(), out low))
            {
                Console.WriteLine("Invalid input. Please enter a valid integer for the Lower Limit:");
            }

            // Input validation for upper limit
            Console.WriteLine("Please enter the Upper Limit");
            while (!int.TryParse(Console.ReadLine(), out high))
            {
                Console.WriteLine("Invalid input. Please enter a valid integer for the Upper Limit:");
            }

            // Validate that lower < upper
            if (low >= high)
            {
                Console.WriteLine("Error: Lower limit must be less than upper limit. Exiting.");
                myPxy.Close();
                return;
            }

            int secret = myPxy.SecretNumber(low, high);

            // Input validation for user guess
            Console.WriteLine("Enter your guess");
            while (!int.TryParse(Console.ReadLine(), out userNum))
            {
                Console.WriteLine("Invalid input. Please enter a valid integer for your guess:");
            }
            String output = myPxy.checkNumber(userNum,secret);



            Console.WriteLine("Secret Number is  = {0}", secret);
            Console.WriteLine("The check number is {0}  ", output);

            // Close the proxy, the channel to the service
            //Console.ReadLine();
            myPxy.Close();
            Console.WriteLine("\n Press <Enter> to terminate the client. \n");
            Console.ReadLine();
        }
    }
}
