using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using Tyuiu.KushnarenkoMA.Sprint6.Task0.V0.Lib;

namespace Tyuiu.KushnarenkoMA.Sprint6.Task0.V16
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        private void buttonDone_KMA_Click(object sender, EventArgs e)
        {
            DataService ds = new DataService();
            try
            {
                textBoxResult_KMA.Text = Convert.ToString(ds.Calculate(Convert.ToInt32(textBoxNamedTwo_KMA.Text)));
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void textBoxNamedTwo_KMA_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar <= 47 || e.KeyChar >= 58) && (e.KeyChar != ',') && (e.KeyChar != 8))
            {
                e.Handled = true;
            }
        }
        private void buttonHelp_KMA_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 0 выполнил студент группы СМАРТб-25-1 Кушнаренко Мария Александровна");
        }

        private void FormMain_Load(object sender, EventArgs e)
        {

        }

        private void pictureBoxFormula_KMA_Click(object sender, EventArgs e)
        {
            
        }
    }


}
    

