namespace GestionEntreeSortie
{
    partial class sortie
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
            this.search_mat_sort = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.sort_search = new System.Windows.Forms.Button();
            this.sort_delete = new System.Windows.Forms.Button();
            this.sort_update = new System.Windows.Forms.Button();
            this.sort = new System.Windows.Forms.Button();
            this.out_name = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.combo_mat = new System.Windows.Forms.ComboBox();
            this.viewPromo = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.combo_fac = new System.Windows.Forms.ComboBox();
            this.tableSort = new System.Windows.Forms.DataGridView();
            this.id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.mat = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.noms = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.timeArr = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.time_out = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.date = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.epreuve = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.jour = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.promo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.tableSort)).BeginInit();
            this.SuspendLayout();
            // 
            // search_mat_sort
            // 
            this.search_mat_sort.Font = new System.Drawing.Font("Arial", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.search_mat_sort.ForeColor = System.Drawing.Color.Black;
            this.search_mat_sort.Location = new System.Drawing.Point(620, 208);
            this.search_mat_sort.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.search_mat_sort.Name = "search_mat_sort";
            this.search_mat_sort.Size = new System.Drawing.Size(475, 36);
            this.search_mat_sort.TabIndex = 23;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Location = new System.Drawing.Point(62, 212);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(539, 28);
            this.label5.TabIndex = 22;
            this.label5.Text = "Entrer un matricule d\'un etudiant a rechercher :";
            // 
            // sort_search
            // 
            this.sort_search.BackColor = System.Drawing.Color.DarkKhaki;
            this.sort_search.Font = new System.Drawing.Font("Arial Narrow", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sort_search.ForeColor = System.Drawing.Color.White;
            this.sort_search.Location = new System.Drawing.Point(630, 260);
            this.sort_search.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.sort_search.Name = "sort_search";
            this.sort_search.Size = new System.Drawing.Size(120, 38);
            this.sort_search.TabIndex = 21;
            this.sort_search.Text = "Search";
            this.sort_search.UseVisualStyleBackColor = false;
            this.sort_search.Click += new System.EventHandler(this.sort_search_Click);
            // 
            // sort_delete
            // 
            this.sort_delete.BackColor = System.Drawing.Color.DarkRed;
            this.sort_delete.Font = new System.Drawing.Font("Arial Narrow", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sort_delete.ForeColor = System.Drawing.Color.White;
            this.sort_delete.Location = new System.Drawing.Point(473, 260);
            this.sort_delete.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.sort_delete.Name = "sort_delete";
            this.sort_delete.Size = new System.Drawing.Size(113, 38);
            this.sort_delete.TabIndex = 20;
            this.sort_delete.Text = "Delete";
            this.sort_delete.UseVisualStyleBackColor = false;
            this.sort_delete.Click += new System.EventHandler(this.sort_delete_Click);
            // 
            // sort_update
            // 
            this.sort_update.BackColor = System.Drawing.Color.DarkGreen;
            this.sort_update.Font = new System.Drawing.Font("Arial Narrow", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sort_update.ForeColor = System.Drawing.Color.White;
            this.sort_update.Location = new System.Drawing.Point(335, 260);
            this.sort_update.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.sort_update.Name = "sort_update";
            this.sort_update.Size = new System.Drawing.Size(111, 38);
            this.sort_update.TabIndex = 19;
            this.sort_update.Text = "Update";
            this.sort_update.UseVisualStyleBackColor = false;
            this.sort_update.Click += new System.EventHandler(this.sort_update_Click);
            // 
            // sort
            // 
            this.sort.BackColor = System.Drawing.Color.DarkBlue;
            this.sort.Font = new System.Drawing.Font("Arial Narrow", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sort.ForeColor = System.Drawing.Color.White;
            this.sort.Location = new System.Drawing.Point(183, 260);
            this.sort.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.sort.Name = "sort";
            this.sort.Size = new System.Drawing.Size(129, 38);
            this.sort.TabIndex = 18;
            this.sort.Text = "Out";
            this.sort.UseVisualStyleBackColor = false;
            this.sort.Click += new System.EventHandler(this.sort_Click);
            // 
            // out_name
            // 
            this.out_name.Font = new System.Drawing.Font("Arial", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.out_name.ForeColor = System.Drawing.Color.Black;
            this.out_name.Location = new System.Drawing.Point(335, 166);
            this.out_name.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.out_name.Name = "out_name";
            this.out_name.Size = new System.Drawing.Size(761, 36);
            this.out_name.TabIndex = 17;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(62, 167);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(236, 28);
            this.label4.TabIndex = 16;
            this.label4.Text = "Noms de l\'etudiant :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(62, 122);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(221, 28);
            this.label3.TabIndex = 14;
            this.label3.Text = "Mat de l\'Etudiatnt :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(232, 26);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(689, 40);
            this.label2.TabIndex = 13;
            this.label2.Text = "SORTIE D\'ETUDIANTS SALLE D\'EXAMEN";
            // 
            // combo_mat
            // 
            this.combo_mat.Font = new System.Drawing.Font("Arial Narrow", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.combo_mat.FormattingEnabled = true;
            this.combo_mat.Location = new System.Drawing.Point(746, 122);
            this.combo_mat.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.combo_mat.Name = "combo_mat";
            this.combo_mat.Size = new System.Drawing.Size(349, 38);
            this.combo_mat.TabIndex = 35;
            // 
            // viewPromo
            // 
            this.viewPromo.BackColor = System.Drawing.Color.LightSlateGray;
            this.viewPromo.Font = new System.Drawing.Font("Arial Narrow", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.viewPromo.ForeColor = System.Drawing.Color.White;
            this.viewPromo.Location = new System.Drawing.Point(784, 260);
            this.viewPromo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.viewPromo.Name = "viewPromo";
            this.viewPromo.Size = new System.Drawing.Size(181, 38);
            this.viewPromo.TabIndex = 52;
            this.viewPromo.Text = "View By Promo";
            this.viewPromo.UseVisualStyleBackColor = false;
            this.viewPromo.Click += new System.EventHandler(this.viewPromo_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Arial", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Location = new System.Drawing.Point(62, 79);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(514, 28);
            this.label6.TabIndex = 51;
            this.label6.Text = "Choisir la promotion appropriée à l\'examen  :";
            // 
            // combo_fac
            // 
            this.combo_fac.BackColor = System.Drawing.Color.White;
            this.combo_fac.Font = new System.Drawing.Font("Arial", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.combo_fac.FormattingEnabled = true;
            this.combo_fac.Location = new System.Drawing.Point(680, 79);
            this.combo_fac.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.combo_fac.Name = "combo_fac";
            this.combo_fac.Size = new System.Drawing.Size(416, 36);
            this.combo_fac.TabIndex = 50;
            // 
            // tableSort
            // 
            this.tableSort.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.tableSort.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tableSort.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.id,
            this.mat,
            this.noms,
            this.timeArr,
            this.time_out,
            this.date,
            this.epreuve,
            this.jour,
            this.promo});
            this.tableSort.Location = new System.Drawing.Point(71, 313);
            this.tableSort.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tableSort.Name = "tableSort";
            this.tableSort.RowHeadersWidth = 62;
            this.tableSort.RowTemplate.Height = 28;
            this.tableSort.Size = new System.Drawing.Size(1025, 175);
            this.tableSort.TabIndex = 53;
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
            // time_out
            // 
            this.time_out.DataPropertyName = "heure_sortie";
            this.time_out.HeaderText = "Heure Sortie";
            this.time_out.MinimumWidth = 6;
            this.time_out.Name = "time_out";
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
            // sortie
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1178, 510);
            this.Controls.Add(this.tableSort);
            this.Controls.Add(this.viewPromo);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.combo_fac);
            this.Controls.Add(this.combo_mat);
            this.Controls.Add(this.search_mat_sort);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.sort_search);
            this.Controls.Add(this.sort_delete);
            this.Controls.Add(this.sort_update);
            this.Controls.Add(this.sort);
            this.Controls.Add(this.out_name);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "sortie";
            this.Text = "SORTIE";
            this.Load += new System.EventHandler(this.sortie_Load);
            ((System.ComponentModel.ISupportInitialize)(this.tableSort)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox search_mat_sort;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button sort_search;
        private System.Windows.Forms.Button sort_delete;
        private System.Windows.Forms.Button sort_update;
        private System.Windows.Forms.Button sort;
        private System.Windows.Forms.TextBox out_name;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox combo_mat;
        private System.Windows.Forms.Button viewPromo;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox combo_fac;
        private System.Windows.Forms.DataGridView tableSort;
        private System.Windows.Forms.DataGridViewTextBoxColumn id;
        private System.Windows.Forms.DataGridViewTextBoxColumn mat;
        private System.Windows.Forms.DataGridViewTextBoxColumn noms;
        private System.Windows.Forms.DataGridViewTextBoxColumn timeArr;
        private System.Windows.Forms.DataGridViewTextBoxColumn time_out;
        private System.Windows.Forms.DataGridViewTextBoxColumn date;
        private System.Windows.Forms.DataGridViewTextBoxColumn epreuve;
        private System.Windows.Forms.DataGridViewTextBoxColumn jour;
        private System.Windows.Forms.DataGridViewTextBoxColumn promo;
    }
}