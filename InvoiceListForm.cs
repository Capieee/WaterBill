using System.ComponentModel;

namespace WaterBill
{
    public partial class InvoiceListForm : Form
    {
        private readonly List<Invoice> invoices;

        public InvoiceListForm(List<Invoice> invoices)
        {
            this.invoices = invoices;
            InitializeComponent();
            LoadInvoices();
        }

        public void LoadInvoices()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = new BindingList<Invoice>(invoices);
            dataGridView1.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
        }
    }
}
