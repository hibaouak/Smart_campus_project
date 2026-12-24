using System;
using System.Collections.Generic;
using System.Text;

namespace SmartCampus.Models
{
    public class Utilisateur
    {
        public int Id { get; set; }

        public string Nom { get; set; } = "";

        public string Email { get; set; } = "";

        public string Filiere { get; set; } = "";

        public string MotDePasseHash { get; set; } = "";
    }
}
