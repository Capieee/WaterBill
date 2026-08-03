namespace WaterBill
{
    /// All logic of calculate, outsiode the UI.
    public static class BillingCalculator
    {
        public static string GetDisplayName(CustomerType type) => type switch
        {
            CustomerType.Household            => "Household customer",
            CustomerType.AdministrativeAgency  => "Administrative agency, public services",
            CustomerType.ProductionUnit        => "Production units",
            CustomerType.BusinessService       => "Business services",
            _ => throw new ArgumentOutOfRangeException(nameof(type))
        };
        public static CustomerType FromDisplayName(string displayName) => displayName switch
        {
            "Household customer"                       => CustomerType.Household,
            "Administrative agency, public services"    => CustomerType.AdministrativeAgency,
            "Production units"                         => CustomerType.ProductionUnit,
            "Business services"                        => CustomerType.BusinessService,
            _ => throw new ArgumentException($"Unknown customer type: {displayName}", nameof(displayName))
        };
        private static (double BasePrice, double EnvFee) GetHouseholdRates(double consumptionPerPerson)
        {
            return consumptionPerPerson switch
            {
                < 10 => (5973, 597.3),
                < 20 => (7052, 705.2),
                < 30 => (8699, 869.9),
                _    => (15929, 1592.9)
            };
        }
        private static (double BasePrice, double EnvFee) GetRates(
            CustomerType type, int waterConsumption, int numberOfPeople)
        {
            return type switch
            {
                CustomerType.Household           => GetHouseholdRates((double)waterConsumption / numberOfPeople),
                CustomerType.AdministrativeAgency => (9955, 995.50),
                CustomerType.ProductionUnit      => (11615, 1161.5),
                CustomerType.BusinessService     => (22068, 2206.80),
                _ => throw new ArgumentOutOfRangeException(nameof(type))
            };
        }
        public static BillingResult Calculate(
            CustomerType type, int lastMonthReading, int thisMonthReading, int numberOfPeople)
        {
            int waterConsumption = thisMonthReading - lastMonthReading;

            var (basePrice, envFee) = GetRates(type, waterConsumption, numberOfPeople);

            double subTotal = basePrice * waterConsumption;
            double vatFee = subTotal * 0.1;
            double total = subTotal + vatFee + envFee;

            return new BillingResult
            {
                WaterConsumption = waterConsumption,
                BasePrice = basePrice,
                EnvFee = envFee,
                SubTotal = subTotal,
                VatFee = vatFee,
                Total = total
            };
        }
    }
}