using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Reshator___4_re_metoda
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double a, b, E, c, fa, fb, fc, f1a, f1b, d;

            a = double.Parse(textBox1.Text);
            b = double.Parse(textBox2.Text);
            E = double.Parse(textBox3.Text);
            double f(double x) => (X.A * Math.Pow(x, 3)) + (X.B * Math.Pow(x, 2)) + (X.C * x) + X.D;
            double f1(double x) => (X.A * 3 * Math.Pow(x, 2)) + (X.B * 2 * x) + X.C;

            fa = f(a);
            fb = f(b);
            f1a = f1(a);
            f1b = f1(b);

            if (fa * fb > 0)
            {
                label1.Text = "ОШИБКА : корня нет на интервале";
                return;
            }
            else { }

            d = Math.Abs(a - b);
            int i = 0;
            while (d>=E)
            {
                c = (b+a)/2;
                fc = f(c);
                if (fc*fa>0) { a = c;}
                else { b = c; }
                d = Math.Abs(a - b);
                i++;
            }

            c = (b + a) / 2;
            label1.Text = $"x={c}";

            if (f1a * f1b > 0) { }
            else { label1.Text = "ОШиБКА : больше одного корня на интервале"; }
        }
    }
}
