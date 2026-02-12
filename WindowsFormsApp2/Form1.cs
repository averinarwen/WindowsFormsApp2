using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            txtbox1.Clear();
            txtbox2.Clear();
            txtbox3.Clear();
            txtbox4.Clear();
            txtbox5.Clear();
            lblresult.Text = "";
        }

        private void btncalc_Click(object sender, EventArgs e)
        {
            double num1, num2, num3, num4, num5;
            double.TryParse(txtbox1.Text, out num1);
            double.TryParse(txtbox2.Text, out num2);
            double.TryParse(txtbox3.Text, out num3);
            double.TryParse(txtbox4.Text, out num4);
            double.TryParse(txtbox5.Text, out num5);

            string results = "";

            results += $"Absolute values:{Math.Abs(num1)}, {Math.Abs(num2)}, {Math.Abs(num3)}, {Math.Abs(num4)}, {Math.Abs(num5)}\n";

            results += $"Square Roots:{Math.Sqrt(num1):F2}, {Math.Sqrt(num2):F2}, {Math.Sqrt(num3):F2}, {Math.Sqrt(num4):F2}, {Math.Sqrt(num5):F2}\n";

            results += $"Floor values:{Math.Floor(num1)}, {Math.Floor(num2)}, {Math.Floor(num3)}, {Math.Floor(num4)}, {Math.Floor(num5)}";

            double max = Math.Max(num1, Math.Max(num2, Math.Max(num3, Math.Max(num4, num5))));
            double min = Math.Min(num1, Math.Min(num2, Math.Min(num3, Math.Min(num4, num5))));

            results += $"\nMaximum  = {max}\nMinimum = {min}";

            lblresult.Text = results;
        }

        private void lbl2_Click(object sender, EventArgs e)
        {

        }
    }
}
