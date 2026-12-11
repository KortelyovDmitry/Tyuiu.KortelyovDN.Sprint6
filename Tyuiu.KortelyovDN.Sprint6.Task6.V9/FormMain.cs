using Tyuiu.KortelyovDN.Sprint6.Task6.V9.Lib;

namespace Tyuiu.KortelyovDN.Sprint6.Task6.V9
{
    public partial class FormMain : Form
    {
        private string openFilePath_KDN = string.Empty;
        private readonly DataService ds_KDN = new DataService();

        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonOpen_KDN_Click(object sender, EventArgs e)
        {
            try
            {
                openFileDialog_KDN.FileName = "InPutDataFileTask6V9.txt";
                openFileDialog_KDN.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";

                if (openFileDialog_KDN.ShowDialog() == DialogResult.OK)
                {
                    openFilePath_KDN = openFileDialog_KDN.FileName;
                    textBoxInput_KDN.Text = File.ReadAllText(openFilePath_KDN);
                    groupBoxInput_KDN.Text = "Ввод: " + openFilePath_KDN;
                    buttonDone_KDN.Enabled = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при открытии файла: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonDone_KDN_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(openFilePath_KDN) || !File.Exists(openFilePath_KDN))
                {
                    MessageBox.Show("Сначала выберите файл через диалог открытия.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                textBoxOutput_KDN.Text = ds_KDN.CollectTextFromFile(openFilePath_KDN);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при обработке файла: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonHelp_KDN_Click(object sender, EventArgs e)
        {
            FormAbout formAbout_KDN = new FormAbout();
            formAbout_KDN.ShowDialog();
        }
    }
}