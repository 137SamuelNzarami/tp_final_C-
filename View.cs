using iTextSharp.text;
using iTextSharp.text.pdf;
using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionEntreeSortie
{
    public partial class View : Form
    {
        public View()
        {
            //QuestPDF.Settings.License = LicenseType.Community;
            InitializeComponent();
        }
        connexionDB connexion = new connexionDB();
        private void ChargerDataGridEtudiants()
        {
            SqlConnection conn = connexion.getConnexion();

            try
            {
                conn.Open();

                // Requête SQL
                string query = "SELECT mat,nom,promotion FROM etudiant ORDER BY promotion ASC";

                // Adapter pour récupérer les données
                SqlDataAdapter da = new SqlDataAdapter(query, conn);

                // Table mémoire
                DataTable dt = new DataTable();

                // Remplir la table
                da.Fill(dt);

                // Empêche de créer de nouvelles colonnes
                table_liste.AutoGenerateColumns = false;

                // Afficher dans DataGridView
                table_liste.DataSource = dt;
                table_liste.AllowUserToAddRows = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void ChargerDataGridCours()
        {
            SqlConnection conn = connexion.getConnexion();

            try
            {
                conn.Open();

                // Requête SQL
                string query = "SELECT id,jour,examen,date_jour FROM cour ORDER BY jour ASC";

                // Adapter pour récupérer les données
                SqlDataAdapter da = new SqlDataAdapter(query, conn);

                // Table mémoire
                DataTable dt = new DataTable();

                // Remplir la table
                da.Fill(dt);

                // Empêche de créer de nouvelles colonnes
                dataCours.AutoGenerateColumns = false;

                // Afficher dans DataGridView
                dataCours.DataSource = dt;
                dataCours.AllowUserToAddRows = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }
        private void ChargerDataGridFinal()
        {
            SqlConnection conn = connexion.getConnexion();

            try
            {
                conn.Open();

                // Requête SQL
                string query = "SELECT id,mat,noms,heure_entree,heure_sortie,date_jour,examen,jour_cour,promotion FROM liste_etudiant_sorti ORDER BY id ASC";

                // Adapter pour récupérer les données
                SqlDataAdapter da = new SqlDataAdapter(query, conn);

                // Table mémoire
                DataTable dt = new DataTable();

                // Remplir la table
                da.Fill(dt);

                // Empêche de créer de nouvelles colonnes
                tableSort.AutoGenerateColumns = false;

                // Afficher dans DataGridView
                tableSort.DataSource = dt;
                tableSort.AllowUserToAddRows = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }
        private void ChargerCombo1()
        {
            SqlConnection conn = connexion.getConnexion();
            try
            {
                conn.Open();

                string query = "SELECT promotion FROM promotion";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                combo_fac.DataSource = dt;
                combo_fac.DisplayMember = "promotion"; // ce que l'utilisateur voit
                combo_fac.ValueMember = "promotion";   // valeur cachée (id)
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }
        private void ChargerCombo2()
        {
            SqlConnection conn = connexion.getConnexion();
            try
            {
                conn.Open();

                string query = "SELECT promotion FROM promotion";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                combo_promo.DataSource = dt;
                combo_promo.DisplayMember = "promotion"; // ce que l'utilisateur voit
                combo_promo.ValueMember = "promotion";   // valeur cachée (id)
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }
        private void ChargerCombo3()
        {
            SqlConnection conn = connexion.getConnexion();
            try
            {
                conn.Open();

                string query = "SELECT jour FROM cour";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                comboJour.DataSource = dt;
                comboJour.DisplayMember = "jour"; // ce que l'utilisateur voit
                comboJour.ValueMember = "jour";   // valeur cachée (id)
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void View_Load(object sender, EventArgs e)
        {
            ChargerDataGridEtudiants();
            ChargerDataGridCours();
            ChargerDataGridFinal();
            ChargerCombo1();
            ChargerCombo2();
            ChargerCombo3();
            comboJour.SelectedValue = -1;
            combo_fac.SelectedValue = -1;
            combo_promo.SelectedValue = -1;
        }
        public static bool IsFormOpen(Type formType)
        {
            return false;
        }

        private void viewEtudiant_Click(object sender, EventArgs e)
        {
            SqlConnection conn = connexion.getConnexion();

            try
            {
                conn.Open();

                // Requête SQL
                string query = "SELECT mat, nom,promotion FROM etudiant where promotion=@promo ORDER BY mat ASC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@promo", combo_fac.SelectedValue);


                // Adapter pour récupérer les données
                SqlDataAdapter da = new SqlDataAdapter(cmd);

                // Table mémoire
                DataTable dt = new DataTable();

                // Remplir la table
                da.Fill(dt);

                // Empêche de créer de nouvelles colonnes
                table_liste.AutoGenerateColumns = false;
                table_liste.AllowUserToAddRows = false;

                // Afficher dans DataGridView
                table_liste.DataSource = dt;
                table_liste.AllowUserToAddRows = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void viewCour_Click(object sender, EventArgs e)
        {
            SqlConnection conn = connexion.getConnexion();

            try
            {
                conn.Open();

                // Requête SQL
                string query = "SELECT id,jour,examen,date_jour FROM cour where jour=@jour ORDER BY jour ASC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@jour", comboJour.SelectedValue);


                // Adapter pour récupérer les données
                SqlDataAdapter da = new SqlDataAdapter(cmd);

                // Table mémoire
                DataTable dt = new DataTable();

                // Remplir la table
                da.Fill(dt);

                // Empêche de créer de nouvelles colonnes
                dataCours.AutoGenerateColumns = false;

                // Afficher dans DataGridView
                dataCours.DataSource = dt;
                dataCours.AllowUserToAddRows = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void viewByPromo_Click(object sender, EventArgs e)
        {
            SqlConnection conn = connexion.getConnexion();

            try
            {
                conn.Open();

                // Requête SQL
                string query = "SELECT id,mat,noms,heure_entree,heure_sortie,date_jour,examen,jour_cour,promotion FROM liste_etudiant_sorti where promotion=@promo and jour_cour=@jour ORDER BY mat ASC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@promo", combo_promo.SelectedValue);
                cmd.Parameters.AddWithValue("@jour", comboJour.SelectedValue);


                // Adapter pour récupérer les données
                SqlDataAdapter da = new SqlDataAdapter(cmd);

                // Table mémoire
                DataTable dt = new DataTable();

                // Remplir la table
                da.Fill(dt);

                // Empêche de créer de nouvelles colonnes
                tableSort.AutoGenerateColumns = false;

                // Afficher dans DataGridView
                tableSort.DataSource = dt;
                tableSort.AllowUserToAddRows = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void view_search_Click(object sender, EventArgs e)
        {
            SqlConnection conn = connexion.getConnexion();

            try
            {
                conn.Open();

                // Requête SQL
                string query = "SELECT id,mat,noms,heure_entree,heure_sortie,date_jour,examen,jour_cour,promotion FROM liste_etudiant_sorti where mat=@mat ORDER BY id ASC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@mat", search_mat.Text);


                // Adapter pour récupérer les données
                SqlDataAdapter da = new SqlDataAdapter(cmd);

                // Table mémoire
                DataTable dt = new DataTable();

                // Remplir la table
                da.Fill(dt);

                // Empêche de créer de nouvelles colonnes
                tableSort.AutoGenerateColumns = false;

                // Afficher dans DataGridView
                tableSort.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void viewByDay_Click(object sender, EventArgs e)
        {
            ChargerDataGridFinal();
        }

        //GenererRapportcs generateReport = new GenererRapportcs();
        GenererRapportcs generateur = new GenererRapportcs();
        private void rapportCour_Click(object sender, EventArgs e)
        {
              generateur.PreviewPdf(dataCours, comboJour.Text);
        }

        private void exportPdf_Click(object sender, EventArgs e)
        {
              generateur.SavePDF(dataCours, comboJour.Text);
        }
        private void previewReportEtudiant_Click(object sender, EventArgs e)
        {
              generateur.PreviewPdf(table_liste, combo_fac.Text);
        }

        private void exportPdfEtudiant_Click(object sender, EventArgs e)
        {
            generateur.SavePDF(table_liste, combo_fac.Text);
        }
        private void viewFin_Click_1(object sender, EventArgs e)
        {
            generateur.PreviewPdf(tableSort, combo_promo.Text);
        }

        private void exportPdfFin_Click_1(object sender, EventArgs e)
        {
            generateur.SavePDF(tableSort, combo_promo.Text);
        }
    }
}
