using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab_7
{
    public partial class Form1 : Form
    {
        int[] Mas = new int[30];

        public Form1()
        {
            InitializeComponent();
        }

        private void buttonGenerate_Click(object sender, EventArgs e)
        {
            listBoxOriginal.Items.Clear();
            Random rand = new Random();

            for (int i = 0; i < Mas.Length; i++)
            {
                Mas[i] = rand.Next(-50, 51);
                listBoxOriginal.Items.Add($"Mas[{i}] = {Mas[i]}");
            }

            textBoxResult.Clear();
            textBoxResult.Clear();
        }

        private void buttonCalc_Click(object sender, EventArgs e)
        {
            textBoxResult.Clear();
            textBoxResult.AppendText("=== Подсчёт суммы ===\r\n");
            textBoxResult.AppendText("Отрицательные нечётные элементы:\r\n");

            int sum = 0;
            int count = 0;

            for (int i = 0; i < Mas.Length; i++)
            {
                if (Mas[i] < 0 && Mas[i] % 2 != 0)
                {
                    sum += Mas[i];
                    count++;
                    textBoxResult.AppendText($"  Mas[{i}] = {Mas[i]}\r\n");
                }
            }

            textBoxResult.AppendText("====================\r\n");

            if (count == 0)
            {
                textBoxResult.AppendText("Нет таких элементов\r\n");
                textBoxResult.Text = "0";
            }
            else
            {
                textBoxResult.AppendText($"Количество элементов: {count}\r\n");
                textBoxResult.AppendText($"Сумма: {sum}\r\n");
                textBoxResult.Text = sum.ToString();
            }
        }

        private void ButtonClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
