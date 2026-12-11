namespace Tyuiu.KortelyovDN.Sprint6.Task4.V10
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
            groupBoxTask1_KDN = new TextBox();
            groupBoxInput_KDN = new GroupBox();
            textBox1 = new TextBox();
            textBoxStart1_KDN = new TextBox();
            textBoxStop_KDN = new TextBox();
            textBoxStart_KDN = new TextBox();
            buttonDone_KDN = new Button();
            buttonSave_KDN = new Button();
            buttonHelp_KDN = new Button();
            groupBoxOutput_KDN = new GroupBox();
            textBoxResult_KDN = new TextBox();
            chartGraphic_KDN = new Syncfusion.Windows.Forms.Chart.ChartControl();
            groupBoxTask_KDN.SuspendLayout();
            groupBoxInput_KDN.SuspendLayout();
            groupBoxOutput_KDN.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxTask_KDN
            // 
            groupBoxTask_KDN.Controls.Add(groupBoxTask1_KDN);
            groupBoxTask_KDN.Location = new Point(12, 1);
            groupBoxTask_KDN.Name = "groupBoxTask_KDN";
            groupBoxTask_KDN.Size = new Size(442, 111);
            groupBoxTask_KDN.TabIndex = 0;
            groupBoxTask_KDN.TabStop = false;
            groupBoxTask_KDN.Text = "Условие";
            // 
            // groupBoxTask1_KDN
            // 
            groupBoxTask1_KDN.BorderStyle = BorderStyle.None;
            groupBoxTask1_KDN.Location = new Point(7, 18);
            groupBoxTask1_KDN.Multiline = true;
            groupBoxTask1_KDN.Name = "groupBoxTask1_KDN";
            groupBoxTask1_KDN.ReadOnly = true;
            groupBoxTask1_KDN.Size = new Size(429, 87);
            groupBoxTask1_KDN.TabIndex = 0;
            groupBoxTask1_KDN.Text = "Протабулировать функцию F(x) на заданном диапазоне.\r\nРезультат вывести в textBox, построить график функции и\r\nвывести в файл OutPutFileTask.txt по нажатию кнопки.\r\n\r\n\r\n";
            // 
            // groupBoxInput_KDN
            // 
            groupBoxInput_KDN.Controls.Add(textBox1);
            groupBoxInput_KDN.Controls.Add(textBoxStart1_KDN);
            groupBoxInput_KDN.Controls.Add(textBoxStop_KDN);
            groupBoxInput_KDN.Controls.Add(textBoxStart_KDN);
            groupBoxInput_KDN.Location = new Point(460, 1);
            groupBoxInput_KDN.Name = "groupBoxInput_KDN";
            groupBoxInput_KDN.Size = new Size(353, 111);
            groupBoxInput_KDN.TabIndex = 1;
            groupBoxInput_KDN.TabStop = false;
            groupBoxInput_KDN.Text = "Ввод данных";
            // 
            // textBox1
            // 
            textBox1.BorderStyle = BorderStyle.None;
            textBox1.Location = new Point(192, 36);
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new Size(161, 20);
            textBox1.TabIndex = 3;
            textBox1.Text = "Конец шага:";
            // 
            // textBoxStart1_KDN
            // 
            textBoxStart1_KDN.BorderStyle = BorderStyle.None;
            textBoxStart1_KDN.Location = new Point(16, 36);
            textBoxStart1_KDN.Name = "textBoxStart1_KDN";
            textBoxStart1_KDN.ReadOnly = true;
            textBoxStart1_KDN.Size = new Size(161, 20);
            textBoxStart1_KDN.TabIndex = 2;
            textBoxStart1_KDN.Text = "Старт шага:";
            // 
            // textBoxStop_KDN
            // 
            textBoxStop_KDN.Location = new Point(186, 62);
            textBoxStop_KDN.Name = "textBoxStop_KDN";
            textBoxStop_KDN.Size = new Size(161, 27);
            textBoxStop_KDN.TabIndex = 1;
            // 
            // textBoxStart_KDN
            // 
            textBoxStart_KDN.Location = new Point(6, 62);
            textBoxStart_KDN.Name = "textBoxStart_KDN";
            textBoxStart_KDN.Size = new Size(161, 27);
            textBoxStart_KDN.TabIndex = 0;
            // 
            // buttonDone_KDN
            // 
            buttonDone_KDN.BackColor = Color.OliveDrab;
            buttonDone_KDN.Font = new Font("Consolas", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonDone_KDN.Location = new Point(826, 10);
            buttonDone_KDN.Name = "buttonDone_KDN";
            buttonDone_KDN.Size = new Size(104, 102);
            buttonDone_KDN.TabIndex = 2;
            buttonDone_KDN.Text = "Выполнить";
            buttonDone_KDN.UseVisualStyleBackColor = false;
            buttonDone_KDN.Click += buttonDone_KDN_Click;
            // 
            // buttonSave_KDN
            // 
            buttonSave_KDN.BackColor = SystemColors.Highlight;
            buttonSave_KDN.Font = new Font("Consolas", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonSave_KDN.Location = new Point(936, 10);
            buttonSave_KDN.Name = "buttonSave_KDN";
            buttonSave_KDN.Size = new Size(104, 102);
            buttonSave_KDN.TabIndex = 3;
            buttonSave_KDN.Text = "Сохранить";
            buttonSave_KDN.UseVisualStyleBackColor = false;
            buttonSave_KDN.Click += buttonSave_KDN_Click;
            // 
            // buttonHelp_KDN
            // 
            buttonHelp_KDN.BackColor = Color.CornflowerBlue;
            buttonHelp_KDN.Font = new Font("Consolas", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonHelp_KDN.Location = new Point(1167, 12);
            buttonHelp_KDN.Name = "buttonHelp_KDN";
            buttonHelp_KDN.Size = new Size(104, 102);
            buttonHelp_KDN.TabIndex = 4;
            buttonHelp_KDN.Text = "Справка";
            buttonHelp_KDN.UseVisualStyleBackColor = false;
            buttonHelp_KDN.Click += buttonHelp_KDN_Click;
            // 
            // groupBoxOutput_KDN
            // 
            groupBoxOutput_KDN.Controls.Add(textBoxResult_KDN);
            groupBoxOutput_KDN.Location = new Point(12, 118);
            groupBoxOutput_KDN.Name = "groupBoxOutput_KDN";
            groupBoxOutput_KDN.Size = new Size(301, 496);
            groupBoxOutput_KDN.TabIndex = 5;
            groupBoxOutput_KDN.TabStop = false;
            groupBoxOutput_KDN.Text = "Вывод";
            // 
            // textBoxResult_KDN
            // 
            textBoxResult_KDN.Location = new Point(6, 26);
            textBoxResult_KDN.Multiline = true;
            textBoxResult_KDN.Name = "textBoxResult_KDN";
            textBoxResult_KDN.ScrollBars = ScrollBars.Vertical;
            textBoxResult_KDN.Size = new Size(289, 464);
            textBoxResult_KDN.TabIndex = 0;
            // 
            // chartGraphic_KDN
            // 
            chartGraphic_KDN.ChartArea.CursorLocation = new Point(0, 0);
            chartGraphic_KDN.ChartArea.CursorReDraw = false;
            // 
            // 
            // 
            chartGraphic_KDN.Legend.Location = new Point(822, 81);
            chartGraphic_KDN.Location = new Point(328, 127);
            chartGraphic_KDN.Name = "chartGraphic_KDN";
            chartGraphic_KDN.PrimaryXAxis.LogLabelsDisplayMode = Syncfusion.Windows.Forms.Chart.LogLabelsDisplayMode.Default;
            chartGraphic_KDN.PrimaryXAxis.Margin = true;
            chartGraphic_KDN.PrimaryYAxis.LogLabelsDisplayMode = Syncfusion.Windows.Forms.Chart.LogLabelsDisplayMode.Default;
            chartGraphic_KDN.PrimaryYAxis.Margin = true;
            chartGraphic_KDN.Size = new Size(943, 487);
            chartGraphic_KDN.TabIndex = 6;
            chartGraphic_KDN.Text = "График функции F(x)";
            // 
            // 
            // 
            chartGraphic_KDN.Title.Name = "Default";
            chartGraphic_KDN.Titles.Add(chartGraphic_KDN.Title);
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1283, 626);
            Controls.Add(chartGraphic_KDN);
            Controls.Add(groupBoxOutput_KDN);
            Controls.Add(buttonHelp_KDN);
            Controls.Add(buttonSave_KDN);
            Controls.Add(buttonDone_KDN);
            Controls.Add(groupBoxInput_KDN);
            Controls.Add(groupBoxTask_KDN);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 4 | Вариант 10 | Кортелёв Д.Н.";
            groupBoxTask_KDN.ResumeLayout(false);
            groupBoxTask_KDN.PerformLayout();
            groupBoxInput_KDN.ResumeLayout(false);
            groupBoxInput_KDN.PerformLayout();
            groupBoxOutput_KDN.ResumeLayout(false);
            groupBoxOutput_KDN.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxTask_KDN;
        private GroupBox groupBoxInput_KDN;
        private Button buttonDone_KDN;
        private Button buttonSave_KDN;
        private Button buttonHelp_KDN;
        private GroupBox groupBoxOutput_KDN;
        private TextBox textBoxResult_KDN;
        private Syncfusion.Windows.Forms.Chart.ChartControl chartGraphic_KDN;
        private TextBox groupBoxTask1_KDN;
        private TextBox textBoxStart1_KDN;
        private TextBox textBoxStop_KDN;
        private TextBox textBoxStart_KDN;
        private TextBox textBox1;
    }
}
