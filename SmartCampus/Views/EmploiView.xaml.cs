
using System;
using System.Linq;
using System.Globalization;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using SmartCampus.Models;

namespace SmartCampus.Views
{
    public partial class EmploiView : UserControl
    {
        private readonly ObservableCollection<Seance> seances
            = new ObservableCollection<Seance>();

        private int prochainId = 1;

        public ObservableCollection<Seance> Seances => seances;

        public EmploiView()
            : this(new ObservableCollection<Matiere>())
        {
        }

        public EmploiView(ObservableCollection<Matiere> matieres)
        {
            InitializeComponent();

            // Vue séparée : la recherche de la page Matières
            // ne doit pas filtrer cette liste.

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
        }

        // RAFRAICHIR LE TABLEAU

        public void ActualiserListe()
        {
            dgSeances.Items.Refresh();
        }

        // AJOUTER UNE SEANCE

        private void Ajouter_Click(object sender, RoutedEventArgs e)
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

            seance.Id = prochainId++;

            seances.Add(seance);

            ViderChamps();

            MessageBox.Show("Séance ajoutée avec succès !");
        }

        // MODIFIER UNE SEANCE

        private void Modifier_Click(object sender, RoutedEventArgs e)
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
                MessageBox.Show(
                    "Cet horaire est déjà occupé.");

                return;
            }

            int index = seances.IndexOf(selection);

            seances[index] = nouvelleSeance;

            ViderChamps();

            MessageBox.Show("Séance modifiée avec succès !");
        }

        // SUPPRIMER UNE SEANCE

        private void Supprimer_Click(object sender, RoutedEventArgs e)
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

            if (resultat == MessageBoxResult.Yes)
            {
                seances.Remove(selection);

                ViderChamps();

                MessageBox.Show("Séance supprimée avec succès !");
            }
        }

        // SELECTIONNER UNE SEANCE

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

        // VIDER LE FORMULAIRE

        private void Vider_Click(object sender, RoutedEventArgs e)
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

            if (fin <= debut)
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

        // DETECTION DES CONFLITS D'HORAIRES

        private bool ExisteConflit(
            Seance nouvelleSeance,
            int idIgnore = 0)
        {
            return seances.Any(s =>
                s.Id != idIgnore &&

                s.Jour == nouvelleSeance.Jour &&

                nouvelleSeance.HeureDebut < s.HeureFin &&

                nouvelleSeance.HeureFin > s.HeureDebut
            );
        }
    }
}
