using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using Microsoft.Data.SqlClient;
using SmartCampus.Models;
using SmartCampus.Services;

namespace SmartCampus.Views
{
    public partial class MatieresView : UserControl
    {
        private readonly ObservableCollection<Matiere> matieres
            = new ObservableCollection<Matiere>();

        private ListCollectionView? vue;

        public ObservableCollection<Matiere> Matieres => matieres;

        public int NombreMatieres => matieres.Count;

        // Fournie par MainWindow : indique si des séances, des
        // tâches ou des examens dépendent de la matière

        public Func<Matiere, bool>? EstUtilisee { get; set; }

        public MatieresView()
        {
            InitializeComponent();

            vue = new ListCollectionView(matieres);

            dgMatieres.ItemsSource = vue;

            if (SessionService.UtilisateurConnecte != null)
            {
                ChargerMatieres();
            }
        }

        // CHARGER LES MATIERES DEPUIS SQL SERVER

        private void ChargerMatieres()
        {
            try
            {
                var liste = MatiereService.Lister();

                matieres.Clear();

                foreach (Matiere matiere in liste)
                {
                    matieres.Add(matiere);
                }
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "Impossible de charger les matières.");
            }
        }

        // AJOUTER

        private void Ajouter_Click(object sender, RoutedEventArgs e)
        {
            if (!ValiderChamps())
                return;

            Matiere matiere = new Matiere
            {
                Nom = txtNom.Text.Trim(),
                Professeur = txtProfesseur.Text.Trim(),
                Coefficient = int.Parse(txtCoefficient.Text)
            };

            try
            {
                matiere.Id = MatiereService.Ajouter(matiere);

                matieres.Add(matiere);

                txtRecherche.Clear();

                ViderChamps();

                MessageBox.Show("Matière ajoutée avec succès !");
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "Erreur lors de l'ajout de la matière.");
            }
        }

        // MODIFIER

        private void Modifier_Click(object sender, RoutedEventArgs e)
        {
            if (dgMatieres.SelectedItem is not Matiere selection)
            {
                MessageBox.Show("Sélectionnez une matière.");
                return;
            }

            if (!ValiderChamps())
                return;

            Matiere nouvelleMatiere = new Matiere
            {
                Id = selection.Id,
                Nom = txtNom.Text.Trim(),
                Professeur = txtProfesseur.Text.Trim(),
                Coefficient = int.Parse(txtCoefficient.Text)
            };

            try
            {
                if (MatiereService.Modifier(nouvelleMatiere))
                {
                    int index = matieres.IndexOf(selection);

                    matieres[index] = nouvelleMatiere;

                    txtRecherche.Clear();

                    ViderChamps();

                    MessageBox.Show("Matière modifiée avec succès !");
                }
                else
                {
                    MessageBox.Show("Matière introuvable.");
                }
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "Erreur lors de la modification.");
            }
        }

        // SUPPRIMER

        private void Supprimer_Click(object sender, RoutedEventArgs e)
        {
            if (dgMatieres.SelectedItem is not Matiere selection)
            {
                MessageBox.Show("Sélectionnez une matière.");
                return;
            }

            if (EstUtilisee?.Invoke(selection) == true)
            {
                MessageBox.Show(
                    "Cette matière est utilisée par des séances," +
                    " des tâches ou des examens." +
                    " Supprimez-les d'abord.");

                return;
            }

            MessageBoxResult resultat = MessageBox.Show(
                "Voulez-vous supprimer cette matière ?",
                "Confirmation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (resultat != MessageBoxResult.Yes)
                return;

            try
            {
                if (MatiereService.Supprimer(selection.Id))
                {
                    matieres.Remove(selection);

                    ViderChamps();

                    MessageBox.Show("Matière supprimée avec succès !");
                }
                else
                {
                    MessageBox.Show("Matière introuvable.");
                }
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show(
                    "Impossible de supprimer cette matière : " +
                    "elle est associée à des séances, tâches ou examens.");
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "Erreur lors de la suppression.");
            }
        }

        // SELECTIONNER

        private void Matiere_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            if (dgMatieres.SelectedItem is Matiere matiere)
            {
                txtNom.Text = matiere.Nom;

                txtProfesseur.Text = matiere.Professeur;

                txtCoefficient.Text =
                    matiere.Coefficient.ToString();
            }
        }

        // RECHERCHER

        private void Recherche_TextChanged(
            object sender, TextChangedEventArgs e)
        {
            if (vue == null)
                return;

            string recherche = txtRecherche.Text.Trim();

            vue.Filter = element =>
            {
                if (element is Matiere matiere)
                {
                    return matiere.Nom.Contains(
                        recherche,
                        StringComparison.OrdinalIgnoreCase)

                        || matiere.Professeur.Contains(
                        recherche,
                        StringComparison.OrdinalIgnoreCase);
                }

                return false;
            };
        }

        // VIDER

        private void Vider_Click(
            object sender, RoutedEventArgs e)
        {
            ViderChamps();
        }

        private void ViderChamps()
        {
            dgMatieres.SelectedItem = null;

            txtNom.Clear();

            txtProfesseur.Clear();

            txtCoefficient.Clear();

            txtNom.Focus();
        }

        // VALIDATION

        private bool ValiderChamps()
        {
            if (string.IsNullOrWhiteSpace(txtNom.Text) ||
                string.IsNullOrWhiteSpace(txtProfesseur.Text) ||
                string.IsNullOrWhiteSpace(txtCoefficient.Text))
            {
                MessageBox.Show("Veuillez remplir tous les champs.");

                return false;
            }

            if (txtNom.Text.Trim().Length > 150 ||
                txtProfesseur.Text.Trim().Length > 100)
            {
                MessageBox.Show("Les informations sont trop longues.");

                return false;
            }

            if (!int.TryParse(txtCoefficient.Text,
                out int coefficient) || coefficient <= 0)
            {
                MessageBox.Show(
                    "Le coefficient doit être un entier positif.");

                return false;
            }

            return true;
        }
    }
}