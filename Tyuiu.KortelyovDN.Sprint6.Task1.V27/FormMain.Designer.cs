namespace Tyuiu.KortelyovDN.Sprint6.Task1.V27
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
            groupBoxOutput_KDN = new GroupBox();
            textBoxResult_KDN = new TextBox();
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
            groupBoxInput_KDN.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxTask_KDN
            // 
            groupBoxTask_KDN.Controls.Add(textBoxTask_KDN);
            groupBoxTask_KDN.Location = new Point(12, 12);
            groupBoxTask_KDN.Name = "groupBoxTask_KDN";
            groupBoxTask_KDN.Size = new Size(553, 270);
            groupBoxTask_KDN.TabIndex = 0;
            groupBoxTask_KDN.TabStop = false;
            groupBoxTask_KDN.Text = "Условие";
            // 
            // textBoxTask_KDN
            // 
            textBoxTask_KDN.BorderStyle = BorderStyle.None;
            textBoxTask_KDN.Location = new Point(7, 23);
            textBoxTask_KDN.Multiline = true;
            textBoxTask_KDN.Name = "textBoxTask_KDN";
            textBoxTask_KDN.ReadOnly = true;
            textBoxTask_KDN.Size = new Size(526, 241);
            textBoxTask_KDN.TabIndex = 0;
            textBoxTask_KDN.Text = "Протабулировать функцию F(x) на заданном диапазоне. \r\nРезультат вывести в виде таблицы.\r\n\r\n\r\n";
            // 
            // groupBoxOutput_KDN
            // 
            groupBoxOutput_KDN.Controls.Add(textBoxResult_KDN);
            groupBoxOutput_KDN.Controls.Add(textBoxResult1_KDN);
            groupBoxOutput_KDN.Location = new Point(571, 12);
            groupBoxOutput_KDN.Name = "groupBoxOutput_KDN";
            groupBoxOutput_KDN.Size = new Size(284, 377);
            groupBoxOutput_KDN.TabIndex = 1;
            groupBoxOutput_KDN.TabStop = false;
            groupBoxOutput_KDN.Text = "Вывод данных";
            // 
            // textBoxResult_KDN
            // 
            textBoxResult_KDN.Location = new Point(5, 44);
            textBoxResult_KDN.Multiline = true;
            textBoxResult_KDN.Name = "textBoxResult_KDN";
            textBoxResult_KDN.ReadOnly = true;
            textBoxResult_KDN.ScrollBars = ScrollBars.Vertical;
            textBoxResult_KDN.Size = new Size(279, 333);
            textBoxResult_KDN.TabIndex = 5;
            // 
            // textBoxResult1_KDN
            // 
            textBoxResult1_KDN.BorderStyle = BorderStyle.None;
            textBoxResult1_KDN.Location = new Point(6, 23);
            textBoxResult1_KDN.Name = "textBoxResult1_KDN";
            textBoxResult1_KDN.ReadOnly = true;
            textBoxResult1_KDN.Size = new Size(149, 20);
            textBoxResult1_KDN.TabIndex = 4;
            textBoxResult1_KDN.Text = "Результат:";
            // 
            // groupBoxInput_KDN
            // 
            groupBoxInput_KDN.Controls.Add(textBoxStop1_KDN);
            groupBoxInput_KDN.Controls.Add(textBoxStart1_KDN);
            groupBoxInput_KDN.Controls.Add(textBoxStop_KDN);
            groupBoxInput_KDN.Controls.Add(textBoxStart_KDN);
            groupBoxInput_KDN.Location = new Point(13, 282);
            groupBoxInput_KDN.Name = "groupBoxInput_KDN";
            groupBoxInput_KDN.Size = new Size(306, 107);
            groupBoxInput_KDN.TabIndex = 2;
            groupBoxInput_KDN.TabStop = false;
            groupBoxInput_KDN.Text = "Ввод данных";
            // 
            // textBoxStop1_KDN
            // 
            textBoxStop1_KDN.BorderStyle = BorderStyle.None;
            textBoxStop1_KDN.Location = new Point(155, 34);
            textBoxStop1_KDN.Name = "textBoxStop1_KDN";
            textBoxStop1_KDN.ReadOnly = true;
            textBoxStop1_KDN.Size = new Size(149, 20);
            textBoxStop1_KDN.TabIndex = 3;
            textBoxStop1_KDN.Text = "Конец шага:";
            // 
            // textBoxStart1_KDN
            // 
            textBoxStart1_KDN.BorderStyle = BorderStyle.None;
            textBoxStart1_KDN.Location = new Point(6, 34);
            textBoxStart1_KDN.Name = "textBoxStart1_KDN";
            textBoxStart1_KDN.ReadOnly = true;
            textBoxStart1_KDN.Size = new Size(143, 20);
            textBoxStart1_KDN.TabIndex = 2;
            textBoxStart1_KDN.Text = "Старт шага:";
            // 
            // textBoxStop_KDN
            // 
            textBoxStop_KDN.Location = new Point(155, 60);
            textBoxStop_KDN.Name = "textBoxStop_KDN";
            textBoxStop_KDN.Size = new Size(145, 27);
            textBoxStop_KDN.TabIndex = 1;
            // 
            // textBoxStart_KDN
            // 
            textBoxStart_KDN.Location = new Point(6, 60);
            textBoxStart_KDN.Name = "textBoxStart_KDN";
            textBoxStart_KDN.Size = new Size(143, 27);
            textBoxStart_KDN.TabIndex = 0;
            // 
            // buttonSpravka_KDN
            // 
            buttonSpravka_KDN.BackColor = SystemColors.Highlight;
            buttonSpravka_KDN.Font = new Font("Consolas", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonSpravka_KDN.Location = new Point(327, 292);
            buttonSpravka_KDN.Name = "buttonSpravka_KDN";
            buttonSpravka_KDN.Size = new Size(103, 97);
            buttonSpravka_KDN.TabIndex = 3;
            buttonSpravka_KDN.Text = "Справка";
            buttonSpravka_KDN.UseVisualStyleBackColor = false;
            buttonSpravka_KDN.Click += buttonSpravka_KDN_Click;
            // 
            // buttonDone_KDN
            // 
            buttonDone_KDN.BackColor = Color.OliveDrab;
            buttonDone_KDN.Font = new Font("Consolas", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonDone_KDN.ForeColor = SystemColors.ActiveCaptionText;
            buttonDone_KDN.Location = new Point(436, 292);
            buttonDone_KDN.Name = "buttonDone_KDN";
            buttonDone_KDN.Size = new Size(129, 97);
            buttonDone_KDN.TabIndex = 4;
            buttonDone_KDN.Text = "Выполнить";
            buttonDone_KDN.UseVisualStyleBackColor = false;
            buttonDone_KDN.Click += buttonDone_KDN_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(867, 395);
            Controls.Add(buttonDone_KDN);
            Controls.Add(buttonSpravka_KDN);
            Controls.Add(groupBoxInput_KDN);
            Controls.Add(groupBoxOutput_KDN);
            Controls.Add(groupBoxTask_KDN);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 1 | Кортелёв Д.Н.";
            groupBoxTask_KDN.ResumeLayout(false);
            groupBoxTask_KDN.PerformLayout();
            groupBoxOutput_KDN.ResumeLayout(false);
            groupBoxOutput_KDN.PerformLayout();
            groupBoxInput_KDN.ResumeLayout(false);
            groupBoxInput_KDN.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxTask_KDN;
        private TextBox textBoxTask_KDN;
        private GroupBox groupBoxOutput_KDN;
        private GroupBox groupBoxInput_KDN;
        private TextBox textBoxResult1_KDN;
        private TextBox textBoxStop1_KDN;
        private TextBox textBoxStart1_KDN;
        private TextBox textBoxStop_KDN;
        private TextBox textBoxStart_KDN;
        private Button buttonSpravka_KDN;
        private Button buttonDone_KDN;
        private TextBox textBoxResult_KDN;
    }
}
