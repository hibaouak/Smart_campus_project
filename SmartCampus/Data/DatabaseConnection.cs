using System;
using System.Collections.Generic;
using System.Text;

using System;
using Microsoft.Data.SqlClient;

namespace SmartCampus.Data
{
    public static class DatabaseConnection
    {
        private static readonly string connectionString =
            Environment.GetEnvironmentVariable("SMARTCAMPUS_SQL_CONNECTION")
            ?? @"Server=.\SQLEXPRESS;
                 Database=SmartCampusDB;
                 Integrated Security=True;
                 TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}