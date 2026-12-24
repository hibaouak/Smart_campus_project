using System;
using System.Data;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using SmartCampus.Data;
using SmartCampus.Models;

namespace SmartCampus.Services
{
    public static class TacheService
    {
        // LISTER
        public static List<Tache> Lister()
        {
            List<Tache> taches = new List<Tache>();

            using SqlConnection connexion =
                DatabaseConnection.GetConnection();

            connexion.Open();

            string query = @"SELECT t.Id, t.Titre,
                            t.MatiereId, m.Nom,
                            t.Description, t.DateLimite,
                            t.Priorite, t.Statut
                            FROM Taches t
                            JOIN Matieres m
                            ON t.MatiereId = m.Id
                            WHERE m.UtilisateurId = @UtilisateurId";

            using SqlCommand cmd =
                new SqlCommand(query, connexion);

            cmd.Parameters.Add("@UtilisateurId", SqlDbType.Int)
                .Value = SessionService.UtilisateurId;

            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                taches.Add(new Tache
                {
                    Id = reader.GetInt32(0),
                    Titre = reader.GetString(1),
                    MatiereId = reader.GetInt32(2),
                    Matiere = reader.GetString(3),
                    Description = reader.GetString(4),
                    DateLimite = reader.GetDateTime(5),
                    Priorite = reader.GetString(6),
                    Statut = reader.GetString(7)
                });
            }

            return taches;
        }

        // AJOUTER
        public static int? Ajouter(Tache tache)
        {
            using SqlConnection connexion =
                DatabaseConnection.GetConnection();

            connexion.Open();

            string query = @"INSERT INTO Taches
                            (Titre, MatiereId, Description,
                             DateLimite, Priorite, Statut)
                            OUTPUT INSERTED.Id
                            SELECT @Titre, Id, @Description,
                                   @DateLimite, @Priorite, @Statut
                            FROM Matieres
                            WHERE Id = @MatiereId
                            AND UtilisateurId = @UtilisateurId";

            using SqlCommand cmd =
                new SqlCommand(query, connexion);

            AjouterParametres(cmd, tache);

            object? resultat = cmd.ExecuteScalar();

            return resultat is int id ? id : null;
        }

        // MODIFIER
        public static bool Modifier(Tache tache)
        {
            using SqlConnection connexion =
                DatabaseConnection.GetConnection();

            connexion.Open();

            string query = @"UPDATE t
                            SET Titre = @Titre,
                                MatiereId = @MatiereId,
                                Description = @Description,
                                DateLimite = @DateLimite,
                                Priorite = @Priorite,
                                Statut = @Statut
                            FROM Taches t
                            JOIN Matieres m
                            ON t.MatiereId = m.Id
                            JOIN Matieres nouvelle
                            ON nouvelle.Id = @MatiereId
                            WHERE t.Id = @Id
                            AND m.UtilisateurId = @UtilisateurId
                            AND nouvelle.UtilisateurId = @UtilisateurId";

            using SqlCommand cmd =
                new SqlCommand(query, connexion);

            AjouterParametres(cmd, tache);

            cmd.Parameters.Add("@Id", SqlDbType.Int)
                .Value = tache.Id;

            return cmd.ExecuteNonQuery() == 1;
        }

        // SUPPRIMER
        public static bool Supprimer(int id)
        {
            using SqlConnection connexion =
                DatabaseConnection.GetConnection();

            connexion.Open();

            string query = @"DELETE t
                            FROM Taches t
                            JOIN Matieres m
                            ON t.MatiereId = m.Id
                            WHERE t.Id = @Id
                            AND m.UtilisateurId = @UtilisateurId";

            using SqlCommand cmd =
                new SqlCommand(query, connexion);

            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;

            cmd.Parameters.Add("@UtilisateurId", SqlDbType.Int)
                .Value = SessionService.UtilisateurId;

            return cmd.ExecuteNonQuery() == 1;
        }

        // PARAMETRES
        private static void AjouterParametres(
            SqlCommand cmd, Tache tache)
        {
            cmd.Parameters.Add("@UtilisateurId", SqlDbType.Int)
                .Value = SessionService.UtilisateurId;

            cmd.Parameters.Add("@Titre", SqlDbType.NVarChar, 200)
                .Value = tache.Titre;

            cmd.Parameters.Add("@MatiereId", SqlDbType.Int)
                .Value = tache.MatiereId;

            cmd.Parameters.Add("@Description", SqlDbType.NVarChar, -1)
                .Value = tache.Description;

            cmd.Parameters.Add("@DateLimite", SqlDbType.Date)
                .Value = tache.DateLimite.Date;

            cmd.Parameters.Add("@Priorite", SqlDbType.NVarChar, 20)
                .Value = tache.Priorite;

            cmd.Parameters.Add("@Statut", SqlDbType.NVarChar, 20)
                .Value = tache.Statut;
        }
    }
}