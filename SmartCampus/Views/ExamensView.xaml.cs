using System;
using System.Linq;
using System.Globalization;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using Microsoft.Data.SqlClient;
using SmartCampus.Models;
using SmartCampus.Services;

namespace SmartCampus.Views
{
    public partial class ExamensView : UserControl
    {
        private readonly ObservableCollection<Examen> examens =
            new ObservableCollection<Examen>();

        private readonly ObservableCollection<Matiere> matieres;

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

        public ExamensView(
            ObservableCollection<Matiere> matieres)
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

            Loaded += (sender, e) =>
            {
                if (SessionService.UtilisateurConnecte != null)
                {
                    ChargerExamens();
                }
            };
        }

        // CHARGER LES EXAMENS

        public void ChargerExamens()
        {
            try
            {
                var liste = ExamenService.Lister();

                examens.Clear();

                foreach (Examen examen in liste)
                {
                    examens.Add(examen);
                }

                ActualiserStatistiques();
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "Impossible de charger les examens.");
            }
        }

        // AJOUTER UN EXAMEN

        private void Ajouter_Click(
            object sender, RoutedEventArgs e)
        {
            Examen? examen = LireFormulaire();

            if (examen == null)
                return;

            try
            {
                int? id = ExamenService.Ajouter(examen);

                if (id == null)
                {
                    MessageBox.Show("Matière introuvable.");
                    return;
                }

                examen.Id = id.Value;

                examens.Add(examen);

                ViderChamps();

                ActualiserStatistiques();

                MessageBox.Show(
                    "Examen ajouté avec succès !");
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "Erreur lors de l'ajout de l'examen.");
            }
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

            try
            {
                if (ExamenService.Modifier(nouvelExamen))
                {
                    int index = examens.IndexOf(selection);

                    examens[index] = nouvelExamen;

                    ViderChamps();

                    ActualiserStatistiques();

                    MessageBox.Show(
                        "Examen modifié avec succès !");
                }
                else
                {
                    MessageBox.Show(
                        "Examen ou matière introuvable.");
                }
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "Erreur lors de la modification.");
            }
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

            if (resultat != MessageBoxResult.Yes)
                return;

            try
            {
                if (ExamenService.Supprimer(selection.Id))
                {
                    examens.Remove(selection);

                    ViderChamps();

                    ActualiserStatistiques();

                    MessageBox.Show(
                        "Examen supprimé avec succès !");
                }
                else
                {
                    MessageBox.Show("Examen introuvable.");
                }
            }
            catch (SqlException)
            {
                MessageBox.Show(
                    "Erreur lors de la suppression.");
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

                dpDateExamen.SelectedDate =
                    examen.DateExamen;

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

            if (txtSalle.Text.Trim().Length > 50)
            {
                MessageBox.Show(
                    "Le nom de la salle est trop long.");

                return null;
            }

            decimal? note = null;

            if (!string.IsNullOrWhiteSpace(txtNote.Text))
            {
                string texte = txtNote.Text.Trim()
                    .Replace(',', '.');

                if (!decimal.TryParse(
                    texte,
                    NumberStyles.AllowDecimalPoint |
                    NumberStyles.AllowLeadingSign,
                    CultureInfo.InvariantCulture,
                    out decimal valeur))
                {
                    MessageBox.Show(
                        "Veuillez saisir une note numérique.");

                    return null;
                }

                if (valeur < 0 || valeur > 20)
                {
                    MessageBox.Show(
                        "La note doit être comprise entre 0 et 20.");

                    return null;
                }

                if (decimal.Round(valeur, 2) != valeur)
                {
                    MessageBox.Show(
                        "La note doit avoir au maximum deux décimales.");

                    return null;
                }

                note = valeur;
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

        // CALCUL DES MOYENNES PAR MATIERE

        public List<MoyenneMatiere> CalculerMoyennesParMatiere()
        {
            var moyennes = new List<MoyenneMatiere>();

            foreach (Matiere matiere in matieres)
            {
                decimal? moyenne = examens

                    .Where(e => e.MatiereId == matiere.Id)

                    .Average(e => e.Note);

                // Ignorer les matières sans notes

                if (!moyenne.HasValue)
                    continue;

                moyennes.Add(new MoyenneMatiere
                {
                    Matiere = matiere.Nom,

                    Coefficient = matiere.Coefficient,

                    Moyenne = moyenne.Value,

                    Texte = moyenne.Value.ToString(
                        "F2", PlanningService.Francais)
                        + " / 20"
                });
            }

            return moyennes;
        }

        // CALCUL DE LA MOYENNE GENERALE PONDEREE

        public decimal? CalculerMoyenne()
        {
            var moyennes = CalculerMoyennesParMatiere();

            if (moyennes.Count == 0)
                return null;

            decimal sommePonderee =
                moyennes.Sum(m => m.Moyenne * m.Coefficient);

            decimal sommeCoefficients =
                moyennes.Sum(m => m.Coefficient);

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