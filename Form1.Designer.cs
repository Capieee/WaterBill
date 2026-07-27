namespace WaterBill
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            inputCustomerName = new TextBox();
            comboCustomerType = new ComboBox();
            inputNumberOfPeople = new TextBox();
            label5 = new Label();
            inputLastMonth = new TextBox();
            label6 = new Label();
            inputThisMonth = new TextBox();
            button1 = new Button();
            label4 = new Label();
            label7 = new Label();
            inputWaterConsumption = new TextBox();
            label8 = new Label();
            inputBasePrice = new TextBox();
            inputEnvFee = new TextBox();
            label9 = new Label();
            label10 = new Label();
            inputSubtotal = new TextBox();
            label11 = new Label();
            inputVATFee = new TextBox();
            label12 = new Label();
            inputTotal = new TextBox();
            menuStrip1 = new MenuStrip();
            homeToolStripMenuItem = new ToolStripMenuItem();
            invoicesToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            resources.ApplyResources(label1, "label1");
            label1.Name = "label1";
            // 
            // label2
            // 
            resources.ApplyResources(label2, "label2");
            label2.Name = "label2";
            // 
            // label3
            // 
            resources.ApplyResources(label3, "label3");
            label3.Name = "label3";
            // 
            // inputCustomerName
            // 
            resources.ApplyResources(inputCustomerName, "inputCustomerName");
            inputCustomerName.Name = "inputCustomerName";
            // 
            // comboCustomerType
            // 
            comboCustomerType.DropDownStyle = ComboBoxStyle.DropDownList;
            comboCustomerType.FormattingEnabled = true;
            comboCustomerType.Items.AddRange(new object[] { resources.GetString("comboCustomerType.Items"), resources.GetString("comboCustomerType.Items1"), resources.GetString("comboCustomerType.Items2"), resources.GetString("comboCustomerType.Items3") });
            resources.ApplyResources(comboCustomerType, "comboCustomerType");
            comboCustomerType.Name = "comboCustomerType";
            comboCustomerType.SelectedValueChanged += comboCustomerType_SelectedValueChanged;
            // 
            // inputNumberOfPeople
            // 
            resources.ApplyResources(inputNumberOfPeople, "inputNumberOfPeople");
            inputNumberOfPeople.Name = "inputNumberOfPeople";
            // 
            // label5
            // 
            resources.ApplyResources(label5, "label5");
            label5.Name = "label5";
            // 
            // inputLastMonth
            // 
            resources.ApplyResources(inputLastMonth, "inputLastMonth");
            inputLastMonth.Name = "inputLastMonth";
            // 
            // label6
            // 
            resources.ApplyResources(label6, "label6");
            label6.Name = "label6";
            // 
            // inputThisMonth
            // 
            resources.ApplyResources(inputThisMonth, "inputThisMonth");
            inputThisMonth.Name = "inputThisMonth";
            // 
            // button1
            // 
            button1.BackColor = Color.LightCyan;
            resources.ApplyResources(button1, "button1");
            button1.Name = "button1";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label4
            // 
            resources.ApplyResources(label4, "label4");
            label4.Name = "label4";
            // 
            // label7
            // 
            resources.ApplyResources(label7, "label7");
            label7.Name = "label7";
            label7.Click += label7_Click;
            // 
            // inputWaterConsumption
            // 
            resources.ApplyResources(inputWaterConsumption, "inputWaterConsumption");
            inputWaterConsumption.Name = "inputWaterConsumption";
            // 
            // label8
            // 
            resources.ApplyResources(label8, "label8");
            label8.Name = "label8";
            // 
            // inputBasePrice
            // 
            resources.ApplyResources(inputBasePrice, "inputBasePrice");
            inputBasePrice.Name = "inputBasePrice";
            // 
            // inputEnvFee
            // 
            resources.ApplyResources(inputEnvFee, "inputEnvFee");
            inputEnvFee.Name = "inputEnvFee";
            // 
            // label9
            // 
            resources.ApplyResources(label9, "label9");
            label9.Name = "label9";
            // 
            // label10
            // 
            resources.ApplyResources(label10, "label10");
            label10.Name = "label10";
            label10.Click += label7_Click;
            // 
            // inputSubtotal
            // 
            resources.ApplyResources(inputSubtotal, "inputSubtotal");
            inputSubtotal.Name = "inputSubtotal";
            // 
            // label11
            // 
            resources.ApplyResources(label11, "label11");
            label11.Name = "label11";
            // 
            // inputVATFee
            // 
            resources.ApplyResources(inputVATFee, "inputVATFee");
            inputVATFee.Name = "inputVATFee";
            // 
            // label12
            // 
            resources.ApplyResources(label12, "label12");
            label12.Name = "label12";
            // 
            // inputTotal
            // 
            resources.ApplyResources(inputTotal, "inputTotal");
            inputTotal.Name = "inputTotal";
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { homeToolStripMenuItem, invoicesToolStripMenuItem });
            resources.ApplyResources(menuStrip1, "menuStrip1");
            menuStrip1.Name = "menuStrip1";
            // 
            // homeToolStripMenuItem
            // 
            homeToolStripMenuItem.Name = "homeToolStripMenuItem";
            resources.ApplyResources(homeToolStripMenuItem, "homeToolStripMenuItem");
            // 
            // invoicesToolStripMenuItem
            // 
            invoicesToolStripMenuItem.Name = "invoicesToolStripMenuItem";
            resources.ApplyResources(invoicesToolStripMenuItem, "invoicesToolStripMenuItem");
            invoicesToolStripMenuItem.Click += invoicesToolStripMenuItem_Click;
            // 
            // Form1
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(inputTotal);
            Controls.Add(inputVATFee);
            Controls.Add(inputSubtotal);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(inputEnvFee);
            Controls.Add(inputBasePrice);
            Controls.Add(inputWaterConsumption);
            Controls.Add(label10);
            Controls.Add(label7);
            Controls.Add(label4);
            Controls.Add(button1);
            Controls.Add(comboCustomerType);
            Controls.Add(inputLastMonth);
            Controls.Add(inputNumberOfPeople);
            Controls.Add(inputThisMonth);
            Controls.Add(label6);
            Controls.Add(inputCustomerName);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox inputCustomerName;
        private ComboBox comboCustomerType;
        private TextBox inputNumberOfPeople;
        private Label label5;
        private TextBox inputLastMonth;
        private Label label6;
        private TextBox inputThisMonth;
        private Button button1;
        private Label label4;
        private Label label7;
        private TextBox inputWaterConsumption;
        private Label label8;
        private TextBox inputBasePrice;
        private TextBox inputEnvFee;
        private Label label9;
        private Label label10;
        private TextBox inputSubtotal;
        private Label label11;
        private TextBox inputVATFee;
        private Label label12;
        private TextBox inputTotal;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem homeToolStripMenuItem;
        private ToolStripMenuItem invoicesToolStripMenuItem;
    }
}
