using System;
using System.Collections.Generic;
using System.Windows.Forms;
using projet_gl.Models;
using projet_gl.Data;

namespace projet_gl.Forms
{
    public partial class ProductForm : Form
    {
        private ProductRepository productRepo;
        private CategoryRepository categoryRepo;

        public ProductForm()
        {
            InitializeComponent();
            productRepo = new ProductRepository();
            categoryRepo = new CategoryRepository();
            ApplyModernStyle();
        }

        private void ApplyModernStyle()
        {
            this.BackColor = System.Drawing.Color.White;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            
            StyleButton(btnAdd);
            StyleButton(btnUpdate);
            StyleButton(btnDelete);
            StyleButton(btnClear);

            // Grid
            dgvProducts.BackgroundColor = System.Drawing.Color.White;
            dgvProducts.BorderStyle = BorderStyle.None;
            dgvProducts.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(52, 73, 94);
            dgvProducts.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgvProducts.EnableHeadersVisualStyles = false;
        }

        private void StyleButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.BackColor = System.Drawing.Color.FromArgb(41, 128, 185);
            btn.ForeColor = System.Drawing.Color.White;
            btn.FlatAppearance.BorderSize = 0;
        }

        private void ProductForm_Load(object sender, EventArgs e)
        {
            LoadCategories();
            LoadProducts();
        }

        private void LoadCategories()
        {
            List<Category> categories = categoryRepo.GetAllCategories();
            // Add a default one if empty just to test the UI or rely on user to add one?
            // Since we don't have a category page yet, let's auto-seed if empty for convenience? 
            // Nah, let's trust the user or add a "Create Default Categories" later.
            // Actually, for this assignment, let's auto-seed general categories if 0.
            if (categories.Count == 0)
            {
                categoryRepo.AddCategory(new Category { Libelle = "Alimentaire" });
                categoryRepo.AddCategory(new Category { Libelle = "Electronique" });
                categoryRepo.AddCategory(new Category { Libelle = "Vêtements" });
                categories = categoryRepo.GetAllCategories();
            }

            cmbCategory.DataSource = categories;
            cmbCategory.DisplayMember = "Libelle";
            cmbCategory.ValueMember = "Id";
            cmbCategory.SelectedIndex = -1;
        }

        private void LoadProducts()
        {
            dgvProducts.DataSource = productRepo.GetAllProducts();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (ValidateInputs())
            {
                if (productRepo.ProductExists(txtCode.Text))
                {
                    MessageBox.Show("Un produit avec ce code existe déjà.");
                    return;
                }

                var p = new Product
                {
                    Code = txtCode.Text,
                    Designation = txtDesignation.Text,
                    PrixUnitaire = double.Parse(txtPrix.Text),
                    QuantiteStock = int.Parse(txtQte.Text),
                    SeuilAlerte = int.Parse(txtSeuil.Text),
                    IdCategorie = Convert.ToInt32(cmbCategory.SelectedValue)
                };

                productRepo.AddProduct(p);
                LoadProducts();
                ClearInputs();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
             if (ValidateInputs())
            {
                if (!productRepo.ProductExists(txtCode.Text))
                {
                    MessageBox.Show("Produit introuvable.");
                    return;
                }

                var p = new Product
                {
                    Code = txtCode.Text,
                    Designation = txtDesignation.Text,
                    PrixUnitaire = double.Parse(txtPrix.Text),
                    // Quantity is NOT updated here normally, it's managed by movements.
                    // But requirements say "Modification", usually for descriptive data.
                    // I will leave Qte as is or read it from DB, but the UI has a txtQte.
                    // Let's assume Update only updates meta-data, not Stock.
                    // But if user wants to correct initial stock? 
                    // Let's stick to update meta-data.
                    SeuilAlerte = int.Parse(txtSeuil.Text),
                    IdCategorie = Convert.ToInt32(cmbCategory.SelectedValue)
                };

                productRepo.UpdateProduct(p);
                LoadProducts();
                ClearInputs();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCode.Text))
            {
                MessageBox.Show("Veuillez sélectionner un produit ou entrer son code.");
                return;
            }

            if (MessageBox.Show("Voulez-vous vraiment supprimer ce produit ?", "Confirmation", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                productRepo.DeleteProduct(txtCode.Text);
                LoadProducts();
                ClearInputs();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvProducts.Rows[e.RowIndex];
                txtCode.Text = row.Cells["Code"].Value.ToString();
                txtDesignation.Text = row.Cells["Designation"].Value.ToString();
                txtPrix.Text = row.Cells["PrixUnitaire"].Value.ToString();
                txtQte.Text = row.Cells["QuantiteStock"].Value.ToString(); // Read-only ideally
                txtSeuil.Text = row.Cells["SeuilAlerte"].Value.ToString();
                cmbCategory.SelectedValue = row.Cells["IdCategorie"].Value;
                
                // Disable Code editing on selection (primary key)
                txtCode.Enabled = false;
                // Create Qte editing disabled for consistency? 
                // Let's keep it simple.
            }
        }

        private void ClearInputs()
        {
            txtCode.Text = "";
            txtDesignation.Text = "";
            txtPrix.Text = "";
            txtQte.Text = "";
            txtSeuil.Text = "";
            cmbCategory.SelectedIndex = -1;
            txtCode.Enabled = true;
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtCode.Text) || string.IsNullOrWhiteSpace(txtDesignation.Text))
            {
                MessageBox.Show("Code et Désignation sont obligatoires.");
                return false;
            }
            if (cmbCategory.SelectedIndex == -1)
            {
                MessageBox.Show("Veuillez sélectionner une catégorie.");
                return false;
            }
            double price;
            if (!double.TryParse(txtPrix.Text, out price))
            {
                 MessageBox.Show("Prix invalide.");
                 return false;
            }
             int qty, seuil;
             if (!int.TryParse(txtQte.Text, out qty))
             {
                 MessageBox.Show("Quantité invalide.");
                 return false;
             }
             if (!int.TryParse(txtSeuil.Text, out seuil))
             {
                 MessageBox.Show("Seuil invalide.");
                 return false;
             }
            return true;
        }
    }
}
