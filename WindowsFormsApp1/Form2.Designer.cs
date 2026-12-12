namespace WindowsFormsApp1
{
    partial class Form2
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
            this.lblHours = new System.Windows.Forms.Label();
            this.lblSubgroups = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnOk = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 12F,
                System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(20, 15);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(186, 21);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Нормативная нагрузка";
            //
            // lblStudents
            //
            this.lblStudents.AutoSize = true;
            this.lblStudents.Location = new System.Drawing.Point(20, 62);
            this.lblStudents.Name = "lblStudents";
            this.lblStudents.Size = new System.Drawing.Size(145, 15);
            this.lblStudents.TabIndex = 1;
            this.lblStudents.Text = "Студентов в группе: 25";
            //
            // lblHours
            //
            this.lblHours.AutoSize = true;
            this.lblHours.Location = new System.Drawing.Point(20, 87);
            this.lblHours.Name = "lblHours";
            this.lblHours.Size = new System.Drawing.Size(128, 15);
            this.lblHours.TabIndex = 2;
            this.lblHours.Text = "Часов по плану: 36";
            //
            // lblSubgroups
            //
            this.lblSubgroups.AutoSize = true;
            this.lblSubgroups.Location = new System.Drawing.Point(20, 112);
            this.lblSubgroups.Name = "lblSubgroups";
            this.lblSubgroups.Size = new System.Drawing.Size(81, 15);
            this.lblSubgroups.TabIndex = 3;
            this.lblSubgroups.Text = "Подгрупп: 1";
            //
            // lblTotal
            //
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 11F,
                System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(0, 90, 160);
            this.lblTotal.Location = new System.Drawing.Point(20, 145);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(139, 20);
            this.lblTotal.TabIndex = 4;
            this.lblTotal.Text = "Итого часов: 36";
            //
            // btnOk
            //
            this.btnOk.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btnOk.Location = new System.Drawing.Point(250, 180);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(110, 30);
            this.btnOk.TabIndex = 5;
            this.btnOk.Text = "Закрыть";
            this.btnOk.UseVisualStyleBackColor = true;
            //
            // Form2
            //
            this.AcceptButton = this.btnOk;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 235);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.lblSubgroups);
            this.Controls.Add(this.lblHours);
            this.Controls.Add(this.lblStudents);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Результат расчёта";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblStudents;
        private System.Windows.Forms.Label lblHours;
        private System.Windows.Forms.Label lblSubgroups;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnOk;
    }
}
