using System;
using System.Data.SQLite;
using System.IO;

namespace projet_gl.Data
{
    public static class DatabaseHelper
    {
        private static string DbName = "stock.db";
        public static string ConnectionString = $"Data Source={DbName};Version=3;";

        public static void InitializeDatabase()
        {
            if (!File.Exists(DbName))
            {
                SQLiteConnection.CreateFile(DbName);
            }

            using (var connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();

                string sql = @"
                    CREATE TABLE IF NOT EXISTS Categorie (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Libelle TEXT NOT NULL
                    );

                    CREATE TABLE IF NOT EXISTS Produit (
                        Code TEXT PRIMARY KEY,
                        Designation TEXT NOT NULL,
                        PrixUnitaire REAL NOT NULL,
                        QuantiteStock INTEGER DEFAULT 0,
                        SeuilAlerte INTEGER DEFAULT 5,
                        IdCategorie INTEGER,
                        FOREIGN KEY(IdCategorie) REFERENCES Categorie(Id)
                    );

                    CREATE TABLE IF NOT EXISTS Utilisateur (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        Email TEXT NOT NULL UNIQUE,
                        Password TEXT NOT NULL,
                        Role TEXT NOT NULL
                    );

                    CREATE TABLE IF NOT EXISTS Mouvement (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        DateMvt TEXT NOT NULL,
                        Quantite INTEGER NOT NULL,
                        TypeMvt TEXT NOT NULL,
                        CodeProduit TEXT,
                        IdUtilisateur INTEGER,
                        FOREIGN KEY(CodeProduit) REFERENCES Produit(Code),
                        FOREIGN KEY(IdUtilisateur) REFERENCES Utilisateur(Id)
                    );

                    CREATE TABLE IF NOT EXISTS Entree (
                        IdMouvement INTEGER PRIMARY KEY,
                        Fournisseur TEXT,
                        FOREIGN KEY(IdMouvement) REFERENCES Mouvement(Id)
                    );

                    CREATE TABLE IF NOT EXISTS Sortie (
                        IdMouvement INTEGER PRIMARY KEY,
                        Motif TEXT,
                        FOREIGN KEY(IdMouvement) REFERENCES Mouvement(Id)
                    );
                ";

                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
