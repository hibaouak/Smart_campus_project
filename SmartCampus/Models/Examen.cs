
using System;

namespace SmartCampus.Models
{
    public class Examen
    {
        public int Id { get; set; }

        public int MatiereId { get; set; }

        public string Matiere { get; set; } = "";

        public string Type { get; set; } = "";

        public DateTime DateExamen { get; set; }

        public string Salle { get; set; } = "";

        public decimal? Note { get; set; }

        public string Statut
        {
            get
            {
                if (Note.HasValue)
                    return "Noté";

                if (DateExamen.Date < DateTime.Today)
                    return "Passé";

                return "À venir";
            }
        }
    }
}
