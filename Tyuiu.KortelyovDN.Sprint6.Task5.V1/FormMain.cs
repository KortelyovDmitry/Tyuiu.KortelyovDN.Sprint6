using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Tyuiu.KortelyovDN.Sprint6.Task5.V1.Lib;

namespace Tyuiu.KortelyovDN.Sprint6.Task5.V1
{
    public partial class FormMain : Form
    {
        private readonly DataService ds_KDN = new DataService();
        private readonly string path_KDN = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "InPutDataFileTask5V1.txt");

        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonDone_KDN_Click(object sender, EventArgs e)
        {
            try
            {
                dataGridViewOutput_KDN.ColumnCount = 2;
                dataGridViewOutput_KDN.Columns[0].Width = 45;
                dataGridViewOutput_KDN.Columns[1].Width = 90;
                dataGridViewOutput_KDN.Rows.Clear();

                double[] numsMass = ds_KDN.LoadFromDataFile(path_KDN);

                UpdateChart_KDN(numsMass);

                for (int i = 0; i < numsMass.Length; i++)
                {
                    double rounded = Math.Round(numsMass[i], 3);
                    dataGridViewOutput_KDN.Rows.Add(
                        Convert.ToString(i),
                        rounded.ToString("0.###", CultureInfo.CurrentCulture));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при выполнении: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateChart_KDN(double[] values)
        {
            try
            {
                dynamic chartObj = chartGraphic_KDN;

                if (chartObj.Series != null && chartObj.Series.Count > 0)
                {
                    var series = chartObj.Series[0];
                    series.Points.Clear();

                    for (int i = 0; i < values.Length; i++)
                    {
                        series.Points.Add(i, Math.Round(values[i], 3));
                    }
                }

                chartGraphic_KDN.Refresh();
            }
            catch
            {
            }
        }

        private void buttonSave_KDN_Click(object sender, EventArgs e)
        {
            try
            {
                string savePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "OutPutFileTask5V1.txt");
                StringBuilder sb = new StringBuilder();

                foreach (DataGridViewRow row in dataGridViewOutput_KDN.Rows)
                {
                    if (!row.IsNewRow && row.Cells[1].Value != null)
                    {
                        sb.AppendLine(row.Cells[1].Value.ToString());
                    }
                }

                File.WriteAllText(savePath, sb.ToString().TrimEnd(), Encoding.UTF8);

                DialogResult dialogResult = MessageBox.Show(
                    "Файл " + savePath + " сохранен успешно!\nОткрыть его в блокноте?",
                    "Сообщение",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);

                if (dialogResult == DialogResult.Yes)
                {
                    System.Diagnostics.Process txt = new System.Diagnostics.Process();
                    txt.StartInfo.FileName = "notepad.exe";
                    txt.StartInfo.Arguments = savePath;
                    txt.Start();
                }
            }
            catch
            {
                MessageBox.Show("Сбой при сохранении файла", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_KDN_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Таск 5 выполнил студент группы ПИНб-26-1 Кортелёв Дмитрий Николаевич",
                "Сообщение",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}