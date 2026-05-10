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

namespace GestionEntreeSortie
{
    public partial class sortie : Form
    {
        public sortie()
        {
            InitializeComponent();
            // 🔹 AJOUTER CETTE LIGNE : Lie l'événement pour le matricule
            combo_mat.SelectedIndexChanged += new EventHandler(combo_mat_SelectedIndexChanged);

            // Garder l'existant
            combo_fac.SelectedIndexChanged += new EventHandler(combo_fac_SelectedIndexChanged);
        }
        connexionDB connexion = new connexionDB();
        public static bool IsFormOpen(Type formType)
        {
            return false;
        }
        private void ChargerComboPromo()
        {
            SqlConnection conn = connexion.getConnexion();
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();

                string query = "SELECT promotion FROM liste_etudiant_entree";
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
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }
        private void ChargerComboMat()
        {
            SqlConnection conn = connexion.getConnexion();
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();

                string query = "SELECT mat FROM liste_etudiant_entree where promotion=@promo";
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
                if (conn.State == ConnectionState.Open) conn.Close();
            }
        }
        private void ChargerNoms()
        {
            SqlConnection conn = connexion.getConnexion();
            {
                try
                {
                    if (conn.State == ConnectionState.Closed) conn.Open();

                    string query = "SELECT noms FROM liste_etudiant_entree WHERE mat=@mat";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@mat", combo_mat.SelectedValue.ToString());

                    // Récupère une seule valeur
                    object result = cmd.ExecuteScalar();

                    if (result != null && result != DBNull.Value)
                    {
                        out_name.Text = result.ToString();
                    }
                    else
                    {
                        out_name.Text = "Aucune donnée";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    if (conn.State == ConnectionState.Open) conn.Close();
                }
            }
        }
        private void ChargerDataGrid()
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

        private void combo_fac_SelectedIndexChanged(object sender, EventArgs e)
        {
            // On vérifie que la valeur n'est pas un DataRowView lors de l'initialisation
            if (combo_fac.SelectedValue != null && !(combo_fac.SelectedValue is DataRowView))
            {
                ChargerComboMat();
            }
        }

        private void combo_mat_SelectedIndexChanged(object sender, EventArgs e)
        {
            // 🔹 On retire .Focused pour tester si cela règle le problème d'affichage
            if (combo_mat.SelectedValue != null && !(combo_mat.SelectedValue is DataRowView))
            {
                ChargerNoms();
            }
        }
        TimeSpan time_in;
        DateTime date_jou;
        string examen_jou = "";
        string jour_cour = "";
        private void RecupererInfosCours()
        {
            using (SqlConnection conn = connexion.getConnexion())
            {
                
                try
                {
                    string query = "SELECT heure_entree,date_jour,examen,jour_cour FROM liste_etudiant_entree where promotion=@promo and mat=@mat";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@promo", combo_fac.SelectedValue ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@mat", combo_mat.SelectedValue ?? DBNull.Value);
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // ON CONSERVE LES VALEURS DANS LES VARIABLES GLOBALES
                            time_in = (TimeSpan)reader["heure_entree"];
                            date_jou = reader["date_jour"] != DBNull.Value ? Convert.ToDateTime(reader["date_jour"]) : DateTime.Now;
                            examen_jou = reader["examen"].ToString();
                            jour_cour = reader["jour_cour"].ToString();

                            // Optionnel : Afficher pour confirmer
                            //search_mat_sort.Text = $"Cours : {examen_jou} | Salle : {jour_cour}";
                        }
                        else
                        {
                            MessageBox.Show("Aucune donnée trouvée.");
                        }
                    }
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
                finally { 
                    conn.Close();
                }
            }
        }

        private void sortie_Load(object sender, EventArgs e)
        {
            ChargerComboPromo();
            ChargerDataGrid();
        }
        private void sort_Click(object sender, EventArgs e)
        {
            //using (SqlConnection conn = connexion.getConnexion())
            //{

                try
                {
                    connexion.getConnexion().Open();
                    SqlCommand cmdRec = new SqlCommand(
                          "SELECT heure_entree,date_jour,examen,jour_cour FROM liste_etudiant_entree where promotion=@promo and mat=@mat",
                           connexion.getConnexion()
                    );
                    cmdRec.Parameters.AddWithValue("@promo", combo_fac.SelectedValue ?? DBNull.Value);
                    cmdRec.Parameters.AddWithValue("@mat", combo_mat.SelectedValue ?? DBNull.Value);
                    //conn.Open();
                    using (SqlDataReader reader = cmdRec.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // ON CONSERVE LES VALEURS DANS LES VARIABLES GLOBALES
                            time_in = (TimeSpan)reader["heure_entree"];
                            date_jou = reader["date_jour"] != DBNull.Value ? Convert.ToDateTime(reader["date_jour"]) : DateTime.Now;
                            examen_jou = reader["examen"].ToString();
                            jour_cour = reader["jour_cour"].ToString();

                            // Optionnel : Afficher pour confirmer
                            //search_mat_sort.Text = $"Cours : {examen_jou} | Salle : {jour_cour}";
                        }
                        else
                        {
                            MessageBox.Show("Aucune donnée trouvée.");
                        }
                    }

                     //🔹 2.INSERTION DANS LA BASE DE DONEES
                    SqlCommand cmdi = new SqlCommand(
                        "INSERT INTO liste_etudiant_sorti(mat, noms, heure_entree, date_jour, examen, jour_cour, promotion, heure_sortie) VALUES(@mat, @noms, @heure_entree, @date_jour, @examen, @jour_cour, @promotion, @heure_sortie)",
                        connexion.getConnexion()
                    );

                    cmdi.Parameters.AddWithValue("@mat", combo_mat.SelectedValue ?? DBNull.Value);
                    cmdi.Parameters.AddWithValue("@noms", out_name.Text);
                    cmdi.Parameters.AddWithValue("@heure_entree", time_in);
                    cmdi.Parameters.AddWithValue("@date_jour", date_jou);
                    cmdi.Parameters.AddWithValue("@examen", examen_jou);
                    cmdi.Parameters.AddWithValue("@jour_cour", jour_cour);
                    cmdi.Parameters.AddWithValue("@promotion", combo_fac.SelectedValue ?? DBNull.Value);
                    cmdi.Parameters.AddWithValue("@heure_sortie", DateTime.Now.ToString("HH:mm:ss"));

                    cmdi.ExecuteNonQuery();
                    MessageBox.Show("L'entrée de l'tudiant en salle d'examen a été enregistrée avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    out_name.Text = "";
                    combo_mat.SelectedIndex = -1;
                }
                catch (Exception ex) { MessageBox.Show("Erreur d'enregistrement de la sortie de l'étudiant en salle d'examendans la base de donnée d'où : " + ex.Message, "Erreur SQL", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                finally { if (connexion.getConnexion().State == ConnectionState.Open) { connexion.getConnexion().Close(); } }
            
        }

        private void sort_update_Click(object sender, EventArgs e)
        {
            try
            {
                connexion.getConnexion().Open();
                SqlCommand cmdRec = new SqlCommand(
                      "SELECT heure_entree,date_jour,examen,jour_cour FROM liste_etudiant_entree where promotion=@promo and mat=@mat",
                       connexion.getConnexion()
                );
                cmdRec.Parameters.AddWithValue("@promo", combo_fac.SelectedValue ?? DBNull.Value);
                cmdRec.Parameters.AddWithValue("@mat", combo_mat.SelectedValue ?? DBNull.Value);
                //conn.Open();
                using (SqlDataReader reader = cmdRec.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        // ON CONSERVE LES VALEURS DANS LES VARIABLES GLOBALES
                        time_in = (TimeSpan)reader["heure_entree"];
                        date_jou = reader["date_jour"] != DBNull.Value ? Convert.ToDateTime(reader["date_jour"]) : DateTime.Now;
                        examen_jou = reader["examen"].ToString();
                        jour_cour = reader["jour_cour"].ToString();

                        // Optionnel : Afficher pour confirmer
                        //search_mat_sort.Text = $"Cours : {examen_jou} | Salle : {jour_cour}";
                    }
                    else
                    {
                        MessageBox.Show("Aucune donnée trouvée.");
                    }
                }

                //🔹 2.MISE A JOUR DANS LA BASE DE DONEES
                SqlCommand cmdi = new SqlCommand(
                    "UPDATE liste_etudiant_sorti SET noms=@noms,heure_entree=@heure_entree,date_jour=@date_jour,examen=@examen,jour_cour=@jour_cour,promotion=@promotion,heure_sortie=@heure_sortie WHERE mat = @mat",
                    connexion.getConnexion()
                );

                cmdi.Parameters.AddWithValue("@mat", search_mat_sort.Text);
                cmdi.Parameters.AddWithValue("@noms", out_name.Text);
                cmdi.Parameters.AddWithValue("@heure_entree", time_in);
                cmdi.Parameters.AddWithValue("@date_jour", date_jou);
                cmdi.Parameters.AddWithValue("@examen", examen_jou);
                cmdi.Parameters.AddWithValue("@jour_cour", jour_cour);
                cmdi.Parameters.AddWithValue("@promotion", combo_fac.SelectedValue ?? DBNull.Value);
                cmdi.Parameters.AddWithValue("@heure_sortie", DateTime.Now.ToString("HH:mm:ss"));

                cmdi.ExecuteNonQuery();
                MessageBox.Show("La mise à jour de la sortie a été effectuée avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                out_name.Text = "";
                combo_mat.SelectedIndex = -1;
                search_mat_sort.Text = "";
            }
            catch (Exception ex) { MessageBox.Show("Erreur d'enregistrement de la mise à jour de la sortie de l'étudiant en salle d'examendans la base de donnée d'où : " + ex.Message, "Erreur SQL", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            finally { if (connexion.getConnexion().State == ConnectionState.Open) { connexion.getConnexion().Close(); } }
        }

        private void sort_delete_Click(object sender, EventArgs e)
        {
            try
            {
                // ouvrir la connexion
                connexion.getConnexion().Open();

                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM liste_etudiant_sorti WHERE promotion = @promotion AND mat = @mat",
                    connexion.getConnexion()
                );
                cmd.Parameters.AddWithValue("@promotion", combo_fac.SelectedValue);
                cmd.Parameters.AddWithValue("@mat", search_mat_sort.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("La suppression de la sorte de l'étudiant en salle d'examen a été effectué avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                search_mat_sort.Text = "";
            }
            catch (Exception ex) { MessageBox.Show("Erreur de supression de la sortie de l'étudiant en salle d'examen dans la base de donnée d'où : " + ex.Message, "Erreur SQL", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            finally { if (connexion.getConnexion().State == ConnectionState.Open) { connexion.getConnexion().Close(); } }
        }

        private void sort_search_Click(object sender, EventArgs e)
        {
            SqlConnection conn = connexion.getConnexion();

            try
            {
                conn.Open();

                // Requête SQL
                string query = "SELECT id,mat,noms,heure_entree,heure_sortie,date_jour,examen,jour_cour,promotion FROM liste_etudiant_sorti where mat=@mat ORDER BY id ASC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@mat", search_mat_sort.Text);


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

        private void viewPromo_Click(object sender, EventArgs e)
        {
            SqlConnection conn = connexion.getConnexion();

            try
            {
                conn.Open();

                // Requête SQL
                string query = "SELECT id,mat,noms,heure_entree,heure_sortie,date_jour,examen,jour_cour,promotion FROM liste_etudiant_sorti where promotion=@promo ORDER BY mat ASC";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@promo", combo_fac.SelectedValue);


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
    }
}
