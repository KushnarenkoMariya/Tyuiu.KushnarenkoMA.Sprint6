using System.Drawing;
using System.Windows.Forms;

namespace Tyuiu.KushnarenkoMA.Sprint6.Task0.V16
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
            this.pictureBoxFormula_KMA = new System.Windows.Forms.PictureBox();
            this.buttonDone_KMA = new System.Windows.Forms.Button();
            this.groupBoxData_KMA = new System.Windows.Forms.GroupBox();
            this.labelNamedOne_KMA = new System.Windows.Forms.Label();
            this.textBoxNamedTwo_KMA = new System.Windows.Forms.TextBox();
            this.groupBoxConclusion_KMA = new System.Windows.Forms.GroupBox();
            this.labelNamedTwo_KMA = new System.Windows.Forms.Label();
            this.textBoxResult_KMA = new System.Windows.Forms.TextBox();
            this.textBoxNamedOne_KMA = new System.Windows.Forms.TextBox();
            this.labelNamedThree_KMA = new System.Windows.Forms.Label();
            this.buttonHelp_KMA = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxFormula_KMA)).BeginInit();
            this.groupBoxData_KMA.SuspendLayout();
            this.groupBoxConclusion_KMA.SuspendLayout();
            this.SuspendLayout();
            // 
            // pictureBoxFormula_KMA
            // 
            this.pictureBoxFormula_KMA.ErrorImage = null;
            this.pictureBoxFormula_KMA.InitialImage = null;
            this.pictureBoxFormula_KMA.Location = new System.Drawing.Point(655, 50);
            this.pictureBoxFormula_KMA.Name = "pictureBoxFormula_KMA";
            this.pictureBoxFormula_KMA.Size = new System.Drawing.Size(136, 79);
            this.pictureBoxFormula_KMA.TabIndex = 1;
            this.pictureBoxFormula_KMA.TabStop = false;
            this.pictureBoxFormula_KMA.Click += new System.EventHandler(this.pictureBoxFormula_KMA_Click);
            // 
            // buttonDone_KMA
            // 
            this.buttonDone_KMA.Location = new System.Drawing.Point(705, 416);
            this.buttonDone_KMA.Name = "buttonDone_KMA";
            this.buttonDone_KMA.Size = new System.Drawing.Size(125, 39);
            this.buttonDone_KMA.TabIndex = 4;
            this.buttonDone_KMA.Text = "Выполнить";
            this.buttonDone_KMA.UseVisualStyleBackColor = true;
            // 
            // groupBoxData_KMA
            // 
            this.groupBoxData_KMA.Controls.Add(this.labelNamedOne_KMA);
            this.groupBoxData_KMA.Controls.Add(this.textBoxNamedTwo_KMA);
            this.groupBoxData_KMA.Location = new System.Drawing.Point(65, 275);
            this.groupBoxData_KMA.Name = "groupBoxData_KMA";
            this.groupBoxData_KMA.Size = new System.Drawing.Size(305, 132);
            this.groupBoxData_KMA.TabIndex = 6;
            this.groupBoxData_KMA.TabStop = false;
            this.groupBoxData_KMA.Text = "Ввод данных";
            // 
            // labelNamedOne_KMA
            // 
            this.labelNamedOne_KMA.AutoSize = true;
            this.labelNamedOne_KMA.Location = new System.Drawing.Point(63, 31);
            this.labelNamedOne_KMA.Name = "labelNamedOne_KMA";
            this.labelNamedOne_KMA.Size = new System.Drawing.Size(103, 16);
            this.labelNamedOne_KMA.TabIndex = 3;
            this.labelNamedOne_KMA.Text = "Переменная X:";
            // 
            // textBoxNamedTwo_KMA
            // 
            this.textBoxNamedTwo_KMA.Location = new System.Drawing.Point(63, 60);
            this.textBoxNamedTwo_KMA.Name = "textBoxNamedTwo_KMA";
            this.textBoxNamedTwo_KMA.Size = new System.Drawing.Size(114, 22);
            this.textBoxNamedTwo_KMA.TabIndex = 2;
            // 
            // groupBoxConclusion_KMA
            // 
            this.groupBoxConclusion_KMA.Controls.Add(this.labelNamedTwo_KMA);
            this.groupBoxConclusion_KMA.Controls.Add(this.textBoxResult_KMA);
            this.groupBoxConclusion_KMA.Location = new System.Drawing.Point(571, 285);
            this.groupBoxConclusion_KMA.Name = "groupBoxConclusion_KMA";
            this.groupBoxConclusion_KMA.Size = new System.Drawing.Size(239, 123);
            this.groupBoxConclusion_KMA.TabIndex = 7;
            this.groupBoxConclusion_KMA.TabStop = false;
            this.groupBoxConclusion_KMA.Text = "Вывод данных";
            // 
            // labelNamedTwo_KMA
            // 
            this.labelNamedTwo_KMA.Location = new System.Drawing.Point(37, 21);
            this.labelNamedTwo_KMA.Name = "labelNamedTwo_KMA";
            this.labelNamedTwo_KMA.Size = new System.Drawing.Size(111, 17);
            this.labelNamedTwo_KMA.TabIndex = 0;
            this.labelNamedTwo_KMA.Text = "Результат";
            // 
            // textBoxResult_KMA
            // 
            this.textBoxResult_KMA.Location = new System.Drawing.Point(37, 50);
            this.textBoxResult_KMA.Name = "textBoxResult_KMA";
            this.textBoxResult_KMA.ReadOnly = true;
            this.textBoxResult_KMA.Size = new System.Drawing.Size(114, 22);
            this.textBoxResult_KMA.TabIndex = 0;
            // 
            // textBoxNamedOne_KMA
            // 
            this.textBoxNamedOne_KMA.BackColor = System.Drawing.SystemColors.Menu;
            this.textBoxNamedOne_KMA.Location = new System.Drawing.Point(65, 50);
            this.textBoxNamedOne_KMA.Multiline = true;
            this.textBoxNamedOne_KMA.Name = "textBoxNamedOne_KMA";
            this.textBoxNamedOne_KMA.Size = new System.Drawing.Size(445, 198);
            this.textBoxNamedOne_KMA.TabIndex = 0;
            this.textBoxNamedOne_KMA.Text = "Вычислить выражение по формуле";
            // 
            // labelNamedThree_KMA
            // 
            this.labelNamedThree_KMA.AutoSize = true;
            this.labelNamedThree_KMA.Location = new System.Drawing.Point(65, 31);
            this.labelNamedThree_KMA.Name = "labelNamedThree_KMA";
            this.labelNamedThree_KMA.Size = new System.Drawing.Size(63, 16);
            this.labelNamedThree_KMA.TabIndex = 8;
            this.labelNamedThree_KMA.Text = "Условие";
            // 
            // buttonHelp_KMA
            // 
            this.buttonHelp_KMA.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonHelp_KMA.Location = new System.Drawing.Point(655, 416);
            this.buttonHelp_KMA.Name = "buttonHelp_KMA";
            this.buttonHelp_KMA.Size = new System.Drawing.Size(40, 39);
            this.buttonHelp_KMA.TabIndex = 9;
            this.buttonHelp_KMA.Text = "?";
            this.buttonHelp_KMA.UseVisualStyleBackColor = true;
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(914, 480);
            this.Controls.Add(this.buttonHelp_KMA);
            this.Controls.Add(this.labelNamedThree_KMA);
            this.Controls.Add(this.textBoxNamedOne_KMA);
            this.Controls.Add(this.groupBoxConclusion_KMA);
            this.Controls.Add(this.pictureBoxFormula_KMA);
            this.Controls.Add(this.groupBoxData_KMA);
            this.Controls.Add(this.buttonDone_KMA);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FormMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Спринт 6 | Таск 0 | Вариант 16 | Кушнаренко М. А. ";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxFormula_KMA)).EndInit();
            this.groupBoxData_KMA.ResumeLayout(false);
            this.groupBoxData_KMA.PerformLayout();
            this.groupBoxConclusion_KMA.ResumeLayout(false);
            this.groupBoxConclusion_KMA.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private PictureBox pictureBoxFormula_KMA;
        private Button buttonDone_KMA;
        private GroupBox groupBoxData_KMA;
        private GroupBox groupBoxConclusion_KMA;
        private TextBox textBoxResult_KMA;
        private TextBox textBoxNamedTwo_KMA;
        private Label labelNamedOne_KMA;
        private Label labelNamedTwo_KMA;
        private TextBox textBoxNamedOne_KMA;
        private Label labelNamedThree_KMA;
        private Button buttonHelp_KMA;
    }


}


