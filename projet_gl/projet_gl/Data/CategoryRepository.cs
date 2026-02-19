using System;
using System.Collections.Generic;
using System.Data.SQLite;
using projet_gl.Models;

namespace projet_gl.Data
{
    public class CategoryRepository
    {
        public List<Category> GetAllCategories()
        {
            var list = new List<Category>();
            using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                string sql = "SELECT * FROM Categorie";
                using (var cmd = new SQLiteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Category
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Libelle = reader["Libelle"].ToString()
                        });
                    }
                }
            }
            return list;
        }

        public void AddCategory(Category cat)
        {
            using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                string sql = "INSERT INTO Categorie (Libelle) VALUES (@Libelle)";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Libelle", cat.Libelle);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
