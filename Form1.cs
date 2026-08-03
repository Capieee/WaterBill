namespace WaterBill
{
    public partial class Form1 : Form
    {
        private readonly List<Invoice> invoices = new();
        private InvoiceListForm? invoiceListForm;

        public Form1()
        {
            InitializeComponent();
            inputNumberOfPeople.Enabled = false;
        }
        //output error message box
        private void ShowError(string message)
        {
            MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        private bool TryParseInt(TextBox input, string fieldName, out int result)
        {
            if (int.TryParse(input.Text, out result)) return true;
            ShowError($"{fieldName} must be a number!");
            input.Focus();
            return false;
        }
        private bool ValidateInputs(
            out int lastMonth, out int thisMonth,
            out CustomerType customerType, out int numberOfPeople)
        {
            lastMonth = 0;
            thisMonth = 0;
            customerType = default;
            numberOfPeople = 0;

            // Validate name of customer
            if (string.IsNullOrWhiteSpace(inputCustomerName.Text))
            {
                ShowError("Customer name cannot be empty");
                inputCustomerName.Focus();
                return false;
            }

            if (int.TryParse(inputCustomerName.Text, out _))
            {
                ShowError("Customer name cannot be a number");
                inputCustomerName.Focus();
                return false;
            }

            // Validate type of customer
            if (comboCustomerType.SelectedItem == null)
            {
                ShowError("Please select a customer type");
                return false;
            }

            customerType = BillingCalculator.FromDisplayName(comboCustomerType.SelectedItem.ToString()!);

            //Validate numberofpeople (only for Household)
            if (customerType == CustomerType.Household)
            {
                if (string.IsNullOrWhiteSpace(inputNumberOfPeople.Text))
                {
                    ShowError("Number of people cannot be empty for Household customer");
                    inputNumberOfPeople.Focus();
                    return false;
                }

                if (!TryParseInt(inputNumberOfPeople, "Number of people", out numberOfPeople)
                    || numberOfPeople <= 0)
                {
                    ShowError("Number of people must be > 0");
                    inputNumberOfPeople.Focus();
                    return false;
                }
            }
            //Validate number thismonth and lastmonth
            if (!TryParseInt(inputLastMonth, "Last month", out lastMonth)) return false;
            if (!TryParseInt(inputThisMonth, "This month", out thisMonth)) return false;

            if (thisMonth < lastMonth)
            {
                ShowError("This month must be >= Last month");
                inputThisMonth.Focus();
                return false;
            }

            return true; 
        }
        //Input number to textbox 
        private void DisplayBillingResult(BillingResult result)
        {
            inputWaterConsumption.Text = result.WaterConsumption.ToString();
            inputBasePrice.Text        = result.BasePrice.ToString("F2");
            inputEnvFee.Text           = result.EnvFee.ToString("F2");
            inputSubtotal.Text         = result.SubTotal.ToString("F2");
            inputVATFee.Text           = result.VatFee.ToString("F2");
            inputTotal.Text            = result.Total.ToString("F2");
        }
        private void ComboCustomerType_SelectedValueChanged(object sender, EventArgs e)
        {
            string? selected = comboCustomerType.SelectedItem?.ToString();
            inputNumberOfPeople.Enabled = selected == "Household customer";
        }

        private void BtnCalculate_Click(object sender, EventArgs e)
        {
            //Validate
            if (!ValidateInputs(out int lastMonth, out int thisMonth,
                                out CustomerType customerType, out int numberOfPeople))
                return;

            //Calculate (logic inside BillingCalculator)
            BillingResult result = BillingCalculator.Calculate(
                customerType, lastMonth, thisMonth, numberOfPeople);

            DisplayBillingResult(result);
            Invoice invoice = new()
            {
                CustomerName     = inputCustomerName.Text,
                CustomerType     = customerType,
                WaterConsumption = result.WaterConsumption,
                ThisMonthReading = thisMonth,
                LastMonthReading = lastMonth,
                NumberOfPeople   = customerType == CustomerType.Household ? numberOfPeople : 0,
                BasePrice        = result.BasePrice,
                EnvFee           = result.EnvFee,
                SubTotal         = result.SubTotal,
                VatFee           = result.VatFee,
                TotalPrice       = result.Total
            };
            invoices.Add(invoice);
            MessageBox.Show("Invoice calculated and saved successfully!",
                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void InvoicesToolStripMenuItem_Click(object sender, EventArgs e)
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