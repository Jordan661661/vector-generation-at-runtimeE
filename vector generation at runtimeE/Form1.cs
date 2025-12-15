using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GeneracionDeVector
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void txtCalculateAverage_Click(object sender, EventArgs e)
        {
            decimal C1 = 0;
            decimal C2 = 0;
            decimal C3 = 0;
            decimal average = 0;

            try
            {
                C1 = decimal.Parse(txtQualifying1.Text);
                C2 = decimal.Parse(txtQualifying2.Text);
                C3 = decimal.Parse(txtQualifying3.Text);
            }
            catch (Exception)
            {
                MessageBox.Show("Enter a valid number");
                return;
            }

            average = (C1 + C2 + C3) / 3;
            lblAverage.Text = average.ToString();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}