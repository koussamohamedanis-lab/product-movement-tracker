using System;
using System.Windows.Forms;
using projet_gl.Forms;
using projet_gl.Models;

namespace projet_gl
{
    public partial class Form1 : Form
    {
        private Utilisateur currentUser;

        public Form1()
        {
            InitializeComponent();
        }

        public void SetUser(Utilisateur user)
        {
            currentUser = user;
            lblWelcome.Text = $"Bienvenue, {user.Name} ({user.Role})";

            ApplyRolePermissions();
        }

        private void ApplyRolePermissions()
        {
            if (currentUser is Admin)
            {
                // Admin manages users and consults stock
                btnProducts.Visible = true; 
                btnMovements.Visible = true;
                btnUsers.Visible = true;
            }
            else if (currentUser is Gestionnaire)
            {
                // Gestionnaire manages products and movements
                btnProducts.Visible = true;
                btnMovements.Visible = true;
                btnUsers.Visible = false;
            }
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            var form = new Forms.UserForm();
            form.ShowDialog();
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            var form = new ProductForm();
            form.ShowDialog();
        }

        private void btnMovements_Click(object sender, EventArgs e)
        {
            var form = new MovementForm();
            form.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close(); // Closing Main Form returns to Login (handled in LoginForm logic)
        }
    }
}
