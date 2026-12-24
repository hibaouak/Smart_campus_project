using System.Windows;
using Microsoft.Data.SqlClient;
using SmartCampus.Models;
using SmartCampus.Services;

namespace SmartCampus.Views
{
    public partial class LoginView : Window
    {
        public LoginView()
        {
            InitializeComponent();
        }

        private void Connexion_Click(
            object sender, RoutedEventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Password;

            // Vérification des champs vides
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Veuillez remplir tous les champs.");

                return;
            }

            try
            {
                Utilisateur? utilisateur =
                    AuthService.Connecter(email, password);

                if (utilisateur == null)
                {
                    MessageBox.Show(
                        "Email ou mot de passe incorrect.");

                    return;
                }

                // Ouvrir la session
                SessionService.Ouvrir(utilisateur);

                // Ouvrir le Dashboard
                MainWindow dashboard = new MainWindow();

                Application.Current.MainWindow = dashboard;

                dashboard.Show();

                this.Close();
            }
            catch (SqlException)
            {
                SessionService.Fermer();

                MessageBox.Show(
                    "Impossible de communiquer avec SQL Server.");
            }
        }

        private void Inscription_Click(
            object sender, RoutedEventArgs e)
        {
            RegisterView register = new RegisterView();

            Application.Current.MainWindow = register;

            register.Show();

            this.Close();
        }
    }
}