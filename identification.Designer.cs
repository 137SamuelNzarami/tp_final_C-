namespace GestionEntreeSortie
{
    partial class identification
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
            this.table_liste = new System.Windows.Forms.DataGridView();
            this.mat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.promotion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sort_search = new System.Windows.Forms.Button();
            this.faculte = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.choise_fac = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.delete = new System.Windows.Forms.Button();
            this.update = new System.Windows.Forms.Button();
            this.mat_etudiant = new System.Windows.Forms.TextBox();
            this.add = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.name_etudiant = new System.Windows.Forms.TextBox();
            this.combo_fac = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.table_liste)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // table_liste
            // 
            this.table_liste.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.table_liste.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.table_liste.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.mat,
            this.nom,
            this.promotion});
            this.table_liste.Location = new System.Drawing.Point(656, 164);
            this.table_liste.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.table_liste.Name = "table_liste";
            this.table_liste.RowHeadersWidth = 62;
            this.table_liste.RowTemplate.Height = 28;
            this.table_liste.Size = new System.Drawing.Size(514, 306);
            this.table_liste.TabIndex = 36;
            this.table_liste.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.table_liste_CellContentClick);
            // 
            // mat
            // 
            this.mat.DataPropertyName = "mat";
            this.mat.HeaderText = "Matricule";
            this.mat.MinimumWidth = 8;
            this.mat.Name = "mat";
            // 
            // nom
            // 
            this.nom.DataPropertyName = "nom";
            this.nom.HeaderText = "Noms";
            this.nom.MinimumWidth = 8;
            this.nom.Name = "nom";
            // 
            // promotion
            // 
            this.promotion.DataPropertyName = "promotion";
            this.promotion.HeaderText = "Promotion";
            this.promotion.MinimumWidth = 8;
            this.promotion.Name = "promotion";
            // 
            // sort_search
            // 
            this.sort_search.BackColor = System.Drawing.Color.LightSlateGray;
            this.sort_search.Font = new System.Drawing.Font("Arial Narrow", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sort_search.ForeColor = System.Drawing.Color.White;
            this.sort_search.Location = new System.Drawing.Point(904, 110);
            this.sort_search.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.sort_search.Name = "sort_search";
            this.sort_search.Size = new System.Drawing.Size(266, 44);
            this.sort_search.TabIndex = 33;
            this.sort_search.Text = "View Students by Promo";
            this.sort_search.UseVisualStyleBackColor = false;
            this.sort_search.Click += new System.EventHandler(this.sort_search_Click);
            // 
            // faculte
            // 
            this.faculte.BackColor = System.Drawing.Color.White;
            this.faculte.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.faculte.ForeColor = System.Drawing.Color.Black;
            this.faculte.Location = new System.Drawing.Point(388, 49);
            this.faculte.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.faculte.Name = "faculte";
            this.faculte.Size = new System.Drawing.Size(201, 30);
            this.faculte.TabIndex = 27;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(435, 18);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(285, 40);
            this.label2.TabIndex = 25;
            this.label2.Text = "IDENTIFICATION";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightGray;
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.faculte);
            this.panel1.Location = new System.Drawing.Point(19, 74);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(608, 146);
            this.panel1.TabIndex = 37;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.DarkBlue;
            this.button1.Font = new System.Drawing.Font("Arial Narrow", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(235, 90);
            this.button1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(201, 41);
            this.button1.TabIndex = 38;
            this.button1.Text = "Add Promo";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial Narrow", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Location = new System.Drawing.Point(175, 12);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(269, 31);
            this.label6.TabIndex = 39;
            this.label6.Text = "Identification promotion";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(3, 52);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(365, 28);
            this.label1.TabIndex = 38;
            this.label1.Text = "Entrer votre promotion/Faculté :";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.LightGray;
            this.panel2.Controls.Add(this.choise_fac);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.delete);
            this.panel2.Controls.Add(this.update);
            this.panel2.Controls.Add(this.mat_etudiant);
            this.panel2.Controls.Add(this.add);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.name_etudiant);
            this.panel2.Location = new System.Drawing.Point(19, 232);
            this.panel2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(624, 238);
            this.panel2.TabIndex = 40;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // choise_fac
            // 
            this.choise_fac.BackColor = System.Drawing.Color.White;
            this.choise_fac.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.choise_fac.FormattingEnabled = true;
            this.choise_fac.Location = new System.Drawing.Point(347, 47);
            this.choise_fac.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.choise_fac.Name = "choise_fac";
            this.choise_fac.Size = new System.Drawing.Size(261, 31);
            this.choise_fac.TabIndex = 44;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Location = new System.Drawing.Point(13, 103);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(247, 23);
            this.label7.TabIndex = 41;
            this.label7.Text = "Entrer le mat de l\'étudiant :";
            // 
            // delete
            // 
            this.delete.BackColor = System.Drawing.Color.DarkRed;
            this.delete.Font = new System.Drawing.Font("Arial Narrow", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.delete.ForeColor = System.Drawing.Color.White;
            this.delete.Location = new System.Drawing.Point(394, 179);
            this.delete.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.delete.Name = "delete";
            this.delete.Size = new System.Drawing.Size(131, 41);
            this.delete.TabIndex = 43;
            this.delete.Text = "Delete";
            this.delete.UseVisualStyleBackColor = false;
            this.delete.Click += new System.EventHandler(this.delete_Click);
            // 
            // update
            // 
            this.update.BackColor = System.Drawing.Color.DarkGreen;
            this.update.Font = new System.Drawing.Font("Arial Narrow", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.update.ForeColor = System.Drawing.Color.White;
            this.update.Location = new System.Drawing.Point(245, 179);
            this.update.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.update.Name = "update";
            this.update.Size = new System.Drawing.Size(138, 41);
            this.update.TabIndex = 42;
            this.update.Text = "Update";
            this.update.UseVisualStyleBackColor = false;
            this.update.Click += new System.EventHandler(this.update_Click);
            // 
            // mat_etudiant
            // 
            this.mat_etudiant.BackColor = System.Drawing.Color.White;
            this.mat_etudiant.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mat_etudiant.ForeColor = System.Drawing.Color.Black;
            this.mat_etudiant.Location = new System.Drawing.Point(349, 94);
            this.mat_etudiant.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.mat_etudiant.Name = "mat_etudiant";
            this.mat_etudiant.Size = new System.Drawing.Size(261, 30);
            this.mat_etudiant.TabIndex = 40;
            // 
            // add
            // 
            this.add.BackColor = System.Drawing.Color.DarkBlue;
            this.add.Font = new System.Drawing.Font("Arial Narrow", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.add.ForeColor = System.Drawing.Color.White;
            this.add.Location = new System.Drawing.Point(119, 179);
            this.add.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.add.Name = "add";
            this.add.Size = new System.Drawing.Size(114, 41);
            this.add.TabIndex = 41;
            this.add.Text = "Add";
            this.add.UseVisualStyleBackColor = false;
            this.add.Click += new System.EventHandler(this.add_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial Narrow", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(18, 8);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(464, 31);
            this.label3.TabIndex = 39;
            this.label3.Text = "Identification des étudiants par  promotion";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(13, 54);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(313, 23);
            this.label4.TabIndex = 38;
            this.label4.Text = "Choisir la promotion  de l\'étudiant :";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.Location = new System.Drawing.Point(13, 149);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(271, 23);
            this.label8.TabIndex = 43;
            this.label8.Text = "Entrer les noms de l\'étudiant :";
            // 
            // name_etudiant
            // 
            this.name_etudiant.BackColor = System.Drawing.Color.White;
            this.name_etudiant.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.name_etudiant.ForeColor = System.Drawing.Color.Black;
            this.name_etudiant.Location = new System.Drawing.Point(291, 140);
            this.name_etudiant.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.name_etudiant.Name = "name_etudiant";
            this.name_etudiant.Size = new System.Drawing.Size(320, 30);
            this.name_etudiant.TabIndex = 42;
            // 
            // combo_fac
            // 
            this.combo_fac.BackColor = System.Drawing.Color.LightGray;
            this.combo_fac.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.combo_fac.FormattingEnabled = true;
            this.combo_fac.Location = new System.Drawing.Point(912, 70);
            this.combo_fac.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.combo_fac.Name = "combo_fac";
            this.combo_fac.Size = new System.Drawing.Size(258, 31);
            this.combo_fac.TabIndex = 45;
            this.combo_fac.SelectedIndexChanged += new System.EventHandler(this.combo_fac_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Location = new System.Drawing.Point(660, 78);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(202, 23);
            this.label5.TabIndex = 46;
            this.label5.Text = "Choisir la promotion  :";
            // 
            // identification
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1194, 584);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.combo_fac);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.table_liste);
            this.Controls.Add(this.sort_search);
            this.Controls.Add(this.label2);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "identification";
            this.Text = "identification";
            this.Load += new System.EventHandler(this.identification_Load);
            ((System.ComponentModel.ISupportInitialize)(this.table_liste)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView table_liste;
        private System.Windows.Forms.Button sort_search;
        private System.Windows.Forms.TextBox faculte;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox mat_etudiant;
        private System.Windows.Forms.Button delete;
        private System.Windows.Forms.Button update;
        private System.Windows.Forms.Button add;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox name_etudiant;
        private System.Windows.Forms.ComboBox choise_fac;
        private System.Windows.Forms.ComboBox combo_fac;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DataGridViewTextBoxColumn mat;
        private System.Windows.Forms.DataGridViewTextBoxColumn nom;
        private System.Windows.Forms.DataGridViewTextBoxColumn promotion;
    }
}