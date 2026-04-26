using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Manapsal_IT201WM_LabExam2
{
    public partial class Lesson2_Example4 : Form
    {
        public Lesson2_Example4()
        {
            InitializeComponent();
        }

        private void displaytxtbox(string itemname,string price)
        {
            ItemnameTxtBox.Text = itemname;
            priceTxtbox.Text = price;
        }

        private void quantitytxtbox()
        {
            qtytextbox.Clear();
            qtytextbox.Focus();
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {
            displaytxtbox("Meal A", "90.50");
            quantitytxtbox();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            displaytxtbox("Meal B", "120.50");
            quantitytxtbox();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            displaytxtbox("Meal C", "88.50");
            quantitytxtbox();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            displaytxtbox("Meal D", "100.50");
            quantitytxtbox();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            displaytxtbox("Meal 1", "95.00");
            quantitytxtbox();
        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {
            displaytxtbox("Meal 2", "120.50");
            quantitytxtbox();
        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {
            displaytxtbox("Meal 3", "120.50");
            quantitytxtbox();
        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {
            displaytxtbox("Meal 4", "120.50");
            quantitytxtbox();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            displaytxtbox("Meal Combo A", "120.50");
            quantitytxtbox();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            displaytxtbox("Meal Budget A", "110.00");
            quantitytxtbox();
        }

        private void pictureBox15_Click(object sender, EventArgs e)
        {
            displaytxtbox("Meal Solo A", "190.50");
            quantitytxtbox();
        }

        private void pictureBox14_Click(object sender, EventArgs e)
        {
            displaytxtbox("Meal Double A", "220.50");
            quantitytxtbox();
        }

        private void pictureBox13_Click(object sender, EventArgs e)
        {
            displaytxtbox("Meal couple A", "100.99");
            quantitytxtbox();
        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {
            displaytxtbox("Meal friend A", "129.70");
            quantitytxtbox();
        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {
            displaytxtbox("Meal combo D ", "220.50");
            quantitytxtbox();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
