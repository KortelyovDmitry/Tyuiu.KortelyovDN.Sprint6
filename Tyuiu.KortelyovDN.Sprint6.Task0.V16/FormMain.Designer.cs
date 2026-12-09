namespace Tyuiu.KortelyovDN.Sprint6.Task0.V16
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
            pictureBoxFormula_KDN = new PictureBox();
            groupBoxInput_KDN = new GroupBox();
            textBoxVarA1_KDN = new TextBox();
            textBoxVarA_KDN = new TextBox();
            groupBoxOutput_KDN = new GroupBox();
            textBoxResult1_KDN = new TextBox();
            textBoxResult_KDN = new TextBox();
            buttonHelp_KDN = new Button();
            buttonDone_KDN = new Button();
            groupBoxTask_KDN.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula_KDN).BeginInit();
            groupBoxInput_KDN.SuspendLayout();
            groupBoxOutput_KDN.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxTask_KDN
            // 
            groupBoxTask_KDN.Controls.Add(textBoxTask_KDN);
            groupBoxTask_KDN.Controls.Add(pictureBoxFormula_KDN);
            groupBoxTask_KDN.Location = new Point(12, 19);
            groupBoxTask_KDN.Name = "groupBoxTask_KDN";
            groupBoxTask_KDN.Size = new Size(674, 256);
            groupBoxTask_KDN.TabIndex = 0;
            groupBoxTask_KDN.TabStop = false;
            groupBoxTask_KDN.Text = "Условие";
            // 
            // textBoxTask_KDN
            // 
            textBoxTask_KDN.BorderStyle = BorderStyle.None;
            textBoxTask_KDN.Location = new Point(6, 26);
            textBoxTask_KDN.Multiline = true;
            textBoxTask_KDN.Name = "textBoxTask_KDN";
            textBoxTask_KDN.ReadOnly = true;
            textBoxTask_KDN.Size = new Size(500, 224);
            textBoxTask_KDN.TabIndex = 1;
            textBoxTask_KDN.Text = "Вычислить выражение по формуле:";
            // 
            // pictureBoxFormula_KDN
            // 
            pictureBoxFormula_KDN.Image = Properties.Resources.formula1;
            pictureBoxFormula_KDN.Location = new Point(512, 26);
            pictureBoxFormula_KDN.Name = "pictureBoxFormula_KDN";
            pictureBoxFormula_KDN.Size = new Size(156, 85);
            pictureBoxFormula_KDN.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxFormula_KDN.TabIndex = 0;
            pictureBoxFormula_KDN.TabStop = false;
            // 
            // groupBoxInput_KDN
            // 
            groupBoxInput_KDN.Controls.Add(textBoxVarA1_KDN);
            groupBoxInput_KDN.Controls.Add(textBoxVarA_KDN);
            groupBoxInput_KDN.Location = new Point(12, 281);
            groupBoxInput_KDN.Name = "groupBoxInput_KDN";
            groupBoxInput_KDN.Size = new Size(400, 114);
            groupBoxInput_KDN.TabIndex = 1;
            groupBoxInput_KDN.TabStop = false;
            groupBoxInput_KDN.Text = "Ввод данных";
            // 
            // textBoxVarA1_KDN
            // 
            textBoxVarA1_KDN.BorderStyle = BorderStyle.None;
            textBoxVarA1_KDN.Location = new Point(6, 44);
            textBoxVarA1_KDN.Name = "textBoxVarA1_KDN";
            textBoxVarA1_KDN.ReadOnly = true;
            textBoxVarA1_KDN.Size = new Size(125, 20);
            textBoxVarA1_KDN.TabIndex = 3;
            textBoxVarA1_KDN.Tag = "";
            textBoxVarA1_KDN.Text = "Переменная X:";
            // 
            // textBoxVarA_KDN
            // 
            textBoxVarA_KDN.Location = new Point(6, 77);
            textBoxVarA_KDN.Name = "textBoxVarA_KDN";
            textBoxVarA_KDN.Size = new Size(125, 27);
            textBoxVarA_KDN.TabIndex = 0;
            textBoxVarA_KDN.Tag = "";
            textBoxVarA_KDN.KeyPress += textBoxVarA_KDN_KeyPress;
            // 
            // groupBoxOutput_KDN
            // 
            groupBoxOutput_KDN.Controls.Add(textBoxResult1_KDN);
            groupBoxOutput_KDN.Controls.Add(textBoxResult_KDN);
            groupBoxOutput_KDN.Location = new Point(418, 281);
            groupBoxOutput_KDN.Name = "groupBoxOutput_KDN";
            groupBoxOutput_KDN.Size = new Size(268, 114);
            groupBoxOutput_KDN.TabIndex = 2;
            groupBoxOutput_KDN.TabStop = false;
            groupBoxOutput_KDN.Text = "Вывод данных";
            // 
            // textBoxResult1_KDN
            // 
            textBoxResult1_KDN.BorderStyle = BorderStyle.None;
            textBoxResult1_KDN.Location = new Point(6, 44);
            textBoxResult1_KDN.Name = "textBoxResult1_KDN";
            textBoxResult1_KDN.ReadOnly = true;
            textBoxResult1_KDN.Size = new Size(256, 20);
            textBoxResult1_KDN.TabIndex = 6;
            textBoxResult1_KDN.Tag = "";
            textBoxResult1_KDN.Text = "Результат:";
            // 
            // textBoxResult_KDN
            // 
            textBoxResult_KDN.Location = new Point(6, 77);
            textBoxResult_KDN.Name = "textBoxResult_KDN";
            textBoxResult_KDN.ReadOnly = true;
            textBoxResult_KDN.Size = new Size(256, 27);
            textBoxResult_KDN.TabIndex = 3;
            // 
            // buttonHelp_KDN
            // 
            buttonHelp_KDN.FlatStyle = FlatStyle.Flat;
            buttonHelp_KDN.Location = new Point(418, 401);
            buttonHelp_KDN.Name = "buttonHelp_KDN";
            buttonHelp_KDN.Size = new Size(45, 45);
            buttonHelp_KDN.TabIndex = 4;
            buttonHelp_KDN.Text = "?";
            buttonHelp_KDN.UseVisualStyleBackColor = true;
            buttonHelp_KDN.Click += buttonHelp_KDN_Click;
            // 
            // buttonDone_KDN
            // 
            buttonDone_KDN.Location = new Point(473, 401);
            buttonDone_KDN.Name = "buttonDone_KDN";
            buttonDone_KDN.Size = new Size(207, 45);
            buttonDone_KDN.TabIndex = 5;
            buttonDone_KDN.Text = "Выполнить";
            buttonDone_KDN.UseVisualStyleBackColor = true;
            buttonDone_KDN.Click += buttonDone_KDN_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(695, 461);
            Controls.Add(buttonDone_KDN);
            Controls.Add(buttonHelp_KDN);
            Controls.Add(groupBoxOutput_KDN);
            Controls.Add(groupBoxInput_KDN);
            Controls.Add(groupBoxTask_KDN);
            MaximizeBox = false;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 0 | Вариант 16 | Кортелёв Д.Н. ";
            groupBoxTask_KDN.ResumeLayout(false);
            groupBoxTask_KDN.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxFormula_KDN).EndInit();
            groupBoxInput_KDN.ResumeLayout(false);
            groupBoxInput_KDN.PerformLayout();
            groupBoxOutput_KDN.ResumeLayout(false);
            groupBoxOutput_KDN.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxTask_KDN;
        private GroupBox groupBoxInput_KDN;
        private GroupBox groupBoxOutput_KDN;
        private PictureBox pictureBoxFormula_KDN;
        private TextBox textBoxVarA_KDN;
        private TextBox textBoxResult_KDN;
        private TextBox textBoxTask_KDN;
        private Button buttonHelp_KDN;
        private Button buttonDone_KDN;
        private TextBox textBoxVarA1_KDN;
        private TextBox textBoxResult1_KDN;
    }
}