namespace StockManagementSystem
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblProduct = new Label();
            txtProductId = new TextBox();
            lblType = new Label();
            cmbType = new ComboBox();
            lblQty = new Label();
            txtQuantity = new TextBox();
            lblDesc = new Label();
            contextMenuStrip1 = new ContextMenuStrip(components);
            txtDescription = new TextBox();
            btnSave = new Button();
            dgvStock = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvStock).BeginInit();
            SuspendLayout();
            // 
            // lblProduct
            // 
            lblProduct.AutoSize = true;
            lblProduct.Location = new Point(60, 112);
            lblProduct.Name = "lblProduct";
            lblProduct.Size = new Size(197, 48);
            lblProduct.TabIndex = 0;
            lblProduct.Text = "Product ID:";
            // 
            // txtProductId
            // 
            txtProductId.Location = new Point(346, 105);
            txtProductId.Name = "txtProductId";
            txtProductId.Size = new Size(177, 55);
            txtProductId.TabIndex = 1;
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.Location = new Point(60, 265);
            lblType.Name = "lblType";
            lblType.Size = new Size(256, 48);
            lblType.TabIndex = 2;
            lblType.Text = "Type (IN/OUT):";
            // 
            // cmbType
            // 
            cmbType.FormattingEnabled = true;
            cmbType.Items.AddRange(new object[] { "IN", "OUT" });
            cmbType.Location = new Point(346, 265);
            cmbType.Name = "cmbType";
            cmbType.Size = new Size(177, 56);
            cmbType.TabIndex = 4;
            // 
            // lblQty
            // 
            lblQty.AutoSize = true;
            lblQty.Location = new Point(60, 402);
            lblQty.Name = "lblQty";
            lblQty.Size = new Size(163, 48);
            lblQty.TabIndex = 6;
            lblQty.Text = "Quantity:";
            // 
            // txtQuantity
            // 
            txtQuantity.Location = new Point(346, 402);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(177, 55);
            txtQuantity.TabIndex = 7;
            // 
            // lblDesc
            // 
            lblDesc.AutoSize = true;
            lblDesc.Location = new Point(60, 557);
            lblDesc.Name = "lblDesc";
            lblDesc.Size = new Size(209, 48);
            lblDesc.TabIndex = 8;
            lblDesc.Text = "Description:";
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(48, 48);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(346, 557);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(177, 55);
            txtDescription.TabIndex = 10;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(91, 711);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(371, 69);
            btnSave.TabIndex = 11;
            btnSave.Text = "SAVE TRANSACTION";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // dgvStock
            // 
            dgvStock.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStock.Location = new Point(653, 105);
            dgvStock.Name = "dgvStock";
            dgvStock.RowHeadersWidth = 123;
            dgvStock.Size = new Size(1270, 675);
            dgvStock.TabIndex = 12;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(20F, 48F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2047, 1301);
            Controls.Add(dgvStock);
            Controls.Add(btnSave);
            Controls.Add(txtDescription);
            Controls.Add(lblDesc);
            Controls.Add(txtQuantity);
            Controls.Add(lblQty);
            Controls.Add(cmbType);
            Controls.Add(lblType);
            Controls.Add(txtProductId);
            Controls.Add(lblProduct);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvStock).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblProduct;
        private TextBox txtProductId;
        private Label lblType;
        private ComboBox cmbType;
        private Label lblQty;
        private TextBox txtQuantity;
        private Label lblDesc;
        private ContextMenuStrip contextMenuStrip1;
        private TextBox txtDescription;
        private Button btnSave;
        private DataGridView dgvStock;
    }
}
