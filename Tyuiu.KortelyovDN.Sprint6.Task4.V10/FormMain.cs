using Tyuiu.KortelyovDN.Sprint6.Task4.V10.Lib;

namespace Tyuiu.KortelyovDN.Sprint6.Task4.V10
{
    public partial class FormMain : Form
    {
        private readonly DataService ds_KDN = new DataService();

        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonDone_KDN_Click(object sender, EventArgs e)
        {
            try
            {
                int startStep = Convert.ToInt32(textBoxStart_KDN.Text);
                int stopStep = Convert.ToInt32(textBoxStop_KDN.Text);

                double[] valueArray = ds_KDN.GetMassFunction(startStep, stopStep);
                int len = valueArray.Length;

                textBoxResult_KDN.Text = "";

                int currentX = startStep;
                for (int i = 0; i <= len - 1; i++)
                {
                    textBoxResult_KDN.AppendText(valueArray[i] + Environment.NewLine);
                    currentX++;
                }

                UpdateChartGraphic_KDN(startStep, valueArray);
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateChartGraphic_KDN(int startX, double[] valueArray)
        {
            try
            {
                dynamic chartObj = chartGraphic_KDN;

                if (chartObj.Series != null && chartObj.Series.Count > 0)
                {
                    var series = chartObj.Series[0];

                    try
                    {
                        series.Type = Syncfusion.Windows.Forms.Chart.ChartSeriesType.Line;
                    }
                    catch
                    {
                        // Если в твоей версии пространство имён отличается, можно задать тип в дизайнере у Series 0
                    }

                    series.Points.Clear();

                    int currentX = startX;
                    for (int i = 0; i < valueArray.Length; i++)
                    {
                        series.Points.Add(currentX, valueArray[i]);
                        currentX++;
                    }
                }

                chartGraphic_KDN.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка обновления графика: " + ex.Message, "График", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void buttonHelp_KDN_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Таск 4 выполнил студент группы ПИНб-26-1 Кортелёв Дмитрий Николаевич",
                "Сообщение",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void buttonSave_KDN_Click(object sender, EventArgs e)
        {
            try
            {
                string path = $@"{Directory.GetCurrentDirectory()}\OutPutFileTask4V10.txt";
                File.WriteAllText(path, textBoxResult_KDN.Text);

                DialogResult dialogResult = MessageBox.Show(
                    "Файл " + path + " сохранен успешно!\nОткрыть его в блокноте?",
                    "Сообщение",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);

                if (dialogResult == DialogResult.Yes)
                {
                    System.Diagnostics.Process txt = new System.Diagnostics.Process();
                    txt.StartInfo.FileName = "notepad.exe";
                    txt.StartInfo.Arguments = path;
                    txt.Start();
                }
            }
            catch
            {
                MessageBox.Show("Сбой при сохранении файла", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}