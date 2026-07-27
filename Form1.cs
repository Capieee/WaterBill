using System.Diagnostics.Eventing.Reader;

namespace WaterBill
{
    public partial class Form1 : Form
    {
        List<Invoice> invoices = new List<Invoice>();
        private InvoiceListForm? invoiceListForm;
        public Form1()
        {
            InitializeComponent();
            inputNumberOfPeople.Enabled = false;
        }
        private bool TryParseInt(TextBox input, string fieldName, out int result)
        {
            if (int.TryParse(input.Text, out result)) return true;
            ShowError($"{fieldName} must be a number!");
            input.Focus();
            return false;
        }
        private void ShowError(string message)
        {
            MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        private void label7_Click(object sender, EventArgs e)
        {
        }
        private void comboCustomerType_SelectedValueChanged(object sender, EventArgs e)
        {
            string customertype = comboCustomerType.SelectedItem.ToString();
            if (customertype == "Household customer")
            {
                inputNumberOfPeople.Enabled = true;
            }
            else
            {
                inputNumberOfPeople.Enabled = false;
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (!TryParseInt(inputLastMonth, "Last month", out int lastMonth)) return;
            if (!TryParseInt(inputThisMonth, "This month", out int thisMonth)) return;
            if (thisMonth < lastMonth) { ShowError("This month must be >= Last month"); return; }
            if (string.IsNullOrWhiteSpace(inputCustomerName.Text)) { ShowError("Customer name cannot be empty"); return; }
            if (comboCustomerType.SelectedItem == null) { ShowError("Please select a customer type"); return; }
            if (int.TryParse(inputCustomerName.Text, out _)) { ShowError("Customer name cannot be a number"); return; }
            if (comboCustomerType.SelectedItem.ToString() == "Household customer" && string.IsNullOrWhiteSpace(inputNumberOfPeople.Text))
            {
                ShowError("Number of people cannot be empty for Household customer"); return;
            }
            string customerType = comboCustomerType.SelectedItem.ToString();
            int numberOfPeople = 0;
            if (customerType == "Household customer")
            {
                if (!TryParseInt(inputNumberOfPeople, "Number of people", out numberOfPeople) || numberOfPeople <= 0)
                { ShowError("Number of people must be > 0"); return; }
            }
            int waterConsumption = thisMonth - lastMonth;
            double basePrice = 0;
            double EnvFee = 0;
            if (customerType == "Household customer")
            {
                double consumptionPerPeople = (double)waterConsumption / numberOfPeople;
                if (consumptionPerPeople < 10)
                {
                    basePrice = 5973;
                    EnvFee = 597.3;
                }
                else if (consumptionPerPeople >= 10 && consumptionPerPeople < 20)
                {
                    basePrice = 7052;
                    EnvFee = 705.2;
                }
                else if (consumptionPerPeople >= 20 && consumptionPerPeople < 30)
                {
                    basePrice = 8699;
                    EnvFee = 866.90;
                }
                else
                {
                    basePrice = 15929;
                    EnvFee = 1592.9;
                }
            }
            else if (customerType == "Administrative agency, public services")
            {
                basePrice = 9955;
                EnvFee = 995.50;
            }
            else if (customerType == "Production units")
            {
                basePrice = 11615;
                EnvFee = 1161.5;
            }
            else if (customerType == "Business services")
            {
                basePrice = 22068;
                EnvFee = 2206.80;
            }
            double subTotal = basePrice * waterConsumption;
            double VATfee = subTotal * 0.1;
            double total = subTotal + VATfee + EnvFee;
            inputWaterConsumption.Text = waterConsumption.ToString();
            inputBasePrice.Text = basePrice.ToString("F2");
            inputEnvFee.Text = EnvFee.ToString("F2");
            inputSubtotal.Text = subTotal.ToString("F2");
            inputVATFee.Text = VATfee.ToString("F2");
            inputTotal.Text = total.ToString("F2");

            Invoice invoice = new Invoice
            {
                customername = inputCustomerName.Text,
                customerType = customerType,
                waterConsumption = waterConsumption,
                thisMonthReading = thisMonth,
                lastMonthReading = lastMonth,
                numberOfPeople = customerType == "Household customer" ? numberOfPeople : 0,
                basePrice = basePrice,
                EnvFee = EnvFee,
                subTotal = subTotal,
                VATfee = VATfee,
                totalPrice = total
            };
            invoices.Add(invoice);
        }

        private void invoicesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (invoiceListForm == null || invoiceListForm.IsDisposed)
            {
                invoiceListForm = new InvoiceListForm(invoices);
                invoiceListForm.Show();
            }
            else
            {
                invoiceListForm.LoadInvoices();
                invoiceListForm.BringToFront();
                invoiceListForm.Show();
            }
        }
    }
}