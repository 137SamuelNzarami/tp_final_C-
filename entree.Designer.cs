namespace GestionEntreeSortie
{
    partial class entree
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
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.name_in = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.add = new System.Windows.Forms.Button();
            this.update = new System.Windows.Forms.Button();
            this.delete = new System.Windows.Forms.Button();
            this.search = new System.Windows.Forms.Button();
            this.search_mat = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.tableEnter = new System.Windows.Forms.DataGridView();
            this.id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.noms = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.timeArr = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.date = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.epreuve = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.jour = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.promo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.combo_mat = new System.Windows.Forms.ComboBox();
            this.combo_jour = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.combo_fac = new System.Windows.Forms.ComboBox();
            this.viewPromo = new System.Windows.Forms.Button();
            this.exportPdfEnt = new System.Windows.Forms.Button();
            this.viewent = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.tableEnter)).BeginInit();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(220, 21);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(702, 40);
            this.label2.TabIndex = 1;
            this.label2.Text = "ENTREE D\'ETUDIANTS SALLE D\'EXAMEN";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(76, 154);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(218, 28);
            this.label3.TabIndex = 2;
            this.label3.Text = "Mat de l\'étudiatnt :";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // name_in
            // 
            this.name_in.Font = new System.Drawing.Font("Arial", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.name_in.Location = new System.Drawing.Point(337, 198);
            this.name_in.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.name_in.Name = "name_in";
            this.name_in.Size = new System.Drawing.Size(758, 36);
            this.name_in.TabIndex = 5;
            this.name_in.TextChanged += new System.EventHandler(this.name_in_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(76, 199);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(243, 28);
            this.label4.TabIndex = 4;
            this.label4.Text = "Noms de l\'étudiatnt :";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // add
            // 
            this.add.BackColor = System.Drawing.Color.DarkBlue;
            this.add.Font = new System.Drawing.Font("Arial Narrow", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.add.ForeColor = System.Drawing.Color.White;
            this.add.Location = new System.Drawing.Point(82, 286);
            this.add.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.add.Name = "add";
            this.add.Size = new System.Drawing.Size(88, 41);
            this.add.TabIndex = 6;
            this.add.Text = "Add";
            this.add.UseVisualStyleBackColor = false;
            this.add.Click += new System.EventHandler(this.add_Click);
            // 
            // update
            // 
            this.update.BackColor = System.Drawing.Color.DarkGreen;
            this.update.Font = new System.Drawing.Font("Arial Narrow", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.update.ForeColor = System.Drawing.Color.White;
            this.update.Location = new System.Drawing.Point(179, 286);
            this.update.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.update.Name = "update";
            this.update.Size = new System.Drawing.Size(119, 41);
            this.update.TabIndex = 7;
            this.update.Text = "Update";
            this.update.UseVisualStyleBackColor = false;
            this.update.Click += new System.EventHandler(this.update_Click);
            // 
            // delete
            // 
            this.delete.BackColor = System.Drawing.Color.DarkRed;
            this.delete.Font = new System.Drawing.Font("Arial Narrow", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.delete.ForeColor = System.Drawing.Color.White;
            this.delete.Location = new System.Drawing.Point(304, 286);
            this.delete.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.delete.Name = "delete";
            this.delete.Size = new System.Drawing.Size(118, 41);
            this.delete.TabIndex = 8;
            this.delete.Text = "Delete";
            this.delete.UseVisualStyleBackColor = false;
            this.delete.Click += new System.EventHandler(this.delete_Click);
            // 
            // search
            // 
            this.search.BackColor = System.Drawing.Color.DarkKhaki;
            this.search.Font = new System.Drawing.Font("Arial Narrow", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.search.ForeColor = System.Drawing.Color.White;
            this.search.Location = new System.Drawing.Point(428, 286);
            this.search.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.search.Name = "search";
            this.search.Size = new System.Drawing.Size(115, 41);
            this.search.TabIndex = 9;
            this.search.Text = "Search";
            this.search.UseVisualStyleBackColor = false;
            this.search.Click += new System.EventHandler(this.search_Click);
            // 
            // search_mat
            // 
            this.search_mat.Font = new System.Drawing.Font("Arial", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.search_mat.Location = new System.Drawing.Point(679, 239);
            this.search_mat.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.search_mat.Name = "search_mat";
            this.search_mat.Size = new System.Drawing.Size(414, 36);
            this.search_mat.TabIndex = 11;
            this.search_mat.TextChanged += new System.EventHandler(this.search_mat_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(76, 243);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(546, 28);
            this.label5.TabIndex = 10;
            this.label5.Text = "Entrer un matricule d\' un étudiant a rechercher :";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // tableEnter
            // 
            this.tableEnter.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.tableEnter.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tableEnter.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.id,
            this.mat,
            this.noms,
            this.timeArr,
            this.date,
            this.epreuve,
            this.jour,
            this.promo});
            this.tableEnter.Location = new System.Drawing.Point(83, 340);
            this.tableEnter.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tableEnter.Name = "tableEnter";
            this.tableEnter.RowHeadersWidth = 62;
            this.tableEnter.RowTemplate.Height = 28;
            this.tableEnter.Size = new System.Drawing.Size(1012, 185);
            this.tableEnter.TabIndex = 12;
            this.tableEnter.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.tableEnter_CellContentClick);
            // 
            // id
            // 
            this.id.DataPropertyName = "id";
            this.id.HeaderText = "Id";
            this.id.MinimumWidth = 8;
            this.id.Name = "id";
            // 
            // mat
            // 
            this.mat.DataPropertyName = "mat";
            this.mat.HeaderText = "Matricule";
            this.mat.MinimumWidth = 8;
            this.mat.Name = "mat";
            // 
            // noms
            // 
            this.noms.DataPropertyName = "noms";
            this.noms.HeaderText = "Noms";
            this.noms.MinimumWidth = 8;
            this.noms.Name = "noms";
            // 
            // timeArr
            // 
            this.timeArr.DataPropertyName = "heure_entree";
            this.timeArr.HeaderText = "Heure d\'Entrée";
            this.timeArr.MinimumWidth = 8;
            this.timeArr.Name = "timeArr";
            // 
            // date
            // 
            this.date.DataPropertyName = "date_jour";
            this.date.HeaderText = "Date de l\'Epreuve";
            this.date.MinimumWidth = 8;
            this.date.Name = "date";
            // 
            // epreuve
            // 
            this.epreuve.DataPropertyName = "examen";
            this.epreuve.HeaderText = "Intitulé d\'Epreuve";
            this.epreuve.MinimumWidth = 8;
            this.epreuve.Name = "epreuve";
            // 
            // jour
            // 
            this.jour.DataPropertyName = "jour_cour";
            this.jour.HeaderText = "Jour";
            this.jour.MinimumWidth = 6;
            this.jour.Name = "jour";
            // 
            // promo
            // 
            this.promo.DataPropertyName = "promotion";
            this.promo.HeaderText = "Promotion";
            this.promo.MinimumWidth = 6;
            this.promo.Name = "promo";
            // 
            // combo_mat
            // 
            this.combo_mat.Font = new System.Drawing.Font("Arial Narrow", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.combo_mat.FormattingEnabled = true;
            this.combo_mat.Location = new System.Drawing.Point(679, 154);
            this.combo_mat.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.combo_mat.Name = "combo_mat";
            this.combo_mat.Size = new System.Drawing.Size(414, 38);
            this.combo_mat.TabIndex = 35;
            this.combo_mat.SelectedIndexChanged += new System.EventHandler(this.combo_mat_SelectedIndexChanged);
            // 
            // combo_jour
            // 
            this.combo_jour.Font = new System.Drawing.Font("Arial Narrow", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.combo_jour.FormattingEnabled = true;
            this.combo_jour.Location = new System.Drawing.Point(681, 67);
            this.combo_jour.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.combo_jour.Name = "combo_jour";
            this.combo_jour.Size = new System.Drawing.Size(414, 38);
            this.combo_jour.TabIndex = 37;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(77, 67);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(217, 28);
            this.label1.TabIndex = 36;
            this.label1.Text = "Jour de l\'examen :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Location = new System.Drawing.Point(77, 111);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(514, 28);
            this.label6.TabIndex = 48;
            this.label6.Text = "Choisir la promotion appropriée à l\'examen  :";
            // 
            // combo_fac
            // 
            this.combo_fac.BackColor = System.Drawing.Color.White;
            this.combo_fac.Font = new System.Drawing.Font("Arial", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.combo_fac.FormattingEnabled = true;
            this.combo_fac.Location = new System.Drawing.Point(679, 111);
            this.combo_fac.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.combo_fac.Name = "combo_fac";
            this.combo_fac.Size = new System.Drawing.Size(416, 36);
            this.combo_fac.TabIndex = 47;
            // 
            // viewPromo
            // 
            this.viewPromo.BackColor = System.Drawing.Color.LightSlateGray;
            this.viewPromo.Font = new System.Drawing.Font("Arial Narrow", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.viewPromo.ForeColor = System.Drawing.Color.White;
            this.viewPromo.Location = new System.Drawing.Point(549, 286);
            this.viewPromo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.viewPromo.Name = "viewPromo";
            this.viewPromo.Size = new System.Drawing.Size(168, 41);
            this.viewPromo.TabIndex = 49;
            this.viewPromo.Text = "View by Promo";
            this.viewPromo.UseVisualStyleBackColor = false;
            this.viewPromo.Click += new System.EventHandler(this.viewPromo_Click);
            // 
            // exportPdfEnt
            // 
            this.exportPdfEnt.BackColor = System.Drawing.Color.DarkRed;
            this.exportPdfEnt.Font = new System.Drawing.Font("Arial Narrow", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.exportPdfEnt.ForeColor = System.Drawing.Color.White;
            this.exportPdfEnt.Location = new System.Drawing.Point(963, 286);
            this.exportPdfEnt.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.exportPdfEnt.Name = "exportPdfEnt";
            this.exportPdfEnt.Size = new System.Drawing.Size(131, 41);
            this.exportPdfEnt.TabIndex = 66;
            this.exportPdfEnt.Text = "Export PDF";
            this.exportPdfEnt.UseVisualStyleBackColor = false;
            this.exportPdfEnt.Click += new System.EventHandler(this.exportPdfEnt_Click);
            // 
            // viewent
            // 
            this.viewent.BackColor = System.Drawing.Color.DarkBlue;
            this.viewent.Font = new System.Drawing.Font("Arial Narrow", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.viewent.ForeColor = System.Drawing.Color.White;
            this.viewent.Location = new System.Drawing.Point(819, 286);
            this.viewent.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.viewent.Name = "viewent";
            this.viewent.Size = new System.Drawing.Size(138, 41);
            this.viewent.TabIndex = 65;
            this.viewent.Text = "Preview PDF";
            this.viewent.UseVisualStyleBackColor = false;
            this.viewent.Click += new System.EventHandler(this.viewent_Click);
            // 
            // entree
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1204, 545);
            this.Controls.Add(this.exportPdfEnt);
            this.Controls.Add(this.viewent);
            this.Controls.Add(this.viewPromo);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.combo_fac);
            this.Controls.Add(this.combo_jour);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.combo_mat);
            this.Controls.Add(this.tableEnter);
            this.Controls.Add(this.search_mat);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.search);
            this.Controls.Add(this.delete);
            this.Controls.Add(this.update);
            this.Controls.Add(this.add);
            this.Controls.Add(this.name_in);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "entree";
            this.Text = "entree";
            this.Load += new System.EventHandler(this.entree_Load);
            ((System.ComponentModel.ISupportInitialize)(this.tableEnter)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox name_in;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button add;
        private System.Windows.Forms.Button update;
        private System.Windows.Forms.Button delete;
        private System.Windows.Forms.Button search;
        private System.Windows.Forms.TextBox search_mat;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DataGridView tableEnter;
        private System.Windows.Forms.ComboBox combo_mat;
        private System.Windows.Forms.ComboBox combo_jour;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox combo_fac;
        private System.Windows.Forms.Button viewPromo;
        private System.Windows.Forms.DataGridViewTextBoxColumn id;
        private System.Windows.Forms.DataGridViewTextBoxColumn mat;
        private System.Windows.Forms.DataGridViewTextBoxColumn noms;
        private System.Windows.Forms.DataGridViewTextBoxColumn timeArr;
        private System.Windows.Forms.DataGridViewTextBoxColumn date;
        private System.Windows.Forms.DataGridViewTextBoxColumn epreuve;
        private System.Windows.Forms.DataGridViewTextBoxColumn jour;
        private System.Windows.Forms.DataGridViewTextBoxColumn promo;
        private System.Windows.Forms.Button exportPdfEnt;
        private System.Windows.Forms.Button viewent;
    }
}