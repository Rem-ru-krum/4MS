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
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double a, b, E, c, fa, fb, fc, f1a, f1b, faa, fab, d, q, e1;

            a = double.Parse(textBox1.Text);
            b = double.Parse(textBox2.Text);
            E = double.Parse(textBox3.Text);
            double f(double x) => (X.A * Math.Pow(x, 3)) + (X.B * Math.Pow(x, 2)) + (X.C * x) + X.D;
            double f1(double x) => (X.A * 3 * Math.Pow(x, 2)) + (X.B * 2 * x) + X.C;
            double y(double x) => ((X.A * Math.Pow(x, 3)) + (X.B * Math.Pow(x, 2)) + X.D)/X.C;
            double y1(double x) => ((X.A * 3 * Math.Pow(x, 2)) + (X.B * 2 * x)) / X.C;

            fa = f(a);
            fb = f(b);
            f1a = f1(a);
            f1b = f1(b);
            faa = Math.Abs(y1(a));
            fab = Math.Abs(y1(b));
            if (fa * fb > 0)
            {
                label1.Text = "ОШИБКА : корня нет на интервале";
                return;
            }
            else { }
            if ((faa > 1) || (fab > 1))
            {
                label1.Text = $"ОШИБКА : границы не подходят";
                return;
            }
            else { }

            if (faa < fab){ q = f1a;
                c = a;}
            else { q = f1b;
                c = b;}

            if(f1a<0) { e1 = E; }
            else { e1 = (1 - q) / q * E; }
            d = 1;
            const int n = 20;
            var xn = new double[n] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
            int i = 0;
            while ((d >= e1)&&(i<n))
            {
                xn[i] = c;
                fc = y(c);
                c = fc;
                d = Math.Abs(xn[i] - c);
                i++;
            }

            if (i == n)
            {
                label1.Text = "ОШИБКА : недостаточный размер массива или слишком много итераций";
                return;
            }

            label1.Text = $"x={c}";

            if (f1a * f1b > 0) { }
            else { label1.Text = "ОШиБКА : больше одного корня на интервале"; }
        }
    }
}
