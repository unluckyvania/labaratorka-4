using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Laba_4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void listBoxFunc_SelectedIndexChanged(object sender, EventArgs e)
        {
            Calculate();
        }

        private void textBoxInput_TextChanged(object sender, EventArgs e)
        {
            Calculate();
       }
        private void Calculate()
        {
            // Проверяем, выбрана ли функция
            if (listBoxFunc.SelectedIndex == -1)
                return;

            // Получаем число из TextBox
            double x;
            if (!double.TryParse(textBoxInput.Text, out x))
                return; // Если введено не число — выходим

            double result = 0;
            string funcName = listBoxFunc.SelectedItem.ToString();

            // Вычисляем в зависимости от выбора
            switch (funcName)
            {
                case "Тангенс":
                    result = Math.Tan(x);
                    break;
                case "Синус":
                    result = Math.Sin(x);
                    break;
                case "Логарифм":
                    if (x <= 0)
                    {
                        MessageBox.Show("Логарифм определен только для x > 0");
                        return;
                    }
                    result = Math.Log(x); // Натуральный логарифм
                    break;
            }

            // Выводим результат (в labelResult или textBoxResult)
            labelResult.Text = result.ToString();
        }
    }
}
