using System;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Tyuiu.KortelyovDN.Sprint6.Task7.V14.Lib;

namespace Tyuiu.KortelyovDN.Sprint6.Task7.V14
{
    public partial class FormMain : Form
    {
        private static int rows_KDN;
        private static int columns_KDN;
        private static string openFilePath_KDN = string.Empty;

        private readonly DataService ds_KDN = new DataService();

        public FormMain()
        {
            InitializeComponent();

            openFileDialog_KDN.Filter =
                "CSV-файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";

            saveFileDialog_KDN.Filter =
                "CSV-файлы (*.csv)|*.csv|Все файлы (*.*)|*.*";
        }

        private int[,] LoadFromFileData_KDN(string filePath)
        {
            string[] lines = File.ReadAllLines(filePath);

            rows_KDN = lines.Length;
            columns_KDN = lines[0].Split(';').Length;

            int[,] matrix = new int[rows_KDN, columns_KDN];

            for (int r = 0; r < rows_KDN; r++)
            {
                string[] values = lines[r].Split(';');

                for (int c = 0; c < columns_KDN; c++)
                {
                    matrix[r, c] = Convert.ToInt32(values[c].Trim());
                }
            }

            return matrix;
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            buttonDone_KDN.Enabled = false;
            buttonSave_KDN.Enabled = false;
        }

        private void buttonOpen_KDN_Click(object sender, EventArgs e)
        {
            openFileDialog_KDN.FileName = "InPutDataFileTask7V14.csv";

            if (openFileDialog_KDN.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                openFilePath_KDN = openFileDialog_KDN.FileName;
                int[,] matrix = LoadFromFileData_KDN(openFilePath_KDN);

                dataGridViewInput_KDN.ColumnCount = columns_KDN;
                dataGridViewInput_KDN.RowCount = rows_KDN;
                dataGridViewOutput_KDN.ColumnCount = columns_KDN;
                dataGridViewOutput_KDN.RowCount = rows_KDN;

                for (int c = 0; c < columns_KDN; c++)
                {
                    dataGridViewInput_KDN.Columns[c].Width = 35;
                    dataGridViewOutput_KDN.Columns[c].Width = 35;
                }

                for (int r = 0; r < rows_KDN; r++)
                {
                    for (int c = 0; c < columns_KDN; c++)
                    {
                        dataGridViewInput_KDN.Rows[r].Cells[c].Value = matrix[r, c];
                    }
                }

                buttonDone_KDN.Enabled = true;
                buttonSave_KDN.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось загрузить файл: " + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void buttonDone_KDN_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(openFilePath_KDN))
            {
                MessageBox.Show("Сначала откройте CSV-файл.");
                return;
            }

            try
            {
                int[,] resultMatrix = ds_KDN.GetMatrix(openFilePath_KDN);

                for (int r = 0; r < resultMatrix.GetLength(0); r++)
                {
                    for (int c = 0; c < resultMatrix.GetLength(1); c++)
                    {
                        dataGridViewOutput_KDN.Rows[r].Cells[c].Value =
                            resultMatrix[r, c];
                    }
                }

                buttonSave_KDN.Enabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось обработать файл: " + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void buttonSave_KDN_Click(object sender, EventArgs e)
        {
            saveFileDialog_KDN.FileName = "OutPutFileTask7.csv";
            saveFileDialog_KDN.InitialDirectory = Directory.GetCurrentDirectory();

            if (saveFileDialog_KDN.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                StringBuilder text = new StringBuilder();

                for (int r = 0; r < rows_KDN; r++)
                {
                    for (int c = 0; c < columns_KDN; c++)
                    {
                        if (c > 0)
                        {
                            text.Append(';');
                        }

                        text.Append(dataGridViewOutput_KDN.Rows[r].Cells[c].Value);
                    }

                    text.AppendLine();
                }

                File.WriteAllText(
                    saveFileDialog_KDN.FileName,
                    text.ToString(),
                    Encoding.UTF8);

                MessageBox.Show(
                    "Файл сохранён:\n" + saveFileDialog_KDN.FileName,
                    "Готово",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось сохранить файл: " + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_KDN_Click(object sender, EventArgs e)
        {
            FormAbout formAbout_KDN = new FormAbout();
            formAbout_KDN.ShowDialog();
        }

        private void buttonOpen_KDN_MouseEnter(object sender, EventArgs e)
        {
            toolTipButton_KDN.ToolTipTitle = "Открыть файл";
            toolTipButton_KDN.SetToolTip(
                buttonOpen_KDN,
                "Открыть файл с матрицей");
        }

        private void buttonDone_KDN_MouseEnter(object sender, EventArgs e)
        {
            toolTipButton_KDN.ToolTipTitle = "Выполнить";
            toolTipButton_KDN.SetToolTip(
                buttonDone_KDN,
                "Заменить чётные элементы второй строки на 44");
        }

        private void buttonSave_KDN_MouseEnter(object sender, EventArgs e)
        {
            toolTipButton_KDN.ToolTipTitle = "Сохранить файл";
            toolTipButton_KDN.SetToolTip(
                buttonSave_KDN,
                "Сохранить результат в CSV");
        }
    }
}