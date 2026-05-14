using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Reshator___4_re_metoda
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        
        private void button5_Click(object sender, EventArgs e)
        {
            double a, b, c, d;
            a = double.Parse(textBox1.Text);
            b = double.Parse(textBox2.Text);
            c = double.Parse(textBox3.Text);
            d = double.Parse(textBox4.Text);

            X.A = a;
            X.B = b;
            X.C = c;
            X.D = d;

            int count = (int)Math.Ceiling(5 / 0.5) + 1;
            double[] x = new double[count];
            double[] y = new double[count];

            for (int i = 0; i < count; i++)
            {
                x[i] = -2.5 + 0.5 * i;
                y[i] = (a * Math.Pow(x[i], 3))+(b * Math.Pow(x[i], 2)) + (c * x[i])+d;
            }

            chart1.ChartAreas[0].AxisX.Minimum = -2.5;
            chart1.ChartAreas[0].AxisX.Maximum = 2.5;
            chart1.ChartAreas[0].AxisX.MajorGrid.Interval = 0.5;
            chart1.Series[0].Points.DataBindXY(x,y);
            

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 f2 = new Form2();
            f2.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form3 f3 = new Form3();
            f3.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form4 f4 = new Form4();
            f4.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form5 f5 = new Form5();
            f5.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Form6 f6 = new Form6();
            f6.Show();
        }
    }
}
