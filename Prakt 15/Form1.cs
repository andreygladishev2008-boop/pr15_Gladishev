using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Prakt_15
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private Vector3D GetVectorA()
        {
            double x1 = Convert.ToDouble(textBox1.Text);
            double y1 = Convert.ToDouble(textBox2.Text);
            double z1 = Convert.ToDouble(textBox3.Text);
            double x2 = Convert.ToDouble(textBox4.Text);
            double y2 = Convert.ToDouble(textBox5.Text);
            double z2 = Convert.ToDouble(textBox6.Text);
            double x = x2 - x1;
            double y = y2 - y1;
            double z = z2 - z1;
            return new Vector3D(x, y, z);
        }

        private Vector3D GetVectorB()
        {
            double x1 = Convert.ToDouble(textBox8.Text);
            double y1 = Convert.ToDouble(textBox9.Text);
            double z1 = Convert.ToDouble(textBox10.Text);
            double x2 = Convert.ToDouble(textBox11.Text);
            double y2 = Convert.ToDouble(textBox12.Text);
            double z2 = Convert.ToDouble(textBox13.Text);
            double x = x2 - x1;
            double y = y2 - y1;
            double z = z2 - z1;
            return new Vector3D(x, y, z);
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            try
            {
                Vector3D A = GetVectorA();
                Vector3D B = GetVectorB();
                Vector3D result = Vector3D.Add(A, B);
                textBox7.Text = $"Сумма векторов A и B = ({result.X:F2}; {result.Y:F2}; {result.Z:F2})";
            }
            catch
            {
                MessageBox.Show("Неправильный формат ввода данных", "Ошибка", MessageBoxButtons.OK);
            }
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            try
            {
                Vector3D A = GetVectorA();
                Vector3D B = GetVectorB();
                Vector3D result = Vector3D.Subtract(A, B);
                textBox7.Text = $"Разность векторов A и B = ({result.X:F2}; {result.Y:F2}; {result.Z:F2})";
            }
            catch
            {
                MessageBox.Show("Неправильный формат ввода данных", "Ошибка", MessageBoxButtons.OK);
            }
        }

        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            try
            {
                Vector3D A = GetVectorA();
                double result = A.Length();
                textBox7.Text = $"Длина вектора A = {result:F2} ед.";
            }
            catch
            {
                MessageBox.Show("Неправильный формат ввода данных", "Ошибка", MessageBoxButtons.OK);
            }
        }

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
            try
            {
                Vector3D B = GetVectorB();
                double result = B.Length();
                textBox7.Text = $"Длина вектора B = {result:F2} ед.";
            }
            catch
            {
                MessageBox.Show("Неправильный формат ввода данных", "Ошибка", MessageBoxButtons.OK);
            }
        }

        private void toolStripMenuItem5_Click(object sender, EventArgs e)
        {
            try
            {
                Vector3D A = GetVectorA();
                Vector3D B = GetVectorB();
                double result = A.DotProduct(B);
                textBox7.Text = $"Скалярное произведение векторов A и B = {result:F2}";
            }
            catch
            {
                MessageBox.Show("Неправильный формат ввода данных", "Ошибка", MessageBoxButtons.OK);
            }
        }

        private void toolStripMenuItem6_Click(object sender, EventArgs e)
        {
            try
            {
                Vector3D A = GetVectorA();
                Vector3D B = GetVectorB();
                double result = A.CosAngle(B);
                textBox7.Text = $"Косинус угла между векторами A и B = {result:F4}";
            }
            catch
            {
                MessageBox.Show("Неправильный формат ввода данных", "Ошибка", MessageBoxButtons.OK);
            }
        }
    }
}
