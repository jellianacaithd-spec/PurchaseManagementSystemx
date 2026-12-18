namespace PurchaseManagementSystem
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabMain10 = new System.Windows.Forms.TabPage();
            this.panel2 = new System.Windows.Forms.Panel();
            this.txtCategoryName = new System.Windows.Forms.TextBox();
            this.btnAddCategory = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.txtSearchCategory = new System.Windows.Forms.TextBox();
            this.btnDeleteCategory = new System.Windows.Forms.Button();
            this.btnUpdateCategory = new System.Windows.Forms.Button();
            this.lbl = new System.Windows.Forms.Label();
            this.dgvCategories = new System.Windows.Forms.DataGridView();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.panel1 = new System.Windows.Forms.Panel();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.btnDeleteSupplier = new System.Windows.Forms.Button();
            this.btnAddSupplier = new System.Windows.Forms.Button();
            this.lblSearchSupplier = new System.Windows.Forms.Label();
            this.txtSearchSupplier = new System.Windows.Forms.TextBox();
            this.txtContactNo = new System.Windows.Forms.TextBox();
            this.lblContactNo = new System.Windows.Forms.Label();
            this.lblAddress = new System.Windows.Forms.Label();
            this.btnUpdateSupplier = new System.Windows.Forms.Button();
            this.txtSupplierName = new System.Windows.Forms.TextBox();
            this.lblSupplierName = new System.Windows.Forms.Label();
            this.dgvSuppliers = new System.Windows.Forms.DataGridView();
            this.SupplierID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.SupplierName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ContactNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Address = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridView6 = new System.Windows.Forms.DataGridView();
            this.dataGridView5 = new System.Windows.Forms.DataGridView();
            this.dataGridView4 = new System.Windows.Forms.DataGridView();
            this.dataGridView3 = new System.Windows.Forms.DataGridView();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.panelProductInput = new System.Windows.Forms.Panel();
            this.btnDeleteProduct = new System.Windows.Forms.Button();
            this.btnAddProduct = new System.Windows.Forms.Button();
            this.lblSearchProduct = new System.Windows.Forms.Label();
            this.txtSearchProduct = new System.Windows.Forms.TextBox();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.cmbSupplier = new System.Windows.Forms.ComboBox();
            this.lblSupplier = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnUpdateProduct = new System.Windows.Forms.Button();
            this.txtProductName = new System.Windows.Forms.TextBox();
            this.lblProductName = new System.Windows.Forms.Label();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.panelPurchaseInput = new System.Windows.Forms.Panel();
            this.btnDeletePurchase = new System.Windows.Forms.Button();
            this.btnCreatePurchase = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.cmbPurchaseStatus = new System.Windows.Forms.ComboBox();
            this.lblSupplier1 = new System.Windows.Forms.Label();
            this.dtpPurchaseDate = new System.Windows.Forms.DateTimePicker();
            this.cmbPurchaseSupplier = new System.Windows.Forms.ComboBox();
            this.lblPurchaseDate = new System.Windows.Forms.Label();
            this.dgvPurchases = new System.Windows.Forms.DataGridView();
            this.PurchaseID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.PurchaseDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabPage5 = new System.Windows.Forms.TabPage();
            this.panelPurchaseDetailInput = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.txtSearchPurchaseDetail = new System.Windows.Forms.TextBox();
            this.btnDeletePurchaseDetail = new System.Windows.Forms.Button();
            this.btnUpdatePurchaseDetail = new System.Windows.Forms.Button();
            this.cmbDetailProduct = new System.Windows.Forms.ComboBox();
            this.txtDetailCost = new System.Windows.Forms.TextBox();
            this.txtDetailQuantity = new System.Windows.Forms.TextBox();
            this.lblCost = new System.Windows.Forms.Label();
            this.lblPurchaseID = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnAddPurchaseDetail = new System.Windows.Forms.Button();
            this.cmbDetailPurchase = new System.Windows.Forms.ComboBox();
            this.lblProduct = new System.Windows.Forms.Label();
            this.dgvPurchaseDetails = new System.Windows.Forms.DataGridView();
            this.tabPage6 = new System.Windows.Forms.TabPage();
            this.panelDeliveryInput = new System.Windows.Forms.Panel();
            this.dtpDeliveryDate = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.txtSearchDelivery = new System.Windows.Forms.TextBox();
            this.btnDeleteDelivery = new System.Windows.Forms.Button();
            this.btnUpdateDelivery = new System.Windows.Forms.Button();
            this.cmbDeliveryProduct = new System.Windows.Forms.ComboBox();
            this.txtUnitCost = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.lblDeliveryPurchase = new System.Windows.Forms.Label();
            this.lblDeliveryDate = new System.Windows.Forms.Label();
            this.btnAddDelivery = new System.Windows.Forms.Button();
            this.cmbDeliveryPurchase = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.dgvDeliveries = new System.Windows.Forms.DataGridView();
            this.tabPage7 = new System.Windows.Forms.TabPage();
            this.panelDeliveryDetailInput = new System.Windows.Forms.Panel();
            this.label6 = new System.Windows.Forms.Label();
            this.txtSearchDeliveryDetail = new System.Windows.Forms.TextBox();
            this.btnDeleteDeliveryDetail = new System.Windows.Forms.Button();
            this.btnUpdateDeliveryDetail = new System.Windows.Forms.Button();
            this.cmbDeliveryDetailDetail = new System.Windows.Forms.ComboBox();
            this.txtQuantityReceived = new System.Windows.Forms.TextBox();
            this.lblDeliveryDetailDelivery = new System.Windows.Forms.Label();
            this.lblQuantityReceived = new System.Windows.Forms.Label();
            this.btnAddDeliveryDetail = new System.Windows.Forms.Button();
            this.cmbDeliveryDetailDelivery = new System.Windows.Forms.ComboBox();
            this.lblDeliveryDetailDetail = new System.Windows.Forms.Label();
            this.dgvDeliveryDetails = new System.Windows.Forms.DataGridView();
            this.btnUpdatePurchase = new System.Windows.Forms.Button();
            this.DeliveryDetailID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DeliveryID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.QuantityReceived = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabMain.SuspendLayout();
            this.tabMain10.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategories)).BeginInit();
            this.tabPage2.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSuppliers)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.tabPage1.SuspendLayout();
            this.panelProductInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            this.tabPage4.SuspendLayout();
            this.panelPurchaseInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPurchases)).BeginInit();
            this.tabPage5.SuspendLayout();
            this.panelPurchaseDetailInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPurchaseDetails)).BeginInit();
            this.tabPage6.SuspendLayout();
            this.panelDeliveryInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDeliveries)).BeginInit();
            this.tabPage7.SuspendLayout();
            this.panelDeliveryDetailInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDeliveryDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // tabMain
            // 
            this.tabMain.Controls.Add(this.tabMain10);
            this.tabMain.Controls.Add(this.tabPage2);
            this.tabMain.Controls.Add(this.tabPage1);
            this.tabMain.Controls.Add(this.tabPage4);
            this.tabMain.Controls.Add(this.tabPage5);
            this.tabMain.Controls.Add(this.tabPage6);
            this.tabMain.Controls.Add(this.tabPage7);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.Font = new System.Drawing.Font("Segoe UI Semibold", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabMain.Location = new System.Drawing.Point(0, 0);
            this.tabMain.Multiline = true;
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(1182, 703);
            this.tabMain.TabIndex = 0;
            this.tabMain.SelectedIndexChanged += new System.EventHandler(this.tabMain_SelectedIndexChanged);
            // 
            // tabMain10
            // 
            this.tabMain10.Controls.Add(this.panel2);
            this.tabMain10.Controls.Add(this.dgvCategories);
            this.tabMain10.Location = new System.Drawing.Point(4, 40);
            this.tabMain10.Name = "tabMain10";
            this.tabMain10.Padding = new System.Windows.Forms.Padding(3);
            this.tabMain10.Size = new System.Drawing.Size(1174, 659);
            this.tabMain10.TabIndex = 0;
            this.tabMain10.Text = "Categories";
            this.tabMain10.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(50)))), ((int)(((byte)(78)))));
            this.panel2.Controls.Add(this.txtCategoryName);
            this.panel2.Controls.Add(this.btnAddCategory);
            this.panel2.Controls.Add(this.label10);
            this.panel2.Controls.Add(this.txtSearchCategory);
            this.panel2.Controls.Add(this.btnDeleteCategory);
            this.panel2.Controls.Add(this.btnUpdateCategory);
            this.panel2.Controls.Add(this.lbl);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(3, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1168, 206);
            this.panel2.TabIndex = 4;
            // 
            // txtCategoryName
            // 
            this.txtCategoryName.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCategoryName.Location = new System.Drawing.Point(204, 19);
            this.txtCategoryName.Name = "txtCategoryName";
            this.txtCategoryName.Size = new System.Drawing.Size(349, 30);
            this.txtCategoryName.TabIndex = 18;
            // 
            // btnAddCategory
            // 
            this.btnAddCategory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(80)))));
            this.btnAddCategory.FlatAppearance.BorderSize = 0;
            this.btnAddCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddCategory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddCategory.ForeColor = System.Drawing.Color.White;
            this.btnAddCategory.Location = new System.Drawing.Point(541, 141);
            this.btnAddCategory.Name = "btnAddCategory";
            this.btnAddCategory.Size = new System.Drawing.Size(180, 38);
            this.btnAddCategory.TabIndex = 17;
            this.btnAddCategory.Text = "ADD";
            this.btnAddCategory.UseVisualStyleBackColor = false;
            this.btnAddCategory.Click += new System.EventHandler(this.btnAddCategory_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label10.Location = new System.Drawing.Point(31, 148);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(135, 23);
            this.label10.TabIndex = 14;
            this.label10.Text = "Search Category";
            // 
            // txtSearchCategory
            // 
            this.txtSearchCategory.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchCategory.Location = new System.Drawing.Point(204, 141);
            this.txtSearchCategory.Name = "txtSearchCategory";
            this.txtSearchCategory.Size = new System.Drawing.Size(303, 30);
            this.txtSearchCategory.TabIndex = 15;
            this.txtSearchCategory.TextChanged += new System.EventHandler(this.txtSearchCategory_TextChanged);
            // 
            // btnDeleteCategory
            // 
            this.btnDeleteCategory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.btnDeleteCategory.FlatAppearance.BorderSize = 0;
            this.btnDeleteCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteCategory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteCategory.ForeColor = System.Drawing.Color.White;
            this.btnDeleteCategory.Location = new System.Drawing.Point(747, 141);
            this.btnDeleteCategory.Name = "btnDeleteCategory";
            this.btnDeleteCategory.Size = new System.Drawing.Size(180, 38);
            this.btnDeleteCategory.TabIndex = 13;
            this.btnDeleteCategory.Text = "DELETE";
            this.btnDeleteCategory.UseVisualStyleBackColor = false;
            this.btnDeleteCategory.Click += new System.EventHandler(this.btnDeleteCategory_Click);
            // 
            // btnUpdateCategory
            // 
            this.btnUpdateCategory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(101)))), ((int)(((byte)(164)))));
            this.btnUpdateCategory.FlatAppearance.BorderSize = 0;
            this.btnUpdateCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateCategory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateCategory.ForeColor = System.Drawing.Color.White;
            this.btnUpdateCategory.Location = new System.Drawing.Point(955, 141);
            this.btnUpdateCategory.Name = "btnUpdateCategory";
            this.btnUpdateCategory.Size = new System.Drawing.Size(180, 38);
            this.btnUpdateCategory.TabIndex = 12;
            this.btnUpdateCategory.Text = "UPDATE";
            this.btnUpdateCategory.UseVisualStyleBackColor = false;
            this.btnUpdateCategory.Click += new System.EventHandler(this.btnUpdateCategory_Click);
            // 
            // lbl
            // 
            this.lbl.AutoSize = true;
            this.lbl.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl.ForeColor = System.Drawing.Color.White;
            this.lbl.Location = new System.Drawing.Point(25, 25);
            this.lbl.Name = "lbl";
            this.lbl.Size = new System.Drawing.Size(136, 23);
            this.lbl.TabIndex = 5;
            this.lbl.Text = "Category Name";
            // 
            // dgvCategories
            // 
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(249)))));
            this.dgvCategories.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvCategories.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCategories.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvCategories.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCategories.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvCategories.EnableHeadersVisualStyles = false;
            this.dgvCategories.Location = new System.Drawing.Point(3, 206);
            this.dgvCategories.Name = "dgvCategories";
            this.dgvCategories.RowHeadersVisible = false;
            this.dgvCategories.RowHeadersWidth = 51;
            this.dgvCategories.RowTemplate.Height = 24;
            this.dgvCategories.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCategories.Size = new System.Drawing.Size(1168, 450);
            this.dgvCategories.TabIndex = 0;
            this.dgvCategories.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCategories_CellClick);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.panel1);
            this.tabPage2.Controls.Add(this.dgvSuppliers);
            this.tabPage2.Controls.Add(this.dataGridView6);
            this.tabPage2.Controls.Add(this.dataGridView5);
            this.tabPage2.Controls.Add(this.dataGridView4);
            this.tabPage2.Controls.Add(this.dataGridView3);
            this.tabPage2.Controls.Add(this.dataGridView2);
            this.tabPage2.Controls.Add(this.dataGridView1);
            this.tabPage2.Location = new System.Drawing.Point(4, 40);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1174, 659);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Suppliers";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(50)))), ((int)(((byte)(78)))));
            this.panel1.Controls.Add(this.txtAddress);
            this.panel1.Controls.Add(this.btnDeleteSupplier);
            this.panel1.Controls.Add(this.btnAddSupplier);
            this.panel1.Controls.Add(this.lblSearchSupplier);
            this.panel1.Controls.Add(this.txtSearchSupplier);
            this.panel1.Controls.Add(this.txtContactNo);
            this.panel1.Controls.Add(this.lblContactNo);
            this.panel1.Controls.Add(this.lblAddress);
            this.panel1.Controls.Add(this.btnUpdateSupplier);
            this.panel1.Controls.Add(this.txtSupplierName);
            this.panel1.Controls.Add(this.lblSupplierName);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1168, 206);
            this.panel1.TabIndex = 8;
            // 
            // txtAddress
            // 
            this.txtAddress.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAddress.Location = new System.Drawing.Point(204, 81);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(349, 30);
            this.txtAddress.TabIndex = 24;
            // 
            // btnDeleteSupplier
            // 
            this.btnDeleteSupplier.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.btnDeleteSupplier.FlatAppearance.BorderSize = 0;
            this.btnDeleteSupplier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteSupplier.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteSupplier.ForeColor = System.Drawing.Color.White;
            this.btnDeleteSupplier.Location = new System.Drawing.Point(747, 141);
            this.btnDeleteSupplier.Name = "btnDeleteSupplier";
            this.btnDeleteSupplier.Size = new System.Drawing.Size(180, 38);
            this.btnDeleteSupplier.TabIndex = 22;
            this.btnDeleteSupplier.Text = "DELETE";
            this.btnDeleteSupplier.UseVisualStyleBackColor = false;
            this.btnDeleteSupplier.Click += new System.EventHandler(this.btnDeleteSupplier_Click);
            // 
            // btnAddSupplier
            // 
            this.btnAddSupplier.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(80)))));
            this.btnAddSupplier.FlatAppearance.BorderSize = 0;
            this.btnAddSupplier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddSupplier.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddSupplier.ForeColor = System.Drawing.Color.White;
            this.btnAddSupplier.Location = new System.Drawing.Point(541, 141);
            this.btnAddSupplier.Name = "btnAddSupplier";
            this.btnAddSupplier.Size = new System.Drawing.Size(180, 38);
            this.btnAddSupplier.TabIndex = 21;
            this.btnAddSupplier.Text = "ADD SUPPLIER";
            this.btnAddSupplier.UseVisualStyleBackColor = false;
            this.btnAddSupplier.Click += new System.EventHandler(this.btnAddSupplier_Click);
            this.btnAddSupplier.Layout += new System.Windows.Forms.LayoutEventHandler(this.btnAddSupplier_Layout);
            // 
            // lblSearchSupplier
            // 
            this.lblSearchSupplier.AutoSize = true;
            this.lblSearchSupplier.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchSupplier.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblSearchSupplier.Location = new System.Drawing.Point(31, 148);
            this.lblSearchSupplier.Name = "lblSearchSupplier";
            this.lblSearchSupplier.Size = new System.Drawing.Size(128, 23);
            this.lblSearchSupplier.TabIndex = 17;
            this.lblSearchSupplier.Text = "Search Supplier";
            // 
            // txtSearchSupplier
            // 
            this.txtSearchSupplier.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchSupplier.Location = new System.Drawing.Point(204, 141);
            this.txtSearchSupplier.Name = "txtSearchSupplier";
            this.txtSearchSupplier.Size = new System.Drawing.Size(303, 30);
            this.txtSearchSupplier.TabIndex = 19;
            this.txtSearchSupplier.TextChanged += new System.EventHandler(this.txtSearchSupplier_TextChanged);
            // 
            // txtContactNo
            // 
            this.txtContactNo.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtContactNo.Location = new System.Drawing.Point(786, 19);
            this.txtContactNo.Name = "txtContactNo";
            this.txtContactNo.Size = new System.Drawing.Size(349, 30);
            this.txtContactNo.TabIndex = 20;
            // 
            // lblContactNo
            // 
            this.lblContactNo.AutoSize = true;
            this.lblContactNo.BackColor = System.Drawing.Color.Transparent;
            this.lblContactNo.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblContactNo.ForeColor = System.Drawing.Color.White;
            this.lblContactNo.Location = new System.Drawing.Point(589, 27);
            this.lblContactNo.Name = "lblContactNo";
            this.lblContactNo.Size = new System.Drawing.Size(143, 23);
            this.lblContactNo.TabIndex = 15;
            this.lblContactNo.Text = "Contact Number";
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.BackColor = System.Drawing.Color.Transparent;
            this.lblAddress.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddress.ForeColor = System.Drawing.Color.White;
            this.lblAddress.Location = new System.Drawing.Point(25, 84);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(74, 23);
            this.lblAddress.TabIndex = 13;
            this.lblAddress.Text = "Address";
            // 
            // btnUpdateSupplier
            // 
            this.btnUpdateSupplier.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(101)))), ((int)(((byte)(164)))));
            this.btnUpdateSupplier.FlatAppearance.BorderSize = 0;
            this.btnUpdateSupplier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateSupplier.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateSupplier.ForeColor = System.Drawing.Color.White;
            this.btnUpdateSupplier.Location = new System.Drawing.Point(954, 141);
            this.btnUpdateSupplier.Name = "btnUpdateSupplier";
            this.btnUpdateSupplier.Size = new System.Drawing.Size(180, 38);
            this.btnUpdateSupplier.TabIndex = 23;
            this.btnUpdateSupplier.Text = "UPDATE";
            this.btnUpdateSupplier.UseVisualStyleBackColor = false;
            this.btnUpdateSupplier.Click += new System.EventHandler(this.btnUpdateSupplier_Click);
            // 
            // txtSupplierName
            // 
            this.txtSupplierName.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSupplierName.Location = new System.Drawing.Point(204, 19);
            this.txtSupplierName.Name = "txtSupplierName";
            this.txtSupplierName.Size = new System.Drawing.Size(349, 30);
            this.txtSupplierName.TabIndex = 12;
            // 
            // lblSupplierName
            // 
            this.lblSupplierName.AutoSize = true;
            this.lblSupplierName.BackColor = System.Drawing.Color.Transparent;
            this.lblSupplierName.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSupplierName.ForeColor = System.Drawing.Color.White;
            this.lblSupplierName.Location = new System.Drawing.Point(25, 25);
            this.lblSupplierName.Name = "lblSupplierName";
            this.lblSupplierName.Size = new System.Drawing.Size(130, 23);
            this.lblSupplierName.TabIndex = 11;
            this.lblSupplierName.Text = "Supplier Name";
            // 
            // dgvSuppliers
            // 
            this.dgvSuppliers.AllowUserToAddRows = false;
            this.dgvSuppliers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSuppliers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSuppliers.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.SupplierID,
            this.SupplierName,
            this.ContactNo,
            this.Address});
            this.dgvSuppliers.Location = new System.Drawing.Point(3, 203);
            this.dgvSuppliers.Name = "dgvSuppliers";
            this.dgvSuppliers.ReadOnly = true;
            this.dgvSuppliers.RowHeadersWidth = 51;
            this.dgvSuppliers.RowTemplate.Height = 24;
            this.dgvSuppliers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSuppliers.Size = new System.Drawing.Size(1168, 460);
            this.dgvSuppliers.TabIndex = 7;
            this.dgvSuppliers.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSuppliers_CellClick);
            this.dgvSuppliers.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSuppliers_CellContentClick);
            // 
            // SupplierID
            // 
            this.SupplierID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.AllCells;
            this.SupplierID.DataPropertyName = "SupplierID";
            this.SupplierID.HeaderText = "SupplierID";
            this.SupplierID.MinimumWidth = 10;
            this.SupplierID.Name = "SupplierID";
            this.SupplierID.ReadOnly = true;
            this.SupplierID.Width = 154;
            // 
            // SupplierName
            // 
            this.SupplierName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.SupplierName.DataPropertyName = "SupplierName";
            this.SupplierName.HeaderText = "SupplierName";
            this.SupplierName.MinimumWidth = 6;
            this.SupplierName.Name = "SupplierName";
            this.SupplierName.ReadOnly = true;
            this.SupplierName.Width = 203;
            // 
            // ContactNo
            // 
            this.ContactNo.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.ContactNo.DataPropertyName = "ContactNo";
            this.ContactNo.FillWeight = 200F;
            this.ContactNo.HeaderText = "ContactNo";
            this.ContactNo.MinimumWidth = 6;
            this.ContactNo.Name = "ContactNo";
            this.ContactNo.ReadOnly = true;
            this.ContactNo.Width = 220;
            // 
            // Address
            // 
            this.Address.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Address.DataPropertyName = "Address";
            this.Address.HeaderText = "Address";
            this.Address.MinimumWidth = 6;
            this.Address.Name = "Address";
            this.Address.ReadOnly = true;
            // 
            // dataGridView6
            // 
            this.dataGridView6.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView6.Location = new System.Drawing.Point(564, 355);
            this.dataGridView6.Name = "dataGridView6";
            this.dataGridView6.RowHeadersWidth = 51;
            this.dataGridView6.RowTemplate.Height = 24;
            this.dataGridView6.Size = new System.Drawing.Size(126, 45);
            this.dataGridView6.TabIndex = 6;
            // 
            // dataGridView5
            // 
            this.dataGridView5.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView5.Location = new System.Drawing.Point(556, 347);
            this.dataGridView5.Name = "dataGridView5";
            this.dataGridView5.RowHeadersWidth = 51;
            this.dataGridView5.RowTemplate.Height = 24;
            this.dataGridView5.Size = new System.Drawing.Size(126, 45);
            this.dataGridView5.TabIndex = 5;
            // 
            // dataGridView4
            // 
            this.dataGridView4.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView4.Location = new System.Drawing.Point(548, 339);
            this.dataGridView4.Name = "dataGridView4";
            this.dataGridView4.RowHeadersWidth = 51;
            this.dataGridView4.RowTemplate.Height = 24;
            this.dataGridView4.Size = new System.Drawing.Size(126, 45);
            this.dataGridView4.TabIndex = 4;
            // 
            // dataGridView3
            // 
            this.dataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView3.Location = new System.Drawing.Point(540, 331);
            this.dataGridView3.Name = "dataGridView3";
            this.dataGridView3.RowHeadersWidth = 51;
            this.dataGridView3.RowTemplate.Height = 24;
            this.dataGridView3.Size = new System.Drawing.Size(126, 45);
            this.dataGridView3.TabIndex = 3;
            // 
            // dataGridView2
            // 
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Location = new System.Drawing.Point(532, 323);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowHeadersWidth = 51;
            this.dataGridView2.RowTemplate.Height = 24;
            this.dataGridView2.Size = new System.Drawing.Size(126, 45);
            this.dataGridView2.TabIndex = 2;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(524, 315);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(126, 45);
            this.dataGridView1.TabIndex = 1;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.panelProductInput);
            this.tabPage1.Controls.Add(this.dgvProducts);
            this.tabPage1.Location = new System.Drawing.Point(4, 40);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1174, 659);
            this.tabPage1.TabIndex = 2;
            this.tabPage1.Text = "Products";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // panelProductInput
            // 
            this.panelProductInput.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(50)))), ((int)(((byte)(78)))));
            this.panelProductInput.Controls.Add(this.btnDeleteProduct);
            this.panelProductInput.Controls.Add(this.btnAddProduct);
            this.panelProductInput.Controls.Add(this.lblSearchProduct);
            this.panelProductInput.Controls.Add(this.txtSearchProduct);
            this.panelProductInput.Controls.Add(this.txtQuantity);
            this.panelProductInput.Controls.Add(this.lblQuantity);
            this.panelProductInput.Controls.Add(this.cmbSupplier);
            this.panelProductInput.Controls.Add(this.lblSupplier);
            this.panelProductInput.Controls.Add(this.cmbCategory);
            this.panelProductInput.Controls.Add(this.label1);
            this.panelProductInput.Controls.Add(this.btnUpdateProduct);
            this.panelProductInput.Controls.Add(this.txtProductName);
            this.panelProductInput.Controls.Add(this.lblProductName);
            this.panelProductInput.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelProductInput.Location = new System.Drawing.Point(3, 3);
            this.panelProductInput.Name = "panelProductInput";
            this.panelProductInput.Size = new System.Drawing.Size(1168, 206);
            this.panelProductInput.TabIndex = 3;
            this.panelProductInput.Paint += new System.Windows.Forms.PaintEventHandler(this.panelProductInput_Paint);
            // 
            // btnDeleteProduct
            // 
            this.btnDeleteProduct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.btnDeleteProduct.FlatAppearance.BorderSize = 0;
            this.btnDeleteProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteProduct.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteProduct.ForeColor = System.Drawing.Color.White;
            this.btnDeleteProduct.Location = new System.Drawing.Point(747, 141);
            this.btnDeleteProduct.Name = "btnDeleteProduct";
            this.btnDeleteProduct.Size = new System.Drawing.Size(180, 38);
            this.btnDeleteProduct.TabIndex = 9;
            this.btnDeleteProduct.Text = "DELETE";
            this.btnDeleteProduct.UseVisualStyleBackColor = false;
            this.btnDeleteProduct.Click += new System.EventHandler(this.btnDeleteProduct_Click_1);
            // 
            // btnAddProduct
            // 
            this.btnAddProduct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(80)))));
            this.btnAddProduct.FlatAppearance.BorderSize = 0;
            this.btnAddProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddProduct.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddProduct.ForeColor = System.Drawing.Color.White;
            this.btnAddProduct.Location = new System.Drawing.Point(541, 141);
            this.btnAddProduct.Name = "btnAddProduct";
            this.btnAddProduct.Size = new System.Drawing.Size(180, 38);
            this.btnAddProduct.TabIndex = 8;
            this.btnAddProduct.Text = "ADD PRODUCT";
            this.btnAddProduct.UseVisualStyleBackColor = false;
            this.btnAddProduct.Click += new System.EventHandler(this.btnAddProduct_Click_1);
            // 
            // lblSearchProduct
            // 
            this.lblSearchProduct.AutoSize = true;
            this.lblSearchProduct.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchProduct.ForeColor = System.Drawing.Color.RoyalBlue;
            this.lblSearchProduct.Location = new System.Drawing.Point(31, 148);
            this.lblSearchProduct.Name = "lblSearchProduct";
            this.lblSearchProduct.Size = new System.Drawing.Size(126, 23);
            this.lblSearchProduct.TabIndex = 6;
            this.lblSearchProduct.Text = "Search Product";
            // 
            // txtSearchProduct
            // 
            this.txtSearchProduct.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchProduct.Location = new System.Drawing.Point(204, 141);
            this.txtSearchProduct.Name = "txtSearchProduct";
            this.txtSearchProduct.Size = new System.Drawing.Size(303, 30);
            this.txtSearchProduct.TabIndex = 7;
            this.txtSearchProduct.TextChanged += new System.EventHandler(this.txtSearchProduct_TextChanged_1);
            // 
            // txtQuantity
            // 
            this.txtQuantity.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtQuantity.Location = new System.Drawing.Point(786, 78);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(191, 30);
            this.txtQuantity.TabIndex = 7;
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.BackColor = System.Drawing.Color.Transparent;
            this.lblQuantity.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuantity.ForeColor = System.Drawing.Color.White;
            this.lblQuantity.Location = new System.Drawing.Point(589, 84);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(80, 23);
            this.lblQuantity.TabIndex = 6;
            this.lblQuantity.Text = "Quantity";
            // 
            // cmbSupplier
            // 
            this.cmbSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSupplier.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbSupplier.FormattingEnabled = true;
            this.cmbSupplier.Location = new System.Drawing.Point(786, 19);
            this.cmbSupplier.Name = "cmbSupplier";
            this.cmbSupplier.Size = new System.Drawing.Size(349, 31);
            this.cmbSupplier.TabIndex = 5;
            // 
            // lblSupplier
            // 
            this.lblSupplier.AutoSize = true;
            this.lblSupplier.BackColor = System.Drawing.Color.Transparent;
            this.lblSupplier.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSupplier.ForeColor = System.Drawing.Color.White;
            this.lblSupplier.Location = new System.Drawing.Point(589, 27);
            this.lblSupplier.Name = "lblSupplier";
            this.lblSupplier.Size = new System.Drawing.Size(78, 23);
            this.lblSupplier.TabIndex = 4;
            this.lblSupplier.Text = "Supplier";
            // 
            // cmbCategory
            // 
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbCategory.FormattingEnabled = true;
            this.cmbCategory.Location = new System.Drawing.Point(204, 81);
            this.cmbCategory.Name = "cmbCategory";
            this.cmbCategory.Size = new System.Drawing.Size(349, 31);
            this.cmbCategory.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(25, 84);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(84, 23);
            this.label1.TabIndex = 2;
            this.label1.Text = "Category";
            // 
            // btnUpdateProduct
            // 
            this.btnUpdateProduct.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(101)))), ((int)(((byte)(164)))));
            this.btnUpdateProduct.FlatAppearance.BorderSize = 0;
            this.btnUpdateProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateProduct.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateProduct.ForeColor = System.Drawing.Color.White;
            this.btnUpdateProduct.Location = new System.Drawing.Point(955, 141);
            this.btnUpdateProduct.Name = "btnUpdateProduct";
            this.btnUpdateProduct.Size = new System.Drawing.Size(180, 38);
            this.btnUpdateProduct.TabIndex = 10;
            this.btnUpdateProduct.Text = "UPDATE";
            this.btnUpdateProduct.UseVisualStyleBackColor = false;
            this.btnUpdateProduct.Click += new System.EventHandler(this.btnUpdateProduct_Click_1);
            // 
            // txtProductName
            // 
            this.txtProductName.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProductName.Location = new System.Drawing.Point(204, 19);
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.Size = new System.Drawing.Size(349, 30);
            this.txtProductName.TabIndex = 1;
            // 
            // lblProductName
            // 
            this.lblProductName.AutoSize = true;
            this.lblProductName.BackColor = System.Drawing.Color.Transparent;
            this.lblProductName.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProductName.ForeColor = System.Drawing.Color.White;
            this.lblProductName.Location = new System.Drawing.Point(25, 25);
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.Size = new System.Drawing.Size(125, 23);
            this.lblProductName.TabIndex = 0;
            this.lblProductName.Text = "Product Name";
            // 
            // dgvProducts
            // 
            this.dgvProducts.AllowUserToAddRows = false;
            this.dgvProducts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvProducts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvProducts.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvProducts.Location = new System.Drawing.Point(3, 208);
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.ReadOnly = true;
            this.dgvProducts.RowHeadersWidth = 51;
            this.dgvProducts.RowTemplate.Height = 24;
            this.dgvProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProducts.Size = new System.Drawing.Size(1168, 448);
            this.dgvProducts.TabIndex = 0;
            this.dgvProducts.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProducts_CellClick);
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.panelPurchaseInput);
            this.tabPage4.Controls.Add(this.dgvPurchases);
            this.tabPage4.Location = new System.Drawing.Point(4, 40);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage4.Size = new System.Drawing.Size(1174, 659);
            this.tabPage4.TabIndex = 4;
            this.tabPage4.Text = "Purchases";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // panelPurchaseInput
            // 
            this.panelPurchaseInput.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(50)))), ((int)(((byte)(78)))));
            this.panelPurchaseInput.Controls.Add(this.btnUpdatePurchase);
            this.panelPurchaseInput.Controls.Add(this.btnDeletePurchase);
            this.panelPurchaseInput.Controls.Add(this.btnCreatePurchase);
            this.panelPurchaseInput.Controls.Add(this.lblStatus);
            this.panelPurchaseInput.Controls.Add(this.cmbPurchaseStatus);
            this.panelPurchaseInput.Controls.Add(this.lblSupplier1);
            this.panelPurchaseInput.Controls.Add(this.dtpPurchaseDate);
            this.panelPurchaseInput.Controls.Add(this.cmbPurchaseSupplier);
            this.panelPurchaseInput.Controls.Add(this.lblPurchaseDate);
            this.panelPurchaseInput.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelPurchaseInput.Location = new System.Drawing.Point(3, 3);
            this.panelPurchaseInput.Name = "panelPurchaseInput";
            this.panelPurchaseInput.Size = new System.Drawing.Size(1168, 206);
            this.panelPurchaseInput.TabIndex = 1;
            // 
            // btnDeletePurchase
            // 
            this.btnDeletePurchase.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.btnDeletePurchase.FlatAppearance.BorderSize = 0;
            this.btnDeletePurchase.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeletePurchase.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeletePurchase.ForeColor = System.Drawing.Color.White;
            this.btnDeletePurchase.Location = new System.Drawing.Point(747, 141);
            this.btnDeletePurchase.Name = "btnDeletePurchase";
            this.btnDeletePurchase.Size = new System.Drawing.Size(180, 38);
            this.btnDeletePurchase.TabIndex = 10;
            this.btnDeletePurchase.Text = "DELETE";
            this.btnDeletePurchase.UseVisualStyleBackColor = false;
            this.btnDeletePurchase.Click += new System.EventHandler(this.btnDeletePurchase_Click1);
            // 
            // btnCreatePurchase
            // 
            this.btnCreatePurchase.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(80)))));
            this.btnCreatePurchase.FlatAppearance.BorderSize = 0;
            this.btnCreatePurchase.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreatePurchase.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCreatePurchase.ForeColor = System.Drawing.Color.White;
            this.btnCreatePurchase.Location = new System.Drawing.Point(541, 141);
            this.btnCreatePurchase.Name = "btnCreatePurchase";
            this.btnCreatePurchase.Size = new System.Drawing.Size(180, 38);
            this.btnCreatePurchase.TabIndex = 9;
            this.btnCreatePurchase.Text = "CREATE PURCHASE";
            this.btnCreatePurchase.UseVisualStyleBackColor = false;
            this.btnCreatePurchase.ClientSizeChanged += new System.EventHandler(this.btnCreatePurchase_ClientSizeChanged);
            this.btnCreatePurchase.Click += new System.EventHandler(this.btnCreatePurchase_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.ForeColor = System.Drawing.Color.White;
            this.lblStatus.Location = new System.Drawing.Point(25, 84);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(60, 23);
            this.lblStatus.TabIndex = 7;
            this.lblStatus.Text = "Status";
            // 
            // cmbPurchaseStatus
            // 
            this.cmbPurchaseStatus.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbPurchaseStatus.FormattingEnabled = true;
            this.cmbPurchaseStatus.Location = new System.Drawing.Point(204, 81);
            this.cmbPurchaseStatus.Name = "cmbPurchaseStatus";
            this.cmbPurchaseStatus.Size = new System.Drawing.Size(349, 31);
            this.cmbPurchaseStatus.TabIndex = 8;
            // 
            // lblSupplier1
            // 
            this.lblSupplier1.AutoSize = true;
            this.lblSupplier1.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSupplier1.ForeColor = System.Drawing.Color.White;
            this.lblSupplier1.Location = new System.Drawing.Point(25, 25);
            this.lblSupplier1.Name = "lblSupplier1";
            this.lblSupplier1.Size = new System.Drawing.Size(78, 23);
            this.lblSupplier1.TabIndex = 2;
            this.lblSupplier1.Text = "Supplier";
            // 
            // dtpPurchaseDate
            // 
            this.dtpPurchaseDate.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpPurchaseDate.Location = new System.Drawing.Point(786, 19);
            this.dtpPurchaseDate.Name = "dtpPurchaseDate";
            this.dtpPurchaseDate.Size = new System.Drawing.Size(349, 30);
            this.dtpPurchaseDate.TabIndex = 6;
            // 
            // cmbPurchaseSupplier
            // 
            this.cmbPurchaseSupplier.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbPurchaseSupplier.FormattingEnabled = true;
            this.cmbPurchaseSupplier.Location = new System.Drawing.Point(204, 19);
            this.cmbPurchaseSupplier.Name = "cmbPurchaseSupplier";
            this.cmbPurchaseSupplier.Size = new System.Drawing.Size(349, 31);
            this.cmbPurchaseSupplier.TabIndex = 3;
            // 
            // lblPurchaseDate
            // 
            this.lblPurchaseDate.AutoSize = true;
            this.lblPurchaseDate.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPurchaseDate.ForeColor = System.Drawing.Color.White;
            this.lblPurchaseDate.Location = new System.Drawing.Point(589, 27);
            this.lblPurchaseDate.Name = "lblPurchaseDate";
            this.lblPurchaseDate.Size = new System.Drawing.Size(123, 23);
            this.lblPurchaseDate.TabIndex = 5;
            this.lblPurchaseDate.Text = "Purchase Date";
            this.lblPurchaseDate.Click += new System.EventHandler(this.lblPurchaseDate_Click);
            // 
            // dgvPurchases
            // 
            this.dgvPurchases.AllowUserToAddRows = false;
            this.dgvPurchases.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPurchases.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPurchases.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.PurchaseID,
            this.PurchaseDate,
            this.Status});
            this.dgvPurchases.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvPurchases.Location = new System.Drawing.Point(3, 206);
            this.dgvPurchases.Name = "dgvPurchases";
            this.dgvPurchases.ReadOnly = true;
            this.dgvPurchases.RowHeadersWidth = 51;
            this.dgvPurchases.RowTemplate.Height = 24;
            this.dgvPurchases.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPurchases.Size = new System.Drawing.Size(1168, 450);
            this.dgvPurchases.TabIndex = 0;
            this.dgvPurchases.Click += new System.EventHandler(this.dgvPurchases_Click);
            // 
            // PurchaseID
            // 
            this.PurchaseID.DataPropertyName = "PurchaseID";
            this.PurchaseID.HeaderText = "PurchaseID";
            this.PurchaseID.MinimumWidth = 6;
            this.PurchaseID.Name = "PurchaseID";
            this.PurchaseID.ReadOnly = true;
            // 
            // PurchaseDate
            // 
            this.PurchaseDate.DataPropertyName = "PurchaseDate";
            this.PurchaseDate.HeaderText = "PurchaseDate";
            this.PurchaseDate.MinimumWidth = 6;
            this.PurchaseDate.Name = "PurchaseDate";
            this.PurchaseDate.ReadOnly = true;
            // 
            // Status
            // 
            this.Status.DataPropertyName = "Status";
            this.Status.HeaderText = "Status";
            this.Status.MinimumWidth = 6;
            this.Status.Name = "Status";
            this.Status.ReadOnly = true;
            // 
            // tabPage5
            // 
            this.tabPage5.Controls.Add(this.panelPurchaseDetailInput);
            this.tabPage5.Controls.Add(this.dgvPurchaseDetails);
            this.tabPage5.Location = new System.Drawing.Point(4, 40);
            this.tabPage5.Name = "tabPage5";
            this.tabPage5.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage5.Size = new System.Drawing.Size(1174, 659);
            this.tabPage5.TabIndex = 5;
            this.tabPage5.Text = "Purchase Details";
            this.tabPage5.UseVisualStyleBackColor = true;
            // 
            // panelPurchaseDetailInput
            // 
            this.panelPurchaseDetailInput.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(50)))), ((int)(((byte)(78)))));
            this.panelPurchaseDetailInput.Controls.Add(this.label3);
            this.panelPurchaseDetailInput.Controls.Add(this.txtSearchPurchaseDetail);
            this.panelPurchaseDetailInput.Controls.Add(this.btnDeletePurchaseDetail);
            this.panelPurchaseDetailInput.Controls.Add(this.btnUpdatePurchaseDetail);
            this.panelPurchaseDetailInput.Controls.Add(this.cmbDetailProduct);
            this.panelPurchaseDetailInput.Controls.Add(this.txtDetailCost);
            this.panelPurchaseDetailInput.Controls.Add(this.txtDetailQuantity);
            this.panelPurchaseDetailInput.Controls.Add(this.lblCost);
            this.panelPurchaseDetailInput.Controls.Add(this.lblPurchaseID);
            this.panelPurchaseDetailInput.Controls.Add(this.label2);
            this.panelPurchaseDetailInput.Controls.Add(this.btnAddPurchaseDetail);
            this.panelPurchaseDetailInput.Controls.Add(this.cmbDetailPurchase);
            this.panelPurchaseDetailInput.Controls.Add(this.lblProduct);
            this.panelPurchaseDetailInput.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelPurchaseDetailInput.Location = new System.Drawing.Point(3, 3);
            this.panelPurchaseDetailInput.Name = "panelPurchaseDetailInput";
            this.panelPurchaseDetailInput.Size = new System.Drawing.Size(1168, 206);
            this.panelPurchaseDetailInput.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label3.Location = new System.Drawing.Point(31, 148);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(135, 23);
            this.label3.TabIndex = 14;
            this.label3.Text = "Search Purchase";
            // 
            // txtSearchPurchaseDetail
            // 
            this.txtSearchPurchaseDetail.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchPurchaseDetail.Location = new System.Drawing.Point(204, 141);
            this.txtSearchPurchaseDetail.Name = "txtSearchPurchaseDetail";
            this.txtSearchPurchaseDetail.Size = new System.Drawing.Size(303, 30);
            this.txtSearchPurchaseDetail.TabIndex = 15;
            this.txtSearchPurchaseDetail.TextChanged += new System.EventHandler(this.txtSearchPurchaseDetail_TextChanged);
            // 
            // btnDeletePurchaseDetail
            // 
            this.btnDeletePurchaseDetail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.btnDeletePurchaseDetail.FlatAppearance.BorderSize = 0;
            this.btnDeletePurchaseDetail.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeletePurchaseDetail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeletePurchaseDetail.ForeColor = System.Drawing.Color.White;
            this.btnDeletePurchaseDetail.Location = new System.Drawing.Point(747, 141);
            this.btnDeletePurchaseDetail.Name = "btnDeletePurchaseDetail";
            this.btnDeletePurchaseDetail.Size = new System.Drawing.Size(180, 38);
            this.btnDeletePurchaseDetail.TabIndex = 13;
            this.btnDeletePurchaseDetail.Text = "DELETE";
            this.btnDeletePurchaseDetail.UseVisualStyleBackColor = false;
            this.btnDeletePurchaseDetail.Click += new System.EventHandler(this.btnDeletePurchaseDetail_Click);
            // 
            // btnUpdatePurchaseDetail
            // 
            this.btnUpdatePurchaseDetail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(101)))), ((int)(((byte)(164)))));
            this.btnUpdatePurchaseDetail.FlatAppearance.BorderSize = 0;
            this.btnUpdatePurchaseDetail.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdatePurchaseDetail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdatePurchaseDetail.ForeColor = System.Drawing.Color.White;
            this.btnUpdatePurchaseDetail.Location = new System.Drawing.Point(955, 141);
            this.btnUpdatePurchaseDetail.Name = "btnUpdatePurchaseDetail";
            this.btnUpdatePurchaseDetail.Size = new System.Drawing.Size(180, 38);
            this.btnUpdatePurchaseDetail.TabIndex = 12;
            this.btnUpdatePurchaseDetail.Text = "UPDATE";
            this.btnUpdatePurchaseDetail.UseVisualStyleBackColor = false;
            this.btnUpdatePurchaseDetail.Click += new System.EventHandler(this.btnUpdatePurchaseDetail_Click);
            // 
            // cmbDetailProduct
            // 
            this.cmbDetailProduct.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDetailProduct.FormattingEnabled = true;
            this.cmbDetailProduct.Location = new System.Drawing.Point(786, 19);
            this.cmbDetailProduct.Name = "cmbDetailProduct";
            this.cmbDetailProduct.Size = new System.Drawing.Size(349, 31);
            this.cmbDetailProduct.TabIndex = 6;
            // 
            // txtDetailCost
            // 
            this.txtDetailCost.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDetailCost.Location = new System.Drawing.Point(786, 78);
            this.txtDetailCost.Name = "txtDetailCost";
            this.txtDetailCost.Size = new System.Drawing.Size(191, 30);
            this.txtDetailCost.TabIndex = 9;
            // 
            // txtDetailQuantity
            // 
            this.txtDetailQuantity.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDetailQuantity.Location = new System.Drawing.Point(204, 81);
            this.txtDetailQuantity.Name = "txtDetailQuantity";
            this.txtDetailQuantity.Size = new System.Drawing.Size(349, 30);
            this.txtDetailQuantity.TabIndex = 11;
            this.txtDetailQuantity.TextChanged += new System.EventHandler(this.txtDetailQuantity_TextChanged);
            // 
            // lblCost
            // 
            this.lblCost.AutoSize = true;
            this.lblCost.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCost.ForeColor = System.Drawing.Color.White;
            this.lblCost.Location = new System.Drawing.Point(589, 81);
            this.lblCost.Name = "lblCost";
            this.lblCost.Size = new System.Drawing.Size(84, 23);
            this.lblCost.TabIndex = 7;
            this.lblCost.Text = "Unit Cost";
            // 
            // lblPurchaseID
            // 
            this.lblPurchaseID.AutoSize = true;
            this.lblPurchaseID.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPurchaseID.ForeColor = System.Drawing.Color.White;
            this.lblPurchaseID.Location = new System.Drawing.Point(25, 25);
            this.lblPurchaseID.Name = "lblPurchaseID";
            this.lblPurchaseID.Size = new System.Drawing.Size(132, 23);
            this.lblPurchaseID.TabIndex = 3;
            this.lblPurchaseID.Text = "Purchase Order";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(25, 84);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(80, 23);
            this.label2.TabIndex = 8;
            this.label2.Text = "Quantity";
            // 
            // btnAddPurchaseDetail
            // 
            this.btnAddPurchaseDetail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(80)))));
            this.btnAddPurchaseDetail.FlatAppearance.BorderSize = 0;
            this.btnAddPurchaseDetail.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddPurchaseDetail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddPurchaseDetail.ForeColor = System.Drawing.Color.White;
            this.btnAddPurchaseDetail.Location = new System.Drawing.Point(541, 141);
            this.btnAddPurchaseDetail.Name = "btnAddPurchaseDetail";
            this.btnAddPurchaseDetail.Size = new System.Drawing.Size(180, 38);
            this.btnAddPurchaseDetail.TabIndex = 10;
            this.btnAddPurchaseDetail.Text = "ADD PRODUCT";
            this.btnAddPurchaseDetail.UseVisualStyleBackColor = false;
            this.btnAddPurchaseDetail.Click += new System.EventHandler(this.btnAddPurchaseDetail_Click);
            // 
            // cmbDetailPurchase
            // 
            this.cmbDetailPurchase.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDetailPurchase.ForeColor = System.Drawing.SystemColors.WindowText;
            this.cmbDetailPurchase.FormattingEnabled = true;
            this.cmbDetailPurchase.Location = new System.Drawing.Point(204, 19);
            this.cmbDetailPurchase.Name = "cmbDetailPurchase";
            this.cmbDetailPurchase.Size = new System.Drawing.Size(349, 31);
            this.cmbDetailPurchase.TabIndex = 4;
            // 
            // lblProduct
            // 
            this.lblProduct.AutoSize = true;
            this.lblProduct.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProduct.ForeColor = System.Drawing.Color.White;
            this.lblProduct.Location = new System.Drawing.Point(589, 27);
            this.lblProduct.Name = "lblProduct";
            this.lblProduct.Size = new System.Drawing.Size(73, 23);
            this.lblProduct.TabIndex = 5;
            this.lblProduct.Text = "Product";
            // 
            // dgvPurchaseDetails
            // 
            this.dgvPurchaseDetails.AllowUserToAddRows = false;
            this.dgvPurchaseDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPurchaseDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPurchaseDetails.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvPurchaseDetails.Location = new System.Drawing.Point(3, 206);
            this.dgvPurchaseDetails.Name = "dgvPurchaseDetails";
            this.dgvPurchaseDetails.ReadOnly = true;
            this.dgvPurchaseDetails.RowHeadersWidth = 51;
            this.dgvPurchaseDetails.RowTemplate.Height = 24;
            this.dgvPurchaseDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPurchaseDetails.Size = new System.Drawing.Size(1168, 450);
            this.dgvPurchaseDetails.TabIndex = 0;
            this.dgvPurchaseDetails.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvPurchaseDetails_CellClick);
            // 
            // tabPage6
            // 
            this.tabPage6.Controls.Add(this.panelDeliveryInput);
            this.tabPage6.Controls.Add(this.dgvDeliveries);
            this.tabPage6.Location = new System.Drawing.Point(4, 40);
            this.tabPage6.Name = "tabPage6";
            this.tabPage6.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage6.Size = new System.Drawing.Size(1174, 659);
            this.tabPage6.TabIndex = 6;
            this.tabPage6.Text = "Deliveries";
            this.tabPage6.UseVisualStyleBackColor = true;
            // 
            // panelDeliveryInput
            // 
            this.panelDeliveryInput.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(50)))), ((int)(((byte)(78)))));
            this.panelDeliveryInput.Controls.Add(this.dtpDeliveryDate);
            this.panelDeliveryInput.Controls.Add(this.label4);
            this.panelDeliveryInput.Controls.Add(this.txtSearchDelivery);
            this.panelDeliveryInput.Controls.Add(this.btnDeleteDelivery);
            this.panelDeliveryInput.Controls.Add(this.btnUpdateDelivery);
            this.panelDeliveryInput.Controls.Add(this.cmbDeliveryProduct);
            this.panelDeliveryInput.Controls.Add(this.txtUnitCost);
            this.panelDeliveryInput.Controls.Add(this.label5);
            this.panelDeliveryInput.Controls.Add(this.lblDeliveryPurchase);
            this.panelDeliveryInput.Controls.Add(this.lblDeliveryDate);
            this.panelDeliveryInput.Controls.Add(this.btnAddDelivery);
            this.panelDeliveryInput.Controls.Add(this.cmbDeliveryPurchase);
            this.panelDeliveryInput.Controls.Add(this.label8);
            this.panelDeliveryInput.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelDeliveryInput.Location = new System.Drawing.Point(3, 3);
            this.panelDeliveryInput.Name = "panelDeliveryInput";
            this.panelDeliveryInput.Size = new System.Drawing.Size(1168, 206);
            this.panelDeliveryInput.TabIndex = 3;
            // 
            // dtpDeliveryDate
            // 
            this.dtpDeliveryDate.CalendarFont = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDeliveryDate.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDeliveryDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDeliveryDate.Location = new System.Drawing.Point(204, 81);
            this.dtpDeliveryDate.Name = "dtpDeliveryDate";
            this.dtpDeliveryDate.Size = new System.Drawing.Size(191, 30);
            this.dtpDeliveryDate.TabIndex = 16;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label4.Location = new System.Drawing.Point(31, 148);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(126, 23);
            this.label4.TabIndex = 14;
            this.label4.Text = "Search Product";
            // 
            // txtSearchDelivery
            // 
            this.txtSearchDelivery.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchDelivery.Location = new System.Drawing.Point(204, 141);
            this.txtSearchDelivery.Name = "txtSearchDelivery";
            this.txtSearchDelivery.Size = new System.Drawing.Size(303, 30);
            this.txtSearchDelivery.TabIndex = 15;
            this.txtSearchDelivery.TextChanged += new System.EventHandler(this.txtSearchDelivery_TextChanged);
            // 
            // btnDeleteDelivery
            // 
            this.btnDeleteDelivery.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.btnDeleteDelivery.FlatAppearance.BorderSize = 0;
            this.btnDeleteDelivery.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteDelivery.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteDelivery.ForeColor = System.Drawing.Color.White;
            this.btnDeleteDelivery.Location = new System.Drawing.Point(747, 141);
            this.btnDeleteDelivery.Name = "btnDeleteDelivery";
            this.btnDeleteDelivery.Size = new System.Drawing.Size(180, 38);
            this.btnDeleteDelivery.TabIndex = 13;
            this.btnDeleteDelivery.Text = "DELETE";
            this.btnDeleteDelivery.UseVisualStyleBackColor = false;
            this.btnDeleteDelivery.Click += new System.EventHandler(this.btnDeleteDelivery_Click);
            // 
            // btnUpdateDelivery
            // 
            this.btnUpdateDelivery.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(101)))), ((int)(((byte)(164)))));
            this.btnUpdateDelivery.FlatAppearance.BorderSize = 0;
            this.btnUpdateDelivery.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateDelivery.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateDelivery.ForeColor = System.Drawing.Color.White;
            this.btnUpdateDelivery.Location = new System.Drawing.Point(955, 141);
            this.btnUpdateDelivery.Name = "btnUpdateDelivery";
            this.btnUpdateDelivery.Size = new System.Drawing.Size(180, 38);
            this.btnUpdateDelivery.TabIndex = 12;
            this.btnUpdateDelivery.Text = "UPDATE";
            this.btnUpdateDelivery.UseVisualStyleBackColor = false;
            this.btnUpdateDelivery.Click += new System.EventHandler(this.btnUpdateDelivery_Click);
            // 
            // cmbDeliveryProduct
            // 
            this.cmbDeliveryProduct.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDeliveryProduct.FormattingEnabled = true;
            this.cmbDeliveryProduct.Location = new System.Drawing.Point(786, 19);
            this.cmbDeliveryProduct.Name = "cmbDeliveryProduct";
            this.cmbDeliveryProduct.Size = new System.Drawing.Size(349, 31);
            this.cmbDeliveryProduct.TabIndex = 6;
            // 
            // txtUnitCost
            // 
            this.txtUnitCost.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUnitCost.Location = new System.Drawing.Point(786, 78);
            this.txtUnitCost.Name = "txtUnitCost";
            this.txtUnitCost.Size = new System.Drawing.Size(191, 30);
            this.txtUnitCost.TabIndex = 9;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(589, 81);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(84, 23);
            this.label5.TabIndex = 7;
            this.label5.Text = "Unit Cost";
            // 
            // lblDeliveryPurchase
            // 
            this.lblDeliveryPurchase.AutoSize = true;
            this.lblDeliveryPurchase.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDeliveryPurchase.ForeColor = System.Drawing.Color.White;
            this.lblDeliveryPurchase.Location = new System.Drawing.Point(25, 25);
            this.lblDeliveryPurchase.Name = "lblDeliveryPurchase";
            this.lblDeliveryPurchase.Size = new System.Drawing.Size(103, 23);
            this.lblDeliveryPurchase.TabIndex = 3;
            this.lblDeliveryPurchase.Text = "Purchase ID";
            // 
            // lblDeliveryDate
            // 
            this.lblDeliveryDate.AutoSize = true;
            this.lblDeliveryDate.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDeliveryDate.ForeColor = System.Drawing.Color.White;
            this.lblDeliveryDate.Location = new System.Drawing.Point(25, 84);
            this.lblDeliveryDate.Name = "lblDeliveryDate";
            this.lblDeliveryDate.Size = new System.Drawing.Size(120, 23);
            this.lblDeliveryDate.TabIndex = 8;
            this.lblDeliveryDate.Text = "Delivery Date";
            // 
            // btnAddDelivery
            // 
            this.btnAddDelivery.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(80)))));
            this.btnAddDelivery.FlatAppearance.BorderSize = 0;
            this.btnAddDelivery.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddDelivery.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddDelivery.ForeColor = System.Drawing.Color.White;
            this.btnAddDelivery.Location = new System.Drawing.Point(541, 141);
            this.btnAddDelivery.Name = "btnAddDelivery";
            this.btnAddDelivery.Size = new System.Drawing.Size(180, 38);
            this.btnAddDelivery.TabIndex = 10;
            this.btnAddDelivery.Text = "ADD DELIVERY";
            this.btnAddDelivery.UseVisualStyleBackColor = false;
            this.btnAddDelivery.Click += new System.EventHandler(this.btnAddDelivery_Click);
            // 
            // cmbDeliveryPurchase
            // 
            this.cmbDeliveryPurchase.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDeliveryPurchase.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDeliveryPurchase.ForeColor = System.Drawing.SystemColors.WindowText;
            this.cmbDeliveryPurchase.FormattingEnabled = true;
            this.cmbDeliveryPurchase.Location = new System.Drawing.Point(204, 19);
            this.cmbDeliveryPurchase.Name = "cmbDeliveryPurchase";
            this.cmbDeliveryPurchase.Size = new System.Drawing.Size(349, 31);
            this.cmbDeliveryPurchase.TabIndex = 4;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(589, 27);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(73, 23);
            this.label8.TabIndex = 5;
            this.label8.Text = "Product";
            // 
            // dgvDeliveries
            // 
            this.dgvDeliveries.AllowUserToAddRows = false;
            this.dgvDeliveries.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDeliveries.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDeliveries.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvDeliveries.Location = new System.Drawing.Point(3, 207);
            this.dgvDeliveries.Name = "dgvDeliveries";
            this.dgvDeliveries.ReadOnly = true;
            this.dgvDeliveries.RowHeadersWidth = 51;
            this.dgvDeliveries.RowTemplate.Height = 24;
            this.dgvDeliveries.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDeliveries.Size = new System.Drawing.Size(1168, 449);
            this.dgvDeliveries.TabIndex = 0;
            this.dgvDeliveries.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDeliveries_CellClick);
            // 
            // tabPage7
            // 
            this.tabPage7.Controls.Add(this.panelDeliveryDetailInput);
            this.tabPage7.Controls.Add(this.dgvDeliveryDetails);
            this.tabPage7.Location = new System.Drawing.Point(4, 40);
            this.tabPage7.Name = "tabPage7";
            this.tabPage7.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage7.Size = new System.Drawing.Size(1174, 659);
            this.tabPage7.TabIndex = 7;
            this.tabPage7.Text = "Delivery Details";
            this.tabPage7.UseVisualStyleBackColor = true;
            // 
            // panelDeliveryDetailInput
            // 
            this.panelDeliveryDetailInput.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(50)))), ((int)(((byte)(78)))));
            this.panelDeliveryDetailInput.Controls.Add(this.label6);
            this.panelDeliveryDetailInput.Controls.Add(this.txtSearchDeliveryDetail);
            this.panelDeliveryDetailInput.Controls.Add(this.btnDeleteDeliveryDetail);
            this.panelDeliveryDetailInput.Controls.Add(this.btnUpdateDeliveryDetail);
            this.panelDeliveryDetailInput.Controls.Add(this.cmbDeliveryDetailDetail);
            this.panelDeliveryDetailInput.Controls.Add(this.txtQuantityReceived);
            this.panelDeliveryDetailInput.Controls.Add(this.lblDeliveryDetailDelivery);
            this.panelDeliveryDetailInput.Controls.Add(this.lblQuantityReceived);
            this.panelDeliveryDetailInput.Controls.Add(this.btnAddDeliveryDetail);
            this.panelDeliveryDetailInput.Controls.Add(this.cmbDeliveryDetailDelivery);
            this.panelDeliveryDetailInput.Controls.Add(this.lblDeliveryDetailDetail);
            this.panelDeliveryDetailInput.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelDeliveryDetailInput.Location = new System.Drawing.Point(3, 3);
            this.panelDeliveryDetailInput.Name = "panelDeliveryDetailInput";
            this.panelDeliveryDetailInput.Size = new System.Drawing.Size(1168, 206);
            this.panelDeliveryDetailInput.TabIndex = 3;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label6.Location = new System.Drawing.Point(31, 148);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(126, 23);
            this.label6.TabIndex = 14;
            this.label6.Text = "Search Product";
            // 
            // txtSearchDeliveryDetail
            // 
            this.txtSearchDeliveryDetail.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchDeliveryDetail.Location = new System.Drawing.Point(204, 141);
            this.txtSearchDeliveryDetail.Name = "txtSearchDeliveryDetail";
            this.txtSearchDeliveryDetail.Size = new System.Drawing.Size(303, 30);
            this.txtSearchDeliveryDetail.TabIndex = 15;
            this.txtSearchDeliveryDetail.TextChanged += new System.EventHandler(this.txtSearchDeliveryDetail_TextChanged);
            // 
            // btnDeleteDeliveryDetail
            // 
            this.btnDeleteDeliveryDetail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(55)))), ((int)(((byte)(55)))));
            this.btnDeleteDeliveryDetail.FlatAppearance.BorderSize = 0;
            this.btnDeleteDeliveryDetail.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteDeliveryDetail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteDeliveryDetail.ForeColor = System.Drawing.Color.White;
            this.btnDeleteDeliveryDetail.Location = new System.Drawing.Point(747, 141);
            this.btnDeleteDeliveryDetail.Name = "btnDeleteDeliveryDetail";
            this.btnDeleteDeliveryDetail.Size = new System.Drawing.Size(180, 38);
            this.btnDeleteDeliveryDetail.TabIndex = 13;
            this.btnDeleteDeliveryDetail.Text = "DELETE";
            this.btnDeleteDeliveryDetail.UseVisualStyleBackColor = false;
            this.btnDeleteDeliveryDetail.Click += new System.EventHandler(this.btnDeleteDeliveryDetail_Click);
            // 
            // btnUpdateDeliveryDetail
            // 
            this.btnUpdateDeliveryDetail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(101)))), ((int)(((byte)(164)))));
            this.btnUpdateDeliveryDetail.FlatAppearance.BorderSize = 0;
            this.btnUpdateDeliveryDetail.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdateDeliveryDetail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateDeliveryDetail.ForeColor = System.Drawing.Color.White;
            this.btnUpdateDeliveryDetail.Location = new System.Drawing.Point(955, 141);
            this.btnUpdateDeliveryDetail.Name = "btnUpdateDeliveryDetail";
            this.btnUpdateDeliveryDetail.Size = new System.Drawing.Size(180, 38);
            this.btnUpdateDeliveryDetail.TabIndex = 12;
            this.btnUpdateDeliveryDetail.Text = "UPDATE";
            this.btnUpdateDeliveryDetail.UseVisualStyleBackColor = false;
            this.btnUpdateDeliveryDetail.Click += new System.EventHandler(this.btnUpdateDeliveryDetail_Click);
            // 
            // cmbDeliveryDetailDetail
            // 
            this.cmbDeliveryDetailDetail.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDeliveryDetailDetail.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDeliveryDetailDetail.FormattingEnabled = true;
            this.cmbDeliveryDetailDetail.Location = new System.Drawing.Point(786, 19);
            this.cmbDeliveryDetailDetail.Name = "cmbDeliveryDetailDetail";
            this.cmbDeliveryDetailDetail.Size = new System.Drawing.Size(349, 31);
            this.cmbDeliveryDetailDetail.TabIndex = 6;
            // 
            // txtQuantityReceived
            // 
            this.txtQuantityReceived.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtQuantityReceived.Location = new System.Drawing.Point(204, 81);
            this.txtQuantityReceived.Name = "txtQuantityReceived";
            this.txtQuantityReceived.Size = new System.Drawing.Size(349, 30);
            this.txtQuantityReceived.TabIndex = 11;
            // 
            // lblDeliveryDetailDelivery
            // 
            this.lblDeliveryDetailDelivery.AutoSize = true;
            this.lblDeliveryDetailDelivery.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDeliveryDetailDelivery.ForeColor = System.Drawing.Color.White;
            this.lblDeliveryDetailDelivery.Location = new System.Drawing.Point(25, 25);
            this.lblDeliveryDetailDelivery.Name = "lblDeliveryDetailDelivery";
            this.lblDeliveryDetailDelivery.Size = new System.Drawing.Size(100, 23);
            this.lblDeliveryDetailDelivery.TabIndex = 3;
            this.lblDeliveryDetailDelivery.Text = "Delivery ID";
            // 
            // lblQuantityReceived
            // 
            this.lblQuantityReceived.AutoSize = true;
            this.lblQuantityReceived.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuantityReceived.ForeColor = System.Drawing.Color.White;
            this.lblQuantityReceived.Location = new System.Drawing.Point(25, 84);
            this.lblQuantityReceived.Name = "lblQuantityReceived";
            this.lblQuantityReceived.Size = new System.Drawing.Size(156, 23);
            this.lblQuantityReceived.TabIndex = 8;
            this.lblQuantityReceived.Text = "Quantity Received";
            // 
            // btnAddDeliveryDetail
            // 
            this.btnAddDeliveryDetail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(125)))), ((int)(((byte)(80)))));
            this.btnAddDeliveryDetail.FlatAppearance.BorderSize = 0;
            this.btnAddDeliveryDetail.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddDeliveryDetail.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddDeliveryDetail.ForeColor = System.Drawing.Color.White;
            this.btnAddDeliveryDetail.Location = new System.Drawing.Point(541, 141);
            this.btnAddDeliveryDetail.Name = "btnAddDeliveryDetail";
            this.btnAddDeliveryDetail.Size = new System.Drawing.Size(180, 38);
            this.btnAddDeliveryDetail.TabIndex = 10;
            this.btnAddDeliveryDetail.Text = "ADD";
            this.btnAddDeliveryDetail.UseVisualStyleBackColor = false;
            this.btnAddDeliveryDetail.Click += new System.EventHandler(this.btnAddDeliveryDetail_Click);
            // 
            // cmbDeliveryDetailDelivery
            // 
            this.cmbDeliveryDetailDelivery.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDeliveryDetailDelivery.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDeliveryDetailDelivery.ForeColor = System.Drawing.SystemColors.WindowText;
            this.cmbDeliveryDetailDelivery.FormattingEnabled = true;
            this.cmbDeliveryDetailDelivery.Location = new System.Drawing.Point(204, 19);
            this.cmbDeliveryDetailDelivery.Name = "cmbDeliveryDetailDelivery";
            this.cmbDeliveryDetailDelivery.Size = new System.Drawing.Size(349, 31);
            this.cmbDeliveryDetailDelivery.TabIndex = 4;
            // 
            // lblDeliveryDetailDetail
            // 
            this.lblDeliveryDetailDetail.AutoSize = true;
            this.lblDeliveryDetailDetail.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDeliveryDetailDetail.ForeColor = System.Drawing.Color.White;
            this.lblDeliveryDetailDetail.Location = new System.Drawing.Point(589, 27);
            this.lblDeliveryDetailDetail.Name = "lblDeliveryDetailDetail";
            this.lblDeliveryDetailDetail.Size = new System.Drawing.Size(156, 23);
            this.lblDeliveryDetailDetail.TabIndex = 5;
            this.lblDeliveryDetailDetail.Text = "Purchase Detail ID";
            // 
            // dgvDeliveryDetails
            // 
            this.dgvDeliveryDetails.AllowUserToAddRows = false;
            this.dgvDeliveryDetails.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDeliveryDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDeliveryDetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.DeliveryDetailID,
            this.DeliveryID,
            this.QuantityReceived});
            this.dgvDeliveryDetails.Location = new System.Drawing.Point(3, 203);
            this.dgvDeliveryDetails.Name = "dgvDeliveryDetails";
            this.dgvDeliveryDetails.ReadOnly = true;
            this.dgvDeliveryDetails.RowHeadersWidth = 51;
            this.dgvDeliveryDetails.RowTemplate.Height = 24;
            this.dgvDeliveryDetails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDeliveryDetails.Size = new System.Drawing.Size(1168, 450);
            this.dgvDeliveryDetails.TabIndex = 0;
            this.dgvDeliveryDetails.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDeliveryDetails_CellClick);
            // 
            // btnUpdatePurchase
            // 
            this.btnUpdatePurchase.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(52)))), ((int)(((byte)(101)))), ((int)(((byte)(164)))));
            this.btnUpdatePurchase.FlatAppearance.BorderSize = 0;
            this.btnUpdatePurchase.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUpdatePurchase.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdatePurchase.ForeColor = System.Drawing.Color.White;
            this.btnUpdatePurchase.Location = new System.Drawing.Point(955, 141);
            this.btnUpdatePurchase.Name = "btnUpdatePurchase";
            this.btnUpdatePurchase.Size = new System.Drawing.Size(180, 38);
            this.btnUpdatePurchase.TabIndex = 11;
            this.btnUpdatePurchase.Text = "UPDATE";
            this.btnUpdatePurchase.UseVisualStyleBackColor = false;
            this.btnUpdatePurchase.Click += new System.EventHandler(this.btnUpdatePurchase_Click_1);
            // 
            // DeliveryDetailID
            // 
            this.DeliveryDetailID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.DeliveryDetailID.DataPropertyName = "DeliveryDetailID";
            this.DeliveryDetailID.HeaderText = "DeliveryDetailID";
            this.DeliveryDetailID.MinimumWidth = 6;
            this.DeliveryDetailID.Name = "DeliveryDetailID";
            this.DeliveryDetailID.ReadOnly = true;
            this.DeliveryDetailID.Width = 230;
            // 
            // DeliveryID
            // 
            this.DeliveryID.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.DeliveryID.DataPropertyName = "DeliveryID";
            this.DeliveryID.HeaderText = "DeliveryID";
            this.DeliveryID.MinimumWidth = 6;
            this.DeliveryID.Name = "DeliveryID";
            this.DeliveryID.ReadOnly = true;
            this.DeliveryID.Width = 215;
            // 
            // QuantityReceived
            // 
            this.QuantityReceived.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None;
            this.QuantityReceived.DataPropertyName = "QuantityReceived";
            this.QuantityReceived.HeaderText = "QuantityReceived";
            this.QuantityReceived.MinimumWidth = 6;
            this.QuantityReceived.Name = "QuantityReceived";
            this.QuantityReceived.ReadOnly = true;
            this.QuantityReceived.Width = 224;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(50)))), ((int)(((byte)(78)))));
            this.ClientSize = new System.Drawing.Size(1182, 703);
            this.Controls.Add(this.tabMain);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Purchase and Inventory Management System";
            this.WindowState = System.Windows.Forms.FormWindowState.Minimized;
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabMain.ResumeLayout(false);
            this.tabMain10.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCategories)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSuppliers)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.tabPage1.ResumeLayout(false);
            this.panelProductInput.ResumeLayout(false);
            this.panelProductInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            this.tabPage4.ResumeLayout(false);
            this.panelPurchaseInput.ResumeLayout(false);
            this.panelPurchaseInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPurchases)).EndInit();
            this.tabPage5.ResumeLayout(false);
            this.panelPurchaseDetailInput.ResumeLayout(false);
            this.panelPurchaseDetailInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPurchaseDetails)).EndInit();
            this.tabPage6.ResumeLayout(false);
            this.panelDeliveryInput.ResumeLayout(false);
            this.panelDeliveryInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDeliveries)).EndInit();
            this.tabPage7.ResumeLayout(false);
            this.panelDeliveryDetailInput.ResumeLayout(false);
            this.panelDeliveryDetailInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDeliveryDetails)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabMain10;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.TabPage tabPage5;
        private System.Windows.Forms.TabPage tabPage6;
        private System.Windows.Forms.TabPage tabPage7;
        private System.Windows.Forms.DataGridView dgvSuppliers;
        private System.Windows.Forms.DataGridView dataGridView6;
        private System.Windows.Forms.DataGridView dataGridView5;
        private System.Windows.Forms.DataGridView dataGridView4;
        private System.Windows.Forms.DataGridView dataGridView3;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.DataGridView dgvPurchases;
        private System.Windows.Forms.DataGridView dgvPurchaseDetails;
        private System.Windows.Forms.DataGridView dgvDeliveries;
        private System.Windows.Forms.DataGridView dgvDeliveryDetails;
        private System.Windows.Forms.DataGridView dgvCategories;
        private System.Windows.Forms.Panel panelProductInput;
        private System.Windows.Forms.Label lblSearchProduct;
        private System.Windows.Forms.TextBox txtSearchProduct;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.ComboBox cmbSupplier;
        private System.Windows.Forms.Label lblSupplier;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtProductName;
        private System.Windows.Forms.Label lblProductName;
        private System.Windows.Forms.Button btnUpdateProduct;
        private System.Windows.Forms.Button btnDeleteProduct;
        private System.Windows.Forms.Button btnAddProduct;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnDeleteSupplier;
        private System.Windows.Forms.Button btnAddSupplier;
        private System.Windows.Forms.Label lblSearchSupplier;
        private System.Windows.Forms.TextBox txtSearchSupplier;
        private System.Windows.Forms.TextBox txtContactNo;
        private System.Windows.Forms.Label lblContactNo;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.Button btnUpdateSupplier;
        private System.Windows.Forms.TextBox txtSupplierName;
        private System.Windows.Forms.Label lblSupplierName;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label lblSupplier1;
        private System.Windows.Forms.Panel panelPurchaseInput;
        private System.Windows.Forms.Button btnCreatePurchase;
        private System.Windows.Forms.ComboBox cmbPurchaseStatus;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.DateTimePicker dtpPurchaseDate;
        private System.Windows.Forms.Label lblPurchaseDate;
        private System.Windows.Forms.ComboBox cmbPurchaseSupplier;
        private System.Windows.Forms.Label lblProduct;
        private System.Windows.Forms.ComboBox cmbDetailPurchase;
        private System.Windows.Forms.Label lblPurchaseID;
        private System.Windows.Forms.Panel panelPurchaseDetailInput;
        private System.Windows.Forms.TextBox txtDetailQuantity;
        private System.Windows.Forms.Button btnAddPurchaseDetail;
        private System.Windows.Forms.Button btnUpdatePurchaseDetail;
        private System.Windows.Forms.Button btnDeletePurchaseDetail;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtSearchPurchaseDetail;
        private System.Windows.Forms.Panel panelDeliveryInput;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtSearchDelivery;
        private System.Windows.Forms.Button btnDeleteDelivery;
        private System.Windows.Forms.Button btnUpdateDelivery;
        private System.Windows.Forms.ComboBox cmbDeliveryProduct;
        private System.Windows.Forms.TextBox txtUnitCost;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblDeliveryPurchase;
        private System.Windows.Forms.Label lblDeliveryDate;
        private System.Windows.Forms.Button btnAddDelivery;
        private System.Windows.Forms.ComboBox cmbDeliveryPurchase;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DateTimePicker dtpDeliveryDate;
        private System.Windows.Forms.Panel panelDeliveryDetailInput;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtSearchDeliveryDetail;
        private System.Windows.Forms.Button btnDeleteDeliveryDetail;
        private System.Windows.Forms.Button btnUpdateDeliveryDetail;
        private System.Windows.Forms.ComboBox cmbDeliveryDetailDetail;
        private System.Windows.Forms.TextBox txtQuantityReceived;
        private System.Windows.Forms.Label lblDeliveryDetailDelivery;
        private System.Windows.Forms.Label lblQuantityReceived;
        private System.Windows.Forms.Button btnAddDeliveryDetail;
        private System.Windows.Forms.ComboBox cmbDeliveryDetailDelivery;
        private System.Windows.Forms.Label lblDeliveryDetailDetail;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtSearchCategory;
        private System.Windows.Forms.Button btnDeleteCategory;
        private System.Windows.Forms.Button btnUpdateCategory;
        private System.Windows.Forms.Label lbl;
        private System.Windows.Forms.DataGridViewTextBoxColumn SupplierID;
        private System.Windows.Forms.DataGridViewTextBoxColumn SupplierName;
        private System.Windows.Forms.DataGridViewTextBoxColumn ContactNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn Address;
        private System.Windows.Forms.Button btnAddCategory;
        private System.Windows.Forms.ComboBox cmbDetailProduct;
        private System.Windows.Forms.TextBox txtDetailCost;
        private System.Windows.Forms.Label lblCost;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtCategoryName;
        private System.Windows.Forms.DataGridViewTextBoxColumn PurchaseID;
        private System.Windows.Forms.DataGridViewTextBoxColumn PurchaseDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn Status;
        private System.Windows.Forms.Button btnDeletePurchase;
        private System.Windows.Forms.Button btnUpdatePurchase;
        private System.Windows.Forms.DataGridViewTextBoxColumn DeliveryDetailID;
        private System.Windows.Forms.DataGridViewTextBoxColumn DeliveryID;
        private System.Windows.Forms.DataGridViewTextBoxColumn QuantityReceived;
    }
}

