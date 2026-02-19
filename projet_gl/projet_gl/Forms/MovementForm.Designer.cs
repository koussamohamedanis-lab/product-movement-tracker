namespace projet_gl.Forms
{
    partial class MovementForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.dgvMovements = new System.Windows.Forms.DataGridView();
            this.grpType = new System.Windows.Forms.GroupBox();
            this.rbSortie = new System.Windows.Forms.RadioButton();
            this.rbEntree = new System.Windows.Forms.RadioButton();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbProduct = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtQty = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblSupplier = new System.Windows.Forms.Label();
            this.txtSupplier = new System.Windows.Forms.TextBox();
            this.lblMotif = new System.Windows.Forms.Label();
            this.txtMotif = new System.Windows.Forms.TextBox();
            this.btnValidate = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovements)).BeginInit();
            this.grpType.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvMovements
            // 
            this.dgvMovements.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMovements.Location = new System.Drawing.Point(12, 250);
            this.dgvMovements.Name = "dgvMovements";
            this.dgvMovements.Size = new System.Drawing.Size(760, 300);
            this.dgvMovements.TabIndex = 0;
            // 
            // grpType
            // 
            this.grpType.Controls.Add(this.rbSortie);
            this.grpType.Controls.Add(this.rbEntree);
            this.grpType.Location = new System.Drawing.Point(12, 12);
            this.grpType.Name = "grpType";
            this.grpType.Size = new System.Drawing.Size(200, 100);
            this.grpType.TabIndex = 1;
            this.grpType.TabStop = false;
            this.grpType.Text = "Type de Mouvement";
            // 
            // rbSortie
            // 
            this.rbSortie.AutoSize = true;
            this.rbSortie.Location = new System.Drawing.Point(20, 50);
            this.rbSortie.Name = "rbSortie";
            this.rbSortie.Size = new System.Drawing.Size(52, 17);
            this.rbSortie.TabIndex = 1;
            this.rbSortie.Text = "Sortie";
            this.rbSortie.UseVisualStyleBackColor = true;
            this.rbSortie.CheckedChanged += new System.EventHandler(this.rbType_CheckedChanged);
            // 
            // rbEntree
            // 
            this.rbEntree.AutoSize = true;
            this.rbEntree.Checked = true;
            this.rbEntree.Location = new System.Drawing.Point(20, 20);
            this.rbEntree.Name = "rbEntree";
            this.rbEntree.Size = new System.Drawing.Size(56, 17);
            this.rbEntree.TabIndex = 0;
            this.rbEntree.TabStop = true;
            this.rbEntree.Text = "Entrée";
            this.rbEntree.UseVisualStyleBackColor = true;
            this.rbEntree.CheckedChanged += new System.EventHandler(this.rbType_CheckedChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(250, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(43, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Produit:";
            // 
            // cmbProduct
            // 
            this.cmbProduct.FormattingEnabled = true;
            this.cmbProduct.Location = new System.Drawing.Point(320, 17);
            this.cmbProduct.Name = "cmbProduct";
            this.cmbProduct.Size = new System.Drawing.Size(200, 21);
            this.cmbProduct.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(250, 50);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(50, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Quantité:";
            // 
            // txtQty
            // 
            this.txtQty.Location = new System.Drawing.Point(320, 47);
            this.txtQty.Name = "txtQty";
            this.txtQty.Size = new System.Drawing.Size(100, 20);
            this.txtQty.TabIndex = 5;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(250, 80);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(33, 13);
            this.label3.TabIndex = 6;
            this.label3.Text = "Date:";
            // 
            // dtpDate
            // 
            this.dtpDate.Location = new System.Drawing.Point(320, 77);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(200, 20);
            this.dtpDate.TabIndex = 7;
            // 
            // lblSupplier
            // 
            this.lblSupplier.AutoSize = true;
            this.lblSupplier.Location = new System.Drawing.Point(250, 110);
            this.lblSupplier.Name = "lblSupplier";
            this.lblSupplier.Size = new System.Drawing.Size(64, 13);
            this.lblSupplier.TabIndex = 8;
            this.lblSupplier.Text = "Fournisseur:";
            // 
            // txtSupplier
            // 
            this.txtSupplier.Location = new System.Drawing.Point(320, 107);
            this.txtSupplier.Name = "txtSupplier";
            this.txtSupplier.Size = new System.Drawing.Size(200, 20);
            this.txtSupplier.TabIndex = 9;
            // 
            // lblMotif
            // 
            this.lblMotif.AutoSize = true;
            this.lblMotif.Location = new System.Drawing.Point(250, 110);
            this.lblMotif.Name = "lblMotif";
            this.lblMotif.Size = new System.Drawing.Size(33, 13);
            this.lblMotif.TabIndex = 10;
            this.lblMotif.Text = "Motif:";
            this.lblMotif.Visible = false;
            // 
            // txtMotif
            // 
            this.txtMotif.Location = new System.Drawing.Point(320, 107);
            this.txtMotif.Name = "txtMotif";
            this.txtMotif.Size = new System.Drawing.Size(200, 20);
            this.txtMotif.TabIndex = 11;
            this.txtMotif.Visible = false;
            // 
            // btnValidate
            // 
            this.btnValidate.Location = new System.Drawing.Point(320, 150);
            this.btnValidate.Name = "btnValidate";
            this.btnValidate.Size = new System.Drawing.Size(150, 40);
            this.btnValidate.TabIndex = 12;
            this.btnValidate.Text = "Enregistrer";
            this.btnValidate.UseVisualStyleBackColor = true;
            this.btnValidate.Click += new System.EventHandler(this.btnValidate_Click);
            // 
            // MovementForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 561);
            this.Controls.Add(this.btnValidate);
            this.Controls.Add(this.txtMotif);
            this.Controls.Add(this.lblMotif);
            this.Controls.Add(this.txtSupplier);
            this.Controls.Add(this.lblSupplier);
            this.Controls.Add(this.dtpDate);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtQty);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cmbProduct);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.grpType);
            this.Controls.Add(this.dgvMovements);
            this.Name = "MovementForm";
            this.Text = "Gestion des Mouvements";
            this.Load += new System.EventHandler(this.MovementForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMovements)).EndInit();
            this.grpType.ResumeLayout(false);
            this.grpType.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvMovements;
        private System.Windows.Forms.GroupBox grpType;
        private System.Windows.Forms.RadioButton rbSortie;
        private System.Windows.Forms.RadioButton rbEntree;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbProduct;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtQty;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblSupplier;
        private System.Windows.Forms.TextBox txtSupplier;
        private System.Windows.Forms.Label lblMotif;
        private System.Windows.Forms.TextBox txtMotif;
        private System.Windows.Forms.Button btnValidate;
    }
}
