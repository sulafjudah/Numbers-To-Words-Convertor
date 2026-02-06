using System;
using System.Security.Cryptography.X509Certificates;
class Program{

    
    static string[] ones = {"zero","one","two","three","four","five","six","seven","eight","nine","eleven","twelve","thirteen","fourteen","fifteen","sixteen","seventeen","eighteen","nineteen"};
    static string[] tens = {"ten","twenty","thirty","forty","fifty","sixty","seventy","eighty","ninety"};

    static void Main()
    {
        int number = 0;
        bool valid = false;

        while (!valid){
            Console.Write("Please enter an integer from 0 to 999 ");
            string check = Console.ReadLine();

            if((int.TryParse(check, out number)) && (number < 1000 && number >= 0))
            {
                valid = true;
            }        
        }

        Console.WriteLine("\n The number you entered is " + NumbersToString(number));
        
    }

    static string NumbersToString(int num)
    {
        if(num <= 9){
            return ones[num];
        }
        else if(num <= 99)
        {
            string ten;
            if(num <= 19)
            {
                return ones[num];      
            }
            else
            {
                ten = tens[(num/10)-1];
            }

            int modulus = num % 10;

            if(modulus != 0)
            {
                string one = NumbersToString(num % 10);
                return ten + "-" + one;
            }
            return ten;
            
        }
        else if(num <= 999)
        {
            string hundred = ones[num/100] + " hundred";

            int modulus = num % 100;
            if(modulus != 0)
            {
                string rest = NumbersToString(modulus);
                return hundred + " " + rest;
            }
            return hundred;
        }
        else return " ";

    }
}
