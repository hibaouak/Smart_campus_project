using System;
using System.Linq;
using System.Globalization;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using Microsoft.Data.SqlClient;
using SmartCampus.Models;
using SmartCampus.Services;

namespace SmartCampus.Views
{
    public partial class EmploiView : UserControl
    {
        private readonly ObservableCollection<Seance> seances
            = new ObservableCollection<Seance>();

        public ObservableCollection<Seance> Seances => seances;

        public EmploiView()
            : this(new ObservableCollection<Matiere>())
        {
        }

        public EmploiView(ObservableCollection<Matiere> matieres)
        {
            InitializeComponent();

            cmbMatiere.ItemsSource =
                new ListCollectionView(matieres);

            cmbJour.ItemsSource = new string[]
            {
                "Lundi",
                "Mardi",
                "Mercredi",
                "Jeudi",
                "Vendredi",
                "Samedi",
                "Dimanche"
            };

            dgSeances.ItemsSource = seances;

            Loaded += (sender, e) =>
            {
                if (SessionService.UtilisateurConnecte != null)
                {
                    ChargerSeances();
                }
            };
        }

        // CHARGER LES SEANCES

        public void ChargerSeances()
        {
            try
            {
                var liste = SeanceService.Lister();

                seances.Clear();

                foreach (Seance seance in liste)
                {
                    seances.Add(seance);
                }
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "Impossible de charger les séances.");
            }
        }

        // AJOUTER

        private void Ajouter_Click(
            object sender, RoutedEventArgs e)
        {
            Seance? seance = LireFormulaire();

            if (seance == null)
                return;

            if (ExisteConflit(seance))
            {
                MessageBox.Show(
                    "Une autre séance existe déjà à cet horaire.");

                return;
            }

            try
            {
                int? id = SeanceService.Ajouter(seance);

                if (id == null)
                {
                    MessageBox.Show("Matière indisponible.");
                    return;
                }

                seance.Id = id.Value;

                seances.Add(seance);

                ViderChamps();

                MessageBox.Show("Séance ajoutée avec succès !");
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "Erreur lors de l'ajout de la séance.");
            }
        }

        // MODIFIER

        private void Modifier_Click(
            object sender, RoutedEventArgs e)
        {
            if (dgSeances.SelectedItem is not Seance selection)
            {
                MessageBox.Show("Sélectionnez une séance.");
                return;
            }

            Seance? nouvelleSeance = LireFormulaire();

            if (nouvelleSeance == null)
                return;

            nouvelleSeance.Id = selection.Id;

            if (ExisteConflit(nouvelleSeance, selection.Id))
            {
                MessageBox.Show("Cet horaire est déjà occupé.");
                return;
            }

            try
            {
                if (SeanceService.Modifier(nouvelleSeance))
                {
                    int index = seances.IndexOf(selection);

                    seances[index] = nouvelleSeance;

                    ViderChamps();

                    MessageBox.Show("Séance modifiée avec succès !");
                }
                else
                {
                    MessageBox.Show("Séance ou matière introuvable.");
                }
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "Erreur lors de la modification.");
            }
        }

        // SUPPRIMER

        private void Supprimer_Click(
            object sender, RoutedEventArgs e)
        {
            if (dgSeances.SelectedItem is not Seance selection)
            {
                MessageBox.Show("Sélectionnez une séance.");
                return;
            }

            MessageBoxResult resultat = MessageBox.Show(
                "Voulez-vous supprimer cette séance ?",
                "Confirmation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (resultat != MessageBoxResult.Yes)
                return;

            try
            {
                if (SeanceService.Supprimer(selection.Id))
                {
                    seances.Remove(selection);

                    ViderChamps();

                    MessageBox.Show("Séance supprimée avec succès !");
                }
                else
                {
                    MessageBox.Show("Séance introuvable.");
                }
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "Erreur lors de la suppression.");
            }
        }

        // SELECTIONNER

        private void Seance_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            if (dgSeances.SelectedItem is Seance seance)
            {
                cmbMatiere.SelectedValue = seance.MatiereId;

                cmbJour.SelectedItem = seance.Jour;

                txtHeureDebut.Text =
                    seance.HeureDebut.ToString(@"hh\:mm");

                txtHeureFin.Text =
                    seance.HeureFin.ToString(@"hh\:mm");

                txtSalle.Text = seance.Salle;
            }
        }

        // VIDER

        private void Vider_Click(
            object sender, RoutedEventArgs e)
        {
            ViderChamps();
        }

        private void ViderChamps()
        {
            dgSeances.SelectedItem = null;

            cmbMatiere.SelectedIndex = -1;

            cmbJour.SelectedIndex = -1;

            txtHeureDebut.Clear();

            txtHeureFin.Clear();

            txtSalle.Clear();
        }

        // VALIDATION DU FORMULAIRE

        private Seance? LireFormulaire()
        {
            if (cmbMatiere.SelectedItem is not Matiere matiere ||
                cmbJour.SelectedItem == null ||
                string.IsNullOrWhiteSpace(txtHeureDebut.Text) ||
                string.IsNullOrWhiteSpace(txtHeureFin.Text) ||
                string.IsNullOrWhiteSpace(txtSalle.Text))
            {
                MessageBox.Show("Veuillez remplir tous les champs.");
                return null;
            }

            if (txtSalle.Text.Trim().Length > 50)
            {
                MessageBox.Show("Le nom de la salle est trop long.");
                return null;
            }

            if (!TimeSpan.TryParseExact(
                    txtHeureDebut.Text.Trim(),
                    @"hh\:mm",
                    CultureInfo.InvariantCulture,
                    out TimeSpan debut) ||

                !TimeSpan.TryParseExact(
                    txtHeureFin.Text.Trim(),
                    @"hh\:mm",
                    CultureInfo.InvariantCulture,
                    out TimeSpan fin))
            {
                MessageBox.Show(
                    "Utilisez le format HH:mm. Exemple : 08:30.");

                return null;
            }

            if (debut < TimeSpan.Zero ||
                fin >= TimeSpan.FromDays(1) ||
                fin <= debut)
            {
                MessageBox.Show(
                    "L'heure de fin doit être supérieure à l'heure de début.");

                return null;
            }

            return new Seance
            {
                MatiereId = matiere.Id,

                Matiere = matiere.Nom,

                Jour = cmbJour.SelectedItem.ToString() ?? "",

                HeureDebut = debut,

                HeureFin = fin,

                Salle = txtSalle.Text.Trim()
            };
        }

        // DETECTION DES CONFLITS HORAIRES

        private bool ExisteConflit(
            Seance nouvelleSeance,
            int idIgnore = 0)
        {
            return seances.Any(s =>
                s.Id != idIgnore &&
                s.Jour == nouvelleSeance.Jour &&
                nouvelleSeance.HeureDebut < s.HeureFin &&
                nouvelleSeance.HeureFin > s.HeureDebut);
        }
    }
}