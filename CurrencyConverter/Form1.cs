using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CurrencyConverter
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double amount;
            //double rate = 1;

            if (txtAmount.Text == "" || cmbFrom.SelectedIndex == -1 || cmbTo.SelectedIndex == -1)
            {
                MessageBox.Show("Please enter amount and select currencies");
                return;
            }

            amount = Convert.ToDouble(txtAmount.Text);

            int from = cmbFrom.SelectedIndex;
            int to = cmbTo.SelectedIndex;

            if (from == to)
            {
                txtResult.Text = amount.ToString();
                return;
            }

            double[] usdRate = new double[5];

            usdRate[0] = 1;    
            usdRate[1] = 83;      
            usdRate[3] = 0.78;    
            usdRate[4] = 300;     

            double amountInUSD = amount / usdRate[from];
            double convertedAmount = amountInUSD * usdRate[to];

            txtResult.Text = convertedAmount.ToString("0.00");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
