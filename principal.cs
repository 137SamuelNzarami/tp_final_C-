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
    public partial class principal : Form
    {
        public principal()
        {
            InitializeComponent();
        }

        private void pannel_Paint(object sender, PaintEventArgs e)
        {
            
        }

        // Variable qui garde la référence du formulaire actuellement affiché
        // dans le panneau central
        private Form activeForm = null;

        // Méthode qui permet d'afficher un formulaire enfant
        // dans le panneau central (pnlCentraleFrmmain)
        private void callMultiForm(Form chilForm)
        {
            // Si un formulaire est déjà ouvert dans le panneau,
            // on le ferme avant d'en afficher un autre
            if (activeForm != null)
                activeForm.Close();

            // Le nouveau formulaire devient le formulaire actif
            activeForm = chilForm;

            // Indique que le formulaire ne sera pas affiché
            // comme une fenêtre indépendante
            chilForm.TopLevel = false;

            // Suppression de la bordure du formulaire
            // pour qu'il s'intègre dans le panneau
            chilForm.FormBorderStyle = FormBorderStyle.None;

            // Le formulaire occupe tout l'espace du panneau central
            chilForm.Dock = DockStyle.Fill;

            // Ajout du formulaire dans le panneau central
            pannel.Controls.Add(chilForm);

            // Stockage du formulaire dans la propriété Tag du panneau
            pannel.Tag = chilForm;

            // Le formulaire est placé au premier plan
            chilForm.BringToFront();

            // Affichage du formulaire
            chilForm.Show();
        }

        // Méthode appelée lorsqu'on veut afficher le formulaire des clients
        private void call_accueil()
        {
            // Cette méthode permet d'afficher le formulaire "frmClients"
            // une seule fois (éviter les doublons)
            try
            {
                // Vérifie si le formulaire frmClients n'est pas déjà ouvert
                if (!Accueil.IsFormOpen(typeof(Accueil)))
                {   // Si le formulaire n'est pas ouvert,
                    // on l'affiche dans le panneau central
                    callMultiForm(new Accueil());
                }
                else{
                    // Si le formulaire est déjà ouvert,
                    // on ne fait rien
                }
            }
            catch{
                // Capture silencieuse des erreurs
                // (non recommandée en production)
            }
        }

        private void call_cour()
        {
            try{
                if (!cours.IsFormOpen(typeof(cours)))
                {callMultiForm(new cours());}
                else {}
            }
            catch { }
        }

        private void call_entree()
        {
            try{
                if (!entree.IsFormOpen(typeof(entree)))
                {callMultiForm(new entree());}
                else{}
                }
            catch {}
        }
        private void call_sortie()
        {
            try
            {
                if (!sortie.IsFormOpen(typeof(sortie)))
                {callMultiForm(new sortie());}
                else{}
            }
            catch { }
        }
        private void call_view()
        {
            try
            {
                if (!View.IsFormOpen(typeof(View)))
                { callMultiForm(new View()); }
                else { }
            }
            catch { }
        }

        private void call_identification()
        {
            try
            {
                if (!identification.IsFormOpen(typeof(identification)))
                { callMultiForm(new identification()); }
                else { }
            }
            catch { }
        }

        // la creation de la varaible de connexion
        SqlConnection connexion = new SqlConnection();
        private void Form1_Load(object sender, EventArgs e)
        {
            //la connexion a la base de donnees
            try
            {
                connexion = new SqlConnection(@"Data Source=.; Initial Catalog=gestion_in_out; Integrated Security=True;");
                connexion.Open();
                //MessageBox.Show("Connexion a la base de donnees reussie !");
            }
            catch (Exception ex)
            {
                MessageBox.Show("L'erreur survenue est : " + ex.Message);
            }
        }

        private void accueilToolStripMenuItem_Click(object sender, EventArgs e)
        {
            call_accueil();
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            call_cour();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            call_entree();
        }

        private void coursToolStripMenuItem_Click(object sender, EventArgs e)
        {
            call_sortie();
        }

        private void entreesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            call_view();
        }

        private void principal_Load(object sender, EventArgs e)
        {

        }

        private void identificationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            call_identification();
        }
    }
}
