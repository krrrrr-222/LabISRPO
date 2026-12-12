namespace WindowsFormsApp1
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освобождение всех используемых ресурсов.
        /// </summary>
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblStudents = new System.Windows.Forms.Label();
            this.numStudents = new System.Windows.Forms.NumericUpDown();
            this.lblHours = new System.Windows.Forms.Label();
            this.numHours = new System.Windows.Forms.NumericUpDown();
            this.btnCalc = new System.Windows.Forms.Button();
            this.lblHint = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numStudents)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numHours)).BeginInit();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 12F,
                System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(203, 21);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Расчёт нормативной нагрузки";
            //
            // lblStudents
            //
            this.lblStudents.AutoSize = true;
            this.lblStudents.Location = new System.Drawing.Point(20, 62);
            this.lblStudents.Name = "lblStudents";
            this.lblStudents.Size = new System.Drawing.Size(120, 15);
            this.lblStudents.TabIndex = 1;
            this.lblStudents.Text = "Студентов в группе:";
            //
            // numStudents
            //
            this.numStudents.Location = new System.Drawing.Point(240, 58);
            this.numStudents.Maximum = new decimal(new int[] { 120, 0, 0, 0 });
            this.numStudents.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numStudents.Name = "numStudents";
            this.numStudents.Size = new System.Drawing.Size(80, 23);
            this.numStudents.TabIndex = 2;
            this.numStudents.Value = new decimal(new int[] { 25, 0, 0, 0 });
            //
            // lblHours
            //
            this.lblHours.AutoSize = true;
            this.lblHours.Location = new System.Drawing.Point(20, 98);
            this.lblHours.Name = "lblHours";
            this.lblHours.Size = new System.Drawing.Size(149, 15);
            this.lblHours.TabIndex = 3;
            this.lblHours.Text = "Часов по учебному плану:";
            //
            // numHours
            //
            this.numHours.Location = new System.Drawing.Point(240, 94);
            this.numHours.Maximum = new decimal(new int[] { 400, 0, 0, 0 });
            this.numHours.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numHours.Name = "numHours";
            this.numHours.Size = new System.Drawing.Size(80, 23);
            this.numHours.TabIndex = 4;
            this.numHours.Value = new decimal(new int[] { 36, 0, 0, 0 });
            //
            // btnCalc
            //
            this.btnCalc.Location = new System.Drawing.Point(20, 140);
            this.btnCalc.Name = "btnCalc";
            this.btnCalc.Size = new System.Drawing.Size(150, 32);
            this.btnCalc.TabIndex = 5;
            this.btnCalc.Text = "Рассчитать";
            this.btnCalc.UseVisualStyleBackColor = true;
            this.btnCalc.Click += new System.EventHandler(this.BtnCalc_Click);
            //
            // lblHint
            //
            this.lblHint.AutoSize = true;
            this.lblHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblHint.Location = new System.Drawing.Point(20, 195);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(245, 15);
            this.lblHint.TabIndex = 6;
            this.lblHint.Text = "Введите данные и нажмите «Рассчитать».";
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(440, 240);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.btnCalc);
            this.Controls.Add(this.numHours);
            this.Controls.Add(this.lblHours);
            this.Controls.Add(this.numStudents);
            this.Controls.Add(this.lblStudents);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "АИС «Учебная нагрузка» — главная форма";
            ((System.ComponentModel.ISupportInitialize)(this.numStudents)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numHours)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblStudents;
        private System.Windows.Forms.NumericUpDown numStudents;
        private System.Windows.Forms.Label lblHours;
        private System.Windows.Forms.NumericUpDown numHours;
        private System.Windows.Forms.Button btnCalc;
        private System.Windows.Forms.Label lblHint;
    }
}
