using Tyuiu.KortelyovDN.Sprint6.Task1.V27.Lib;

namespace Tyuiu.KortelyovDN.Sprint6.Task1.V27
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        DataService ds_KDN = new DataService(); 

        private void buttonDone_KDN_Click(object sender, EventArgs e)
        {
            try
            {
                int startStep = Convert.ToInt32(textBoxStart_KDN.Text);
                int stopStep = Convert.ToInt32(textBoxStop_KDN.Text);

                string strLine;

                int len = ds_KDN.GetMassFunction(startStep, stopStep).Length;

                double[] valueArray;
                valueArray = new double[len];

                valueArray = ds_KDN.GetMassFunction(startStep, stopStep);
                textBoxResult_KDN.Font = new Font("Consolas", 10F);
                textBoxResult_KDN.Text = "";
                textBoxResult_KDN.AppendText("+----+--------+" + Environment.NewLine);
                textBoxResult_KDN.AppendText("| X  |  f(x)  |" + Environment.NewLine);
                textBoxResult_KDN.AppendText("+----+--------+" + Environment.NewLine);

                for (int i = 0; i <= len - 1; i++)
                {
                    strLine = String.Format("|{0,3} |{1,8:f2}|", startStep, valueArray[i]);
                    textBoxResult_KDN.AppendText(strLine + Environment.NewLine);
                    startStep++;
                }

                textBoxResult_KDN.AppendText("+----+--------+" + Environment.NewLine);
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonSpravka_KDN_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 1 выполнил студент группы ПИНб-26-1 Кортелёв Дмитрий Николаевич", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}