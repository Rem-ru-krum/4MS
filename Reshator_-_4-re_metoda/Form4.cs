using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Reshator___4_re_metoda
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double a, b, E, c, fa, fb, fc, f1a, f1b, f2a, f2b, d;

            a = double.Parse(textBox1.Text);
            b = double.Parse(textBox2.Text);
            E = double.Parse(textBox3.Text);
            double f(double x) => (X.A * Math.Pow(x, 3)) + (X.B * Math.Pow(x, 2)) + (X.C * x) + X.D;
            double f1(double x) => (X.A * 3 * Math.Pow(x, 2)) + (X.B * 2 * x) + X.C;
            double f2(double x) => (X.A * 6 * a) + X.B * 2;

            fa = f(a);
            fb = f(b);
            f1a = f1(a);
            f1b = f1(b);
            f2a = f2(a);
            f2b = f2(b);
            if (fa * fb > 0)
            {
                label1.Text = "ОШИБКА : корня нет на интервале";
                return;
            }
            else { }

            d = 1;
            const int n = 10;
            var xn = new double[n] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
            int i = 0;

            if (fa * f2a < 0)
            {
                c = a;
                while (d >= E)
                {
                    xn[i] = c;
                    fc = f(c);
                    double x = c - (fc * (b - c) / (fb - fc));
                    c = x;
                    d = Math.Abs(xn[i] - c);
                    i++;
                }
            }
            else
            {
                c = b;
                while (d >= E)
                {
                    xn[i] = c;
                    fc = f(c);
                    double x = c - (fc * (c - a) / (fc - fa));
                    d = Math.Abs(xn[i] - c);
                    c = x;
                    i++;
                }
            }

            label1.Text = $"x={c}";

            if (f1a * f1b > 0) { }
            else { label1.Text = "ОШиБКА : больше одного корня на интервале"; }
        }
    }
}
