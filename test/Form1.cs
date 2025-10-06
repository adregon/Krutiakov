using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace test
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // описываем переменные
            int a, b, c;
            // пытаем преобразовать строку из textBox1.Text в целое число
            bool rez1 = int.TryParse(textBox1.Text, out a);
            if (rez1 == false) // если возникла ли ошибка преобразования
            { // то выводим сообщение и заканчиваем работу метода
                MessageBox.Show("Неверный формат числа [" +textBox1.Text + "] !");
                return; // заканчиваем работу метода
            }
            // пытаем преобразовать строку из textBox2.Text в целое число
            bool rez2 = int.TryParse(textBox2.Text, out b);
            if (rez2 == false) // если возникла ли ошибка преобразования
            { // то выводим сообщение и заканчиваем работу метода
                MessageBox.Show("Неверный формат числа [" +textBox2.Text + "] !");
                return; // заканчиваем работу метода
            }
            c = a + b;
            string cStr = c.ToString();
            label3.Text = cStr;
            return; // заканчиваем работу метода
        }

        private void button2_Click(object sender, EventArgs e)
        {
            // описываем переменные
            int x, y, c;
            // пытаем преобразовать строку из textBox1.Text в целое число
            bool rez1 = int.TryParse(textBox3.Text, out x);
            if (rez1 == false) // если возникла ли ошибка преобразования
            { // то выводим сообщение и заканчиваем работу метода
                MessageBox.Show("Неверный формат числа [" + textBox3.Text + "] !");
                return; // заканчиваем работу метода
            }
            // пытаем преобразовать строку из textBox2.Text в целое число
            bool rez2 = int.TryParse(textBox4.Text, out y);
            if (rez2 == false) // если возникла ли ошибка преобразования
            { // то выводим сообщение и заканчиваем работу метода
                MessageBox.Show("Неверный формат числа [" + textBox4.Text + "] !");
                return; // заканчиваем работу метода
            }
            c = 2 * (5 * x + 6 * y) / 5;
            string cStr = c.ToString();
            label6.Text = cStr;
            return; // заканчиваем работу метода
        }


    }
}
