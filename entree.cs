using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionEntreeSortie
{
    public partial class entree : Form
    {
        public entree()
        {
            InitializeComponent();
            combo_fac.SelectedIndexChanged += new EventHandler(combo_fac_SelectedIndexChanged);
        }
        connexionDB connexion = new connexionDB();
        private void ChargerComboJour()
        {
            SqlConnection conn = connexion.getConnexion();
            try
            {
                conn.Open();

                string query = "SELECT jour FROM cour";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                combo_jour.DataSource = dt;
                combo_jour.DisplayMember = "jour"; // ce que l'utilisateur voit
                combo_jour.ValueMember = "jour";   // valeur cachée (id)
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
        private void ChargerComboPromo()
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
        private void ChargerComboMat()
        {
            SqlConnection conn = connexion.getConnexion();
            try
            {
                conn.Open();

                string query = "SELECT mat FROM etudiant where promotion=@promo";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                da.SelectCommand.Parameters.AddWithValue("@promo", combo_fac.SelectedValue);
                DataTable dt = new DataTable();
                da.Fill(dt);

                combo_mat.DataSource = dt;
                combo_mat.DisplayMember = "mat"; // ce que l'utilisateur voit
                combo_mat.ValueMember = "mat";   // valeur cachée (id)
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
        private void ChargerNomsEtudiant()
        {
            SqlConnection conn = connexion.getConnexion();
            {
                try
                {
                    conn.Open();

                    string query = "SELECT nom FROM etudiant WHERE mat=@mat";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@mat", combo_mat.SelectedValue);

                    // Récupère une seule valeur
                    object result = cmd.ExecuteScalar();

                    if (result != null)
                    {
                        name_in.Text = result.ToString();
                    }
                    else
                    {
                        name_in.Text = "Aucune donnée";
                    }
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
        }
        private void combo_fac_SelectedIndexChanged(object sender, EventArgs e)
        {
            // On ne déclenche ChargerComboMat que si :
            // 1. L'utilisateur a cliqué sur le combo (Focused)
            // 2. Une valeur valide est réellement sélectionnée
            if (combo_fac.Focused && combo_fac.SelectedValue != null)
            {
                ChargerComboMat();
            }
        }
        private void combo_mat_SelectedIndexChanged(object sender, EventArgs e)
        {
            // On ne déclenche l'affichage du nom que si :
            // 1. L'utilisateur a cliqué sur ce combo (Focused)
            // 2. Un matricule est réellement sélectionné
            if (combo_mat.Focused && combo_mat.SelectedValue != null)
            {
                ChargerNomsEtudiant();
            }
        }
        private void ChargerDataGrid()
        {
            SqlConnection conn = connexion.getConnexion();

            try
            {
                conn.Open();

                // Requête SQL
                string query = "SELECT id,mat,noms,heure_entree,date_jour,examen,jour_cour,promotion FROM liste_etudiant_entree ORDER BY promotion ASC";

                // Adapter pour récupérer les données
                SqlDataAdapter da = new SqlDataAdapter(query, conn);

                // Table mémoire
                DataTable dt = new DataTable();

                // Remplir la table
                da.Fill(dt);

                // Empêche de créer de nouvelles colonnes
                tableEnter.AutoGenerateColumns = false;

                // Afficher dans DataGridView
                tableEnter.DataSource = dt;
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
        private void add_Click(object sender, EventArgs e)
        {
            try
            {
                // ouvrir la connexion
                connexion.getConnexion().Open();
                // 🔹 1. Récupérer la date de l'exmen
                SqlCommand cmdNom = new SqlCommand(
                    "SELECT date_jour FROM cours WHERE jour = @jour",
                    connexion.getConnexion()
                );

                cmdNom.Parameters.AddWithValue("@jour", combo_jour.SelectedValue);

                object result = cmdNom.ExecuteScalar();

                DateTime date_jou;

                if (result != null && result != DBNull.Value)
                {
                    date_jou = Convert.ToDateTime(result);
                }
                else
                {
                    MessageBox.Show("Aucune date trouvée !");
                    return;
                }

                // 🔹 2. Récupérer l'examen
                SqlCommand cmdCours = new SqlCommand(
                    "SELECT examen FROM cours WHERE jour = @jour",
                    connexion.getConnexion()
                );

                // ✔ BON objet
                cmdCours.Parameters.AddWithValue("@jour", combo_jour.SelectedValue);

                object resultat = cmdCours.ExecuteScalar();

                string examen_jou = "";

                if (resultat != null)
                {
                    examen_jou = resultat.ToString();
                }
                else
                {
                    MessageBox.Show("Aucun examen trouvé !");
                    return;
                }

                // 🔹 2. INSERTION DANS LA BASE DE DONEES
                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO liste_etudiant_entree(mat,noms,heure_entree,date_jour,examen,jour_cour,promotion) VALUES(@mat,@noms,@heure_entree,@date_jour,@examen,@jour_cour,@promotion)",
                    connexion.getConnexion()
                );

                cmd.Parameters.AddWithValue("@mat", combo_mat.SelectedValue);
                cmd.Parameters.AddWithValue("@noms", name_in.Text);
                cmd.Parameters.AddWithValue("@heure_entree", DateTime.Now.ToString("HH:mm:ss"));
                cmd.Parameters.AddWithValue("@date_jour", date_jou);
                cmd.Parameters.AddWithValue("@examen", examen_jou);
                cmd.Parameters.AddWithValue("@jour_cour", combo_jour.SelectedValue);
                cmd.Parameters.AddWithValue("@promotion", combo_fac.SelectedValue);

                cmd.ExecuteNonQuery();
                MessageBox.Show("L'entrée de l'tudiant en salle d'examen a été enregistrée avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                name_in.Text = "";
                combo_fac.SelectedValue = -1;
                combo_jour.SelectedValue = -1;
                combo_jour.SelectedValue = -1;
            }
            catch (Exception ex) { MessageBox.Show("Erreur d'enregistrement de l'entrée de l'étudiant en salle d'examendans la base de donnée d'où : " + ex.Message, "Erreur SQL", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            finally { if (connexion.getConnexion().State == ConnectionState.Open) { connexion.getConnexion().Close(); } }
        }

        private void update_Click(object sender, EventArgs e)
        {
            try
            {
                // ouvrir la connexion
                connexion.getConnexion().Open();

                // 🔹 1. Récupérer la date de l'exmen
                SqlCommand cmdNom = new SqlCommand(
                    "SELECT date_jour FROM cours WHERE jour = @jour",
                    connexion.getConnexion()
                );

                cmdNom.Parameters.AddWithValue("@jour", combo_jour.SelectedValue);

                object result = cmdNom.ExecuteScalar();

                DateTime date_jou;

                if (result != null && result != DBNull.Value)
                {
                    date_jou = Convert.ToDateTime(result);
                }
                else
                {
                    MessageBox.Show("Aucune date trouvée !");
                    return;
                }

                // 🔹 2. Récupérer l'examen
                SqlCommand cmdCours = new SqlCommand(
                    "SELECT examen FROM cours WHERE jour = @jour",
                    connexion.getConnexion()
                );

                // ✔ BON objet
                cmdCours.Parameters.AddWithValue("@jour", combo_jour.SelectedValue);

                object resultat = cmdCours.ExecuteScalar();

                string examen_jou = "";

                if (resultat != null)
                {
                    examen_jou = resultat.ToString();
                }
                else
                {
                    MessageBox.Show("Aucun examen trouvé !");
                    return;
                }

                SqlCommand cmd = new SqlCommand(

                    "UPDATE liste_etudiant_entree SET noms=@noms,heure_entree=@heure_entree,date_jour=@date_jour,examen=@examen,jour_cour=@jour_cour,promotion=@promotion WHERE mat = @mat",
                    connexion.getConnexion()
                );

                cmd.Parameters.AddWithValue("@mat", search_mat.Text);
                cmd.Parameters.AddWithValue("@noms", name_in.Text);
                cmd.Parameters.AddWithValue("@heure_entree", DateTime.Now.ToString("HH:mm:ss"));
                cmd.Parameters.AddWithValue("@date_jour", date_jou);
                cmd.Parameters.AddWithValue("@examen", examen_jou);
                cmd.Parameters.AddWithValue("@jour_cour", combo_jour.SelectedValue);
                cmd.Parameters.AddWithValue("@promotion", combo_fac.SelectedValue);

                cmd.ExecuteNonQuery();
                MessageBox.Show("L'entrée de l'étudiant en salle d'examen a été mise à jour avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                name_in.Text = "";
                search_mat.Text = "";
                combo_fac.SelectedValue = -1;
            }
            catch (Exception ex) { MessageBox.Show("Erreur lors de l'entrée de l'étudiant en salle d'examen dans la base de donnée d'où : " + ex.Message, "Erreur SQL", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            finally { if (connexion.getConnexion().State == ConnectionState.Open) { connexion.getConnexion().Close(); } }
        }
 

        private void entree_Load(object sender, EventArgs e)
        {
            ChargerComboJour();
            ChargerComboPromo();
            ChargerDataGrid();
            combo_fac.SelectedValue = -1;
            combo_jour.SelectedValue = -1;
            combo_jour.SelectedValue = -1;
            tableEnter.AllowUserToAddRows = false;
        }
        public static bool IsFormOpen(Type formType)
        {
            return false;
        }

        private void delete_Click(object sender, EventArgs e)
        {
            try
            {
                // ouvrir la connexion
                connexion.getConnexion().Open();

                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM liste_etudiant_entree WHERE promotion = @promotion AND mat = @mat",
                    connexion.getConnexion()
                );
                cmd.Parameters.AddWithValue("@promotion", combo_fac.SelectedValue);
                cmd.Parameters.AddWithValue("@mat", search_mat.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("La suppression de l'entrée a été effectué avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                search_mat.Text = "";
                combo_fac.SelectedValue = -1;
                combo_jour.SelectedValue = -1;
                combo_jour.SelectedValue = -1;
            }
            catch (Exception ex) { MessageBox.Show("Erreur de supression lors de l'entée dans la base de donnée d'où : " + ex.Message, "Erreur SQL", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            finally { if (connexion.getConnexion().State == ConnectionState.Open) { connexion.getConnexion().Close(); } }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void search_Click(object sender, EventArgs e)
        {
            SqlConnection conn = connexion.getConnexion();

            try
            {
                conn.Open();

                // Requête SQL
                string query = "SELECT id,mat,noms,heure_entree,date_jour,examen,jour_cour,promotion FROM liste_etudiant_entree where mat=@mat";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@mat", search_mat.Text);


                // Adapter pour récupérer les données
                SqlDataAdapter da = new SqlDataAdapter(cmd);

                // Table mémoire
                DataTable dt = new DataTable();

                // Remplir la table
                da.Fill(dt);

                // Empêche de créer de nouvelles colonnes
                tableEnter.AutoGenerateColumns = false;

                // Afficher dans DataGridView
                tableEnter.DataSource = dt;
                tableEnter.AllowUserToAddRows = false;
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

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void search_mat_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void tableEnter_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void name_in_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void viewPromo_Click(object sender, EventArgs e)
        {
            SqlConnection conn = connexion.getConnexion();

            try
            {
                conn.Open();

                // Requête SQL
                string query = "SELECT id,mat,noms,heure_entree,date_jour,examen,jour_cour,promotion FROM liste_etudiant_entree where promotion=@promo ORDER BY mat ASC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@promo", combo_fac.SelectedValue);


                // Adapter pour récupérer les données
                SqlDataAdapter da = new SqlDataAdapter(cmd);

                // Table mémoire
                DataTable dt = new DataTable();

                // Remplir la table
                da.Fill(dt);

                // Empêche de créer de nouvelles colonnes
                tableEnter.AutoGenerateColumns = false;

                // Afficher dans DataGridView
                tableEnter.DataSource = dt;
                tableEnter.AllowUserToAddRows = false;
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

        GenererRapportcs generateur = new GenererRapportcs();
        private void viewent_Click(object sender, EventArgs e)
        {
            generateur.PreviewPdf(tableEnter, combo_fac.Text);
        }

        private void exportPdfEnt_Click(object sender, EventArgs e)
        {
            generateur.SavePDF(tableEnter, combo_fac.Text);
        }
    }
}
