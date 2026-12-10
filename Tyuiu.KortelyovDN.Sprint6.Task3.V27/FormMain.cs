using Tyuiu.KortelyovDN.Sprint6.Task3.V27.Lib;

namespace Tyuiu.KortelyovDN.Sprint6.Task3.V27
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private readonly DataService ds_KDN = new DataService();

        private readonly int[,] mtrx_KDN = new int[5, 5]
        {
            { 9, 13, -14, 23, 1 },
            { 15, 17, 21, 25, 23 },
            { -4, 29, -20, -10, 14 },
            { 27, 33, 12, 33, -12 },
            { 18, -9, -5, 6, 3 }
        };

        private void FillMatrixGrid_KDN(int[,] matrix)
        {
            int rows = matrix.GetUpperBound(0) + 1;
            int columns = matrix.Length / rows;

            dataGridViewMatrix_KDN.ColumnCount = columns;
            dataGridViewMatrix_KDN.RowCount = rows;
            dataGridViewMatrix_KDN.RowHeadersVisible = false;
            dataGridViewMatrix_KDN.ColumnHeadersVisible = false;

            for (int i = 0; i < columns; i++)
            {
                dataGridViewMatrix_KDN.Columns[i].Width = 42;
            }

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    dataGridViewMatrix_KDN.Rows[i].Cells[j].Value = Convert.ToString(matrix[i, j]);
                }
            }
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            FillMatrixGrid_KDN(mtrx_KDN);
        }

        private void buttonDone_KDN_Click(object sender, EventArgs e)
        {
            try
            {
                int[,] sortedMatrix = ds_KDN.Calculate(mtrx_KDN);
                FillMatrixGrid_KDN(sortedMatrix);

                if (textBoxResult_KDN != null)
                {
                    textBoxResult_KDN.Text = "Отсортировано по 4-му столбцу";
                }
            }
            catch
            {
                MessageBox.Show("Ошибка при обработке данных", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_KDN_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 3 выполнил студент группы ПИНб-26-1 Кортелёв Дмитрий Николаевич", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}