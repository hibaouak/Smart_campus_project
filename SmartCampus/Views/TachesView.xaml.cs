using System;
using System.Linq;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using Microsoft.Data.SqlClient;
using SmartCampus.Models;
using SmartCampus.Services;

namespace SmartCampus.Views
{
    public partial class TachesView : UserControl
    {
        private readonly ObservableCollection<Tache> taches
            = new ObservableCollection<Tache>();

        public ObservableCollection<Tache> Taches => taches;

        public int NombreTachesEnAttente =>
            taches.Count(t => t.Statut != "Terminée");

        public int NombreTachesEnRetard =>
            taches.Count(t => t.EstEnRetard);

        public TachesView()
            : this(new ObservableCollection<Matiere>())
        {
        }

        public TachesView(ObservableCollection<Matiere> matieres)
        {
            InitializeComponent();

            cmbMatiere.ItemsSource =
                new ListCollectionView(matieres);

            cmbPriorite.ItemsSource = new string[]
            {
                "Faible",
                "Moyenne",
                "Élevée"
            };

            cmbStatut.ItemsSource = new string[]
            {
                "À faire",
                "En cours",
                "Terminée"
            };

            dgTaches.ItemsSource = taches;

            ViderChamps();

            Loaded += (sender, e) =>
            {
                if (SessionService.UtilisateurConnecte != null)
                {
                    ChargerTaches();
                }
            };
        }

        // CHARGER
        public void ChargerTaches()
        {
            try
            {
                var liste = TacheService.Lister();

                taches.Clear();

                foreach (Tache tache in liste)
                {
                    taches.Add(tache);
                }
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "Impossible de charger les tâches.");
            }
        }

        // AJOUTER
        private void Ajouter_Click(
            object sender, RoutedEventArgs e)
        {
            Tache? tache = LireFormulaire();

            if (tache == null)
                return;

            try
            {
                int? id = TacheService.Ajouter(tache);

                if (id == null)
                {
                    MessageBox.Show("Matière introuvable.");
                    return;
                }

                tache.Id = id.Value;

                taches.Add(tache);

                ViderChamps();

                MessageBox.Show("Tâche ajoutée avec succès !");
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "Erreur lors de l'ajout de la tâche.");
            }
        }

        // MODIFIER
        private void Modifier_Click(
            object sender, RoutedEventArgs e)
        {
            if (dgTaches.SelectedItem is not Tache selection)
            {
                MessageBox.Show("Sélectionnez une tâche.");
                return;
            }

            Tache? nouvelleTache = LireFormulaire();

            if (nouvelleTache == null)
                return;

            nouvelleTache.Id = selection.Id;

            try
            {
                if (TacheService.Modifier(nouvelleTache))
                {
                    int index = taches.IndexOf(selection);

                    taches[index] = nouvelleTache;

                    ViderChamps();

                    MessageBox.Show("Tâche modifiée avec succès !");
                }
                else
                {
                    MessageBox.Show("Tâche ou matière introuvable.");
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
            if (dgTaches.SelectedItem is not Tache selection)
            {
                MessageBox.Show("Sélectionnez une tâche.");
                return;
            }

            MessageBoxResult resultat = MessageBox.Show(
                "Voulez-vous supprimer cette tâche ?",
                "Confirmation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (resultat != MessageBoxResult.Yes)
                return;

            try
            {
                if (TacheService.Supprimer(selection.Id))
                {
                    taches.Remove(selection);

                    ViderChamps();

                    MessageBox.Show("Tâche supprimée avec succès !");
                }
                else
                {
                    MessageBox.Show("Tâche introuvable.");
                }
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "Erreur lors de la suppression.");
            }
        }

        // SELECTIONNER
        private void Tache_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            if (dgTaches.SelectedItem is Tache tache)
            {
                txtTitre.Text = tache.Titre;

                cmbMatiere.SelectedValue = tache.MatiereId;

                txtDescription.Text = tache.Description;

                dpDateLimite.SelectedDate = tache.DateLimite;

                cmbPriorite.SelectedItem = tache.Priorite;

                cmbStatut.SelectedItem = tache.Statut;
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
            dgTaches.SelectedItem = null;

            txtTitre.Clear();

            txtDescription.Clear();

            cmbMatiere.SelectedIndex = -1;

            dpDateLimite.SelectedDate = DateTime.Today;

            cmbPriorite.SelectedItem = "Moyenne";

            cmbStatut.SelectedItem = "À faire";
        }

        // VALIDATION
        private Tache? LireFormulaire()
        {
            if (string.IsNullOrWhiteSpace(txtTitre.Text) ||
                cmbMatiere.SelectedItem is not Matiere matiere ||
                dpDateLimite.SelectedDate == null ||
                cmbPriorite.SelectedItem == null ||
                cmbStatut.SelectedItem == null)
            {
                MessageBox.Show(
                    "Veuillez remplir les champs obligatoires.");

                return null;
            }

            if (txtTitre.Text.Trim().Length > 200)
            {
                MessageBox.Show("Le titre est trop long.");
                return null;
            }

            return new Tache
            {
                Titre = txtTitre.Text.Trim(),

                MatiereId = matiere.Id,

                Matiere = matiere.Nom,

                Description = txtDescription.Text.Trim(),

                DateLimite = dpDateLimite.SelectedDate.Value,

                Priorite = cmbPriorite.SelectedItem.ToString() ?? "",

                Statut = cmbStatut.SelectedItem.ToString() ?? ""
            };
        }
    }
}