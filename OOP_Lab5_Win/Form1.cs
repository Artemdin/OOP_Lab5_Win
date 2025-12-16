using OOP_Lab5;
using System;
using System.Numerics;
using System.Windows.Forms;

namespace OOP_Lab5_Win
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
         
        private void btnFracTest_Click(object sender, EventArgs e)
        {
            try
            {
                BigInteger nomA = BigInteger.Parse(txtNomA.Text);
                BigInteger denA = BigInteger.Parse(txtDenA.Text);
                BigInteger nomB = BigInteger.Parse(txtNomB.Text);
                BigInteger denB = BigInteger.Parse(txtDenB.Text);

                MyFrac a = new MyFrac(nomA, denA);
                MyFrac b = new MyFrac(nomB, denB);

                txtOutput.Text = FormulaTest(a, b);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message);
            }
        }

        private void btnComplexTest_Click(object sender, EventArgs e)
        {
            try
            {
                double realA = double.Parse(txtRealA.Text);
                double imagA = double.Parse(txtImagA.Text);
                double realB = double.Parse(txtRealB.Text);
                double imagB = double.Parse(txtImagB.Text);

                MyComplex a = new MyComplex(realA, imagA);
                MyComplex b = new MyComplex(realB, imagB);

                txtOutput.Text = FormulaTest(a, b);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message);
            }
        }

        private void lblImag_Click(object sender, EventArgs e)
        {

        }

        private string FormulaTest<T>(T a, T b) where T : IMyNumber<T>
        {
            string output = $"=== Testing (a+b)^2 with a={a}, b={b} ===\r\n";

            T sum = a.Add(b);
            T left = sum.Multiply(sum);
            T a2 = a.Multiply(a);
            T ab2 = a.Multiply(b).Add(a.Multiply(b));
            T b2 = b.Multiply(b);
            T right = a2.Add(ab2).Add(b2);

            output += $"a = {a}\r\n";
            output += $"b = {b}\r\n";
            output += $"(a+b) = {sum}\r\n";
            output += $"(a+b)^2 = {left}\r\n";
            output += $"a^2 = {a2}\r\n";
            output += $"2*a*b = {ab2}\r\n";
            output += $"b^2 = {b2}\r\n";
            output += $"a^2+2ab+b^2 = {right}\r\n";
            output += $"=== Finished ===";

            return output;
        }
    }
}
