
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
    public partial class ExamensView : UserControl
    {
        private readonly ObservableCollection<Examen> examens
            = new ObservableCollection<Examen>();

        private readonly ObservableCollection<Matiere> matieres;

        private int prochainId = 1;

        public ObservableCollection<Examen> Examens => examens;

        public int NombreExamensAVenir =>
            examens.Count(e =>
                e.DateExamen.Date >= DateTime.Today &&
                !e.Note.HasValue);

        public int NombreExamensNotes =>
            examens.Count(e => e.Note.HasValue);

        public ExamensView()
            : this(new ObservableCollection<Matiere>())
        {
        }

        public ExamensView(ObservableCollection<Matiere> matieres)
        {
            InitializeComponent();

            this.matieres = matieres;

            cmbMatiere.ItemsSource =
                new ListCollectionView(matieres);

            cmbType.ItemsSource = new string[]
            {
                "Contrôle",
                "Examen final",
                "TP noté",
                "Projet",
                "Rattrapage"
            };

            dgExamens.ItemsSource = examens;

            ViderChamps();

            ActualiserStatistiques();
        }

        // AJOUTER UN EXAMEN

        private void Ajouter_Click(
            object sender, RoutedEventArgs e)
        {
            Examen? examen = LireFormulaire();

            if (examen == null)
                return;

            examen.Id = prochainId++;

            examens.Add(examen);

            ViderChamps();

            ActualiserStatistiques();

            MessageBox.Show("Examen ajouté avec succès !");
        }

        // MODIFIER UN EXAMEN

        private void Modifier_Click(
            object sender, RoutedEventArgs e)
        {
            if (dgExamens.SelectedItem is not Examen selection)
            {
                MessageBox.Show("Sélectionnez un examen.");
                return;
            }

            Examen? nouvelExamen = LireFormulaire();

            if (nouvelExamen == null)
                return;

            nouvelExamen.Id = selection.Id;

            int index = examens.IndexOf(selection);

            examens[index] = nouvelExamen;

            ViderChamps();

            ActualiserStatistiques();

            MessageBox.Show("Examen modifié avec succès !");
        }

        // SUPPRIMER UN EXAMEN

        private void Supprimer_Click(
            object sender, RoutedEventArgs e)
        {
            if (dgExamens.SelectedItem is not Examen selection)
            {
                MessageBox.Show("Sélectionnez un examen.");
                return;
            }

            MessageBoxResult resultat = MessageBox.Show(
                "Voulez-vous supprimer cet examen ?",
                "Confirmation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (resultat == MessageBoxResult.Yes)
            {
                examens.Remove(selection);

                ViderChamps();

                ActualiserStatistiques();

                MessageBox.Show("Examen supprimé avec succès !");
            }
        }

        // SELECTIONNER UN EXAMEN

        private void Examen_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            if (dgExamens.SelectedItem is Examen examen)
            {
                cmbMatiere.SelectedValue = examen.MatiereId;

                cmbType.SelectedItem = examen.Type;

                dpDateExamen.SelectedDate = examen.DateExamen;

                txtSalle.Text = examen.Salle;

                txtNote.Text =
                    examen.Note?.ToString("0.##") ?? "";
            }
        }

        // VIDER LE FORMULAIRE

        private void Vider_Click(
            object sender, RoutedEventArgs e)
        {
            ViderChamps();
        }

        private void ViderChamps()
        {
            dgExamens.SelectedItem = null;

            cmbMatiere.SelectedIndex = -1;

            cmbType.SelectedItem = "Contrôle";

            dpDateExamen.SelectedDate = DateTime.Today;

            txtSalle.Clear();

            txtNote.Clear();
        }

        // VALIDATION DU FORMULAIRE

        private Examen? LireFormulaire()
        {
            if (cmbMatiere.SelectedItem is not Matiere matiere ||
                cmbType.SelectedItem == null ||
                dpDateExamen.SelectedDate == null ||
                string.IsNullOrWhiteSpace(txtSalle.Text))
            {
                MessageBox.Show(
                    "Veuillez remplir les champs obligatoires.");

                return null;
            }

            decimal? note = null;

            // La note est facultative

            if (!string.IsNullOrWhiteSpace(txtNote.Text))
            {
                string texteNote = txtNote.Text
                    .Trim()
                    .Replace(',', '.');

                if (!decimal.TryParse(
                        texteNote,
                        NumberStyles.AllowDecimalPoint |
                        NumberStyles.AllowLeadingSign,
                        CultureInfo.InvariantCulture,
                        out decimal valeurNote))
                {
                    MessageBox.Show(
                        "Veuillez saisir une note numérique.");

                    return null;
                }

                if (valeurNote < 0 || valeurNote > 20)
                {
                    MessageBox.Show(
                        "La note doit être comprise entre 0 et 20.");

                    return null;
                }

                note = valeurNote;
            }

            return new Examen
            {
                MatiereId = matiere.Id,

                Matiere = matiere.Nom,

                Type = cmbType.SelectedItem.ToString() ?? "",

                DateExamen = dpDateExamen.SelectedDate.Value,

                Salle = txtSalle.Text.Trim(),

                Note = note
            };
        }

        // CALCUL DE LA MOYENNE PONDEREE

        public decimal? CalculerMoyenne()
        {
            decimal sommePonderee = 0;

            decimal sommeCoefficients = 0;

            foreach (Matiere matiere in matieres)
            {
                var notesMatiere = examens

                    .Where(e =>
                        e.MatiereId == matiere.Id &&
                        e.Note.HasValue)

                    .Select(e => e.Note.GetValueOrDefault())

                    .ToList();

                if (notesMatiere.Count == 0)
                    continue;

                decimal moyenneMatiere =
                    notesMatiere.Average();

                sommePonderee +=
                    moyenneMatiere * matiere.Coefficient;

                sommeCoefficients +=
                    matiere.Coefficient;
            }

            if (sommeCoefficients == 0)
                return null;

            return sommePonderee / sommeCoefficients;
        }

        // ACTUALISER LES STATISTIQUES

        public void ActualiserStatistiques()
        {
            txtExamensAVenir.Text =
                NombreExamensAVenir.ToString();

            txtExamensNotes.Text =
                NombreExamensNotes.ToString();

            decimal? moyenne = CalculerMoyenne();

            txtMoyenne.Text = moyenne.HasValue

                ? moyenne.Value.ToString("F2") + " / 20"

                : "-- / 20";

            dgExamens.Items.Refresh();
        }
    }
}
