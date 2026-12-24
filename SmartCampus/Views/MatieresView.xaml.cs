
using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using SmartCampus.Models;

namespace SmartCampus.Views
{
    public partial class MatieresView : UserControl
    {
        private readonly ObservableCollection<Matiere> matieres
            = new ObservableCollection<Matiere>();

        private int prochainId = 1;

        public int NombreMatieres => matieres.Count;
        public ObservableCollection<Matiere> Matieres => matieres;

        // Fournie par MainWindow : indique si des séances, des
        // tâches ou des examens dépendent de la matière

        public Func<Matiere, bool>? EstUtilisee { get; set; }

        public MatieresView()
        {
            InitializeComponent();

            dgMatieres.ItemsSource = matieres;
        }

        // AJOUTER UNE MATIERE
        private void Ajouter_Click(object sender, RoutedEventArgs e)
        {
            if (!ValiderChamps())
                return;

            Matiere matiere = new Matiere
            {
                Id = prochainId++,
                Nom = txtNom.Text.Trim(),
                Professeur = txtProfesseur.Text.Trim(),
                Coefficient = int.Parse(txtCoefficient.Text)
            };

            matieres.Add(matiere);

            txtRecherche.Clear();

            ViderChamps();

            MessageBox.Show("Matière ajoutée avec succès !");
        }

        // MODIFIER UNE MATIERE
        private void Modifier_Click(object sender, RoutedEventArgs e)
        {
            Matiere? selection = dgMatieres.SelectedItem as Matiere;

            if (selection == null)
            {
                MessageBox.Show("Sélectionnez une matière.");
                return;
            }

            if (!ValiderChamps())
                return;

            int index = matieres.IndexOf(selection);

            matieres[index] = new Matiere
            {
                Id = selection.Id,
                Nom = txtNom.Text.Trim(),
                Professeur = txtProfesseur.Text.Trim(),
                Coefficient = int.Parse(txtCoefficient.Text)
            };

            txtRecherche.Clear();

            ViderChamps();

            MessageBox.Show("Matière modifiée avec succès !");
        }

        // SUPPRIMER UNE MATIERE
        private void Supprimer_Click(object sender, RoutedEventArgs e)
        {
            Matiere? selection = dgMatieres.SelectedItem as Matiere;

            if (selection == null)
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

            if (resultat == MessageBoxResult.Yes)
            {
                matieres.Remove(selection);

                ViderChamps();

                MessageBox.Show("Matière supprimée avec succès !");
            }
        }

        // SELECTIONNER UNE MATIERE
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

        // RECHERCHER UNE MATIERE
        private void Recherche_TextChanged(
            object sender, TextChangedEventArgs e)
        {
            if (dgMatieres == null ||
                dgMatieres.ItemsSource == null)
                return;

            string recherche = txtRecherche.Text.Trim();

            var vue = CollectionViewSource.GetDefaultView(
                dgMatieres.ItemsSource);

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

        // VIDER LES CHAMPS
        private void Vider_Click(object sender, RoutedEventArgs e)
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

        // VALIDATION DU FORMULAIRE
        private bool ValiderChamps()
        {
            if (string.IsNullOrWhiteSpace(txtNom.Text) ||
                string.IsNullOrWhiteSpace(txtProfesseur.Text) ||
                string.IsNullOrWhiteSpace(txtCoefficient.Text))
            {
                MessageBox.Show("Veuillez remplir tous les champs.");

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
