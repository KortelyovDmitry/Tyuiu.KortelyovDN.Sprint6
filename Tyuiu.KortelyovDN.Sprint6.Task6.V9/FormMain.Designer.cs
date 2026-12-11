namespace Tyuiu.KortelyovDN.Sprint6.Task6.V9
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            buttonOpen_KDN = new Button();
            buttonDone_KDN = new Button();
            groupBoxTask_KDN = new GroupBox();
            textBoxTask_KDN = new TextBox();
            openFileDialog_KDN = new OpenFileDialog();
            toolTipOpen_KDN = new ToolTip(components);
            toolTipDone_KDN = new ToolTip(components);
            buttonHelp_KDN = new Button();
            groupBoxInput_KDN = new GroupBox();
            textBoxInput_KDN = new TextBox();
            groupBoxOutput_KDN = new GroupBox();
            textBoxOutput_KDN = new TextBox();
            groupBoxTask_KDN.SuspendLayout();
            groupBoxInput_KDN.SuspendLayout();
            groupBoxOutput_KDN.SuspendLayout();
            SuspendLayout();
            // 
            // buttonOpen_KDN
            // 
            buttonOpen_KDN.BackColor = SystemColors.ActiveCaption;
            buttonOpen_KDN.Font = new Font("Consolas", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonOpen_KDN.Location = new Point(12, 12);
            buttonOpen_KDN.Name = "buttonOpen_KDN";
            buttonOpen_KDN.Size = new Size(84, 79);
            buttonOpen_KDN.TabIndex = 0;
            buttonOpen_KDN.Text = "Открыть файл";
            toolTipOpen_KDN.SetToolTip(buttonOpen_KDN, "Открыть файл\r\nВыберите нужный файл для обработки\r\n");
            buttonOpen_KDN.UseVisualStyleBackColor = false;
            buttonOpen_KDN.Click += buttonOpen_KDN_Click;
            // 
            // buttonDone_KDN
            // 
            buttonDone_KDN.BackColor = SystemColors.Highlight;
            buttonDone_KDN.Font = new Font("Consolas", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonDone_KDN.Location = new Point(102, 12);
            buttonDone_KDN.Name = "buttonDone_KDN";
            buttonDone_KDN.Size = new Size(100, 79);
            buttonDone_KDN.TabIndex = 1;
            buttonDone_KDN.Text = "Выполнить";
            toolTipDone_KDN.SetToolTip(buttonDone_KDN, "Производит поиск последнего слова каждой строки");
            buttonDone_KDN.UseVisualStyleBackColor = false;
            buttonDone_KDN.Click += buttonDone_KDN_Click;
            // 
            // groupBoxTask_KDN
            // 
            groupBoxTask_KDN.Controls.Add(textBoxTask_KDN);
            groupBoxTask_KDN.Location = new Point(12, 90);
            groupBoxTask_KDN.Name = "groupBoxTask_KDN";
            groupBoxTask_KDN.Size = new Size(1158, 91);
            groupBoxTask_KDN.TabIndex = 2;
            groupBoxTask_KDN.TabStop = false;
            groupBoxTask_KDN.Text = "Условие";
            // 
            // textBoxTask_KDN
            // 
            textBoxTask_KDN.BorderStyle = BorderStyle.None;
            textBoxTask_KDN.Location = new Point(7, 26);
            textBoxTask_KDN.Multiline = true;
            textBoxTask_KDN.Name = "textBoxTask_KDN";
            textBoxTask_KDN.ReadOnly = true;
            textBoxTask_KDN.Size = new Size(1145, 59);
            textBoxTask_KDN.TabIndex = 0;
            textBoxTask_KDN.Text = resources.GetString("textBoxTask_KDN.Text");
            // 
            // toolTipOpen_KDN
            // 
            toolTipOpen_KDN.ToolTipIcon = ToolTipIcon.Info;
            toolTipOpen_KDN.ToolTipTitle = "Подсказка";
            // 
            // toolTipDone_KDN
            // 
            toolTipDone_KDN.ToolTipIcon = ToolTipIcon.Info;
            toolTipDone_KDN.ToolTipTitle = "Подсказка";
            // 
            // buttonHelp_KDN
            // 
            buttonHelp_KDN.BackColor = SystemColors.InactiveCaption;
            buttonHelp_KDN.Font = new Font("Consolas", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonHelp_KDN.Location = new Point(1080, 5);
            buttonHelp_KDN.Name = "buttonHelp_KDN";
            buttonHelp_KDN.Size = new Size(84, 79);
            buttonHelp_KDN.TabIndex = 3;
            buttonHelp_KDN.Text = "Справка";
            toolTipDone_KDN.SetToolTip(buttonHelp_KDN, "Производит поиск последнего слова каждой строки");
            buttonHelp_KDN.UseVisualStyleBackColor = false;
            buttonHelp_KDN.Click += buttonHelp_KDN_Click;
            // 
            // groupBoxInput_KDN
            // 
            groupBoxInput_KDN.Controls.Add(textBoxInput_KDN);
            groupBoxInput_KDN.Location = new Point(14, 183);
            groupBoxInput_KDN.Name = "groupBoxInput_KDN";
            groupBoxInput_KDN.Size = new Size(549, 288);
            groupBoxInput_KDN.TabIndex = 4;
            groupBoxInput_KDN.TabStop = false;
            groupBoxInput_KDN.Text = "Ввод";
            // 
            // textBoxInput_KDN
            // 
            textBoxInput_KDN.Location = new Point(11, 22);
            textBoxInput_KDN.Multiline = true;
            textBoxInput_KDN.Name = "textBoxInput_KDN";
            textBoxInput_KDN.ScrollBars = ScrollBars.Both;
            textBoxInput_KDN.Size = new Size(532, 260);
            textBoxInput_KDN.TabIndex = 0;
            // 
            // groupBoxOutput_KDN
            // 
            groupBoxOutput_KDN.Controls.Add(textBoxOutput_KDN);
            groupBoxOutput_KDN.Location = new Point(615, 183);
            groupBoxOutput_KDN.Name = "groupBoxOutput_KDN";
            groupBoxOutput_KDN.Size = new Size(549, 288);
            groupBoxOutput_KDN.TabIndex = 5;
            groupBoxOutput_KDN.TabStop = false;
            groupBoxOutput_KDN.Text = "Вывод";
            // 
            // textBoxOutput_KDN
            // 
            textBoxOutput_KDN.Location = new Point(11, 22);
            textBoxOutput_KDN.Multiline = true;
            textBoxOutput_KDN.Name = "textBoxOutput_KDN";
            textBoxOutput_KDN.ScrollBars = ScrollBars.Both;
            textBoxOutput_KDN.Size = new Size(532, 260);
            textBoxOutput_KDN.TabIndex = 1;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1182, 496);
            Controls.Add(groupBoxOutput_KDN);
            Controls.Add(groupBoxInput_KDN);
            Controls.Add(buttonHelp_KDN);
            Controls.Add(groupBoxTask_KDN);
            Controls.Add(buttonDone_KDN);
            Controls.Add(buttonOpen_KDN);
            Name = "FormMain";
            Text = "Спринт 6 | Таск 6 | Вариант 9 | Кортелёв Д.Н.";
            groupBoxTask_KDN.ResumeLayout(false);
            groupBoxTask_KDN.PerformLayout();
            groupBoxInput_KDN.ResumeLayout(false);
            groupBoxInput_KDN.PerformLayout();
            groupBoxOutput_KDN.ResumeLayout(false);
            groupBoxOutput_KDN.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button buttonOpen_KDN;
        private Button buttonDone_KDN;
        private GroupBox groupBoxTask_KDN;
        private TextBox textBoxTask_KDN;
        private OpenFileDialog openFileDialog_KDN;
        private ToolTip toolTipOpen_KDN;
        private ToolTip toolTipDone_KDN;
        private Button buttonHelp_KDN;
        private GroupBox groupBoxInput_KDN;
        private GroupBox groupBoxOutput_KDN;
        private TextBox textBoxInput_KDN;
        private TextBox textBoxOutput_KDN;
    }
}
