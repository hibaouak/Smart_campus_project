using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using SmartCampus.Models;
using SmartCampus.Services;
using SmartCampus.Views;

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
        private ProfilView? profilView;

        private readonly NotificationsView notificationsView;

        private readonly NotificationService notificationService =
            new NotificationService();

        private readonly ProfilService profilService =
            new ProfilService();

        private readonly Etudiant etudiant;

        private readonly DispatcherTimer minuterie =
            new DispatcherTimer
            {
                Interval = TimeSpan.FromMinutes(1)
            };

        public MainWindow()
        {
            InitializeComponent();

            boutonActif = btnDashboard;

            etudiant = profilService.Charger();

            // Chargement initial des données SQL Server

            if (SessionService.UtilisateurConnecte != null)
            {
                emploiView = new EmploiView(
                    matieresView.Matieres);

                tachesView = new TachesView(
                    matieresView.Matieres);

                examensView = new ExamensView(
                    matieresView.Matieres);

                emploiView.ChargerSeances();

                tachesView.ChargerTaches();

                examensView.ChargerExamens();
            }

            matieresView.EstUtilisee = matiere =>
                Seances.Any(s => s.MatiereId == matiere.Id) ||
                Taches.Any(t => t.MatiereId == matiere.Id) ||
                Examens.Any(e => e.MatiereId == matiere.Id);

            notificationsView =
                new NotificationsView(notificationService);

            notificationsView.PageDemandee += OuvrirPage;

            notificationsView.LectureModifiee +=
                ActualiserNotifications;

            minuterie.Tick +=
                (sender, e) => ActualiserDonnees();

            minuterie.Start();

            Closed += (sender, e) => minuterie.Stop();

            ActualiserDonnees();
        }

        // DONNEES DES INTERFACES

        private IEnumerable<Tache> Taches =>
            tachesView?.Taches ?? Enumerable.Empty<Tache>();

        private IEnumerable<Examen> Examens =>
            examensView?.Examens ?? Enumerable.Empty<Examen>();

        private IEnumerable<Seance> Seances =>
            emploiView?.Seances ?? Enumerable.Empty<Seance>();

        // NAVIGATION

        private void Navigation_Click(
            object sender, RoutedEventArgs e)
        {
            if (sender is Button bouton)
            {
                OuvrirPage(bouton.Tag?.ToString() ?? "");
            }
        }

        private void Raccourci_Click(
            object sender, MouseButtonEventArgs e)
        {
            if (sender is FrameworkElement element)
            {
                OuvrirPage(element.Tag?.ToString() ?? "");
            }
        }

        private void OuvrirPage(string page)
        {
            Button? bouton = MenuPanel.Children
                .OfType<Button>()
                .FirstOrDefault(b => page.Equals(b.Tag));

            if (bouton == null)
                return;

            SynchroniserNomsMatieres();

            boutonActif.Background = Brushes.Transparent;

            bouton.Background = new SolidColorBrush(
                Color.FromRgb(128, 0, 32));

            boutonActif = bouton;

            DashboardPanel.Visibility =
                Visibility.Collapsed;

            MainContent.Visibility =
                Visibility.Visible;

            switch (page)
            {
                // DASHBOARD

                case "Dashboard":

                    txtTitre.Text = "Tableau de bord";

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

                // TACHES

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

                // EXAMENS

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

                    txtTitre.Text = "Notifications";

                    txtSousTitre.Text =
                        "Consultez vos rappels importants.";

                    MainContent.Content = notificationsView;

                    break;

                // PROFIL

                case "Profil":

                    txtTitre.Text = "Mon profil";

                    txtSousTitre.Text =
                        "Gérez vos informations personnelles.";

                    if (profilView == null)
                    {
                        profilView = new ProfilView(
                            etudiant, profilService);

                        profilView.ProfilModifie +=
                            ActualiserNotifications;
                    }

                    profilView.AfficherResume(
                        matieresView.NombreMatieres,
                        Taches.Count(t => t.Statut == "Terminée"),
                        Taches.Count(),
                        examensView?.NombreExamensNotes ?? 0,
                        FormaterMoyenne());

                    MainContent.Content = profilView;

                    break;
            }

            ActualiserNotifications();
        }

        // SYNCHRONISATION DES MATIERES AVEC SQL SERVER

        private void SynchroniserNomsMatieres()
        {
            if (SessionService.UtilisateurConnecte == null)
                return;

            emploiView?.ChargerSeances();

            tachesView?.ChargerTaches();

            examensView?.ChargerExamens();
        }

        // NOTIFICATIONS

        private void ActualiserNotifications()
        {
            List<Notification> notifications =
                notificationService.Generer(
                    Taches,
                    Examens,
                    Seances,
                    DateTime.Now,
                    etudiant);

            notificationsView.Afficher(notifications);

            ActualiserRappels(notifications);

            int nonLues =
                notifications.Count(n => !n.EstLue);

            txtBadge.Text = nonLues.ToString();

            badgeNotifications.Visibility = nonLues > 0
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        // RAPPELS PRIORITAIRES

        private void ActualiserRappels(
            List<Notification> notifications)
        {
            var lignes = notifications

                .Where(n => !n.EstLue)

                .Take(3)

                .Select(n => new LigneDashboard
                {
                    Titre = n.Titre,

                    Detail = n.Message,

                    Echeance = n.Niveau.ToString(),

                    EstUrgent =
                        n.Niveau == NiveauNotification.Urgent
                })

                .ToList();

            AfficherLignes(
                lstRappels,
                txtRappelsVide,
                lignes,
                "Aucun rappel non lu.");
        }

        private void ActualiserDonnees()
        {
            if (boutonActif == btnDashboard)
            {
                ActualiserDashboard();
            }

            ActualiserNotifications();
        }

        // ACTUALISATION DU DASHBOARD

        private void ActualiserDashboard()
        {
            DateTime maintenant = DateTime.Now;

            string? nom =
                SessionService.UtilisateurConnecte?.Nom;

            txtSousTitre.Text =
                (string.IsNullOrWhiteSpace(nom)
                    ? "Bienvenue dans votre espace étudiant"
                    : "Bonjour, " + nom)
                + " • " +
                maintenant.ToString(
                    "dddd d MMMM yyyy",
                    PlanningService.Francais);

            ActualiserStatistiques();

            ActualiserCours(maintenant);

            ActualiserExamens(maintenant);

            ActualiserTachesPrioritaires(maintenant);

            ActualiserAvancement();

            ActualiserMoyennes();
        }

        // STATISTIQUES

        private void ActualiserStatistiques()
        {
            txtNombreMatieres.Text =
                matieresView.NombreMatieres.ToString();

            txtDetailMatieres.Text =
                Seances.Count() + " séance(s) par semaine";

            txtNombreTaches.Text =
                (tachesView?.NombreTachesEnAttente ?? 0)
                .ToString();

            int retards =
                tachesView?.NombreTachesEnRetard ?? 0;

            txtDetailTaches.Text = retards == 0
                ? "Aucun retard"
                : "Dont " + retards + " en retard";

            txtNombreExamens.Text =
                (examensView?.NombreExamensAVenir ?? 0)
                .ToString();

            DateTime limite = DateTime.Today.AddDays(7);

            txtDetailExamens.Text =
                ExamensAVenir()
                    .Count(e => e.DateExamen.Date <= limite)
                + " dans les 7 jours";

            txtMoyenne.Text = FormaterMoyenne();

            txtDetailMoyenne.Text =
                (examensView?.NombreExamensNotes ?? 0)
                + " examen(s) noté(s)";
        }

        // MOYENNE GENERALE

        private string FormaterMoyenne()
        {
            return examensView?.CalculerMoyenne()?.ToString(
                "F2", PlanningService.Francais) ?? "--";
        }

        // COURS A VENIR

        private void ActualiserCours(DateTime maintenant)
        {
            var lignes = Seances

                .Select(s => new
                {
                    Seance = s,

                    Debut = PlanningService.ProchaineOccurrence(
                        s, maintenant)
                })

                .OrderBy(c => c.Debut)

                .Take(4)

                .Select(c => new LigneDashboard
                {
                    Titre = c.Seance.Matiere,

                    Detail =
                        c.Seance.HeureDebut.ToString(@"hh\:mm")
                        + " - " +
                        c.Seance.HeureFin.ToString(@"hh\:mm")
                        + " • Salle " + c.Seance.Salle,

                    Echeance = c.Debut <= maintenant
                        ? "En cours"
                        : PlanningService.FormaterJour(
                            c.Debut, maintenant),

                    EstUrgent =
                        c.Debut.Date == maintenant.Date
                })

                .ToList();

            AfficherLignes(
                lstCours,
                txtCoursVide,
                lignes,
                "Aucune séance dans l'emploi du temps.");
        }

        // EXAMENS A VENIR

        private IEnumerable<Examen> ExamensAVenir()
        {
            return Examens.Where(e =>
                !e.Note.HasValue &&
                e.DateExamen.Date >= DateTime.Today);
        }

        private void ActualiserExamens(DateTime maintenant)
        {
            var lignes = ExamensAVenir()

                .OrderBy(e => e.DateExamen)

                .Take(4)

                .Select(e => new LigneDashboard
                {
                    Titre = e.Matiere,

                    Detail = e.Type + " • Salle " + e.Salle,

                    Echeance = PlanningService.FormaterJour(
                        e.DateExamen, maintenant),

                    EstUrgent =
                        e.DateExamen.Date <=
                        maintenant.Date.AddDays(3)
                })

                .ToList();

            AfficherLignes(
                lstExamens,
                txtExamensVide,
                lignes,
                "Aucun examen à venir.");
        }

        // TACHES PRIORITAIRES

        private void ActualiserTachesPrioritaires(
            DateTime maintenant)
        {
            var lignes = Taches

                .Where(t =>
                    t.Statut != "Terminée" &&
                    (t.Priorite == "Élevée" || t.EstEnRetard))

                .OrderByDescending(t => t.EstEnRetard)

                .ThenBy(t => t.DateLimite)

                .Take(5)

                .Select(t => new LigneDashboard
                {
                    Titre = t.Titre,

                    Detail = t.Matiere + " • " + t.Statut,

                    Echeance = t.EstEnRetard
                        ? "En retard"
                        : PlanningService.FormaterJour(
                            t.DateLimite, maintenant),

                    EstUrgent =
                        t.DateLimite.Date <=
                        maintenant.Date.AddDays(1)
                })

                .ToList();

            AfficherLignes(
                lstTaches,
                txtTachesVide,
                lignes,
                "Aucune tâche prioritaire.");
        }

        // AVANCEMENT DES TACHES

        private void ActualiserAvancement()
        {
            int total = Taches.Count();

            int terminees =
                Taches.Count(t => t.Statut == "Terminée");

            int pourcentage =
                total == 0 ? 0 : terminees * 100 / total;

            barAvancement.Value = pourcentage;

            txtAvancement.Text = total == 0
                ? "Aucune tâche enregistrée."
                : terminees + " tâche(s) terminée(s) sur "
                  + total + " (" + pourcentage + " %)";

            txtDetailAvancement.Text = total == 0
                ? ""
                : Taches.Count(t => t.Statut == "À faire")
                  + " à faire • "
                  + Taches.Count(t => t.Statut == "En cours")
                  + " en cours • "
                  + Taches.Count(t => t.EstEnRetard)
                  + " en retard";
        }

        // MOYENNES PAR MATIERE

        private void ActualiserMoyennes()
        {
            var moyennes =
                (examensView?.CalculerMoyennesParMatiere()
                    ?? new List<MoyenneMatiere>())

                .OrderBy(m => m.Moyenne)

                .ToList();

            lstMoyennes.ItemsSource = moyennes;

            txtMoyennesVide.Visibility = moyennes.Count == 0
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        // AFFICHAGE DES LISTES DU DASHBOARD

        private static void AfficherLignes(
            ItemsControl liste,
            TextBlock messageVide,
            List<LigneDashboard> lignes,
            string message)
        {
            liste.ItemsSource = lignes;

            messageVide.Text = message;

            messageVide.Visibility = lignes.Count == 0
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        // DECONNEXION SECURISEE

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
                SessionService.Fermer();

                LoginView login = new LoginView();

                Application.Current.MainWindow = login;

                login.Show();

                this.Close();
            }
        }
    }
}