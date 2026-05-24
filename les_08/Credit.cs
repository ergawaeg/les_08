using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace les_08
{
    public class Credit
    {
        public string fullName { get; set; }
        public decimal paymentAmount { get; set; }
        public decimal summ { get; set; }
        public static double percent { get; } = 0.10;

        public Credit(string fullName, decimal paymentAmount) 
        {
            this.fullName = fullName;
            this.paymentAmount = paymentAmount;

        }

        public static Credit operator --(Credit credit)
        {
            credit.summ -= credit.paymentAmount;
            return credit;
        }

        public static double Getpercent()
        {
            return percent;
        }
    }


}
