namespace Tyuiu.KortelyovDN.Sprint6.Task7.V14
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
            buttonSave_KDN = new Button();
            buttonHelp_KDN = new Button();
            groupBoxTask_KDN = new GroupBox();
            textBoxTask_KDN = new TextBox();
            dataGridViewInput_KDN = new DataGridView();
            groupBoxInput_KDN = new GroupBox();
            groupBoxOutput_KDN = new GroupBox();
            dataGridViewOutput_KDN = new DataGridView();
            openFileDialog_KDN = new OpenFileDialog();
            toolTip_KDN = new ToolTip(components);
            toolTipButton_KDN = new ToolTip(components);
            saveFileDialog_KDN = new SaveFileDialog();
            groupBoxTask_KDN.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewInput_KDN).BeginInit();
            groupBoxOutput_KDN.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewOutput_KDN).BeginInit();
            SuspendLayout();
            // 
            // buttonOpen_KDN
            // 
            buttonOpen_KDN.BackColor = SystemColors.ActiveCaption;
            buttonOpen_KDN.Font = new Font("Consolas", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonOpen_KDN.Location = new Point(12, 12);
            buttonOpen_KDN.Name = "buttonOpen_KDN";
            buttonOpen_KDN.Size = new Size(84, 79);
            buttonOpen_KDN.TabIndex = 1;
            buttonOpen_KDN.Text = "Открыть файл";
            buttonOpen_KDN.UseVisualStyleBackColor = false;
            buttonOpen_KDN.Click += this.buttonOpen_KDN_Click;
            buttonOpen_KDN.MouseEnter += this.buttonOpen_KDN_MouseEnter;
            // 
            // buttonDone_KDN
            // 
            buttonDone_KDN.BackColor = SystemColors.Highlight;
            buttonDone_KDN.Font = new Font("Consolas", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonDone_KDN.Location = new Point(102, 12);
            buttonDone_KDN.Name = "buttonDone_KDN";
            buttonDone_KDN.Size = new Size(100, 79);
            buttonDone_KDN.TabIndex = 2;
            buttonDone_KDN.Text = "Выполнить";
            buttonDone_KDN.UseVisualStyleBackColor = false;
            buttonDone_KDN.Click += buttonDone_KDN_Click;
            buttonDone_KDN.MouseEnter += buttonDone_KDN_MouseEnter;
            // 
            // buttonSave_KDN
            // 
            buttonSave_KDN.BackColor = SystemColors.ActiveCaption;
            buttonSave_KDN.Font = new Font("Consolas", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonSave_KDN.Location = new Point(208, 12);
            buttonSave_KDN.Name = "buttonSave_KDN";
            buttonSave_KDN.Size = new Size(99, 79);
            buttonSave_KDN.TabIndex = 3;
            buttonSave_KDN.Text = "Сохранить в файл";
            buttonSave_KDN.UseVisualStyleBackColor = false;
            buttonSave_KDN.Click += this.buttonSave_KDN_Click;
            buttonSave_KDN.MouseEnter += this.buttonSave_KDN_MouseEnter;
            // 
            // buttonHelp_KDN
            // 
            buttonHelp_KDN.BackColor = SystemColors.InactiveCaption;
            buttonHelp_KDN.Font = new Font("Consolas", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 204);
            buttonHelp_KDN.Location = new Point(1828, 12);
            buttonHelp_KDN.Name = "buttonHelp_KDN";
            buttonHelp_KDN.Size = new Size(84, 79);
            buttonHelp_KDN.TabIndex = 4;
            buttonHelp_KDN.Text = "Справка";
            buttonHelp_KDN.UseVisualStyleBackColor = false;
            buttonHelp_KDN.Click += buttonHelp_KDN_Click;
            // 
            // groupBoxTask_KDN
            // 
            groupBoxTask_KDN.Controls.Add(textBoxTask_KDN);
            groupBoxTask_KDN.Location = new Point(12, 97);
            groupBoxTask_KDN.Name = "groupBoxTask_KDN";
            groupBoxTask_KDN.Size = new Size(1900, 91);
            groupBoxTask_KDN.TabIndex = 5;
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
            textBoxTask_KDN.Size = new Size(1756, 59);
            textBoxTask_KDN.TabIndex = 0;
            textBoxTask_KDN.Text = resources.GetString("textBoxTask_KDN.Text");
            // 
            // dataGridViewInput_KDN
            // 
            dataGridViewInput_KDN.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewInput_KDN.Location = new Point(19, 213);
            dataGridViewInput_KDN.Name = "dataGridViewInput_KDN";
            dataGridViewInput_KDN.RowHeadersWidth = 51;
            dataGridViewInput_KDN.Size = new Size(891, 717);
            dataGridViewInput_KDN.TabIndex = 6;
            // 
            // groupBoxInput_KDN
            // 
            groupBoxInput_KDN.Location = new Point(12, 194);
            groupBoxInput_KDN.Name = "groupBoxInput_KDN";
            groupBoxInput_KDN.Size = new Size(904, 748);
            groupBoxInput_KDN.TabIndex = 8;
            groupBoxInput_KDN.TabStop = false;
            groupBoxInput_KDN.Text = "Ввод";
            // 
            // groupBoxOutput_KDN
            // 
            groupBoxOutput_KDN.Controls.Add(dataGridViewOutput_KDN);
            groupBoxOutput_KDN.Location = new Point(979, 194);
            groupBoxOutput_KDN.Name = "groupBoxOutput_KDN";
            groupBoxOutput_KDN.Size = new Size(933, 748);
            groupBoxOutput_KDN.TabIndex = 9;
            groupBoxOutput_KDN.TabStop = false;
            groupBoxOutput_KDN.Text = "Вывод";
            // 
            // dataGridViewOutput_KDN
            // 
            dataGridViewOutput_KDN.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewOutput_KDN.Location = new Point(6, 19);
            dataGridViewOutput_KDN.Name = "dataGridViewOutput_KDN";
            dataGridViewOutput_KDN.RowHeadersWidth = 51;
            dataGridViewOutput_KDN.Size = new Size(921, 717);
            dataGridViewOutput_KDN.TabIndex = 10;
            // 
            // toolTip_KDN
            // 
            toolTip_KDN.IsBalloon = true;
            toolTip_KDN.Tag = "Подсказка";
            toolTip_KDN.ToolTipIcon = ToolTipIcon.Info;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1924, 960);
            Controls.Add(groupBoxOutput_KDN);
            Controls.Add(dataGridViewInput_KDN);
            Controls.Add(groupBoxTask_KDN);
            Controls.Add(buttonHelp_KDN);
            Controls.Add(buttonSave_KDN);
            Controls.Add(buttonDone_KDN);
            Controls.Add(buttonOpen_KDN);
            Controls.Add(groupBoxInput_KDN);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Спринт 6 | Таск 7 | Вариант 14 | Кортелёв Д.Н.";
            WindowState = FormWindowState.Maximized;
            groupBoxTask_KDN.ResumeLayout(false);
            groupBoxTask_KDN.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewInput_KDN).EndInit();
            groupBoxOutput_KDN.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewOutput_KDN).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button buttonOpen_KDN;
        private Button buttonDone_KDN;
        private Button buttonSave_KDN;
        private Button buttonHelp_KDN;
        private GroupBox groupBoxTask_KDN;
        private TextBox textBoxTask_KDN;
        private DataGridView dataGridViewInput_KDN;
        private GroupBox groupBoxInput_KDN;
        private GroupBox groupBoxOutput_KDN;
        private DataGridView dataGridViewOutput_KDN;
        private OpenFileDialog openFileDialog_KDN;
        private ToolTip toolTip_KDN;
        private ToolTip toolTipButton_KDN;
        private SaveFileDialog saveFileDialog_KDN;
    }
}
