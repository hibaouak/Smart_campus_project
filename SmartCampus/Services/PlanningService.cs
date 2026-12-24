using System;
using System.Globalization;
using SmartCampus.Models;

namespace SmartCampus.Services
{
    // Calculs de dates partagés par le tableau de bord
    // et les notifications

    public static class PlanningService
    {
        private static readonly string[] Jours =
        {
            "Lundi",
            "Mardi",
            "Mercredi",
            "Jeudi",
            "Vendredi",
            "Samedi",
            "Dimanche"
        };

        public static readonly CultureInfo Francais =
            CultureInfo.GetCultureInfo("fr-FR");

        // Les séances se répètent chaque semaine : on cherche
        // le début de la prochaine (ou de celle en cours).

        public static DateTime ProchaineOccurrence(
            Seance seance, DateTime maintenant)
        {
            int jourSeance = Array.IndexOf(Jours, seance.Jour);

            int jourActuel =
                ((int)maintenant.DayOfWeek + 6) % 7;

            int ecart = (jourSeance - jourActuel + 7) % 7;

            // La séance d'aujourd'hui est déjà terminée

            if (ecart == 0 &&
                seance.HeureFin <= maintenant.TimeOfDay)
            {
                ecart = 7;
            }

            return maintenant.Date
                .AddDays(ecart)
                .Add(seance.HeureDebut);
        }

        // "Aujourd'hui", "Demain" ou "lun. 05/01"

        public static string FormaterJour(
            DateTime date, DateTime maintenant)
        {
            int ecart = (date.Date - maintenant.Date).Days;

            if (ecart == 0)
                return "Aujourd'hui";

            if (ecart == 1)
                return "Demain";

            return date.ToString("ddd dd/MM", Francais);
        }
    }
}
