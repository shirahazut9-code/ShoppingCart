using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp71
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CartItem C1 = new CartItem("pen",5,3);
            CartItem C2 = new CartItem("table",6,10);
            CartItem C3 = new CartItem("Pilot", 3, 10);
            CartItem C4 = new CartItem("computer", 3, 10);
            CartItem C5 = new CartItem("notebook", 3, 10);
            CartItem C6= new CartItem("keyboard", 3, 10);
            CartItem C7 = new CartItem("mouse", 3, 10);
            CartItem C8 = new CartItem("monitor", 3, 10);
            CartItem C9 = new CartItem("printer", 3, 10);

            ShoppingCart sc = new ShoppingCart ();
            sc.insert(C1);
            sc.insert(C2);
            sc.insert(C3);
            Console.WriteLine(sc);
            Console.WriteLine(" _______________________");
            Console.WriteLine("Average Price:");
            Console.WriteLine(sc.average());
            Console.WriteLine(" _______________________");
            Console.WriteLine("TotalPrice:");
            Console.WriteLine(sc.TotalPrice());
            ShoppingCart[] ScArr = new ShoppingCart[3]; 
            ScArr[0]=sc;
            ScArr[1]= new ShoppingCart();
            ScArr[1].insert(C4);
            ScArr[2]=new ShoppingCart();
            ScArr[2].insert(C5);
            Console.WriteLine("Print Scrr");
            for(int i = 0; i < ScArr.Length; i++)
            {
                Console.WriteLine(ScArr[i]);
            }
        } 
        public static void PrintExpensive (ShoppingCart[] scArr,double sum)
        {
           for(int i= 0; i < scArr.Length; i++)
            {
                if (scArr[i].TotalPrice()>sum)
                    Console.WriteLine(scArr[i]);
            }
        }
    }
}
