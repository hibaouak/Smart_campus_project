
using System.Windows;

namespace SmartCampus.Views
{
    public partial class LoginView : Window
    {
        public LoginView()
        {
            InitializeComponent();
        }

        // Bouton de connexion
        private void Connexion_Click(object sender, RoutedEventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Password;

            // Vérification des champs vides
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show(
                    "Veuillez remplir tous les champs.",
                    "Attention",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // Authentification temporaire
            if (email == "admin" &&
                password == "1234")
            {
                MainWindow dashboard = new MainWindow();

                Application.Current.MainWindow = dashboard;

                dashboard.Show();

                this.Close();
            }
            else
            {
                MessageBox.Show(
                    "Email ou mot de passe incorrect.",
                    "Erreur de connexion",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
        private void Inscription_Click(object sender, RoutedEventArgs e)
        {
            RegisterView register = new RegisterView();

            Application.Current.MainWindow = register;

            register.Show();

            this.Close();
        }
    }
}
