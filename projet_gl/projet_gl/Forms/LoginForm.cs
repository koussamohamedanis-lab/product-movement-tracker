using System;
using System.Windows.Forms;
using projet_gl.Data;
using projet_gl.Models;

namespace projet_gl.Forms
{
    public partial class LoginForm : Form
    {
        private AuthRepository authRepo;

        public LoginForm()
        {
            InitializeComponent();
            authRepo = new AuthRepository();
            
            // Seed Admin if no users exist
            if (!authRepo.HasUsers())
            {
                authRepo.Register(new Admin { 
                    Name = "Admin System", 
                    Email = "admin@test.com", 
                    Password = "admin" 
                });
                authRepo.Register(new Gestionnaire { 
                    Name = "John Doe", 
                    Email = "user@test.com", 
                    Password = "user" 
                });
            }
        }

        private void lblExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            var user = authRepo.Login(txtEmail.Text, txtPassword.Text);
            if (user != null)
            {
                // Hide Login Form and Show Main Form
                this.Hide();
                var mainForm = new Form1(); // Use existing Form1 but we will update it soon
                mainForm.SetUser(user);
                mainForm.Closed += (s, args) => this.Close(); 
                mainForm.Show();
            }
            else
            {
                MessageBox.Show("Email ou mot de passe incorrect.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
