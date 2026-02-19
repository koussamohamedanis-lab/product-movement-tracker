using System;
using System.Collections.Generic;
using System.Data.SQLite;
using projet_gl.Models;

namespace projet_gl.Data
{
    public class ProductRepository
    {
        public List<Product> GetAllProducts()
        {
            var list = new List<Product>();
            using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                // Join with Categorie to get category name if needed, but for now simple select
                string sql = @"SELECT p.*, c.Libelle as CategorieLibelle 
                               FROM Produit p 
                               LEFT JOIN Categorie c ON p.IdCategorie = c.Id";
                
                using (var cmd = new SQLiteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var p = new Product
                        {
                            Code = reader["Code"].ToString(),
                            Designation = reader["Designation"].ToString(),
                            PrixUnitaire = Convert.ToDouble(reader["PrixUnitaire"]),
                            QuantiteStock = Convert.ToInt32(reader["QuantiteStock"]),
                            SeuilAlerte = Convert.ToInt32(reader["SeuilAlerte"]),
                            IdCategorie = reader["IdCategorie"] != DBNull.Value ? Convert.ToInt32(reader["IdCategorie"]) : 0
                        };
                        
                        // Populate Category object if joined
                        if (reader["IdCategorie"] != DBNull.Value)
                        {
                            p.Categorie = new Category 
                            { 
                                Id = p.IdCategorie, 
                                Libelle = reader["CategorieLibelle"].ToString() 
                            };
                        }
                        
                        list.Add(p);
                    }
                }
            }
            return list;
        }

        public void AddProduct(Product p)
        {
            using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                string sql = @"INSERT INTO Produit (Code, Designation, PrixUnitaire, QuantiteStock, SeuilAlerte, IdCategorie) 
                               VALUES (@Code, @Designation, @Prix, @Qte, @Seuil, @IdCat)";
                
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Code", p.Code);
                    cmd.Parameters.AddWithValue("@Designation", p.Designation);
                    cmd.Parameters.AddWithValue("@Prix", p.PrixUnitaire);
                    cmd.Parameters.AddWithValue("@Qte", p.QuantiteStock);
                    cmd.Parameters.AddWithValue("@Seuil", p.SeuilAlerte);
                    cmd.Parameters.AddWithValue("@IdCat", p.IdCategorie);
                    
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void UpdateProduct(Product p)
        {
            using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                string sql = @"UPDATE Produit 
                               SET Designation = @Designation, 
                                   PrixUnitaire = @Prix, 
                                   SeuilAlerte = @Seuil, 
                                   IdCategorie = @IdCat
                               WHERE Code = @Code";
                               
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Code", p.Code);
                    cmd.Parameters.AddWithValue("@Designation", p.Designation);
                    cmd.Parameters.AddWithValue("@Prix", p.PrixUnitaire);
                    cmd.Parameters.AddWithValue("@Seuil", p.SeuilAlerte);
                    cmd.Parameters.AddWithValue("@IdCat", p.IdCategorie);
                    
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteProduct(string code)
        {
            using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                string sql = "DELETE FROM Produit WHERE Code = @Code";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Code", code);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        
        public bool ProductExists(string code)
        {
             using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                string sql = "SELECT COUNT(*) FROM Produit WHERE Code = @Code";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Code", code);
                    long count = (long)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }
    }
}
