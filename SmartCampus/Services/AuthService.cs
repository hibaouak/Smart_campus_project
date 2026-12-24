using System;
using System.Data;
using Microsoft.Data.SqlClient;
using SmartCampus.Data;
using SmartCampus.Models;

namespace SmartCampus.Services
{
    public static class AuthService
    {
        // INSCRIPTION
        public static bool Inscrire(
            string nom,
            string email,
            string filiere,
            string password)
        {
            nom = nom.Trim();
            email = email.Trim().ToLowerInvariant();
            filiere = filiere.Trim();

            if (nom.Length == 0 || nom.Length > 100 ||
                email.Length == 0 || email.Length > 150 ||
                filiere.Length == 0 || filiere.Length > 100 ||
                string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException(
                    "Informations d'inscription invalides.");
            }

            string passwordHash =
                PasswordService.HashPassword(password);

            using SqlConnection connexion =
                DatabaseConnection.GetConnection();

            connexion.Open();

            string query = @"INSERT INTO Utilisateurs
                            (Nom, Email, Filiere, MotDePasseHash)
                            VALUES
                            (@Nom, @Email, @Filiere, @Password)";

            using SqlCommand cmd =
                new SqlCommand(query, connexion);

            cmd.Parameters.Add("@Nom",
                SqlDbType.NVarChar, 100).Value = nom;

            cmd.Parameters.Add("@Email",
                SqlDbType.NVarChar, 150).Value = email;

            cmd.Parameters.Add("@Filiere",
                SqlDbType.NVarChar, 100).Value = filiere;

            cmd.Parameters.Add("@Password",
                SqlDbType.NVarChar, 255).Value = passwordHash;

            try
            {
                return cmd.ExecuteNonQuery() == 1;
            }
            catch (SqlException ex)
                when (ex.Number == 2601 || ex.Number == 2627)
            {
                return false;
            }
        }

        // CONNEXION
        public static Utilisateur? Connecter(
            string email, string password)
        {
            email = email.Trim().ToLowerInvariant();

            if (email.Length == 0 || email.Length > 150)
                return null;

            using SqlConnection connexion =
                DatabaseConnection.GetConnection();

            connexion.Open();

            string query = @"SELECT Id, Nom, Email,
                            Filiere, MotDePasseHash
                            FROM Utilisateurs
                            WHERE Email = @Email";

            using SqlCommand cmd =
                new SqlCommand(query, connexion);

            cmd.Parameters.Add("@Email",
                SqlDbType.NVarChar, 150).Value = email;

            using SqlDataReader reader = cmd.ExecuteReader();

            if (!reader.Read())
                return null;

            string storedHash =
                reader.GetString(4);

            if (!PasswordService.VerifyPassword(
                password, storedHash))
            {
                return null;
            }

            return new Utilisateur
            {
                Id = reader.GetInt32(0),
                Nom = reader.GetString(1),
                Email = reader.GetString(2),
                Filiere = reader.GetString(3)
            };
        }
    }
}