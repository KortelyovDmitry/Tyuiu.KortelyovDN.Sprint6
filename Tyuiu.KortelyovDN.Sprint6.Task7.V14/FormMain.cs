using System;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Tyuiu.KortelyovDN.Sprint6.Task7.V14.Lib;

namespace Tyuiu.KortelyovDN.Sprint6.Task7.V14
{
    public partial class FormMain : Form
    {
        // поля с размерами ь
        static int rows_KDN;
        static int columns_KDN;
        static string openFilePath_KDN = string.Empty;
        DataService ds_KDN = new DataService();

        public FormMain()
        {
            InitializeComponent();

            // открывает файл
            openFileDialog_KDN.Filter = "Значения, разделённые запятыми(*.csv)|*.csv|Все файлы(*.*)|*.*";
            saveFileDialog_KDN.Filter = "Значения, разделённые запятыми(*.csv)|*.csv|Все файлы(*.*)|*.*";
        }

        public int[,] LoadFromFileData_KDN(string filePath)
        {
            string fileData = File.ReadAllText(filePath);

            // делит на стр
            fileData = fileData.Replace('\n', '\r');
            string[] lines = fileData.Split(new char[] { '\r' }, StringSplitOptions.RemoveEmptyEntries);

            // колво стр и столб
            rows_KDN = lines.Length;
            columns_KDN = lines[0].Split(';').Length;

            int[,] arrayValues = new int[rows_KDN, columns_KDN];

            for (int r = 0; r < rows_KDN; r++)
            {
                string[] line_r = lines[r].Split(';');
                for (int c = 0; c < columns_KDN; c++)
                {
                    arrayValues[r, c] = Convert.ToInt32(line_r[c]);
                }
            }

            return arrayValues;
        }

        // загруз формы
        private void FormMain_Load(object sender, EventArgs e)
        {
            dataGridViewInput_KDN.ColumnCount = 50;
            dataGridViewOutput_KDN.ColumnCount = 50;

            dataGridViewInput_KDN.RowCount = 50;
            dataGridViewOutput_KDN.RowCount = 50;
        }

        private void buttonOpen_KDN_Click(object sender, EventArgs e)
        {
            openFileDialog_KDN.FileName = "InPutDataFileTask7V14.csv";
            if (openFileDialog_KDN.ShowDialog() == DialogResult.OK)
            {
                openFilePath_KDN = openFileDialog_KDN.FileName;

                int[,] arrayValues = LoadFromFileData_KDN(openFilePath_KDN);

                // размеры таблиц
                dataGridViewInput_KDN.ColumnCount = columns_KDN;
                dataGridViewInput_KDN.RowCount = rows_KDN;
                dataGridViewOutput_KDN.ColumnCount = columns_KDN;
                dataGridViewOutput_KDN.RowCount = rows_KDN;

                // шир
                for (int i = 0; i < columns_KDN; i++)
                {
                    dataGridViewInput_KDN.Columns[i].Width = 35;
                    dataGridViewOutput_KDN.Columns[i].Width = 35;
                }

                // добав данные
                for (int r = 0; r < rows_KDN; r++)
                {
                    for (int c = 0; c < columns_KDN; c++)
                    {
                        dataGridViewInput_KDN.Rows[r].Cells[c].Value = arrayValues[r, c];
                    }
                }

                buttonDone_KDN.Enabled = true;
            }
        }

        private void buttonDone_KDN_Click(object sender, EventArgs e)
        {
            // начальн матрица 
            int[,] inputMatrix = new int[rows_KDN, columns_KDN];
            for (int r = 0; r < rows_KDN; r++)
            {
                for (int c = 0; c < columns_KDN; c++)
                {
                    inputMatrix[r, c] = Convert.ToInt32(dataGridViewInput_KDN.Rows[r].Cells[c].Value);
                }
            }

            // изм матрица
            int[,] resultMatrix = ds_KDN.GetMatrix(inputMatrix);
            for (int r = 0; r < rows_KDN; r++)
            {
                for (int c = 0; c < columns_KDN; c++)
                {
                    dataGridViewOutput_KDN.Rows[r].Cells[c].Value = resultMatrix[r, c];
                }
            }

            buttonSave_KDN.Enabled = true;
        }

        // сохр результата
        private void buttonSave_KDN_Click(object sender, EventArgs e)
        {
            saveFileDialog_KDN.FileName = "OutPutFileTask7.csv";
            saveFileDialog_KDN.InitialDirectory = Directory.GetCurrentDirectory();

            if (saveFileDialog_KDN.ShowDialog() == DialogResult.OK)
            {
                string path = saveFileDialog_KDN.FileName;

                if (File.Exists(path))
                {
                    File.Delete(path);
                }

                // цсв из датагридвью
                StringBuilder sb_KDN = new StringBuilder();
                for (int i = 0; i < rows_KDN; i++)
                {
                    for (int j = 0; j < columns_KDN; j++)
                    {
                        sb_KDN.Append(dataGridViewOutput_KDN.Rows[i].Cells[j].Value);
                        if (j != columns_KDN - 1)
                        {
                            sb_KDN.Append(';');
                        }
                    }
                    sb_KDN.AppendLine();
                }

                File.WriteAllText(path, sb_KDN.ToString(), Encoding.UTF8);

                DialogResult dialogResult = MessageBox.Show(
                    "Файл " + path + " сохранен успешно!\nОткрыть его в Excel?",
                    "Сообщение",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Information);

                if (dialogResult == DialogResult.Yes)
                {
                    System.Diagnostics.Process txt = new System.Diagnostics.Process();
                    txt.StartInfo.FileName = "EXCEL.exe";
                    txt.StartInfo.Arguments = $"\"{path}\"";
                    txt.StartInfo.UseShellExecute = true;
                    txt.Start();
                }
            }
        }

        // о проге
        private void buttonHelp_KDN_Click(object sender, EventArgs e)
        {
            FormAbout formAbout_KDN = new FormAbout();
            formAbout_KDN.ShowDialog();
        }

        // подсказкии.
        private void buttonOpen_KDN_MouseEnter(object sender, EventArgs e)
        {
            toolTipButton_KDN.ToolTipTitle = "Открыть файл";
            toolTipButton_KDN.SetToolTip(buttonOpen_KDN, "Открыть файл с матрицей");
        }

        private void buttonDone_KDN_MouseEnter(object sender, EventArgs e)
        {
            toolTipButton_KDN.ToolTipTitle = "Выполнить";
            toolTipButton_KDN.SetToolTip(buttonDone_KDN, "Обработать матрицу");
        }
        
        private void buttonSave_KDN_MouseEnter(object sender, EventArgs e)
        {
            toolTipButton_KDN.ToolTipTitle = "Сохранить в файл";
            toolTipButton_KDN.SetToolTip(buttonSave_KDN, "Сохранить результат в CSV");
        }
    }
}