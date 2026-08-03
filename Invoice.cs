namespace WaterBill
{
    public class Invoice
    {
        public string CustomerName { get; set; } = string.Empty;
        public CustomerType CustomerType { get; set; }
        public int WaterConsumption { get; set; }
        public int ThisMonthReading { get; set; }
        public int LastMonthReading { get; set; }
        public int NumberOfPeople { get; set; }

        public double BasePrice { get; set; }
        public double EnvFee { get; set; }
        public double SubTotal { get; set; }
        public double VatFee { get; set; }
        public double TotalPrice { get; set; }
        public string CustomerTypeName => BillingCalculator.GetDisplayName(CustomerType);
    }
}