namespace Tyuiu.KortelyovDN.Sprint6.Task5.V1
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
            textBoxTask_KDN = new TextBox();
            buttonDone_KDN = new Button();
            buttonSave_KDN = new Button();
            buttonHelp_KDN = new Button();
            groupBoxOutput_KDN = new GroupBox();
            dataGridViewOutput_KDN = new DataGridView();
            chartGraphic_KDN = new Syncfusion.Windows.Forms.Chart.ChartControl();
            groupBoxTask_KDN.SuspendLayout();
            groupBoxOutput_KDN.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOutput_KDN).BeginInit();
            SuspendLayout();
            // 
            // groupBoxTask_KDN
            // 
            groupBoxTask_KDN.Controls.Add(textBoxTask_KDN);
            groupBoxTask_KDN.Location = new Point(12, 12);
            groupBoxTask_KDN.Name = "groupBoxTask_KDN";
            groupBoxTask_KDN.Size = new Size(590, 111);
            groupBoxTask_KDN.TabIndex = 2;
            groupBoxTask_KDN.TabStop = false;
            groupBoxTask_KDN.Text = "Условие";
            // 
            // textBoxTask_KDN
            // 
            textBoxTask_KDN.BorderStyle = BorderStyle.None;
            textBoxTask_KDN.Location = new Point(7, 18);
            textBoxTask_KDN.Multiline = true;
            textBoxTask_KDN.Name = "textBoxTask_KDN";
            textBoxTask_KDN.ReadOnly = true;
            textBoxTask_KDN.Size = new Size(577, 87);
            textBoxTask_KDN.TabIndex = 0;
            textBoxTask_KDN.Text = "Прочитать данные из файла InPutFileTask5.txt. Вывести в dataGridView\r\nположительные значения и построить диаграмму по этим значениям\r\n \r\n\r\n\r\n\r\n";
            // 
            // buttonDone_KDN
            // 
            buttonDone_KDN.BackColor = Color.OliveDrab;
            buttonDone_KDN.Font = new Font("Consolas", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonDone_KDN.Location = new Point(608, 21);
            buttonDone_KDN.Name = "buttonDone_KDN";
            buttonDone_KDN.Size = new Size(104, 102);
            buttonDone_KDN.TabIndex = 3;
            buttonDone_KDN.Text = "Выполнить";
            buttonDone_KDN.UseVisualStyleBackColor = false;
            buttonDone_KDN.Click += buttonDone_KDN_Click;
            // 
            // buttonSave_KDN
            // 
            buttonSave_KDN.BackColor = SystemColors.Highlight;
            buttonSave_KDN.Font = new Font("Consolas", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonSave_KDN.Location = new Point(738, 21);
            buttonSave_KDN.Name = "buttonSave_KDN";
            buttonSave_KDN.Size = new Size(104, 102);
            buttonSave_KDN.TabIndex = 4;
            buttonSave_KDN.Text = "Открыть файл";
            buttonSave_KDN.UseVisualStyleBackColor = false;
            buttonSave_KDN.Click += buttonSave_KDN_Click;
            // 
            // buttonHelp_KDN
            // 
            buttonHelp_KDN.BackColor = Color.CornflowerBlue;
            buttonHelp_KDN.Font = new Font("Consolas", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonHelp_KDN.Location = new Point(871, 21);
            buttonHelp_KDN.Name = "buttonHelp_KDN";
            buttonHelp_KDN.Size = new Size(104, 102);
            buttonHelp_KDN.TabIndex = 5;
            buttonHelp_KDN.Text = "Справка";
            buttonHelp_KDN.UseVisualStyleBackColor = false;
            buttonHelp_KDN.Click += buttonHelp_KDN_Click;
            // 
            // groupBoxOutput_KDN
            // 
            groupBoxOutput_KDN.Controls.Add(dataGridViewOutput_KDN);
            groupBoxOutput_KDN.Location = new Point(12, 129);
            groupBoxOutput_KDN.Name = "groupBoxOutput_KDN";
            groupBoxOutput_KDN.Size = new Size(301, 473);
            groupBoxOutput_KDN.TabIndex = 6;
            groupBoxOutput_KDN.TabStop = false;
            groupBoxOutput_KDN.Text = "Вывод";
            // 
            // dataGridViewOutput_KDN
            // 
            dataGridViewOutput_KDN.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOutput_KDN.Location = new Point(6, 25);
            dataGridViewOutput_KDN.Name = "dataGridViewOutput_KDN";
            dataGridViewOutput_KDN.RowHeadersWidth = 51;
            dataGridViewOutput_KDN.Size = new Size(276, 442);
            dataGridViewOutput_KDN.TabIndex = 0;
            // 
            // chartGraphic_KDN
            // 
            chartGraphic_KDN.ChartArea.CursorLocation = new Point(0, 0);
            chartGraphic_KDN.ChartArea.CursorReDraw = false;
            // 
            // 
            // 
            chartGraphic_KDN.Legend.Location = new Point(532, 31);
            chartGraphic_KDN.Location = new Point(322, 140);
            chartGraphic_KDN.Name = "chartGraphic_KDN";
            chartGraphic_KDN.PrimaryXAxis.LogLabelsDisplayMode = Syncfusion.Windows.Forms.Chart.LogLabelsDisplayMode.Default;
            chartGraphic_KDN.PrimaryXAxis.Margin = true;
            chartGraphic_KDN.PrimaryYAxis.LogLabelsDisplayMode = Syncfusion.Windows.Forms.Chart.LogLabelsDisplayMode.Default;
            chartGraphic_KDN.PrimaryYAxis.Margin = true;
            chartGraphic_KDN.Size = new Size(653, 462);
            chartGraphic_KDN.TabIndex = 7;
            // 
            // 
            // 
            chartGraphic_KDN.Title.Name = "Default";
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(982, 614);
            Controls.Add(chartGraphic_KDN);
            Controls.Add(groupBoxOutput_KDN);
            Controls.Add(buttonHelp_KDN);
            Controls.Add(buttonSave_KDN);
            Controls.Add(buttonDone_KDN);
            Controls.Add(groupBoxTask_KDN);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 5 | Вариант 1 | Кортелёв Д.Н.";
            groupBoxTask_KDN.ResumeLayout(false);
            groupBoxTask_KDN.PerformLayout();
            groupBoxOutput_KDN.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewOutput_KDN).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxTask_KDN;
        private TextBox textBoxTask_KDN;
        private Button buttonDone_KDN;
        private Button buttonSave_KDN;
        private Button buttonHelp_KDN;
        private GroupBox groupBoxOutput_KDN;
        private DataGridView dataGridViewOutput_KDN;
        private Syncfusion.Windows.Forms.Chart.ChartControl chartGraphic_KDN;
    }
}
