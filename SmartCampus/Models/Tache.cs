using System;

namespace SmartCampus.Models
{
    public class Tache
    {
        public int Id { get; set; }

        public string Titre { get; set; } = "";

        public int MatiereId { get; set; }

        public string Matiere { get; set; } = "";

        public string Description { get; set; } = "";

        public DateTime DateLimite { get; set; }

        public string Priorite { get; set; } = "";

        public string Statut { get; set; } = "";

        public bool EstEnRetard =>
            DateLimite.Date < DateTime.Today &&
            Statut != "Terminée";
    }
}