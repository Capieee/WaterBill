using System;
using System.Collections.Generic;
using System.Text;

namespace WaterBill
{
    public class Invoice
    {
        public String customername { get; set; }
        public String customerType { get; set; }
        public int waterConsumption { get; set; }
        public int thisMonthReading { get; set; }
        public int lastMonthReading { get; set; }
        public int numberOfPeople { get; set; } 

        public double basePrice { get; set; }
        public double EnvFee { get; set; }
        public double totalPrice { get; set; }
        public double subTotal { get; set; }
        public double VATfee { get; set; }

    }
}
