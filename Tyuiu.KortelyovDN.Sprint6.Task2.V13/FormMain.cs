using Tyuiu.KortelyovDN.Sprint6.Task2.V13.Lib;
namespace Tyuiu.KortelyovDN.Sprint6.Task2.V13
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private readonly DataService ds_KDN = new DataService();

        private void buttonDone_KDN_Click(object sender, EventArgs e)
        {
            try
            {
                int startStep = Convert.ToInt32(textBoxStart_KDN.Text);
                int stopStep = Convert.ToInt32(textBoxStop_KDN.Text);

                if (stopStep < startStep)
                {
                    MessageBox.Show("Конечное значение должно быть не меньше начального", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                //
                int len = ds_KDN.GetMassFunction(startStep, stopStep).Length;
                double[] valueArray = new double[len];
                valueArray = ds_KDN.GetMassFunction(startStep, stopStep);

                dataGridViewResult_KDN.Rows.Clear();
                dataGridViewResult_KDN.ColumnCount = 2;
                dataGridViewResult_KDN.Columns[0].Name = "X";
                dataGridViewResult_KDN.Columns[1].Name = "f(x)";

                int currentX = startStep;
                for (int i = 0; i <= len - 1; i++)
                {
                    dataGridViewResult_KDN.Rows.Add(Convert.ToString(currentX), Convert.ToString(valueArray[i]));
                    currentX++;
                }

                DrawGraph_KDN(startStep, valueArray);
            }
            catch
            {
                MessageBox.Show("Введены неверные данные", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DrawGraph_KDN(int startStep, double[] values)
        {
            if (values == null || values.Length == 0 || pictureBoxGraph_KDN == null)
            {
                return;
            }

            int w = Math.Max(1, pictureBoxGraph_KDN.Width);
            int h = Math.Max(1, pictureBoxGraph_KDN.Height);
            Bitmap bmp = new Bitmap(w, h);

            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);

                double minY = values[0];
                double maxY = values[0];
                foreach (double v in values)
                {
                    if (v < minY) minY = v;
                    if (v > maxY) maxY = v;
                }

                if (Math.Abs(maxY - minY) < 1e-9)
                {
                    maxY += 1;
                    minY -= 1;
                }

                int pad = 36;
                int plotW = Math.Max(1, w - pad * 2);
                int plotH = Math.Max(1, h - pad * 2);

                PointF[] pts = new PointF[values.Length];
                for (int i = 0; i < values.Length; i++)
                {
                    float px = pad + (values.Length == 1 ? plotW / 2f : (float)i / (values.Length - 1) * plotW);
                    float py = pad + (float)((maxY - values[i]) / (maxY - minY) * plotH);
                    pts[i] = new PointF(px, py);
                }

                using (Pen borderPen = new Pen(Color.Silver, 1))
                using (Pen linePen = new Pen(Color.DodgerBlue, 2))
                using (Brush dotBrush = new SolidBrush(Color.DarkBlue))
                using (Font font = new Font("Segoe UI", 8))
                using (Brush textBrush = new SolidBrush(Color.Black))
                {
                    g.DrawRectangle(borderPen, pad, pad, plotW, plotH);

                    if (pts.Length > 1)
                    {
                        g.DrawLines(linePen, pts);
                    }

                    for (int i = 0; i < pts.Length; i++)
                    {
                        g.FillEllipse(dotBrush, pts[i].X - 3, pts[i].Y - 3, 6, 6);
                        g.DrawString((startStep + i).ToString(), font, textBrush, pts[i].X - 6, h - pad + 4);
                    }
                }
            }

            Image oldImage = pictureBoxGraph_KDN.Image;
            pictureBoxGraph_KDN.Image = bmp;
            oldImage?.Dispose();
        }

        private void buttonSpravka_KDN_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Таск 2 выполнил студент группы ПИНб-26-1 Кортелёв Дмитрий Николаевич", "Сообщение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void buttonSpravkaKDN_Click(object sender, EventArgs e)
        {

        }
    }
}