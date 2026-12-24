using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using SmartCampus.Views;
using SmartCampus.Services;

namespace SmartCampus
{
    public partial class MainWindow : Window
    {
        private Button boutonActif;

        private readonly MatieresView matieresView =
            new MatieresView();

        private EmploiView? emploiView;
        private TachesView? tachesView;
        private ExamensView? examensView;

        public MainWindow()
        {
            InitializeComponent();

            boutonActif = btnDashboard;

            ActualiserDashboard();
        }

        // NAVIGATION ENTRE LES INTERFACES

        private void Navigation_Click(
            object sender, RoutedEventArgs e)
        {
            if (sender is not Button bouton)
                return;

            string page = bouton.Tag?.ToString() ?? "";

            boutonActif.Background = Brushes.Transparent;

            bouton.Background = new SolidColorBrush(
                Color.FromRgb(128, 0, 32));

            boutonActif = bouton;

            DashboardPanel.Visibility = Visibility.Collapsed;

            MainContent.Visibility = Visibility.Visible;

            switch (page)
            {
                // DASHBOARD

                case "Dashboard":

                    txtTitre.Text = "Tableau de bord";

                    txtSousTitre.Text =
                        "Bienvenue dans votre espace étudiant.";

                    ActualiserDashboard();

                    DashboardPanel.Visibility =
                        Visibility.Visible;

                    MainContent.Visibility =
                        Visibility.Collapsed;

                    break;

                // MATIERES

                case "Matieres":

                    txtTitre.Text = "Gestion des matières";

                    txtSousTitre.Text =
                        "Consultez et gérez vos matières.";

                    MainContent.Content = matieresView;

                    break;

                // EMPLOI DU TEMPS

                case "Emploi":

                    txtTitre.Text = "Emploi du temps";

                    txtSousTitre.Text =
                        "Organisez vos séances de cours.";

                    if (emploiView == null)
                    {
                        emploiView = new EmploiView(
                            matieresView.Matieres);
                    }

                    MainContent.Content = emploiView;

                    break;

                // TACHES ET PROJETS

                case "Taches":

                    txtTitre.Text = "Tâches et projets";

                    txtSousTitre.Text =
                        "Organisez vos devoirs et vos projets.";

                    if (tachesView == null)
                    {
                        tachesView = new TachesView(
                            matieresView.Matieres);
                    }

                    MainContent.Content = tachesView;

                    break;

                // EXAMENS ET NOTES

                case "Examens":

                    txtTitre.Text = "Examens et notes";

                    txtSousTitre.Text =
                        "Suivez vos examens et vos résultats.";

                    if (examensView == null)
                    {
                        examensView = new ExamensView(
                            matieresView.Matieres);
                    }

                    examensView.ActualiserStatistiques();

                    MainContent.Content = examensView;

                    break;

                // NOTIFICATIONS

                case "Notifications":

                    AfficherPage(
                        "Notifications",
                        "Consultez vos rappels importants.");

                    break;

                // PROFIL

                case "Profil":

                    AfficherPage(
                        "Mon profil",
                        "Gérez vos informations personnelles.");

                    break;
            }
        }

        // ACTUALISATION DES STATISTIQUES

        private void ActualiserDashboard()
        {
            txtNombreMatieres.Text =
                matieresView.NombreMatieres.ToString();

            txtNombreTaches.Text =
                (tachesView?.NombreTachesEnAttente ?? 0)
                .ToString();

            txtNombreExamens.Text =
                (examensView?.NombreExamensAVenir ?? 0)
                .ToString();

            ActualiserTachesPrioritaires();
        }

        // TACHES PRIORITAIRES

        private void ActualiserTachesPrioritaires()
        {
            if (tachesView == null)
            {
                txtTachesPrioritaires.Text =
                    "Aucune tâche prioritaire.";

                return;
            }

            var tachesPrioritaires = tachesView.Taches

                .Where(t =>
                    t.Statut != "Terminée" &&
                    (t.Priorite == "Élevée" || t.EstEnRetard))

                .OrderByDescending(t => t.EstEnRetard)

                .ThenBy(t => t.DateLimite)

                .Take(5)

                .ToList();

            if (tachesPrioritaires.Count == 0)
            {
                txtTachesPrioritaires.Text =
                    "Aucune tâche prioritaire.";

                return;
            }

            txtTachesPrioritaires.Text = string.Join(
                Environment.NewLine + Environment.NewLine,

                tachesPrioritaires.Select(t =>
                    "• " + t.Titre +
                    " - " + t.DateLimite.ToString("dd/MM/yyyy") +
                    (t.EstEnRetard ? " (En retard)" : "")
                )
            );
        }

        // AFFICHAGE DES INTERFACES NON DEVELOPPEES

        private void AfficherPage(
            string titre, string sousTitre)
        {
            txtTitre.Text = titre;

            txtSousTitre.Text = sousTitre;

            MainContent.Content = new TextBlock
            {
                Text = "Interface en cours de développement.",

                FontSize = 18,

                Foreground = Brushes.Gray,

                HorizontalAlignment =
                    HorizontalAlignment.Center,

                VerticalAlignment =
                    VerticalAlignment.Center
            };
        }

        // DECONNEXION

        private void Deconnexion_Click(
            object sender, RoutedEventArgs e)
        {
            MessageBoxResult resultat = MessageBox.Show(
                "Voulez-vous vraiment vous déconnecter ?",
                "Déconnexion",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (resultat == MessageBoxResult.Yes)
            {
                // Fermer la session utilisateur
                SessionService.Fermer();

                // Retourner à la page de connexion
                LoginView login = new LoginView();

                Application.Current.MainWindow = login;

                login.Show();

                this.Close();
            }
        }
    }
}