using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestionEntreeSortie
{
    internal class connexionDB
    {
        private SqlConnection conn;
        public connexionDB()
        {
            // lachaine de connexion a la base de donnees
            //conn = new SqlConnection(@"Data Source=.; Initial Catalog=gestion_in_out; Integrated Security=True;"); ;
            // Utilisation de Trusted_Connection pour plus de clarté avec l'authentification Windows
            string connectionString = @"Data Source=DESKTOP-MHKPMVN\SQLEXPRESS;Initial Catalog=gestion_in_out;Integrated Security = false; Trusted_Connection=True;TrustServerCertificate=True;";
            conn = new SqlConnection(connectionString);

        }

         //🔥 méthode pour récupérer la connexion
        public SqlConnection getConnexion()
        {
            return conn;
        }


        public SqlConnection GetConnexion()
        {
            if (conn.State != ConnectionState.Open)
                conn.Open();

            return conn;
        }

        public void FermerConnexion()
        {
            if (conn.State != ConnectionState.Closed)
                conn.Close();
        }

        public void ExecuterCommande(string requete, string messageSucces)
        {
            try
            {
                if (conn.State != ConnectionState.Open)
                    conn.Open();

                SqlCommand cmd = new SqlCommand(requete, conn);
                cmd.CommandType = CommandType.Text;

                int lignesAffectees = cmd.ExecuteNonQuery();

                if (lignesAffectees > 0)
                {
                    MessageBox.Show(
                        messageSucces,
                        "Succès",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
            catch
            {
                MessageBox.Show(
                    "Erreur lors de l'exécution de la commande",
                    "Erreur",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                if (conn.State != ConnectionState.Closed)
                    conn.Close();
            }
        }
    }
}
