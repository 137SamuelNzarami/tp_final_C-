namespace GestionEntreeSortie
{
    partial class View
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
            this.search_mat = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.view_search = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.combo_fac = new System.Windows.Forms.ComboBox();
            this.table_liste = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.promotion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.viewEtudiant = new System.Windows.Forms.Button();
            this.dataCours = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.comboJour = new System.Windows.Forms.ComboBox();
            this.viewCour = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.combo_promo = new System.Windows.Forms.ComboBox();
            this.viewByPromo = new System.Windows.Forms.Button();
            this.viewByDay = new System.Windows.Forms.Button();
            this.rapportCour = new System.Windows.Forms.Button();
            this.previewReportEtudiant = new System.Windows.Forms.Button();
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
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.exportPdf = new System.Windows.Forms.Button();
            this.exportPdfEtudiant = new System.Windows.Forms.Button();
            this.exportPdfFin = new System.Windows.Forms.Button();
            this.viewFin = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.table_liste)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataCours)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tableSort)).BeginInit();
            this.SuspendLayout();
            // 
            // search_mat
            // 
            this.search_mat.Font = new System.Drawing.Font("Arial", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.search_mat.Location = new System.Drawing.Point(454, 277);
            this.search_mat.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.search_mat.Name = "search_mat";
            this.search_mat.Size = new System.Drawing.Size(113, 36);
            this.search_mat.TabIndex = 28;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(31, 282);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(420, 23);
            this.label5.TabIndex = 27;
            this.label5.Text = "Entrer un matricule d\'un étudiant à rechercher :";
            // 
            // view_search
            // 
            this.view_search.BackColor = System.Drawing.Color.DarkKhaki;
            this.view_search.Font = new System.Drawing.Font("Arial Narrow", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.view_search.ForeColor = System.Drawing.Color.White;
            this.view_search.Location = new System.Drawing.Point(420, 318);
            this.view_search.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.view_search.Name = "view_search";
            this.view_search.Size = new System.Drawing.Size(147, 42);
            this.view_search.TabIndex = 26;
            this.view_search.Text = "Rechercher";
            this.view_search.UseVisualStyleBackColor = false;
            this.view_search.Click += new System.EventHandler(this.view_search_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(478, 2);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(213, 40);
            this.label2.TabIndex = 32;
            this.label2.Text = "AFFICHAGE";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(637, 47);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(202, 23);
            this.label3.TabIndex = 50;
            this.label3.Text = "Choisir la promotion  :";
            // 
            // combo_fac
            // 
            this.combo_fac.BackColor = System.Drawing.Color.LightGray;
            this.combo_fac.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.combo_fac.FormattingEnabled = true;
            this.combo_fac.Location = new System.Drawing.Point(889, 39);
            this.combo_fac.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.combo_fac.Name = "combo_fac";
            this.combo_fac.Size = new System.Drawing.Size(258, 31);
            this.combo_fac.TabIndex = 49;
            // 
            // table_liste
            // 
            this.table_liste.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.table_liste.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.table_liste.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.nom,
            this.promotion});
            this.table_liste.Location = new System.Drawing.Point(633, 133);
            this.table_liste.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.table_liste.Name = "table_liste";
            this.table_liste.RowHeadersWidth = 62;
            this.table_liste.RowTemplate.Height = 28;
            this.table_liste.Size = new System.Drawing.Size(514, 134);
            this.table_liste.TabIndex = 48;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.DataPropertyName = "mat";
            this.dataGridViewTextBoxColumn1.HeaderText = "Matricule";
            this.dataGridViewTextBoxColumn1.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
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
            // viewEtudiant
            // 
            this.viewEtudiant.BackColor = System.Drawing.Color.LightSlateGray;
            this.viewEtudiant.Font = new System.Drawing.Font("Arial Narrow", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.viewEtudiant.ForeColor = System.Drawing.Color.White;
            this.viewEtudiant.Location = new System.Drawing.Point(633, 78);
            this.viewEtudiant.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.viewEtudiant.Name = "viewEtudiant";
            this.viewEtudiant.Size = new System.Drawing.Size(181, 44);
            this.viewEtudiant.TabIndex = 47;
            this.viewEtudiant.Text = "View par Promo\r\n\r\n";
            this.viewEtudiant.UseVisualStyleBackColor = false;
            this.viewEtudiant.Click += new System.EventHandler(this.viewEtudiant_Click);
            // 
            // dataCours
            // 
            this.dataCours.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataCours.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataCours.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.Column1});
            this.dataCours.Location = new System.Drawing.Point(37, 133);
            this.dataCours.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.dataCours.Name = "dataCours";
            this.dataCours.RowHeadersWidth = 62;
            this.dataCours.RowTemplate.Height = 28;
            this.dataCours.Size = new System.Drawing.Size(530, 134);
            this.dataCours.TabIndex = 51;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.DataPropertyName = "id";
            this.dataGridViewTextBoxColumn2.HeaderText = "Id";
            this.dataGridViewTextBoxColumn2.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.DataPropertyName = "jour";
            this.dataGridViewTextBoxColumn3.HeaderText = "Jour";
            this.dataGridViewTextBoxColumn3.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.DataPropertyName = "examen";
            this.dataGridViewTextBoxColumn4.HeaderText = "Examen";
            this.dataGridViewTextBoxColumn4.MinimumWidth = 8;
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            // 
            // Column1
            // 
            this.Column1.DataPropertyName = "date_jour";
            this.Column1.HeaderText = "Date de l\'Examen";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(41, 47);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(129, 23);
            this.label1.TabIndex = 54;
            this.label1.Text = "Choisir le jour";
            // 
            // comboJour
            // 
            this.comboJour.BackColor = System.Drawing.Color.LightGray;
            this.comboJour.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboJour.FormattingEnabled = true;
            this.comboJour.Location = new System.Drawing.Point(341, 44);
            this.comboJour.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.comboJour.Name = "comboJour";
            this.comboJour.Size = new System.Drawing.Size(226, 31);
            this.comboJour.TabIndex = 53;
            // 
            // viewCour
            // 
            this.viewCour.BackColor = System.Drawing.Color.LightSlateGray;
            this.viewCour.Font = new System.Drawing.Font("Arial Narrow", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.viewCour.ForeColor = System.Drawing.Color.White;
            this.viewCour.Location = new System.Drawing.Point(35, 82);
            this.viewCour.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.viewCour.Name = "viewCour";
            this.viewCour.Size = new System.Drawing.Size(228, 44);
            this.viewCour.TabIndex = 52;
            this.viewCour.Text = "View Courses by Day";
            this.viewCour.UseVisualStyleBackColor = false;
            this.viewCour.Click += new System.EventHandler(this.viewCour_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(628, 283);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(202, 23);
            this.label4.TabIndex = 56;
            this.label4.Text = "Choisir la promotion  :";
            // 
            // combo_promo
            // 
            this.combo_promo.BackColor = System.Drawing.Color.LightGray;
            this.combo_promo.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.combo_promo.FormattingEnabled = true;
            this.combo_promo.Location = new System.Drawing.Point(889, 280);
            this.combo_promo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.combo_promo.Name = "combo_promo";
            this.combo_promo.Size = new System.Drawing.Size(258, 31);
            this.combo_promo.TabIndex = 55;
            // 
            // viewByPromo
            // 
            this.viewByPromo.BackColor = System.Drawing.Color.LightSlateGray;
            this.viewByPromo.Font = new System.Drawing.Font("Arial Narrow", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.viewByPromo.ForeColor = System.Drawing.Color.White;
            this.viewByPromo.Location = new System.Drawing.Point(630, 316);
            this.viewByPromo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.viewByPromo.Name = "viewByPromo";
            this.viewByPromo.Size = new System.Drawing.Size(218, 42);
            this.viewByPromo.TabIndex = 25;
            this.viewByPromo.Text = "View by Promo/Day";
            this.viewByPromo.UseVisualStyleBackColor = false;
            this.viewByPromo.Click += new System.EventHandler(this.viewByPromo_Click);
            // 
            // viewByDay
            // 
            this.viewByDay.BackColor = System.Drawing.Color.Thistle;
            this.viewByDay.Font = new System.Drawing.Font("Arial Narrow", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.viewByDay.ForeColor = System.Drawing.Color.White;
            this.viewByDay.Location = new System.Drawing.Point(37, 319);
            this.viewByDay.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.viewByDay.Name = "viewByDay";
            this.viewByDay.Size = new System.Drawing.Size(135, 39);
            this.viewByDay.TabIndex = 57;
            this.viewByDay.Text = "View All\r\n";
            this.viewByDay.UseVisualStyleBackColor = false;
            this.viewByDay.Click += new System.EventHandler(this.viewByDay_Click);
            // 
            // rapportCour
            // 
            this.rapportCour.BackColor = System.Drawing.Color.DarkBlue;
            this.rapportCour.Font = new System.Drawing.Font("Arial Narrow", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rapportCour.ForeColor = System.Drawing.Color.White;
            this.rapportCour.Location = new System.Drawing.Point(298, 82);
            this.rapportCour.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.rapportCour.Name = "rapportCour";
            this.rapportCour.Size = new System.Drawing.Size(132, 41);
            this.rapportCour.TabIndex = 58;
            this.rapportCour.Text = "Preview PDF";
            this.rapportCour.UseVisualStyleBackColor = false;
            this.rapportCour.Click += new System.EventHandler(this.rapportCour_Click);
            // 
            // previewReportEtudiant
            // 
            this.previewReportEtudiant.BackColor = System.Drawing.Color.DarkBlue;
            this.previewReportEtudiant.Font = new System.Drawing.Font("Arial Narrow", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.previewReportEtudiant.ForeColor = System.Drawing.Color.White;
            this.previewReportEtudiant.Location = new System.Drawing.Point(872, 81);
            this.previewReportEtudiant.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.previewReportEtudiant.Name = "previewReportEtudiant";
            this.previewReportEtudiant.Size = new System.Drawing.Size(138, 41);
            this.previewReportEtudiant.TabIndex = 59;
            this.previewReportEtudiant.Text = "Preview PDF";
            this.previewReportEtudiant.UseVisualStyleBackColor = false;
            this.previewReportEtudiant.Click += new System.EventHandler(this.previewReportEtudiant_Click);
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
            this.tableSort.Location = new System.Drawing.Point(37, 366);
            this.tableSort.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.tableSort.Name = "tableSort";
            this.tableSort.RowHeadersWidth = 62;
            this.tableSort.RowTemplate.Height = 28;
            this.tableSort.Size = new System.Drawing.Size(1110, 160);
            this.tableSort.TabIndex = 60;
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
            // reportViewer1
            // 
            this.reportViewer1.Location = new System.Drawing.Point(0, 0);
            this.reportViewer1.Name = "ReportViewer";
            this.reportViewer1.Size = new System.Drawing.Size(396, 246);
            this.reportViewer1.TabIndex = 0;
            // 
            // exportPdf
            // 
            this.exportPdf.BackColor = System.Drawing.Color.DarkRed;
            this.exportPdf.Font = new System.Drawing.Font("Arial Narrow", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.exportPdf.ForeColor = System.Drawing.Color.White;
            this.exportPdf.Location = new System.Drawing.Point(436, 82);
            this.exportPdf.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.exportPdf.Name = "exportPdf";
            this.exportPdf.Size = new System.Drawing.Size(131, 41);
            this.exportPdf.TabIndex = 61;
            this.exportPdf.Text = "Export PDF";
            this.exportPdf.UseVisualStyleBackColor = false;
            this.exportPdf.Click += new System.EventHandler(this.exportPdf_Click);
            // 
            // exportPdfEtudiant
            // 
            this.exportPdfEtudiant.BackColor = System.Drawing.Color.DarkRed;
            this.exportPdfEtudiant.Font = new System.Drawing.Font("Arial Narrow", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.exportPdfEtudiant.ForeColor = System.Drawing.Color.White;
            this.exportPdfEtudiant.Location = new System.Drawing.Point(1016, 81);
            this.exportPdfEtudiant.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.exportPdfEtudiant.Name = "exportPdfEtudiant";
            this.exportPdfEtudiant.Size = new System.Drawing.Size(131, 41);
            this.exportPdfEtudiant.TabIndex = 62;
            this.exportPdfEtudiant.Text = "Export PDF";
            this.exportPdfEtudiant.UseVisualStyleBackColor = false;
            this.exportPdfEtudiant.Click += new System.EventHandler(this.exportPdfEtudiant_Click);
            // 
            // exportPdfFin
            // 
            this.exportPdfFin.BackColor = System.Drawing.Color.DarkRed;
            this.exportPdfFin.Font = new System.Drawing.Font("Arial Narrow", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.exportPdfFin.ForeColor = System.Drawing.Color.White;
            this.exportPdfFin.Location = new System.Drawing.Point(1018, 319);
            this.exportPdfFin.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.exportPdfFin.Name = "exportPdfFin";
            this.exportPdfFin.Size = new System.Drawing.Size(131, 41);
            this.exportPdfFin.TabIndex = 66;
            this.exportPdfFin.Text = "Export PDF";
            this.exportPdfFin.UseVisualStyleBackColor = false;
            this.exportPdfFin.Click += new System.EventHandler(this.exportPdfFin_Click_1);
            // 
            // viewFin
            // 
            this.viewFin.BackColor = System.Drawing.Color.DarkBlue;
            this.viewFin.Font = new System.Drawing.Font("Arial Narrow", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.viewFin.ForeColor = System.Drawing.Color.White;
            this.viewFin.Location = new System.Drawing.Point(872, 319);
            this.viewFin.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.viewFin.Name = "viewFin";
            this.viewFin.Size = new System.Drawing.Size(140, 41);
            this.viewFin.TabIndex = 65;
            this.viewFin.Text = "Preview PDF";
            this.viewFin.UseVisualStyleBackColor = false;
            this.viewFin.Click += new System.EventHandler(this.viewFin_Click_1);
            // 
            // View
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1179, 537);
            this.Controls.Add(this.exportPdfFin);
            this.Controls.Add(this.viewFin);
            this.Controls.Add(this.exportPdfEtudiant);
            this.Controls.Add(this.exportPdf);
            this.Controls.Add(this.tableSort);
            this.Controls.Add(this.previewReportEtudiant);
            this.Controls.Add(this.rapportCour);
            this.Controls.Add(this.viewByDay);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.combo_promo);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.comboJour);
            this.Controls.Add(this.viewCour);
            this.Controls.Add(this.dataCours);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.combo_fac);
            this.Controls.Add(this.table_liste);
            this.Controls.Add(this.viewEtudiant);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.search_mat);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.view_search);
            this.Controls.Add(this.viewByPromo);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "View";
            this.Text = "View";
            this.Load += new System.EventHandler(this.View_Load);
            ((System.ComponentModel.ISupportInitialize)(this.table_liste)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataCours)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tableSort)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox search_mat;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button view_search;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox combo_fac;
        private System.Windows.Forms.DataGridView table_liste;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn nom;
        private System.Windows.Forms.DataGridViewTextBoxColumn promotion;
        private System.Windows.Forms.Button viewEtudiant;
        private System.Windows.Forms.DataGridView dataCours;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox comboJour;
        private System.Windows.Forms.Button viewCour;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox combo_promo;
        private System.Windows.Forms.Button viewByPromo;
        private System.Windows.Forms.Button viewByDay;
        private System.Windows.Forms.Button rapportCour;
        private System.Windows.Forms.Button previewReportEtudiant;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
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
        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.Button exportPdf;
        private System.Windows.Forms.Button exportPdfEtudiant;
        private System.Windows.Forms.Button exportPdfFin;
        private System.Windows.Forms.Button viewFin;
    }
}