namespace Tyuiu.KortelyovDN.Sprint6.Task2.V13
{
    partial class FormMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBoxTask_KDN = new GroupBox();
            textBoxTask1_KDN = new TextBox();
            groupBoxOutput_KDN = new GroupBox();
            pictureBoxGraph_KDN = new PictureBox();
            dataGridViewResult_KDN = new DataGridView();
            textBoxResult1_KDN = new TextBox();
            groupBoxInput_KDN = new GroupBox();
            textBoxStop1_KDN = new TextBox();
            textBoxStart1_KDN = new TextBox();
            textBoxStop_KDN = new TextBox();
            textBoxStart_KDN = new TextBox();
            buttonSpravka_KDN = new Button();
            buttonDone_KDN = new Button();
            groupBoxTask_KDN.SuspendLayout();
            groupBoxOutput_KDN.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxGraph_KDN).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_KDN).BeginInit();
            groupBoxInput_KDN.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxTask_KDN
            // 
            groupBoxTask_KDN.Controls.Add(textBoxTask1_KDN);
            groupBoxTask_KDN.Location = new Point(12, 9);
            groupBoxTask_KDN.Name = "groupBoxTask_KDN";
            groupBoxTask_KDN.Size = new Size(652, 329);
            groupBoxTask_KDN.TabIndex = 0;
            groupBoxTask_KDN.TabStop = false;
            groupBoxTask_KDN.Text = "Условие";
            // 
            // textBoxTask1_KDN
            // 
            textBoxTask1_KDN.BackColor = SystemColors.Control;
            textBoxTask1_KDN.BorderStyle = BorderStyle.None;
            textBoxTask1_KDN.Location = new Point(7, 26);
            textBoxTask1_KDN.Multiline = true;
            textBoxTask1_KDN.Name = "textBoxTask1_KDN";
            textBoxTask1_KDN.ReadOnly = true;
            textBoxTask1_KDN.Size = new Size(638, 280);
            textBoxTask1_KDN.TabIndex = 0;
            textBoxTask1_KDN.Text = "Протабулировать функцию F(x) на заданном диапазоне.\r\nЗначения занести в DataGridView и округлить до двух знаков после запятой.";
            // 
            // groupBoxOutput_KDN
            // 
            groupBoxOutput_KDN.Controls.Add(pictureBoxGraph_KDN);
            groupBoxOutput_KDN.Controls.Add(dataGridViewResult_KDN);
            groupBoxOutput_KDN.Controls.Add(textBoxResult1_KDN);
            groupBoxOutput_KDN.Location = new Point(670, 9);
            groupBoxOutput_KDN.Name = "groupBoxOutput_KDN";
            groupBoxOutput_KDN.Size = new Size(711, 491);
            groupBoxOutput_KDN.TabIndex = 1;
            groupBoxOutput_KDN.TabStop = false;
            groupBoxOutput_KDN.Text = "Вывод данных";
            // 
            // pictureBoxGraph_KDN
            // 
            pictureBoxGraph_KDN.BackColor = Color.White;
            pictureBoxGraph_KDN.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxGraph_KDN.Location = new Point(220, 52);
            pictureBoxGraph_KDN.Name = "pictureBoxGraph_KDN";
            pictureBoxGraph_KDN.Size = new Size(480, 428);
            pictureBoxGraph_KDN.TabIndex = 6;
            pictureBoxGraph_KDN.TabStop = false;
            // 
            // dataGridViewResult_KDN
            // 
            dataGridViewResult_KDN.AllowUserToAddRows = false;
            dataGridViewResult_KDN.AllowUserToDeleteRows = false;
            dataGridViewResult_KDN.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewResult_KDN.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewResult_KDN.Location = new Point(6, 52);
            dataGridViewResult_KDN.Name = "dataGridViewResult_KDN";
            dataGridViewResult_KDN.ReadOnly = true;
            dataGridViewResult_KDN.RowHeadersVisible = false;
            dataGridViewResult_KDN.ScrollBars = ScrollBars.Vertical;
            dataGridViewResult_KDN.Size = new Size(204, 428);
            dataGridViewResult_KDN.TabIndex = 5;
            // 
            // textBoxResult1_KDN
            // 
            textBoxResult1_KDN.BackColor = SystemColors.Control;
            textBoxResult1_KDN.BorderStyle = BorderStyle.None;
            textBoxResult1_KDN.Location = new Point(6, 26);
            textBoxResult1_KDN.Name = "textBoxResult1_KDN";
            textBoxResult1_KDN.ReadOnly = true;
            textBoxResult1_KDN.Size = new Size(145, 20);
            textBoxResult1_KDN.TabIndex = 4;
            textBoxResult1_KDN.Text = "Результат:";
            // 
            // groupBoxInput_KDN
            // 
            groupBoxInput_KDN.Controls.Add(textBoxStop1_KDN);
            groupBoxInput_KDN.Controls.Add(textBoxStart1_KDN);
            groupBoxInput_KDN.Controls.Add(textBoxStop_KDN);
            groupBoxInput_KDN.Controls.Add(textBoxStart_KDN);
            groupBoxInput_KDN.Location = new Point(15, 344);
            groupBoxInput_KDN.Name = "groupBoxInput_KDN";
            groupBoxInput_KDN.Size = new Size(323, 156);
            groupBoxInput_KDN.TabIndex = 2;
            groupBoxInput_KDN.TabStop = false;
            groupBoxInput_KDN.Text = "Ввод данных";
            // 
            // textBoxStop1_KDN
            // 
            textBoxStop1_KDN.BackColor = SystemColors.Control;
            textBoxStop1_KDN.BorderStyle = BorderStyle.None;
            textBoxStop1_KDN.Location = new Point(171, 52);
            textBoxStop1_KDN.Name = "textBoxStop1_KDN";
            textBoxStop1_KDN.ReadOnly = true;
            textBoxStop1_KDN.Size = new Size(145, 20);
            textBoxStop1_KDN.TabIndex = 3;
            textBoxStop1_KDN.Text = "Конец шага:";
            // 
            // textBoxStart1_KDN
            // 
            textBoxStart1_KDN.BackColor = SystemColors.Control;
            textBoxStart1_KDN.BorderStyle = BorderStyle.None;
            textBoxStart1_KDN.Location = new Point(20, 52);
            textBoxStart1_KDN.Name = "textBoxStart1_KDN";
            textBoxStart1_KDN.ReadOnly = true;
            textBoxStart1_KDN.Size = new Size(145, 20);
            textBoxStart1_KDN.TabIndex = 2;
            textBoxStart1_KDN.Text = "Старт шага:";
            // 
            // textBoxStop_KDN
            // 
            textBoxStop_KDN.Location = new Point(165, 78);
            textBoxStop_KDN.Name = "textBoxStop_KDN";
            textBoxStop_KDN.Size = new Size(145, 27);
            textBoxStop_KDN.TabIndex = 1;
            // 
            // textBoxStart_KDN
            // 
            textBoxStart_KDN.Location = new Point(6, 78);
            textBoxStart_KDN.Name = "textBoxStart_KDN";
            textBoxStart_KDN.Size = new Size(145, 27);
            textBoxStart_KDN.TabIndex = 0;
            // 
            // buttonSpravka_KDN
            // 
            buttonSpravka_KDN.BackColor = SystemColors.Highlight;
            buttonSpravka_KDN.Font = new Font("Consolas", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonSpravka_KDN.ForeColor = Color.White;
            buttonSpravka_KDN.Location = new Point(344, 353);
            buttonSpravka_KDN.Name = "buttonSpravka_KDN";
            buttonSpravka_KDN.Size = new Size(156, 147);
            buttonSpravka_KDN.TabIndex = 3;
            buttonSpravka_KDN.Text = "Справка";
            buttonSpravka_KDN.UseVisualStyleBackColor = false;
            buttonSpravka_KDN.Click += buttonSpravkaKDN_Click;
            // 
            // buttonDone_KDN
            // 
            buttonDone_KDN.BackColor = Color.OliveDrab;
            buttonDone_KDN.Font = new Font("Consolas", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonDone_KDN.ForeColor = Color.White;
            buttonDone_KDN.Location = new Point(506, 353);
            buttonDone_KDN.Name = "buttonDone_KDN";
            buttonDone_KDN.Size = new Size(156, 147);
            buttonDone_KDN.TabIndex = 4;
            buttonDone_KDN.Text = "Выполнить";
            buttonDone_KDN.UseVisualStyleBackColor = false;
            buttonDone_KDN.Click += buttonDone_KDN_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1393, 512);
            Controls.Add(buttonDone_KDN);
            Controls.Add(buttonSpravka_KDN);
            Controls.Add(groupBoxInput_KDN);
            Controls.Add(groupBoxOutput_KDN);
            Controls.Add(groupBoxTask_KDN);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 2 | Вариант 13 | Кортелёв Д. Н.";
            groupBoxTask_KDN.ResumeLayout(false);
            groupBoxTask_KDN.PerformLayout();
            groupBoxOutput_KDN.ResumeLayout(false);
            groupBoxOutput_KDN.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxGraph_KDN).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResult_KDN).EndInit();
            groupBoxInput_KDN.ResumeLayout(false);
            groupBoxInput_KDN.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxTask_KDN;
        private TextBox textBoxTask1_KDN;
        private GroupBox groupBoxOutput_KDN;
        private GroupBox groupBoxInput_KDN;
        private TextBox textBoxStop_KDN;
        private TextBox textBoxStart_KDN;
        private TextBox textBoxStop1_KDN;
        private TextBox textBoxStart1_KDN;
        private Button buttonSpravka_KDN;
        private Button buttonDone_KDN;
        private TextBox textBoxResult1_KDN;
        private DataGridView dataGridViewResult_KDN;
        private PictureBox pictureBoxGraph_KDN;
    }
}