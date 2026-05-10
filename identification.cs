using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace GestionEntreeSortie
{
    public partial class identification : Form
    {
        public identification()
        {
            InitializeComponent();
        }
        connexionDB connexion = new connexionDB();

        private void ChargerCombo1(){
            SqlConnection conn = connexion.getConnexion();
            try
            {
                conn.Open();

                string query = "SELECT promotion FROM promotion";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                choise_fac.DataSource = dt;
                choise_fac.DisplayMember = "promotion"; // ce que l'utilisateur voit
                choise_fac.ValueMember = "promotion";   // valeur cachée (id)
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
        private void ChargerDataGrid()
        {
            SqlConnection conn = connexion.getConnexion();

            try
            {
                conn.Open();

                // Requête SQL
                string query = "SELECT mat, nom,promotion FROM etudiant ORDER BY promotion ASC";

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
        private void identification_Load(object sender, EventArgs e)
        {
            ChargerCombo1();
            ChargerCombo2();
            ChargerDataGrid();
            combo_fac.SelectedValue = -1;
            choise_fac.SelectedIndex = -1;
        }
        public static bool IsFormOpen(Type formType)
        {
            return false;
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void table_liste_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (table_liste.SelectedRows.Count > 0) // on verifie si la ligne clickee contient des contenues
            {
                var selectedRow = table_liste.SelectedRows[0];   // puis on chargent tout les contenues dans une variable 
                mat_etudiant.Text = selectedRow.Cells[0].Value.ToString(); // on charge l'id du client cible
                name_etudiant.Text = selectedRow.Cells[1].Value.ToString(); // la on passe dans chaque champ la  valeur y relatif
            }
        }

        private void sort_search_Click(object sender, EventArgs e)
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

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // ouvrir la connexion
                connexion.getConnexion().Open();

                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO promotion(promotion) VALUES(@promotion)",
                    connexion.getConnexion()
                );

                cmd.Parameters.AddWithValue("@promotion", faculte.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Cours enregistré avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                faculte.Text="";
            }
            catch (Exception ex){MessageBox.Show("Erreur d'insertion dans la base de donnée d'où : " + ex.Message, "Erreur SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);}
            finally{if (connexion.getConnexion().State == ConnectionState.Open){ connexion.getConnexion().Close();}}
        }

        private void add_Click(object sender, EventArgs e)
        {
            try
            {
                // ouvrir la connexion
                connexion.getConnexion().Open();

                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO etudiant(promotion,mat,nom) VALUES(@promotion,@mat,@nom)",
                    connexion.getConnexion()
                );

                cmd.Parameters.AddWithValue("@promotion", choise_fac.SelectedValue);
                cmd.Parameters.AddWithValue("@mat", mat_etudiant.Text);
                cmd.Parameters.AddWithValue("@nom", name_etudiant.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Etudiant enregistré avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                mat_etudiant.Text = "";
                name_etudiant.Text = "";
                choise_fac.SelectedIndex = -1;
            }
            catch (Exception ex) { MessageBox.Show("Erreur d'enregistrement de l'étudiant dans la base de donnée d'où : " + ex.Message, "Erreur SQL", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            finally { if (connexion.getConnexion().State == ConnectionState.Open) { connexion.getConnexion().Close(); } }
        }

        private void update_Click(object sender, EventArgs e)
        {
            try
            {
                // ouvrir la connexion
                connexion.getConnexion().Open();

                SqlCommand cmd = new SqlCommand(

                    "UPDATE etudiant SET nom = @nom WHERE promotion = @promotion AND mat = @mat",
                    connexion.getConnexion()
                );

                cmd.Parameters.AddWithValue("@nom", name_etudiant.Text);
                cmd.Parameters.AddWithValue("@promotion", choise_fac.SelectedValue);
                cmd.Parameters.AddWithValue("@mat", mat_etudiant.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Les noms de l'étudiant a été mis à jour avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                mat_etudiant.Text = "";
                name_etudiant.Text = "";
                choise_fac.SelectedIndex = -1;
            }
            catch (Exception ex) { MessageBox.Show("Erreur de mise à jour du nom de l'étudiant dans la base de donnée d'où : " + ex.Message, "Erreur SQL", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            finally { if (connexion.getConnexion().State == ConnectionState.Open) { connexion.getConnexion().Close(); } }
        }

        private void delete_Click(object sender, EventArgs e)
        {
            try
            {
                // ouvrir la connexion
                connexion.getConnexion().Open();

                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM etudiant WHERE promotion = @promotion AND mat = @mat",
                    connexion.getConnexion()
                );
                cmd.Parameters.AddWithValue("@promotion", choise_fac.SelectedValue);
                cmd.Parameters.AddWithValue("@mat", mat_etudiant.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("La suppression de l'étudiant a été effectué avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                mat_etudiant.Text = "";
                choise_fac.SelectedIndex = -1;
            }
            catch (Exception ex) { MessageBox.Show("Erreur de supression de l'étudiant dans la base de donnée d'où : " + ex.Message, "Erreur SQL", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            finally { if (connexion.getConnexion().State == ConnectionState.Open) { connexion.getConnexion().Close(); } }
        }

        private void combo_fac_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
