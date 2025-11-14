/*using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Encapsulation
{
    public class Bank
    {
        private int balance;
        public int get_Amount()
        {
            return balance;
        }
        public void SetAmount(int balance)
        {
            if (balance > 0)
                this.balance = balance;
            else
                throw new Exception("pass a positive value");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Bank bank = new Bank();            
                bank.SetAmount(100);
                Console.WriteLine(bank.get_Amount());
                bank.SetAmount(-1);
                Console.WriteLine(bank.get_Amount());
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message); 
            }
            Console.ReadKey();
        }
    }
}
*/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Encapsulation
{
    public class Bank
    {
        private double _Amount;
        public double Amount
        {
            get {
                return _Amount;
            }
            set
            {
                if (value > 0)
                    _Amount = value;
                else
                    throw new Exception("pass a positive value");
            }
        }
       
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Bank bank = new Bank();
                bank.Amount=100;
                Console.WriteLine(bank.Amount);
                bank.Amount = -1;
                Console.WriteLine(bank.Amount);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            Console.ReadKey();
        }
    }
}
