using System;
using System.Net.Mail;
using System.Windows;
using Microsoft.Data.SqlClient;
using SmartCampus.Services;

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
                MessageBox.Show("Veuillez remplir tous les champs.");
                return;
            }

            // Vérification de l'adresse email
            if (!MailAddress.TryCreate(email, out var adresse) ||
                adresse.Address != email)
            {
                MessageBox.Show("Adresse e-mail invalide.");
                return;
            }

            // Vérification du mot de passe
            if (password.Length < 15)
            {
                MessageBox.Show(
                    "Le mot de passe doit contenir au moins 15 caractères.");
                return;
            }

            // Vérification de la confirmation
            if (password != confirmation)
            {
                MessageBox.Show(
                    "Les mots de passe ne correspondent pas.");
                return;
            }

            // Inscription dans SQL Server
            try
            {
                bool resultat = AuthService.Inscrire(
                    nom, email, filiere, password);

                if (resultat)
                {
                    MessageBox.Show(
                        "Compte créé avec succès !",
                        "SmartCampus",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    OuvrirLogin();
                }
                else
                {
                    MessageBox.Show(
                        "Cette adresse e-mail est déjà utilisée.");
                }
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "Impossible de communiquer avec SQL Server.");
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message);
            }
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