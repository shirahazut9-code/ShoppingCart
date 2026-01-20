using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ConsoleApp71
{
    internal class ShoppingCart
    {
        private CartItem[] itemArr;
        private int count;

        public ShoppingCart()
        {
            this.itemArr = new CartItem[100];
            this.count = 0;
        }
        public ShoppingCart(CartItem[] itemArr, int count )
        {
            this.itemArr = itemArr;
            this.count = count;
        }
        public double average()
        {
            double total = 0;
            for (int i = 0; i < count; i++)
            {
                total += itemArr[i].TotalPrice();
            }
            return total / count;
        }
        public CartItem[] aboveAvgItem()
        {
            double avg = this.average();
            CartItem[] aboveAvgItems = new CartItem[this.count];
            int index = 0;
            for (int i = 0; i < count; i++)
            {
              if( this.itemArr[i].TotalPrice()>avg);
              {
                    aboveAvgItems[index] = this.itemArr[i];
                    index++;
              }                
            }
            return aboveAvgItems;
        }
        public double TotalPrice()
        {
            double total = 0;
            for (int i = 0; i < count; i++)
            {
                total += itemArr[i].TotalPrice();
            }
            return total;
        }
        public CartItem FindByName(CartItem Cartitem)
        {
            for (int i = 0; i < this.count; i++)
            {
                if (this.itemArr[i].GetproductName() == Cartitem.GetproductName())
                {
                    return this.itemArr[i];
                }
            }
            return null;
        }
        public bool insert (CartItem cartItem)
        {
            if(this.count==100)
            {
                return false;
            }
            CartItem CartFound = this.FindByName(cartItem);
            if(this.FindByName(cartItem)==null)
            {
               this.itemArr[count]=  cartItem;
                count++;              
            }
            else
            {
                CartFound.Setquantity(CartFound.Getquantity() + cartItem.Getquantity());
            }
            return true;
        }
        string str="";
        public override string ToString()
        {
           for(int i=0;i<this.count;i++)
            {
               str+= this.itemArr[i].ToString()+"\n";                                                                                                                  
            }
            return str;
        }
    }
}
