using System;

namespace SmartCampus.Models
{
    public class Seance
    {
        public int Id { get; set; }

        public int MatiereId { get; set; }

        public string Matiere { get; set; } = "";

        public string Jour { get; set; } = "";

        public TimeSpan HeureDebut { get; set; }

        public TimeSpan HeureFin { get; set; }

        public string Salle { get; set; } = "";
    }
}