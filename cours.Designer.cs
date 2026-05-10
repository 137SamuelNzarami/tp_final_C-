namespace GestionEntreeSortie
{
    partial class cours
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label4 = new System.Windows.Forms.Label();
            this.dateDay = new System.Windows.Forms.DateTimePicker();
            this.text_epreuve = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.add_course = new System.Windows.Forms.Button();
            this.day = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(344, 220);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(221, 28);
            this.label4.TabIndex = 26;
            this.label4.Text = "Date de l\'épreuve :";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // dateDay
            // 
            this.dateDay.Font = new System.Drawing.Font("Arial", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateDay.Location = new System.Drawing.Point(619, 216);
            this.dateDay.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dateDay.Name = "dateDay";
            this.dateDay.Size = new System.Drawing.Size(258, 34);
            this.dateDay.TabIndex = 28;
            this.dateDay.ValueChanged += new System.EventHandler(this.dateDay_ValueChanged);
            // 
            // text_epreuve
            // 
            this.text_epreuve.Font = new System.Drawing.Font("Arial", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.text_epreuve.Location = new System.Drawing.Point(619, 278);
            this.text_epreuve.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.text_epreuve.Name = "text_epreuve";
            this.text_epreuve.Size = new System.Drawing.Size(258, 36);
            this.text_epreuve.TabIndex = 34;
            this.text_epreuve.TextChanged += new System.EventHandler(this.test_name_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(320, 281);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(242, 28);
            this.label5.TabIndex = 33;
            this.label5.Text = "Intitulé de l\'épreuve :";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(384, 122);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(453, 40);
            this.label6.TabIndex = 35;
            this.label6.Text = "PRELIMINAIRE DU COURS";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // add_course
            // 
            this.add_course.BackColor = System.Drawing.Color.DarkBlue;
            this.add_course.Font = new System.Drawing.Font("Arial Narrow", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.add_course.ForeColor = System.Drawing.Color.White;
            this.add_course.Location = new System.Drawing.Point(512, 337);
            this.add_course.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.add_course.Name = "add_course";
            this.add_course.Size = new System.Drawing.Size(183, 52);
            this.add_course.TabIndex = 36;
            this.add_course.Text = "Add Examen";
            this.add_course.UseVisualStyleBackColor = false;
            this.add_course.Click += new System.EventHandler(this.add_course_Click);
            // 
            // day
            // 
            this.day.Font = new System.Drawing.Font("Arial", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.day.Location = new System.Drawing.Point(619, 169);
            this.day.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.day.Name = "day";
            this.day.Size = new System.Drawing.Size(258, 36);
            this.day.TabIndex = 25;
            this.day.TextChanged += new System.EventHandler(this.day_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(498, 173);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(75, 28);
            this.label3.TabIndex = 24;
            this.label3.Text = "Jour :";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // cours
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1182, 486);
            this.Controls.Add(this.add_course);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.text_epreuve);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.dateDay);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.day);
            this.Controls.Add(this.label3);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "cours";
            this.Text = "cours";
            this.Load += new System.EventHandler(this.cours_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DateTimePicker dateDay;
        private System.Windows.Forms.TextBox text_epreuve;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button add_course;
        private System.Windows.Forms.TextBox day;
        private System.Windows.Forms.Label label3;
    }
}