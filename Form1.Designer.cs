namespace Lab_7
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBoxArray = new System.Windows.Forms.GroupBox();
            this.listBoxOriginal = new System.Windows.Forms.ListBox();
            this.buttonGenerate = new System.Windows.Forms.Button();
            this.buttonCalc = new System.Windows.Forms.Button();
            this.buttonClose = new System.Windows.Forms.Button();
            this.labelSum = new System.Windows.Forms.Label();
            this.textBoxResult = new System.Windows.Forms.TextBox();
            this.groupBoxArray.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBoxArray
            // 
            this.groupBoxArray.Controls.Add(this.listBoxOriginal);
            this.groupBoxArray.Location = new System.Drawing.Point(12, 12);
            this.groupBoxArray.Name = "groupBoxArray";
            this.groupBoxArray.Size = new System.Drawing.Size(271, 262);
            this.groupBoxArray.TabIndex = 0;
            this.groupBoxArray.TabStop = false;
            this.groupBoxArray.Text = "Исходный массив";
            // 
            // listBoxOriginal
            // 
            this.listBoxOriginal.FormattingEnabled = true;
            this.listBoxOriginal.ItemHeight = 16;
            this.listBoxOriginal.Location = new System.Drawing.Point(7, 22);
            this.listBoxOriginal.Name = "listBoxOriginal";
            this.listBoxOriginal.Size = new System.Drawing.Size(240, 228);
            this.listBoxOriginal.TabIndex = 0;
            // 
            // buttonGenerate
            // 
            this.buttonGenerate.Location = new System.Drawing.Point(321, 95);
            this.buttonGenerate.Name = "buttonGenerate";
            this.buttonGenerate.Size = new System.Drawing.Size(157, 36);
            this.buttonGenerate.TabIndex = 1;
            this.buttonGenerate.Text = "Заполнить";
            this.buttonGenerate.UseVisualStyleBackColor = true;
            this.buttonGenerate.Click += new System.EventHandler(this.buttonGenerate_Click);
            // 
            // buttonCalc
            // 
            this.buttonCalc.Location = new System.Drawing.Point(482, 95);
            this.buttonCalc.Name = "buttonCalc";
            this.buttonCalc.Size = new System.Drawing.Size(155, 36);
            this.buttonCalc.TabIndex = 2;
            this.buttonCalc.Text = "Вычислить сумму";
            this.buttonCalc.UseVisualStyleBackColor = true;
            this.buttonCalc.Click += new System.EventHandler(this.buttonCalc_Click);
            // 
            // buttonClose
            // 
            this.buttonClose.Location = new System.Drawing.Point(517, 236);
            this.buttonClose.Name = "buttonClose";
            this.buttonClose.Size = new System.Drawing.Size(151, 38);
            this.buttonClose.TabIndex = 3;
            this.buttonClose.Text = "Закрыть";
            this.buttonClose.UseVisualStyleBackColor = true;
            this.buttonClose.Click += new System.EventHandler(this.ButtonClose_Click);
            // 
            // labelSum
            // 
            this.labelSum.AutoSize = true;
            this.labelSum.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelSum.Location = new System.Drawing.Point(318, 12);
            this.labelSum.Name = "labelSum";
            this.labelSum.Size = new System.Drawing.Size(319, 18);
            this.labelSum.TabIndex = 4;
            this.labelSum.Text = "Сумма нечетных отрицательных элементов:";
            // 
            // textBoxResult
            // 
            this.textBoxResult.Location = new System.Drawing.Point(321, 47);
            this.textBoxResult.Multiline = true;
            this.textBoxResult.Name = "textBoxResult";
            this.textBoxResult.ReadOnly = true;
            this.textBoxResult.Size = new System.Drawing.Size(316, 30);
            this.textBoxResult.TabIndex = 5;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(680, 287);
            this.Controls.Add(this.textBoxResult);
            this.Controls.Add(this.labelSum);
            this.Controls.Add(this.buttonClose);
            this.Controls.Add(this.buttonCalc);
            this.Controls.Add(this.buttonGenerate);
            this.Controls.Add(this.groupBoxArray);
            this.Name = "Form1";
            this.Text = "Form1";
            this.groupBoxArray.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxArray;
        private System.Windows.Forms.ListBox listBoxOriginal;
        private System.Windows.Forms.Button buttonGenerate;
        private System.Windows.Forms.Button buttonCalc;
        private System.Windows.Forms.Button buttonClose;
        private System.Windows.Forms.Label labelSum;
        private System.Windows.Forms.TextBox textBoxResult;
    }
}

