using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace PESIDAS_IT202WMT_LABACT2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            double num1, num2, num3, num4, num5;

            if (double.TryParse(txtnum1.Text, out num1) &&
            double.TryParse(txtnum2.Text, out num2) &&
            double.TryParse(txtnum3.Text, out num3) &&
            double.TryParse(txtnum4.Text, out num4) &&
            double.TryParse(txtnum5.Text, out num5)) {

                double abs1 = Math.Abs(num1);
                double abs2 = Math.Abs(num2);
                double abs3 = Math.Abs(num3);
                double abs4 = Math.Abs(num4);
                double abs5 = Math.Abs(num5);

                double sqrt1 = Math.Sqrt(num1);
                double sqrt2 = Math.Sqrt(num2);
                double sqrt3 = Math.Sqrt(num3);
                double sqrt4 = Math.Sqrt(num4);
                double sqrt5 = Math.Sqrt(num5);

                double floor1 = Math.Floor(num1);
                double floor2 = Math.Floor(num2);
                double floor3 = Math.Floor(num3);
                double floor4 = Math.Floor(num4);
                double floor5 = Math.Floor(num5);

                double min = Math.Min(Math.Min(Math.Min(Math.Min(num1, num2), num3), num4), num5);
                double max = Math.Max(Math.Max(Math.Max(Math.Max(num1, num2), num3), num4), num5);


                lblResult.Text =
                "Absolute Value: " + abs1 + ", " + abs2 + ", " + abs3 + ", " + abs4 + ", " + abs5 +
                "\nSquare Roots: " + sqrt1 + ", " + sqrt2 + ", " + sqrt3 + ", " + sqrt4 + ", " + sqrt5 +
                "\nFloor Values: " + floor1 + ", " + floor2 + ", " + floor3 + ", " + floor4 + ", " + floor5 +
                "\nMaximum Value: " + max +
                "\nMinimum Value: " + min;

            }
            else
            {
                MessageBox.Show("Invalid Input");
            }
        }
            
           

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtnum1.Clear();
            txtnum2.Clear();
            txtnum3.Clear();
            txtnum4.Clear();
            txtnum5.Clear();
            lblResult.Text = "";
            txtnum1.Focus();

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblResult_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
