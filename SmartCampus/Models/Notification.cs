using System;

namespace SmartCampus.Models
{
    // L'ordre des valeurs sert au tri : le plus urgent d'abord.

    public enum NiveauNotification
    {
        Urgent,
        Important,
        Information
    }

    public class Notification
    {
        // Identifie le rappel, pour retenir s'il a été lu.
        // La clé contient le niveau : un rappel qui devient
        // plus urgent redevient donc "non lu".

        public string Cle { get; set; } = "";

        public string Titre { get; set; } = "";

        public string Message { get; set; } = "";

        public NiveauNotification Niveau { get; set; }

        public DateTime Date { get; set; }

        // Page à ouvrir : "Taches", "Examens", "Emploi" ou "Profil"

        public string Page { get; set; } = "";

        public bool EstLue { get; set; }
    }
}
