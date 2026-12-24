using System;
using System.Collections.Generic;
using System.Linq;
using SmartCampus.Models;

namespace SmartCampus.Services
{
    // Génère les rappels à partir des tâches, des examens
    // et de l'emploi du temps. Rien n'est saisi à la main.

    public class NotificationService
    {
        private const int JoursRappelTache = 3;

        private const int JoursRappelTachePrioritaire = 7;

        private const int JoursRappelExamen = 7;

        private const int MinutesRappelCours = 60;

        private const int SeuilSemaineChargee = 4;

        private const decimal MoyenneMinimale = 10;

        private readonly HashSet<string> clesLues =
            new HashSet<string>();

        // GENERER LES NOTIFICATIONS

        public List<Notification> Generer(
            IEnumerable<Tache> taches,
            IEnumerable<Examen> examens,
            IEnumerable<Seance> seances,
            DateTime maintenant,
            Etudiant? etudiant = null)
        {
            var listeTaches = taches
                .Where(t => t.Statut != "Terminée")
                .ToList();

            var listeExamens = examens.ToList();

            var notifications = new List<Notification>();

            AjouterTaches(
                notifications, listeTaches, maintenant);

            AjouterExamens(
                notifications, listeExamens, maintenant);

            AjouterCours(
                notifications, seances, maintenant);

            AjouterSemaineChargee(
                notifications, listeTaches,
                listeExamens, maintenant);

            AjouterMoyennesFaibles(
                notifications, listeExamens, maintenant);

            AjouterExamensMemeJour(
                notifications, listeExamens, maintenant);

            AjouterProfilIncomplet(
                notifications, etudiant, maintenant);

            foreach (Notification notification in notifications)
            {
                notification.EstLue =
                    clesLues.Contains(notification.Cle);
            }

            return notifications
                .OrderBy(n => n.Niveau)
                .ThenBy(n => n.Date)
                .ToList();
        }

        public void MarquerCommeLue(Notification notification)
        {
            clesLues.Add(notification.Cle);
        }

        // TACHES : EN RETARD OU BIENTOT A RENDRE

        private static void AjouterTaches(
            List<Notification> notifications,
            List<Tache> taches,
            DateTime maintenant)
        {
            foreach (Tache tache in taches)
            {
                int jours =
                    (tache.DateLimite.Date - maintenant.Date).Days;

                bool prioritaire = tache.Priorite == "Élevée";

                int delai = prioritaire
                    ? JoursRappelTachePrioritaire
                    : JoursRappelTache;

                if (jours > delai)
                    continue;

                NiveauNotification niveau;

                if (jours <= 0 || (jours == 1 && prioritaire))
                    niveau = NiveauNotification.Urgent;
                else if (jours == 1 || prioritaire)
                    niveau = NiveauNotification.Important;
                else
                    niveau = NiveauNotification.Information;

                string message = jours < 0
                    ? "En retard de " +
                      FormaterNombreJours(-jours) + "."
                    : "À rendre " + FormaterDelai(jours) + ".";

                Ajouter(
                    notifications,
                    (jours < 0 ? "retard-" : "tache-") + tache.Id,
                    (jours < 0
                        ? "Tâche en retard : "
                        : "Tâche à rendre : ") + tache.Titre,
                    tache.Matiere + " • " + message +
                        " Priorité : " +
                        tache.Priorite.ToLower() + ".",
                    niveau,
                    tache.DateLimite.Date,
                    "Taches");
            }
        }

        // EXAMENS : PROCHES OU PASSES SANS NOTE

        private static void AjouterExamens(
            List<Notification> notifications,
            List<Examen> examens,
            DateTime maintenant)
        {
            foreach (Examen examen in examens)
            {
                if (examen.Note.HasValue)
                    continue;

                int jours =
                    (examen.DateExamen.Date - maintenant.Date).Days;

                if (jours > JoursRappelExamen)
                    continue;

                if (jours < 0)
                {
                    Ajouter(
                        notifications,
                        "note-" + examen.Id,
                        "Note à saisir : " + examen.Matiere,
                        examen.Type + " du " +
                            examen.DateExamen.ToString("dd'/'MM'/'yyyy") +
                            ". Ajoutez la note pour mettre à jour" +
                            " votre moyenne.",
                        NiveauNotification.Information,
                        examen.DateExamen.Date,
                        "Examens");

                    continue;
                }

                NiveauNotification niveau =
                    jours <= 1 ? NiveauNotification.Urgent :
                    jours <= 3 ? NiveauNotification.Important :
                    NiveauNotification.Information;

                string message =
                    examen.Type + " • Salle " + examen.Salle + ".";

                // Matière en difficulté : rappel plus important

                decimal? moyenne = CalculerMoyenne(
                    examens, examen.MatiereId);

                if (moyenne < MoyenneMinimale)
                {
                    if (niveau == NiveauNotification.Information)
                        niveau = NiveauNotification.Important;

                    message += " À réviser en priorité :" +
                        " votre moyenne est de " +
                        moyenne.Value.ToString(
                            "F2", PlanningService.Francais) +
                        " / 20.";
                }

                Ajouter(
                    notifications,
                    "examen-" + examen.Id,
                    "Examen " + FormaterDelai(jours) +
                        " : " + examen.Matiere,
                    message,
                    niveau,
                    examen.DateExamen.Date,
                    "Examens");
            }
        }

        // COURS : EN COURS OU DANS MOINS D'UNE HEURE

        private static void AjouterCours(
            List<Notification> notifications,
            IEnumerable<Seance> seances,
            DateTime maintenant)
        {
            foreach (Seance seance in seances)
            {
                DateTime debut =
                    PlanningService.ProchaineOccurrence(
                        seance, maintenant);

                double minutes =
                    Math.Ceiling((debut - maintenant).TotalMinutes);

                if (minutes > MinutesRappelCours)
                    continue;

                bool enCours = minutes <= 0;

                Ajouter(
                    notifications,
                    "cours-" + seance.Id,
                    enCours
                        ? "Cours en cours : " + seance.Matiere
                        : "Cours dans " + minutes +
                          " min : " + seance.Matiere,
                    "De " + seance.HeureDebut.ToString(@"hh\:mm") +
                        " à " + seance.HeureFin.ToString(@"hh\:mm") +
                        " • Salle " + seance.Salle + ".",
                    enCours
                        ? NiveauNotification.Information
                        : NiveauNotification.Important,
                    debut,
                    "Emploi");
            }
        }

        // SEMAINE CHARGEE : TROP D'ECHEANCES SUR 7 JOURS

        private static void AjouterSemaineChargee(
            List<Notification> notifications,
            List<Tache> taches,
            List<Examen> examens,
            DateTime maintenant)
        {
            DateTime debut = maintenant.Date;

            DateTime fin = debut.AddDays(7);

            int nombreTaches = taches.Count(t =>
                t.DateLimite.Date >= debut &&
                t.DateLimite.Date <= fin);

            int nombreExamens = examens.Count(e =>
                !e.Note.HasValue &&
                e.DateExamen.Date >= debut &&
                e.DateExamen.Date <= fin);

            if (nombreTaches + nombreExamens < SeuilSemaineChargee)
                return;

            Ajouter(
                notifications,
                "semaine",
                "Semaine chargée",
                "Dans les 7 prochains jours : " +
                    nombreTaches + " tâche(s) et " +
                    nombreExamens + " examen(s). " +
                    "Commencez par les plus urgents.",
                NiveauNotification.Important,
                debut,
                nombreTaches > 0 ? "Taches" : "Examens");
        }

        // PLUSIEURS EXAMENS LE MEME JOUR

        private static void AjouterExamensMemeJour(
            List<Notification> notifications,
            List<Examen> examens,
            DateTime maintenant)
        {
            var groupes = examens
                .Where(e =>
                    !e.Note.HasValue &&
                    e.DateExamen.Date >= maintenant.Date &&
                    e.DateExamen.Date <= maintenant.Date
                        .AddDays(JoursRappelExamen))
                .GroupBy(e => e.DateExamen.Date)
                .Where(g => g.Count() > 1);

            foreach (var groupe in groupes)
            {
                int jours = (groupe.Key - maintenant.Date).Days;

                Ajouter(
                    notifications,
                    "memejour-" + groupe.Count(),
                    groupe.Count() + " examens le même jour",
                    "Prévus " + FormaterDelai(jours) + " : " +
                        string.Join(", ",
                            groupe.Select(e => e.Matiere)) +
                        ". Répartissez vos révisions.",
                    NiveauNotification.Important,
                    groupe.Key,
                    "Examens");
            }
        }

        // PROFIL A COMPLETER

        private static void AjouterProfilIncomplet(
            List<Notification> notifications,
            Etudiant? etudiant,
            DateTime maintenant)
        {
            if (etudiant == null ||
                etudiant.ChampsManquants.Count == 0)
                return;

            Ajouter(
                notifications,
                "profil",
                "Profil à compléter",
                "Il manque : " + string.Join(
                    ", ", etudiant.ChampsManquants) + ".",
                NiveauNotification.Information,
                maintenant.Date,
                "Profil");
        }

        // MATIERES DONT LA MOYENNE EST INFERIEURE A 10

        private static void AjouterMoyennesFaibles(
            List<Notification> notifications,
            List<Examen> examens,
            DateTime maintenant)
        {
            var groupes = examens
                .Where(e => e.Note.HasValue)
                .GroupBy(e => e.MatiereId);

            foreach (var groupe in groupes)
            {
                decimal moyenne = groupe.Average(
                    e => e.Note.GetValueOrDefault());

                if (moyenne >= MoyenneMinimale)
                    continue;

                string texte = moyenne.ToString(
                    "F2", PlanningService.Francais);

                Ajouter(
                    notifications,
                    "moyenne-" + groupe.Key + "-" + texte,
                    "Moyenne faible : " + groupe.First().Matiere,
                    "Votre moyenne est de " + texte +
                        " / 20 dans cette matière.",
                    NiveauNotification.Important,
                    maintenant.Date,
                    "Examens");
            }
        }

        // OUTILS

        private static decimal? CalculerMoyenne(
            List<Examen> examens, int matiereId)
        {
            return examens
                .Where(e => e.MatiereId == matiereId)
                .Average(e => e.Note);
        }

        private static void Ajouter(
            List<Notification> notifications,
            string cle,
            string titre,
            string message,
            NiveauNotification niveau,
            DateTime date,
            string page)
        {
            notifications.Add(new Notification
            {
                Cle = cle + "-" + niveau + "-" +
                    date.ToString("yyyyMMdd"),

                Titre = titre,

                Message = message,

                Niveau = niveau,

                Date = date,

                Page = page
            });
        }

        private static string FormaterDelai(int jours)
        {
            if (jours == 0)
                return "aujourd'hui";

            if (jours == 1)
                return "demain";

            return "dans " + FormaterNombreJours(jours);
        }

        private static string FormaterNombreJours(int jours)
        {
            return jours + (jours > 1 ? " jours" : " jour");
        }
    }
}
