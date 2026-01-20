using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp71
{
    internal class CartItem
    {
        private string productName;
        private int quantity;
        private double pricePerUnit;
        public CartItem(string productName, int quantity, double pricePerUnit)
        {
            this.productName = productName;
            this.quantity = quantity;
            this.pricePerUnit =  pricePerUnit;
        }
        public string GetproductName () 
        { 
            return productName;  

        }
        public int Getquantity ()
        {
               return quantity;
        }
      
        public double GetpricePerUnit()
        {
            return pricePerUnit;
        }
        public void Setquantity(int quantity)
        {
            this.quantity = quantity;
        }
        public void SetpricePerUnit(double pricePerUnit)
        {
            this.pricePerUnit = pricePerUnit;
        }
        public void SetproductName(string productName)
        {
            this.productName = productName;
        }
        public override string ToString()
        {
            return $"Product: {productName}, Quantity: {quantity}, Price per unit: {pricePerUnit}";
        }
        public double TotalPrice()
        {
            return quantity * pricePerUnit;
        }
        public CartItem (CartItem other )
        {
            this.productName = other.productName;
            this.quantity = other.quantity;
            this.pricePerUnit = other.pricePerUnit;
        }
    }
}
