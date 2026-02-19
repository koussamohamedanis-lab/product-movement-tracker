using System;
using System.Windows.Forms;
using projet_gl.Data;
using projet_gl.Models;

namespace projet_gl.Forms
{
    public partial class UserForm : Form
    {
        private UserRepository userRepo;
        private int selectedId = -1;

        public UserForm()
        {
            InitializeComponent();
            userRepo = new UserRepository();
            LoadUsers();
            ApplyModernStyle();
        }

        private void ApplyModernStyle()
        {
            this.BackColor = System.Drawing.Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            
            // Buttons
            btnDelete.BackColor = System.Drawing.Color.FromArgb(231, 76, 60);
            btnClear.FlatStyle = FlatStyle.Flat;

            // Grid
            dgvUsers.BackgroundColor = System.Drawing.Color.White;
            dgvUsers.BorderStyle = BorderStyle.None;
            dgvUsers.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(52, 73, 94);
            dgvUsers.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgvUsers.EnableHeadersVisualStyles = false;
        }

        private void LoadUsers()
        {
            dgvUsers.DataSource = userRepo.GetAllUsers();
            dgvUsers.Columns["Id"].Visible = false;
            dgvUsers.Columns["Password"].Visible = false; // Hide password
        }

        private void ClearFields()
        {
            txtName.Text = "";
            txtEmail.Text = "";
            txtPassword.Text = "";
            cmbRole.SelectedIndex = -1;
            selectedId = -1;
            btnAdd.Enabled = true;
            btnUpdate.Enabled = false;
            btnDelete.Enabled = false;
            txtEmail.Enabled = true; // Email can be editable on add
        }

        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvUsers.Rows[e.RowIndex];
                selectedId = Convert.ToInt32(row.Cells["Id"].Value);
                txtName.Text = row.Cells["Name"].Value.ToString();
                txtEmail.Text = row.Cells["Email"].Value.ToString();
                txtPassword.Text = row.Cells["Password"].Value.ToString();
                cmbRole.SelectedItem = row.Cells["Role"].Value.ToString(); // Assuming Roles are strings in grid

                btnAdd.Enabled = false;
                btnUpdate.Enabled = true;
                btnDelete.Enabled = true;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtEmail.Text) || cmbRole.SelectedIndex == -1)
            {
                MessageBox.Show("Veuillez remplir tous les champs obligatoires.");
                return;
            }

            Utilisateur user;
            if (cmbRole.SelectedItem.ToString() == "ADMIN") user = new Admin();
            else user = new Gestionnaire();

            user.Name = txtName.Text;
            user.Email = txtEmail.Text;
            user.Password = txtPassword.Text;

            try
            {
                userRepo.AddUser(user);
                LoadUsers();
                ClearFields();
                MessageBox.Show("Utilisateur ajouté avec succès.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'ajout : " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedId == -1) return;

            Utilisateur user;
            if (cmbRole.SelectedItem.ToString() == "ADMIN") user = new Admin();
            else user = new Gestionnaire();

            user.Id = selectedId;
            user.Name = txtName.Text;
            user.Email = txtEmail.Text;
            user.Password = txtPassword.Text;

            userRepo.UpdateUser(user);
            LoadUsers();
            ClearFields();
            MessageBox.Show("Utilisateur modifié avec succès.");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedId == -1) return;

            if (MessageBox.Show("Voulez-vous vraiment supprimer cet utilisateur ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                userRepo.DeleteUser(selectedId);
                LoadUsers();
                ClearFields();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
    }
}
