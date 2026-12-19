namespace PurchaseManagementSystem
{
    partial class FrmMain
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel pnlSidebar, pnlHeader, pnlWorkArea, pnlDashboard, pnlRecords;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblBrand, lblPageTitle, lblSignedIn, lblWelcome, lblTableHeading;
        private System.Windows.Forms.Button btnDashboard, btnCategories, btnSuppliers, btnProducts, btnPurchases, btnPurchaseDetails, btnDeliveries, btnDeliveryDetails, btnLogout, btnRefresh;
        private System.Windows.Forms.DataGridView dgvRecords;
        private System.Windows.Forms.Panel cardProducts, cardCategories, cardSuppliers, cardPurchases;
        private System.Windows.Forms.Label lblProductCaption, lblCategoryCaption, lblSupplierCaption, lblPurchaseCaption, lblProductCount, lblCategoryCount, lblSupplierCount, lblPurchaseCount;
        protected override void Dispose(bool disposing) { if (disposing && (components != null)) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblBrand = new System.Windows.Forms.Label();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.btnCategories = new System.Windows.Forms.Button();
            this.btnSuppliers = new System.Windows.Forms.Button();
            this.btnProducts = new System.Windows.Forms.Button();
            this.btnPurchases = new System.Windows.Forms.Button();
            this.btnPurchaseDetails = new System.Windows.Forms.Button();
            this.btnDeliveries = new System.Windows.Forms.Button();
            this.btnDeliveryDetails = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblPageTitle = new System.Windows.Forms.Label();
            this.lblSignedIn = new System.Windows.Forms.Label();
            this.pnlWorkArea = new System.Windows.Forms.Panel();
            this.pnlDashboard = new System.Windows.Forms.Panel();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.cardProducts = new System.Windows.Forms.Panel();
            this.lblProductCaption = new System.Windows.Forms.Label();
            this.lblProductCount = new System.Windows.Forms.Label();
            this.cardCategories = new System.Windows.Forms.Panel();
            this.lblCategoryCaption = new System.Windows.Forms.Label();
            this.lblCategoryCount = new System.Windows.Forms.Label();
            this.cardSuppliers = new System.Windows.Forms.Panel();
            this.lblSupplierCaption = new System.Windows.Forms.Label();
            this.lblSupplierCount = new System.Windows.Forms.Label();
            this.cardPurchases = new System.Windows.Forms.Panel();
            this.lblPurchaseCaption = new System.Windows.Forms.Label();
            this.lblPurchaseCount = new System.Windows.Forms.Label();
            this.pnlRecords = new System.Windows.Forms.Panel();
            this.lblTableHeading = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.dgvRecords = new System.Windows.Forms.DataGridView();
            this.pnlSidebar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.pnlHeader.SuspendLayout();
            this.pnlWorkArea.SuspendLayout();
            this.pnlDashboard.SuspendLayout();
            this.cardProducts.SuspendLayout();
            this.cardCategories.SuspendLayout();
            this.cardSuppliers.SuspendLayout();
            this.cardPurchases.SuspendLayout();
            this.pnlRecords.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecords)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(77)))));
            this.pnlSidebar.Controls.Add(this.picLogo);
            this.pnlSidebar.Controls.Add(this.lblBrand);
            this.pnlSidebar.Controls.Add(this.btnDashboard);
            this.pnlSidebar.Controls.Add(this.btnCategories);
            this.pnlSidebar.Controls.Add(this.btnSuppliers);
            this.pnlSidebar.Controls.Add(this.btnProducts);
            this.pnlSidebar.Controls.Add(this.btnPurchases);
            this.pnlSidebar.Controls.Add(this.btnPurchaseDetails);
            this.pnlSidebar.Controls.Add(this.btnDeliveries);
            this.pnlSidebar.Controls.Add(this.btnDeliveryDetails);
            this.pnlSidebar.Controls.Add(this.btnLogout);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(246, 747);
            this.pnlSidebar.TabIndex = 2;
            // 
            // picLogo
            // 
            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.Image = global::PurchaseManagementSystem.Properties.Resources.waken_bacon_logo;
            this.picLogo.Location = new System.Drawing.Point(32, 17);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(181, 123);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 0;
            this.picLogo.TabStop = false;
            // 
            // lblBrand
            // 
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.White;
            this.lblBrand.Location = new System.Drawing.Point(14, 141);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Size = new System.Drawing.Size(217, 32);
            this.lblBrand.TabIndex = 1;
            this.lblBrand.Text = "PURCHASE SYSTEM";
            this.lblBrand.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnDashboard
            // 
            this.btnDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(77)))));
            this.btnDashboard.FlatAppearance.BorderSize = 0;
            this.btnDashboard.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(65)))), ((int)(((byte)(100)))));
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnDashboard.ForeColor = System.Drawing.Color.White;
            this.btnDashboard.Location = new System.Drawing.Point(14, 192);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new System.Drawing.Size(217, 42);
            this.btnDashboard.TabIndex = 2;
            this.btnDashboard.Text = "   Dashboard";
            this.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.UseVisualStyleBackColor = false;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // 
            // btnCategories
            // 
            this.btnCategories.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(77)))));
            this.btnCategories.FlatAppearance.BorderSize = 0;
            this.btnCategories.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(65)))), ((int)(((byte)(100)))));
            this.btnCategories.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCategories.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnCategories.ForeColor = System.Drawing.Color.White;
            this.btnCategories.Location = new System.Drawing.Point(14, 240);
            this.btnCategories.Name = "btnCategories";
            this.btnCategories.Size = new System.Drawing.Size(217, 42);
            this.btnCategories.TabIndex = 3;
            this.btnCategories.Text = "   Categories";
            this.btnCategories.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCategories.UseVisualStyleBackColor = false;
            this.btnCategories.Click += new System.EventHandler(this.btnCategories_Click);
            // 
            // btnSuppliers
            // 
            this.btnSuppliers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(77)))));
            this.btnSuppliers.FlatAppearance.BorderSize = 0;
            this.btnSuppliers.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(65)))), ((int)(((byte)(100)))));
            this.btnSuppliers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSuppliers.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnSuppliers.ForeColor = System.Drawing.Color.White;
            this.btnSuppliers.Location = new System.Drawing.Point(14, 288);
            this.btnSuppliers.Name = "btnSuppliers";
            this.btnSuppliers.Size = new System.Drawing.Size(217, 42);
            this.btnSuppliers.TabIndex = 4;
            this.btnSuppliers.Text = "   Suppliers";
            this.btnSuppliers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSuppliers.UseVisualStyleBackColor = false;
            this.btnSuppliers.Click += new System.EventHandler(this.btnSuppliers_Click);
            // 
            // btnProducts
            // 
            this.btnProducts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(77)))));
            this.btnProducts.FlatAppearance.BorderSize = 0;
            this.btnProducts.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(65)))), ((int)(((byte)(100)))));
            this.btnProducts.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnProducts.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnProducts.ForeColor = System.Drawing.Color.White;
            this.btnProducts.Location = new System.Drawing.Point(14, 336);
            this.btnProducts.Name = "btnProducts";
            this.btnProducts.Size = new System.Drawing.Size(217, 42);
            this.btnProducts.TabIndex = 5;
            this.btnProducts.Text = "   Products / Inventory";
            this.btnProducts.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnProducts.UseVisualStyleBackColor = false;
            this.btnProducts.Click += new System.EventHandler(this.btnProducts_Click);
            // 
            // btnPurchases
            // 
            this.btnPurchases.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(77)))));
            this.btnPurchases.FlatAppearance.BorderSize = 0;
            this.btnPurchases.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(65)))), ((int)(((byte)(100)))));
            this.btnPurchases.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPurchases.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnPurchases.ForeColor = System.Drawing.Color.White;
            this.btnPurchases.Location = new System.Drawing.Point(14, 384);
            this.btnPurchases.Name = "btnPurchases";
            this.btnPurchases.Size = new System.Drawing.Size(217, 42);
            this.btnPurchases.TabIndex = 6;
            this.btnPurchases.Text = "   Purchases";
            this.btnPurchases.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPurchases.UseVisualStyleBackColor = false;
            this.btnPurchases.Click += new System.EventHandler(this.btnPurchases_Click);
            // 
            // btnPurchaseDetails
            // 
            this.btnPurchaseDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(77)))));
            this.btnPurchaseDetails.FlatAppearance.BorderSize = 0;
            this.btnPurchaseDetails.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(65)))), ((int)(((byte)(100)))));
            this.btnPurchaseDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPurchaseDetails.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnPurchaseDetails.ForeColor = System.Drawing.Color.White;
            this.btnPurchaseDetails.Location = new System.Drawing.Point(14, 432);
            this.btnPurchaseDetails.Name = "btnPurchaseDetails";
            this.btnPurchaseDetails.Size = new System.Drawing.Size(217, 42);
            this.btnPurchaseDetails.TabIndex = 7;
            this.btnPurchaseDetails.Text = "   Purchase Details";
            this.btnPurchaseDetails.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPurchaseDetails.UseVisualStyleBackColor = false;
            this.btnPurchaseDetails.Click += new System.EventHandler(this.btnPurchaseDetails_Click);
            // 
            // btnDeliveries
            // 
            this.btnDeliveries.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(77)))));
            this.btnDeliveries.FlatAppearance.BorderSize = 0;
            this.btnDeliveries.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(65)))), ((int)(((byte)(100)))));
            this.btnDeliveries.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeliveries.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnDeliveries.ForeColor = System.Drawing.Color.White;
            this.btnDeliveries.Location = new System.Drawing.Point(14, 480);
            this.btnDeliveries.Name = "btnDeliveries";
            this.btnDeliveries.Size = new System.Drawing.Size(217, 42);
            this.btnDeliveries.TabIndex = 8;
            this.btnDeliveries.Text = "   Deliveries";
            this.btnDeliveries.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDeliveries.UseVisualStyleBackColor = false;
            this.btnDeliveries.Click += new System.EventHandler(this.btnDeliveries_Click);
            // 
            // btnDeliveryDetails
            // 
            this.btnDeliveryDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(77)))));
            this.btnDeliveryDetails.FlatAppearance.BorderSize = 0;
            this.btnDeliveryDetails.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(65)))), ((int)(((byte)(100)))));
            this.btnDeliveryDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeliveryDetails.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnDeliveryDetails.ForeColor = System.Drawing.Color.White;
            this.btnDeliveryDetails.Location = new System.Drawing.Point(14, 528);
            this.btnDeliveryDetails.Name = "btnDeliveryDetails";
            this.btnDeliveryDetails.Size = new System.Drawing.Size(217, 42);
            this.btnDeliveryDetails.TabIndex = 9;
            this.btnDeliveryDetails.Text = "   Delivery Details";
            this.btnDeliveryDetails.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDeliveryDetails.UseVisualStyleBackColor = false;
            this.btnDeliveryDetails.Click += new System.EventHandler(this.btnDeliveryDetails_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(77)))));
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(14, 597);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(217, 43);
            this.btnLogout.TabIndex = 10;
            this.btnLogout.Text = "↪   Logout";
            this.btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.lblPageTitle);
            this.pnlHeader.Controls.Add(this.lblSignedIn);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(246, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1125, 81);
            this.pnlHeader.TabIndex = 1;
            // 
            // lblPageTitle
            // 
            this.lblPageTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblPageTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(77)))));
            this.lblPageTitle.Location = new System.Drawing.Point(29, 13);
            this.lblPageTitle.Name = "lblPageTitle";
            this.lblPageTitle.Size = new System.Drawing.Size(537, 51);
            this.lblPageTitle.TabIndex = 0;
            this.lblPageTitle.Text = "Dashboard";
            // 
            // lblSignedIn
            // 
            this.lblSignedIn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSignedIn.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSignedIn.ForeColor = System.Drawing.Color.DimGray;
            this.lblSignedIn.Location = new System.Drawing.Point(738, 26);
            this.lblSignedIn.Name = "lblSignedIn";
            this.lblSignedIn.Size = new System.Drawing.Size(343, 32);
            this.lblSignedIn.TabIndex = 1;
            this.lblSignedIn.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlWorkArea
            // 
            this.pnlWorkArea.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(250)))));
            this.pnlWorkArea.Controls.Add(this.pnlDashboard);
            this.pnlWorkArea.Controls.Add(this.pnlRecords);
            this.pnlWorkArea.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlWorkArea.Location = new System.Drawing.Point(246, 81);
            this.pnlWorkArea.Name = "pnlWorkArea";
            this.pnlWorkArea.Padding = new System.Windows.Forms.Padding(29, 27, 29, 27);
            this.pnlWorkArea.Size = new System.Drawing.Size(1125, 666);
            this.pnlWorkArea.TabIndex = 0;
            // 
            // pnlDashboard
            // 
            this.pnlDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(250)))));
            this.pnlDashboard.Controls.Add(this.lblWelcome);
            this.pnlDashboard.Controls.Add(this.cardProducts);
            this.pnlDashboard.Controls.Add(this.cardCategories);
            this.pnlDashboard.Controls.Add(this.cardSuppliers);
            this.pnlDashboard.Controls.Add(this.cardPurchases);
            this.pnlDashboard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDashboard.Location = new System.Drawing.Point(29, 27);
            this.pnlDashboard.Name = "pnlDashboard";
            this.pnlDashboard.Size = new System.Drawing.Size(1067, 612);
            this.pnlDashboard.TabIndex = 0;
            // 
            // lblWelcome
            // 
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 17F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(77)))));
            this.lblWelcome.Location = new System.Drawing.Point(29, 16);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(800, 48);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Welcome to Waken\' Bacon!";
            // 
            // cardProducts
            // 
            this.cardProducts.BackColor = System.Drawing.Color.White;
            this.cardProducts.Controls.Add(this.lblProductCaption);
            this.cardProducts.Controls.Add(this.lblProductCount);
            this.cardProducts.Location = new System.Drawing.Point(29, 133);
            this.cardProducts.Name = "cardProducts";
            this.cardProducts.Size = new System.Drawing.Size(251, 133);
            this.cardProducts.TabIndex = 1;
            // 
            // lblProductCaption
            // 
            this.lblProductCaption.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblProductCaption.ForeColor = System.Drawing.Color.Gray;
            this.lblProductCaption.Location = new System.Drawing.Point(17, 16);
            this.lblProductCaption.Name = "lblProductCaption";
            this.lblProductCaption.Size = new System.Drawing.Size(217, 27);
            this.lblProductCaption.TabIndex = 0;
            this.lblProductCaption.Text = "TOTAL PRODUCTS";
            // 
            // lblProductCount
            // 
            this.lblProductCount.Font = new System.Drawing.Font("Segoe UI", 27F, System.Drawing.FontStyle.Bold);
            this.lblProductCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(77)))));
            this.lblProductCount.Location = new System.Drawing.Point(17, 51);
            this.lblProductCount.Name = "lblProductCount";
            this.lblProductCount.Size = new System.Drawing.Size(217, 69);
            this.lblProductCount.TabIndex = 1;
            this.lblProductCount.Text = "—";
            // 
            // cardCategories
            // 
            this.cardCategories.BackColor = System.Drawing.Color.White;
            this.cardCategories.Controls.Add(this.lblCategoryCaption);
            this.cardCategories.Controls.Add(this.lblCategoryCount);
            this.cardCategories.Location = new System.Drawing.Point(314, 133);
            this.cardCategories.Name = "cardCategories";
            this.cardCategories.Size = new System.Drawing.Size(251, 133);
            this.cardCategories.TabIndex = 2;
            // 
            // lblCategoryCaption
            // 
            this.lblCategoryCaption.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCategoryCaption.ForeColor = System.Drawing.Color.Gray;
            this.lblCategoryCaption.Location = new System.Drawing.Point(17, 16);
            this.lblCategoryCaption.Name = "lblCategoryCaption";
            this.lblCategoryCaption.Size = new System.Drawing.Size(217, 27);
            this.lblCategoryCaption.TabIndex = 0;
            this.lblCategoryCaption.Text = "TOTAL CATEGORIES";
            // 
            // lblCategoryCount
            // 
            this.lblCategoryCount.Font = new System.Drawing.Font("Segoe UI", 27F, System.Drawing.FontStyle.Bold);
            this.lblCategoryCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(77)))));
            this.lblCategoryCount.Location = new System.Drawing.Point(17, 51);
            this.lblCategoryCount.Name = "lblCategoryCount";
            this.lblCategoryCount.Size = new System.Drawing.Size(217, 69);
            this.lblCategoryCount.TabIndex = 1;
            this.lblCategoryCount.Text = "—";
            // 
            // cardSuppliers
            // 
            this.cardSuppliers.BackColor = System.Drawing.Color.White;
            this.cardSuppliers.Controls.Add(this.lblSupplierCaption);
            this.cardSuppliers.Controls.Add(this.lblSupplierCount);
            this.cardSuppliers.Location = new System.Drawing.Point(600, 133);
            this.cardSuppliers.Name = "cardSuppliers";
            this.cardSuppliers.Size = new System.Drawing.Size(251, 133);
            this.cardSuppliers.TabIndex = 3;
            // 
            // lblSupplierCaption
            // 
            this.lblSupplierCaption.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSupplierCaption.ForeColor = System.Drawing.Color.Gray;
            this.lblSupplierCaption.Location = new System.Drawing.Point(17, 16);
            this.lblSupplierCaption.Name = "lblSupplierCaption";
            this.lblSupplierCaption.Size = new System.Drawing.Size(217, 27);
            this.lblSupplierCaption.TabIndex = 0;
            this.lblSupplierCaption.Text = "TOTAL SUPPLIERS";
            // 
            // lblSupplierCount
            // 
            this.lblSupplierCount.Font = new System.Drawing.Font("Segoe UI", 27F, System.Drawing.FontStyle.Bold);
            this.lblSupplierCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(77)))));
            this.lblSupplierCount.Location = new System.Drawing.Point(17, 51);
            this.lblSupplierCount.Name = "lblSupplierCount";
            this.lblSupplierCount.Size = new System.Drawing.Size(217, 69);
            this.lblSupplierCount.TabIndex = 1;
            this.lblSupplierCount.Text = "—";
            // 
            // cardPurchases
            // 
            this.cardPurchases.BackColor = System.Drawing.Color.White;
            this.cardPurchases.Controls.Add(this.lblPurchaseCaption);
            this.cardPurchases.Controls.Add(this.lblPurchaseCount);
            this.cardPurchases.Location = new System.Drawing.Point(886, 133);
            this.cardPurchases.Name = "cardPurchases";
            this.cardPurchases.Size = new System.Drawing.Size(251, 133);
            this.cardPurchases.TabIndex = 4;
            // 
            // lblPurchaseCaption
            // 
            this.lblPurchaseCaption.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPurchaseCaption.ForeColor = System.Drawing.Color.Gray;
            this.lblPurchaseCaption.Location = new System.Drawing.Point(17, 16);
            this.lblPurchaseCaption.Name = "lblPurchaseCaption";
            this.lblPurchaseCaption.Size = new System.Drawing.Size(217, 27);
            this.lblPurchaseCaption.TabIndex = 0;
            this.lblPurchaseCaption.Text = "TOTAL PURCHASES";
            // 
            // lblPurchaseCount
            // 
            this.lblPurchaseCount.Font = new System.Drawing.Font("Segoe UI", 27F, System.Drawing.FontStyle.Bold);
            this.lblPurchaseCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(77)))));
            this.lblPurchaseCount.Location = new System.Drawing.Point(17, 51);
            this.lblPurchaseCount.Name = "lblPurchaseCount";
            this.lblPurchaseCount.Size = new System.Drawing.Size(217, 69);
            this.lblPurchaseCount.TabIndex = 1;
            this.lblPurchaseCount.Text = "—";
            // 
            // pnlRecords
            // 
            this.pnlRecords.BackColor = System.Drawing.Color.White;
            this.pnlRecords.Controls.Add(this.lblTableHeading);
            this.pnlRecords.Controls.Add(this.btnRefresh);
            this.pnlRecords.Controls.Add(this.dgvRecords);
            this.pnlRecords.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRecords.Location = new System.Drawing.Point(29, 27);
            this.pnlRecords.Name = "pnlRecords";
            this.pnlRecords.Padding = new System.Windows.Forms.Padding(23, 21, 23, 21);
            this.pnlRecords.Size = new System.Drawing.Size(1067, 612);
            this.pnlRecords.TabIndex = 1;
            this.pnlRecords.Visible = false;
            // 
            // lblTableHeading
            // 
            this.lblTableHeading.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTableHeading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(77)))));
            this.lblTableHeading.Location = new System.Drawing.Point(29, 16);
            this.lblTableHeading.Name = "lblTableHeading";
            this.lblTableHeading.Size = new System.Drawing.Size(571, 43);
            this.lblTableHeading.TabIndex = 0;
            this.lblTableHeading.Text = "Records";
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(185)))), ((int)(((byte)(0)))));
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(77)))));
            this.btnRefresh.Location = new System.Drawing.Point(1809, 19);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(114, 36);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Text = "Refresh";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // dgvRecords
            // 
            this.dgvRecords.AllowUserToAddRows = false;
            this.dgvRecords.AllowUserToDeleteRows = false;
            this.dgvRecords.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRecords.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRecords.BackgroundColor = System.Drawing.Color.White;
            this.dgvRecords.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvRecords.ColumnHeadersHeight = 29;
            this.dgvRecords.Location = new System.Drawing.Point(23, 80);
            this.dgvRecords.Name = "dgvRecords";
            this.dgvRecords.ReadOnly = true;
            this.dgvRecords.RowHeadersVisible = false;
            this.dgvRecords.RowHeadersWidth = 51;
            this.dgvRecords.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRecords.Size = new System.Drawing.Size(1901, 974);
            this.dgvRecords.TabIndex = 2;
            // 
            // FrmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1371, 747);
            this.Controls.Add(this.pnlWorkArea);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.pnlSidebar);
            this.MinimumSize = new System.Drawing.Size(1255, 690);
            this.Name = "FrmMain";
            this.ShowIcon = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Purchase and Inventory Management System";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.pnlSidebar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.pnlHeader.ResumeLayout(false);
            this.pnlWorkArea.ResumeLayout(false);
            this.pnlDashboard.ResumeLayout(false);
            this.cardProducts.ResumeLayout(false);
            this.cardCategories.ResumeLayout(false);
            this.cardSuppliers.ResumeLayout(false);
            this.cardPurchases.ResumeLayout(false);
            this.pnlRecords.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecords)).EndInit();
            this.ResumeLayout(false);

        }
    }
}
