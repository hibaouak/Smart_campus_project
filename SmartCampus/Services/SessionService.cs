using System;
using SmartCampus.Models;

namespace SmartCampus.Services
{
    public static class SessionService
    {
        public static Utilisateur? UtilisateurConnecte
        {
            get;
            private set;
        }

        public static int UtilisateurId =>
            UtilisateurConnecte?.Id ??
            throw new InvalidOperationException(
                "Aucun utilisateur connecté.");

        public static void Ouvrir(Utilisateur utilisateur)
        {
            UtilisateurConnecte = utilisateur;
        }

        public static void Fermer()
        {
            UtilisateurConnecte = null;
        }
    }
}