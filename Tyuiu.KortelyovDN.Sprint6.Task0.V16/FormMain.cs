using Tyuiu.KortelyovDN.Sprint6.Task0.V16.Lib;

namespace Tyuiu.KortelyovDN.Sprint6.Task0.V16
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonDone_KDN_Click(object sender, EventArgs e)
        {
            DataService ds_KDN = new DataService();
            try
            {
                textBoxResult_KDN.Text = Convert.ToString(ds_KDN.Calculate(Convert.ToInt32(textBoxVarA_KDN.Text)));
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBoxVarA_KDN_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar <= 47 || e.KeyChar >= 58) && (e.KeyChar != ',') && (e.KeyChar != '-') && (e.KeyChar != 8))
            {
                e.Handled = true;
            }
        }

        private void buttonHelp_KDN_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 0 выполнил студент группы ПИНб-26-1 Кортелёв Дмитрий Николаевич", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}