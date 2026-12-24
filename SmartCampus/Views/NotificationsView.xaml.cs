using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using SmartCampus.Models;
using SmartCampus.Services;

namespace SmartCampus.Views
{
    public partial class NotificationsView : UserControl
    {
        private readonly NotificationService service;

        private List<Notification> notifications =
            new List<Notification>();

        // Demande à MainWindow d'ouvrir la page concernée

        public event Action<string>? PageDemandee;

        // Prévient MainWindow que le compteur a changé

        public event Action? LectureModifiee;

        public NotificationsView()
            : this(new NotificationService())
        {
        }

        public NotificationsView(NotificationService service)
        {
            InitializeComponent();

            this.service = service;

            cmbFiltre.ItemsSource = new string[]
            {
                "Toutes",
                "Non lues",
                "Urgentes",
                "Tâches",
                "Examens",
                "Cours"
            };

            cmbFiltre.SelectedIndex = 0;
        }

        // RECEVOIR LA LISTE A JOUR

        public void Afficher(List<Notification> liste)
        {
            notifications = liste;

            ActualiserListe();
        }

        private void ActualiserListe()
        {
            string filtre =
                cmbFiltre.SelectedItem?.ToString() ?? "Toutes";

            var visibles = notifications
                .Where(n =>
                    filtre == "Toutes" ||
                    (filtre == "Non lues" && !n.EstLue) ||
                    (filtre == "Urgentes" &&
                        n.Niveau == NiveauNotification.Urgent) ||
                    (filtre == "Tâches" && n.Page == "Taches") ||
                    (filtre == "Examens" && n.Page == "Examens") ||
                    (filtre == "Cours" && n.Page == "Emploi"))
                .ToList();

            lstNotifications.ItemsSource = visibles;

            int nonLues = notifications.Count(n => !n.EstLue);

            txtResume.Text = nonLues + " non lue(s) sur " +
                notifications.Count;

            btnToutLire.IsEnabled = nonLues > 0;

            txtVide.Text = notifications.Count == 0
                ? "Aucun rappel pour le moment." +
                  Environment.NewLine +
                  "Ajoutez des tâches, des examens ou des séances" +
                  " pour en recevoir."
                : "Aucune notification dans ce filtre.";

            txtVide.Visibility = visibles.Count == 0
                ? Visibility.Visible
                : Visibility.Collapsed;
        }

        // FILTRER

        private void Filtre_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            ActualiserListe();
        }

        // MARQUER COMME LUE

        private void MarquerLue_Click(
            object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement element &&
                element.DataContext is Notification notification)
            {
                Lire(notification);

                TerminerLecture();
            }
        }

        private void ToutLire_Click(
            object sender, RoutedEventArgs e)
        {
            foreach (Notification notification in notifications)
            {
                Lire(notification);
            }

            TerminerLecture();
        }

        // OUVRIR LA PAGE CONCERNEE

        private void Voir_Click(
            object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement element &&
                element.DataContext is Notification notification)
            {
                Lire(notification);

                TerminerLecture();

                PageDemandee?.Invoke(notification.Page);
            }
        }

        private void Lire(Notification notification)
        {
            service.MarquerCommeLue(notification);

            notification.EstLue = true;
        }

        private void TerminerLecture()
        {
            ActualiserListe();

            LectureModifiee?.Invoke();
        }
    }
}
