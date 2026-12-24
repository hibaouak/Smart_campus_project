using System;
using System.Linq;
using System.Net.Mail;
using System.Windows;
using System.Windows.Controls;
using SmartCampus.Models;
using SmartCampus.Services;

namespace SmartCampus.Views
{
    public partial class ProfilView : UserControl
    {
        private readonly Etudiant etudiant;

        private readonly ProfilService service;

        // Prévient MainWindow que le profil a changé

        public event Action? ProfilModifie;

        public ProfilView()
            : this(new Etudiant(), new ProfilService())
        {
        }

        public ProfilView(
            Etudiant etudiant, ProfilService service)
        {
            InitializeComponent();

            this.etudiant = etudiant;

            this.service = service;

            cmbNiveau.ItemsSource = new string[]
            {
                "1ère année",
                "2ème année",
                "3ème année",
                "4ème année",
                "5ème année"
            };

            RemplirFormulaire();

            ActualiserCarte();
        }

        // RESUME ACADEMIQUE

        public void AfficherResume(
            int nombreMatieres,
            int tachesTerminees,
            int nombreTaches,
            int examensNotes,
            string moyenne)
        {
            txtMatieres.Text = nombreMatieres.ToString();

            txtTaches.Text =
                tachesTerminees + " / " + nombreTaches;

            txtExamens.Text = examensNotes.ToString();

            txtMoyenne.Text = moyenne;
        }

        // ENREGISTRER LE PROFIL

        private void Enregistrer_Click(
            object sender, RoutedEventArgs e)
        {
            if (!ValiderChamps())
                return;

            etudiant.NomComplet = txtNom.Text.Trim();

            etudiant.Email = txtEmail.Text.Trim();

            etudiant.Filiere = txtFiliere.Text.Trim();

            etudiant.Niveau =
                cmbNiveau.SelectedItem?.ToString() ?? "";

            etudiant.NumeroEtudiant = txtNumero.Text.Trim();

            etudiant.Telephone = txtTelephone.Text.Trim();

            bool enregistre = service.Enregistrer(etudiant);

            RemplirFormulaire();

            ActualiserCarte();

            ProfilModifie?.Invoke();

            MessageBox.Show(enregistre
                ? "Profil enregistré avec succès !"
                : "Le profil est à jour, mais il n'a pas pu être" +
                  " sauvegardé sur cet ordinateur.");
        }

        // ANNULER LES MODIFICATIONS

        private void Annuler_Click(
            object sender, RoutedEventArgs e)
        {
            RemplirFormulaire();
        }

        private void RemplirFormulaire()
        {
            txtNom.Text = etudiant.NomComplet;

            txtEmail.Text = etudiant.Email;

            txtFiliere.Text = etudiant.Filiere;

            cmbNiveau.SelectedItem =
                etudiant.Niveau == "" ? null : etudiant.Niveau;

            txtNumero.Text = etudiant.NumeroEtudiant;

            txtTelephone.Text = etudiant.Telephone;
        }

        // CARTE DE L'ETUDIANT

        private void ActualiserCarte()
        {
            txtNomCarte.Text = etudiant.NomComplet == ""
                ? "Profil à compléter"
                : etudiant.NomComplet;

            txtInitiales.Text =
                CalculerInitiales(etudiant.NomComplet);

            txtFiliereCarte.Text = string.Join(
                " • ",
                new[] { etudiant.Filiere, etudiant.Niveau }
                    .Where(texte => texte != ""));

            barCompletion.Value = etudiant.TauxCompletion;

            txtCompletion.Text =
                "Profil complété à " +
                etudiant.TauxCompletion + " %";

            var manquants = etudiant.ChampsManquants;

            txtManquants.Text = manquants.Count == 0
                ? "Toutes les informations sont remplies."
                : "À ajouter : " +
                  string.Join(", ", manquants) + ".";
        }

        private static string CalculerInitiales(string nom)
        {
            string[] mots = nom.Split(
                new[] { ' ' },
                StringSplitOptions.RemoveEmptyEntries);

            if (mots.Length == 0)
                return "?";

            string initiales = mots[0].Substring(0, 1);

            if (mots.Length > 1)
                initiales += mots[mots.Length - 1].Substring(0, 1);

            return initiales.ToUpper();
        }

        // VALIDATION DU FORMULAIRE

        private bool ValiderChamps()
        {
            if (string.IsNullOrWhiteSpace(txtNom.Text) ||
                string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtFiliere.Text))
            {
                MessageBox.Show(
                    "Veuillez remplir les champs obligatoires.");

                return false;
            }

            string email = txtEmail.Text.Trim();

            if (!MailAddress.TryCreate(email, out var adresse) ||
                adresse.Address != email)
            {
                MessageBox.Show("Adresse e-mail invalide.");

                return false;
            }

            string telephone = txtTelephone.Text.Trim();

            if (telephone != "" &&
                (telephone.Count(char.IsDigit) < 8 ||
                 !telephone.All(c =>
                     char.IsDigit(c) || "+ .-()".IndexOf(c) >= 0)))
            {
                MessageBox.Show(
                    "Numéro de téléphone invalide." +
                    " Exemple : 06 12 34 56 78.");

                return false;
            }

            return true;
        }
    }
}
