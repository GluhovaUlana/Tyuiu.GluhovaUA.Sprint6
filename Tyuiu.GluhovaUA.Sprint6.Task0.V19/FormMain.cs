using System;
using Tyuiu.GluhovaUA.Sprint6.Task0.V19.Lib;

namespace Tyuiu.GluhovaUA.Sprint6.Task0.V19
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void FormMain_Load(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void buttonQ_Click(object sender, EventArgs e)
        {

        }


        private void buttonCalculate_GUA_Click(object sender, EventArgs e)
        {
            try
            {
                DataService ds = new DataService();
                textBoxResult_GUA.Text = Convert.ToString(ds.Calculate(Convert.ToInt32(textBoxPositionWinX_GUA.Text)));
            }
            catch
            {
                MessageBox.Show("Введите целое число", "Ошибка!", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void groupBoxCalculation_GUA_Enter(object sender, EventArgs e)
        {

        }

        private void pictureBoxFormula_GUA_Click(object sender, EventArgs e)
        {

        }

        private void groupBoxInput_GUA_Enter(object sender, EventArgs e)
        {

        }

        private void labelVariable_GUA_Click(object sender, EventArgs e)
        {

        }

        private void textBoxPositionWinX_GUA_TextChanged(object sender, EventArgs e)
        {

        }

        private void groupBoxConclusion_GUA_Enter(object sender, EventArgs e)
        {

        }

        private void groupBoxResult_GUA_Enter(object sender, EventArgs e)
        {

        }

        private void buttonQuestion_GUA_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 0 выполнила Глухова Ульяна Александровна студентка группы ПИНб-26-1 ", "Сообщение");
        }

        private void textBoxVarA_KeyPress(object sender, KeyPressEventArgs e)
        {

        }
    }
}

