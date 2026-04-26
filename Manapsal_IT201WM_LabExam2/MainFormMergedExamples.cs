using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Manapsal_IT201WM_LabExam2
{
    public partial class MainFormMergedExamples : Form
    {
        public MainFormMergedExamples()
        {
            InitializeComponent();
        }

        public Double amount_paid;
        public Double price;
        public Double total_price;
        public Double total_bill;
        public Double change;
        public Double discount_amt;
        public Double discounted_amt;

        public void ClearVariables()
        {
            amount_paid = 0;
            price = 0;
            total_bill = 0;
            change = 0;
            discount_amt = 0;
            discounted_amt = 0;
            total_price = 0;
        }

        public String itemprice, itemname, discount_amount;
        public void SetPriceItemValue(string item_name, string item_price)
        {
            this.itemname = item_name;
            this.itemprice = item_price;
        }

        public void SetPriceDiscountAmountValue(string discount_amt, string priceItem)
        {
            this.itemprice = priceItem;
            this.discount_amount = discount_amt;
        }

        public String GetItemName()
        {
            return itemname;
        }

        public String GetPrice()
        {
            return itemprice;
        }

        public String GetDiscountAmount()
        {
            return discount_amount;
        }

        private void GetPriceItemValue()
        {
            Nametxt.Text = (GetItemName());
            pricetxt.Text = (GetPrice());
        }

        private void AddItem()
        {
            try
            {
                var item_name = Nametxt.Text.Trim();
                var price = Convert.ToDouble(pricetxt.Text);
                var qty = Convert.ToDouble(qtytxt.Text);
                var total = price * qty;

                total_price += total;
                string entry = string.Format("{0} {1} - ₱ {2}", qty, item_name, total);

                listBox1.Items.Insert(0, entry);
                Nametxt.Clear();
                pricetxt.Clear();
                qtytxt.Clear();
                totaltxt.Text = total_price.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                "An unexpected error occurred: " + ex.Message,
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            }
        }

        private void Calculate()
        {
            try
            {
                amount_paid = Convert.ToDouble(cashgiventxt.Text);
                discounted_amt = total_price * discount_amt;
                total_bill = total_price - discounted_amt;
                if (amount_paid >= total_bill)
                {
                    change = amount_paid - total_bill;
                    changetxt.Text = change.ToString("C");
                    totalbilltxt.Text = total_bill.ToString("C");
                    discounttxt.Text = discounted_amt.ToString("C");
                }
                else
                {
                    MessageBox.Show("Insufficient Funds.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An unexpected error occurred: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void form3_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            SetPriceItemValue("Meal B", "120.50");
            GetPriceItemValue();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            SetPriceItemValue("Meal D", "100.50");
            GetPriceItemValue();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            SetPriceItemValue("Meal 1", "95.00");
            GetPriceItemValue();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            SetPriceItemValue("Meal 2", "120.50");
            GetPriceItemValue();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            SetPriceItemValue("Meal 3", "120.50");
            GetPriceItemValue();
        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {
            SetPriceItemValue("Meal 4", "120.50");
            GetPriceItemValue();
        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {
            SetPriceItemValue("Meal Combo A", "120.50");
            GetPriceItemValue();
        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            SetPriceItemValue("Meal Budget A", "110.00");
            GetPriceItemValue();
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            SetPriceItemValue("Meal Solo A", "190.50");
            GetPriceItemValue();
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            SetPriceItemValue("Meal A", "220.50");
            GetPriceItemValue();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            SetPriceItemValue("Meal Frank", "69.69");
            GetPriceItemValue();
        }

        private void addbtn_Click(object sender, EventArgs e)
        {
            AddItem();
        }

        private void calculatebtn_Click(object sender, EventArgs e)
        {
            Calculate();
        }

        void ClearAllTextboxes(Control container)
        {
            foreach (Control c in container.Controls)
            {
                if (c is TextBox textBox)
                {
                    textBox.Clear();
                }
                if (c.HasChildren)
                {
                    ClearAllTextboxes(c);
                }
            }
        }
        private void newbtn_Click(object sender, EventArgs e)
        {
            ClearAllTextboxes(this);
            ClearVariables();
            listBox1.Items.Clear();
        }

        private void seniorrd_CheckedChanged(object sender, EventArgs e)
        {
            discount_amt = 0.3;
            pwdrd.Checked = false;
            employeerd.Checked = false;
            nodiscountrd.Checked = false;
        }

        private void pwdrd_CheckedChanged(object sender, EventArgs e)
        {
            discount_amt = 0.10;
            seniorrd.Checked = false;
            employeerd.Checked = false;
            nodiscountrd.Checked = false;
        }

        private void employeerd_CheckedChanged(object sender, EventArgs e)
        {
            discount_amt = 0.15;
            seniorrd.Checked = false;
            pwdrd.Checked = false;
            nodiscountrd.Checked = false;
        }

        private void nodiscountrd_CheckedChanged(object sender, EventArgs e)
        {
            discount_amt = 0;
            seniorrd.Checked = false;
            employeerd.Checked = false;
            pwdrd.Checked = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Lesson2_Example4 frm = new Lesson2_Example4();
            frm.Show();
        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            SetPriceItemValue("Meal A", "90.50");
            GetPriceItemValue();
        }
    }
}
