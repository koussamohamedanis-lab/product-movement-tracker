using System;
using System.Collections.Generic;
using System.Data.SQLite;
using projet_gl.Models;

namespace projet_gl.Data
{
    public class MovementRepository
    {
        public List<Movement> GetAllMovements()
        {
            var list = new List<Movement>();
            using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                string sql = @"
                    SELECT m.Id, m.DateMvt, m.Quantite, m.TypeMvt, m.CodeProduit, 
                           e.Fournisseur, s.Motif, p.PrixUnitaire
                    FROM Mouvement m
                    LEFT JOIN Entree e ON m.Id = e.IdMouvement
                    LEFT JOIN Sortie s ON m.Id = s.IdMouvement
                    LEFT JOIN Produit p ON m.CodeProduit = p.Code
                    ORDER BY m.DateMvt DESC";

                using (var cmd = new SQLiteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var m = new Movement
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            DateMvt = DateTime.Parse(reader["DateMvt"].ToString()),
                            Quantite = Convert.ToInt32(reader["Quantite"]),
                            TypeMvt = reader["TypeMvt"].ToString(),
                            CodeProduit = reader["CodeProduit"].ToString(),
                            PrixUnitaire = reader["PrixUnitaire"] != DBNull.Value ? Convert.ToDouble(reader["PrixUnitaire"]) : 0.0,
                            Fournisseur = reader["Fournisseur"] != DBNull.Value ? reader["Fournisseur"].ToString() : null,
                            Motif = reader["Motif"] != DBNull.Value ? reader["Motif"].ToString() : null
                        };
                        list.Add(m);
                    }
                }
            }
            return list;
        }

        public void AddMovement(Movement m)
        {
            using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Check Stock if Exit
                        if (m.TypeMvt == "SORTIE")
                        {
                            string checkSql = "SELECT QuantiteStock FROM Produit WHERE Code = @Code";
                            using (var checkCmd = new SQLiteCommand(checkSql, conn))
                            {
                                checkCmd.Parameters.AddWithValue("@Code", m.CodeProduit);
                                int currentStock = Convert.ToInt32(checkCmd.ExecuteScalar());
                                if (currentStock < m.Quantite)
                                {
                                    throw new Exception("Stock insuffisant !");
                                }
                            }
                        }

                        // 2. Insert into Mouvement
                        string sqlMvt = @"INSERT INTO Mouvement (DateMvt, Quantite, TypeMvt, CodeProduit) 
                                          VALUES (@Date, @Qte, @Type, @Code); 
                                          SELECT last_insert_rowid();";
                        
                        long mvtId;
                        using (var cmd = new SQLiteCommand(sqlMvt, conn))
                        {
                            cmd.Parameters.AddWithValue("@Date", m.DateMvt.ToString("yyyy-MM-dd HH:mm:ss"));
                            cmd.Parameters.AddWithValue("@Qte", m.Quantite);
                            cmd.Parameters.AddWithValue("@Type", m.TypeMvt);
                            cmd.Parameters.AddWithValue("@Code", m.CodeProduit);
                            mvtId = (long)cmd.ExecuteScalar();
                        }

                        // 3. Insert into Entree/Sortie
                        if (m.TypeMvt == "ENTREE")
                        {
                            string sqlEntree = "INSERT INTO Entree (IdMouvement, Fournisseur) VALUES (@Id, @Fournisseur)";
                            using (var cmd = new SQLiteCommand(sqlEntree, conn))
                            {
                                cmd.Parameters.AddWithValue("@Id", mvtId);
                                cmd.Parameters.AddWithValue("@Fournisseur", m.Fournisseur ?? "");
                                cmd.ExecuteNonQuery();
                            }
                        }
                        else if (m.TypeMvt == "SORTIE")
                        {
                            string sqlSortie = "INSERT INTO Sortie (IdMouvement, Motif) VALUES (@Id, @Motif)";
                            using (var cmd = new SQLiteCommand(sqlSortie, conn))
                            {
                                cmd.Parameters.AddWithValue("@Id", mvtId);
                                cmd.Parameters.AddWithValue("@Motif", m.Motif ?? "");
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // 4. Update Product Stock
                        string updateSql = "";
                        if (m.TypeMvt == "ENTREE")
                            updateSql = "UPDATE Produit SET QuantiteStock = QuantiteStock + @Qte WHERE Code = @Code";
                        else
                            updateSql = "UPDATE Produit SET QuantiteStock = QuantiteStock - @Qte WHERE Code = @Code";

                        using (var cmd = new SQLiteCommand(updateSql, conn))
                        {
                            cmd.Parameters.AddWithValue("@Qte", m.Quantite);
                            cmd.Parameters.AddWithValue("@Code", m.CodeProduit);
                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        throw; 
                    }
                }
            }
        }
    }
}
