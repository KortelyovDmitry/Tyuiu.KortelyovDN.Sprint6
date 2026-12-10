namespace Tyuiu.KortelyovDN.Sprint6.Task3.V27
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            groupBoxTask_KDN = new GroupBox();
            textBoxTask_KDN = new TextBox();
            dataGridViewMatrix_KDN = new DataGridView();
            groupBoxOutput_KDN = new GroupBox();
            textBoxResult_KDN = new TextBox();
            buttonHelp_KDN = new Button();
            buttonDone_KDN = new Button();
            groupBoxTask_KDN.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrix_KDN).BeginInit();
            groupBoxOutput_KDN.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxTask_KDN
            // 
            groupBoxTask_KDN.Controls.Add(textBoxTask_KDN);
            groupBoxTask_KDN.Location = new Point(12, 12);
            groupBoxTask_KDN.Name = "groupBoxTask_KDN";
            groupBoxTask_KDN.Size = new Size(210, 355);
            groupBoxTask_KDN.TabIndex = 0;
            groupBoxTask_KDN.TabStop = false;
            groupBoxTask_KDN.Text = "Условие";
            // 
            // textBoxTask_KDN
            // 
            textBoxTask_KDN.BackColor = SystemColors.Control;
            textBoxTask_KDN.BorderStyle = BorderStyle.None;
            textBoxTask_KDN.Location = new Point(12, 26);
            textBoxTask_KDN.Multiline = true;
            textBoxTask_KDN.Name = "textBoxTask_KDN";
            textBoxTask_KDN.ReadOnly = true;
            textBoxTask_KDN.Size = new Size(186, 315);
            textBoxTask_KDN.TabIndex = 0;
            textBoxTask_KDN.Text = "Дан массив 5 на 5 элементов.\r\nВыполнить сортировку по возрастанию в четвертом столбце.\r\n";
            // 
            // dataGridViewMatrix_KDN
            // 
            dataGridViewMatrix_KDN.AllowUserToAddRows = false;
            dataGridViewMatrix_KDN.AllowUserToDeleteRows = false;
            dataGridViewMatrix_KDN.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewMatrix_KDN.Location = new Point(234, 18);
            dataGridViewMatrix_KDN.Name = "dataGridViewMatrix_KDN";
            dataGridViewMatrix_KDN.ReadOnly = true;
            dataGridViewMatrix_KDN.RowHeadersWidth = 51;
            dataGridViewMatrix_KDN.Size = new Size(255, 225);
            dataGridViewMatrix_KDN.TabIndex = 1;
            // 
            // groupBoxOutput_KDN
            // 
            groupBoxOutput_KDN.Controls.Add(textBoxResult_KDN);
            groupBoxOutput_KDN.Location = new Point(501, 12);
            groupBoxOutput_KDN.Name = "groupBoxOutput_KDN";
            groupBoxOutput_KDN.Size = new Size(255, 231);
            groupBoxOutput_KDN.TabIndex = 2;
            groupBoxOutput_KDN.TabStop = false;
            groupBoxOutput_KDN.Text = "Вывод данных";
            // 
            // textBoxResult_KDN
            // 
            textBoxResult_KDN.Location = new Point(10, 23);
            textBoxResult_KDN.Multiline = true;
            textBoxResult_KDN.Name = "textBoxResult_KDN";
            textBoxResult_KDN.Size = new Size(222, 69);
            textBoxResult_KDN.TabIndex = 0;
            // 
            // buttonHelp_KDN
            // 
            buttonHelp_KDN.Location = new Point(501, 326);
            buttonHelp_KDN.Name = "buttonHelp_KDN";
            buttonHelp_KDN.Size = new Size(119, 42);
            buttonHelp_KDN.TabIndex = 3;
            buttonHelp_KDN.Text = "?";
            buttonHelp_KDN.UseVisualStyleBackColor = true;
            buttonHelp_KDN.Click += buttonHelp_KDN_Click;
            // 
            // buttonDone_KDN
            // 
            buttonDone_KDN.Location = new Point(626, 325);
            buttonDone_KDN.Name = "buttonDone_KDN";
            buttonDone_KDN.Size = new Size(130, 42);
            buttonDone_KDN.TabIndex = 4;
            buttonDone_KDN.Text = "Выполнить";
            buttonDone_KDN.UseVisualStyleBackColor = true;
            buttonDone_KDN.Click += buttonDone_KDN_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(768, 380);
            Controls.Add(buttonDone_KDN);
            Controls.Add(buttonHelp_KDN);
            Controls.Add(groupBoxOutput_KDN);
            Controls.Add(dataGridViewMatrix_KDN);
            Controls.Add(groupBoxTask_KDN);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 3 | Вариант 27 | Кортелёв Д. Н.";
            groupBoxTask_KDN.ResumeLayout(false);
            groupBoxTask_KDN.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewMatrix_KDN).EndInit();
            groupBoxOutput_KDN.ResumeLayout(false);
            groupBoxOutput_KDN.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxTask_KDN;
        private TextBox textBoxTask_KDN;
        private DataGridView dataGridViewMatrix_KDN;
        private GroupBox groupBoxOutput_KDN;
        private Button buttonHelp_KDN;
        private Button buttonDone_KDN;
        private TextBox textBoxResult_KDN;
    }
}
