using System;
using System.Windows.Forms;
using projet_gl.Models;
using projet_gl.Data;

namespace projet_gl.Forms
{
    public partial class MovementForm : Form
    {
        private MovementRepository movementRepo;
        private ProductRepository productRepo;

        public MovementForm()
        {
            InitializeComponent();
            movementRepo = new MovementRepository();
            productRepo = new ProductRepository();
            ApplyModernStyle();
        }

        private void ApplyModernStyle()
        {
            this.BackColor = System.Drawing.Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            
            // Buttons
            btnValidate.FlatStyle = FlatStyle.Flat;
            btnValidate.BackColor = System.Drawing.Color.FromArgb(41, 128, 185);
            btnValidate.ForeColor = System.Drawing.Color.White;
            btnValidate.FlatAppearance.BorderSize = 0;

            // Grid
            dgvMovements.BackgroundColor = System.Drawing.Color.White;
            dgvMovements.BorderStyle = BorderStyle.None;
            dgvMovements.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(52, 73, 94);
            dgvMovements.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgvMovements.EnableHeadersVisualStyles = false;
        }

        private void MovementForm_Load(object sender, EventArgs e)
        {
            LoadProducts();
            LoadMovements();
        }

        private void LoadProducts()
        {
            cmbProduct.DataSource = productRepo.GetAllProducts();
            cmbProduct.DisplayMember = "Designation"; // Or "Code" + "Designation"
            cmbProduct.ValueMember = "Code";
            cmbProduct.SelectedIndex = -1;
        }

        private void LoadMovements()
        {
            dgvMovements.DataSource = movementRepo.GetAllMovements();
        }

        private void rbType_CheckedChanged(object sender, EventArgs e)
        {
            if (rbEntree.Checked)
            {
                lblSupplier.Visible = true;
                txtSupplier.Visible = true;
                lblMotif.Visible = false;
                txtMotif.Visible = false;
            }
            else
            {
                lblSupplier.Visible = false;
                txtSupplier.Visible = false;
                lblMotif.Visible = true;
                txtMotif.Visible = true;
            }
        }

        private void btnValidate_Click(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedIndex == -1)
            {
                MessageBox.Show("Veuillez sélectionner un produit.");
                return;
            }

            int qty;
            if (!int.TryParse(txtQty.Text, out qty) || qty <= 0)
            {
                MessageBox.Show("Quantité invalide.");
                return;
            }

            try
            {
                var m = new Movement
                {
                    DateMvt = dtpDate.Value,
                    Quantite = qty,
                    CodeProduit = cmbProduct.SelectedValue.ToString(),
                    TypeMvt = rbEntree.Checked ? "ENTREE" : "SORTIE",
                    Fournisseur = rbEntree.Checked ? txtSupplier.Text : null,
                    Motif = rbSortie.Checked ? txtMotif.Text : null
                };

                movementRepo.AddMovement(m);
                MessageBox.Show("Mouvement enregistré avec succès.");
                LoadMovements();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        private void ClearInputs()
        {
            txtQty.Text = "";
            txtSupplier.Text = "";
            txtMotif.Text = "";
            cmbProduct.SelectedIndex = -1;
        }
    }
}
