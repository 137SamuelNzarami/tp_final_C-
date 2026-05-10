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
    public partial class cours : Form
    {
        public cours()
        {
            InitializeComponent();
        }

        private void cours_Load(object sender, EventArgs e)
        {

        }
        public static bool IsFormOpen(Type formType)
        {
            return false;
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        connexionDB connexion = new connexionDB();
        private void add_course_Click(object sender, EventArgs e)
        {

            try {
                // ouvrir la connexion
                connexion.getConnexion().Open();

                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO cour(jour, date_jour, examen) VALUES(@jour, @date, @examen)",
                    connexion.getConnexion()
                );

                cmd.Parameters.AddWithValue("@jour", day.Text);
                cmd.Parameters.AddWithValue("@date", dateDay.Value); // si DateTimePicker
                cmd.Parameters.AddWithValue("@examen", text_epreuve.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Cours enregistré avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ViderChamps();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur d'insertion dans la base de donnée d'où : " + ex.Message, "Erreur SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // 5. TOUJOURS FERMER LA CONNEXION ICI
                // Le bloc finally s'exécute quoi qu'il arrive (succès ou erreur)
                if (connexion.getConnexion().State == ConnectionState.Open)
                {
                    connexion.getConnexion().Close();
                }
            }


        }
        // Méthode pour vider les contrôles de l'interface
        private void ViderChamps()
        {
            day.Text = "";              // Vide le champ jour
            text_epreuve.Clear();       // Vide le champ examen
            dateDay.Value = DateTime.Now; // Remet la date à aujourd'hui

            // Replace le curseur sur le premier champ pour gagner du temps
            day.Focus();
        }

        private void test_name_TextChanged(object sender, EventArgs e)
        {

        }

        private void faculte_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void promotion_TextChanged(object sender, EventArgs e)
        {

        }

        private void dateDay_ValueChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void day_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}
