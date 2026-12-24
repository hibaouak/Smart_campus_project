
using System;
using System.Net.Mail;
using System.Windows;

namespace SmartCampus.Views
{
    public partial class RegisterView : Window
    {
        public RegisterView()
        {
            InitializeComponent();
        }

        private void Inscription_Click(object sender, RoutedEventArgs e)
        {
            string nom = txtNom.Text.Trim();
            string email = txtEmail.Text.Trim();
            string filiere = txtFiliere.Text.Trim();
            string password = txtPassword.Password;
            string confirmation = txtConfirmPassword.Password;

            // Vérification des champs vides
            if (string.IsNullOrWhiteSpace(nom) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(filiere) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmation))
            {
                MessageBox.Show(
                    "Veuillez remplir tous les champs.",
                    "Attention",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // Vérification de l'adresse email
            if (!MailAddress.TryCreate(email, out var adresse) ||
                adresse.Address != email)
            {
                MessageBox.Show(
                    "Adresse e-mail invalide.",
                    "Attention",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // Vérification de la longueur du mot de passe
            if (password.Length < 6)
            {
                MessageBox.Show(
                    "Le mot de passe doit contenir au moins 6 caractères.");

                return;
            }

            // Vérification de la confirmation
            if (password != confirmation)
            {
                MessageBox.Show(
                    "Les mots de passe ne correspondent pas.");

                return;
            }

            // Inscription temporaire
            MessageBox.Show(
                "Formulaire validé ! L'enregistrement du compte sera disponible après la connexion à SQL Server.",
                "SmartCampus",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            OuvrirLogin();
        }

        private void Retour_Click(object sender, RoutedEventArgs e)
        {
            OuvrirLogin();
        }

        private void OuvrirLogin()
        {
            LoginView login = new LoginView();

            Application.Current.MainWindow = login;

            login.Show();

            this.Close();
        }
    }
}
