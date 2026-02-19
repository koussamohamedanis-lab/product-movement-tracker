using System;
using System.Data.SQLite;
using projet_gl.Models;

namespace projet_gl.Data
{
    public class AuthRepository
    {
        public void Register(Utilisateur user)
        {
            using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                string sql = "INSERT INTO Utilisateur (Name, Email, Password, Role) VALUES (@Name, @Email, @Password, @Role)";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Name", user.Name);
                    cmd.Parameters.AddWithValue("@Email", user.Email);
                    cmd.Parameters.AddWithValue("@Password", user.Password); // Plain text for now as per simple reqs
                    cmd.Parameters.AddWithValue("@Role", user.Role);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public Utilisateur Login(string email, string password)
        {
            using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                string sql = "SELECT * FROM Utilisateur WHERE Email = @Email AND Password = @Password";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@Password", password);
                    
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            string role = reader["Role"].ToString();
                            Utilisateur user = null;
                            
                            if (role == "ADMIN") user = new Admin();
                            else if (role == "GESTIONNAIRE") user = new Gestionnaire();
                            
                            if (user != null)
                            {
                                user.Id = Convert.ToInt32(reader["Id"]);
                                user.Name = reader["Name"].ToString();
                                user.Email = reader["Email"].ToString();
                                user.Password = reader["Password"].ToString();
                                return user;
                            }
                        }
                    }
                }
            }
            return null;
        }

        public bool HasUsers()
        {
            using (var conn = new SQLiteConnection(DatabaseHelper.ConnectionString))
            {
                conn.Open();
                string sql = "SELECT COUNT(*) FROM Utilisateur";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    long count = (long)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
        }
    }
}
