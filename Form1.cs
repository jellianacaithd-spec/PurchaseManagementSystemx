using System;
using System.Data.SqlClient;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PurchaseManagementSystem
{
    public partial class Form1 : Form
    {

        public string UserRole { get; set; }

        string connectionString =
            @"Data Source=LAPTOP-74DQCRB4\SQLEXPRESS;
            Initial Catalog=PurchaseManagementDB;
            Integrated Security=True;";

        public Form1()
        {
            InitializeComponent();

            cmbPurchaseStatus.Items.Clear();

            cmbPurchaseStatus.Items.Add("Pending");
            cmbPurchaseStatus.Items.Add("Approved");
            cmbPurchaseStatus.Items.Add("Completed");
            cmbPurchaseStatus.Items.Add("Cancelled");

            cmbPurchaseStatus.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbPurchaseStatus.SelectedIndex = 0;

            LoadAllTables();
            ShowLowStockAlert();
            LoadProductCategories();
            LoadProductSuppliers();
            LoadPurchaseSuppliers();
            LoadDetailPurchases();
            LoadDetailProducts();
            LoadDeliveryPurchases();
            LoadDeliveryProducts();
            LoadDeliveryDetailDeliveries();
           

            cmbDeliveryDetailDelivery.SelectedIndexChanged +=
                cmbDeliveryDetailDelivery_SelectedIndexChanged;

            LoadDeliveryDetailDetails();
            ApplyGridStyles();
        }

        private void LoadPurchases()
        {
            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string query = @"
                SELECT
                    P.PurchaseID,
                    S.SupplierName AS Supplier,
                    U.Username AS CreatedBy,
                    P.PurchaseDate,
                    ISNULL(T.TotalAmount, 0) AS TotalAmount,
                    P.Status
                FROM dbo.tblPurchase P

                LEFT JOIN dbo.tblSupplier S
                    ON P.SupplierID = S.SupplierID

                LEFT JOIN dbo.tblUser U
                    ON P.UserID = U.UserID

                LEFT JOIN
                (
                    SELECT
                        PurchaseID,
                        SUM(Quantity * Cost) AS TotalAmount
                    FROM dbo.tblPurchaseDetail
                    GROUP BY PurchaseID
                ) T
                    ON P.PurchaseID = T.PurchaseID

                ORDER BY P.PurchaseID DESC";

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(query, connection);

                    DataTable table = new DataTable();

                    adapter.Fill(table);

                    dgvPurchases.DataSource = table;

                    dgvPurchases.Columns["PurchaseID"].HeaderText =
                        "Purchase ID";

                    dgvPurchases.Columns["Supplier"].HeaderText =
                        "Supplier Name";

                    dgvPurchases.Columns["CreatedBy"].HeaderText =
                        "Created By";

                    dgvPurchases.Columns["PurchaseDate"].HeaderText =
                        "Purchase Date";

                    dgvPurchases.Columns["TotalAmount"].HeaderText =
                        "Total Amount";

                    dgvPurchases.Columns["Status"].HeaderText =
                        "Status";

                    dgvPurchases.Columns["PurchaseDate"]
                        .DefaultCellStyle.Format = "dd/MM/yyyy";

                    dgvPurchases.Columns["TotalAmount"]
                        .DefaultCellStyle.Format = "N2";
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Error loading purchases: " + ex.Message);
                }
            }
        }

        private void LoadPurchaseDetails()
        {
            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string query = @"
                SELECT
                    PD.DetailID,
                    PD.PurchaseID,
                    PD.ProductID,
                    P.ProductName AS Product,
                    PD.Quantity,
                    PD.Cost
                FROM dbo.tblPurchaseDetail PD
                INNER JOIN dbo.tblProduct P
                    ON PD.ProductID = P.ProductID
                ORDER BY PD.DetailID";

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(query, connection);

                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dgvPurchaseDetails.DataSource = table;

                    dgvPurchaseDetails.Columns["DetailID"].HeaderText = "Detail ID";
                    dgvPurchaseDetails.Columns["PurchaseID"].HeaderText = "Purchase ID";
                    dgvPurchaseDetails.Columns["ProductID"].Visible = false;
                    dgvPurchaseDetails.Columns["Product"].HeaderText = "Product";
                    dgvPurchaseDetails.Columns["Quantity"].HeaderText = "Quantity";
                    dgvPurchaseDetails.Columns["Cost"].HeaderText = "Unit Cost";

                    dgvPurchaseDetails.Columns["Cost"]
                        .DefaultCellStyle.Format = "N2";
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Error loading purchase details: " + ex.Message);
                }
            }
        }



        private void LoadTable(DataGridView grid, string tableName)
        {
            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string query;

                    if (tableName == "tblProduct")
                    {
                        query = @"
                    SELECT
                        ProductID,
                        ProductName,
                        CategoryID,
                        SupplierID,
                        QuantityInStock,
                        CASE
                            WHEN QuantityInStock = 0
                                THEN 'Out of Stock'
                            WHEN QuantityInStock <= 5
                                THEN 'Low Stock'
                            ELSE 'In Stock'
                        END AS StockStatus
                    FROM dbo.tblProduct";
                    }
                    else
                    {
                        query = "SELECT * FROM dbo." + tableName;
                    }

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(query, connection);

                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    grid.DataSource = table;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Error loading " + tableName + ": " + ex.Message);
                }
            }
        }

        private void ShowLowStockAlert()
        {
            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string query = @"
                SELECT ProductName, QuantityInStock
                FROM dbo.tblProduct
                WHERE QuantityInStock <= 5
                ORDER BY QuantityInStock ASC";

                    SqlCommand command =
                        new SqlCommand(query, connection);

                    SqlDataReader reader = command.ExecuteReader();

                    StringBuilder alertMessage = new StringBuilder();

                    while (reader.Read())
                    {
                        alertMessage.AppendLine(
                            reader["ProductName"].ToString() +
                            " - Remaining: " +
                            reader["QuantityInStock"].ToString());
                    }

                    reader.Close();

                    if (alertMessage.Length > 0)
                    {
                        MessageBox.Show(
                            "The following products need restocking:\n\n" +
                            alertMessage.ToString(),
                            "Low Stock Alert",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Error checking low stock: " + ex.Message);
                }
            }
        }



        private void LoadAllTables()
        {
            LoadTable(dgvCategories, "tblCategory");
            LoadTable(dgvSuppliers, "tblSupplier");
            LoadTable(dgvProducts, "tblProduct");
            LoadPurchases();
            LoadPurchaseDetails();
            LoadTable(dgvDeliveries, "tblDelivery");
            LoadDeliveryDetails();
        }


        private void LoadDeliveryDetails()
        {
            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string query = @"
                SELECT
                    DDD.DeliveryDetailID,
                    DDD.DeliveryID,
                    P.ProductName AS Product,
                    DDD.QuantityReceived
                FROM dbo.tblDeliveryDetail DDD
                INNER JOIN dbo.tblPurchaseDetail PD
                    ON DDD.DetailID = PD.DetailID
                INNER JOIN dbo.tblProduct P
                    ON PD.ProductID = P.ProductID
                ORDER BY DDD.DeliveryDetailID";

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(query, connection);

                    DataTable table = new DataTable();
                    adapter.Fill(table);

                    dgvDeliveryDetails.DataSource = table;

                    dgvDeliveryDetails.Columns["DeliveryDetailID"].HeaderText =
                        "Delivery Detail ID";

                    dgvDeliveryDetails.Columns["DeliveryID"].HeaderText =
                        "Delivery ID";

                    dgvDeliveryDetails.Columns["Product"].HeaderText =
                        "Product";

                    dgvDeliveryDetails.Columns["QuantityReceived"].HeaderText =
                        "Quantity Received";
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Error loading delivery details: " + ex.Message);
                }
            }
        }


        private void TestConnection()
        {
            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    MessageBox.Show(
                        "Database connected successfully!",
                        "Connection Successful",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Database connection failed: " + ex.Message,
                        "Connection Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }
            }
        }

        private void StyleGrid(DataGridView grid)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;

            grid.EnableHeadersVisualStyles = false;

            // Column Headers
            grid.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(31, 50, 78);

            grid.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            grid.ColumnHeadersHeight = 40;

            // Rows
            grid.DefaultCellStyle.BackColor = Color.White;

            grid.DefaultCellStyle.ForeColor =
                Color.FromArgb(40, 40, 40);

            grid.DefaultCellStyle.Font =
                new Font("Segoe UI", 10);

            grid.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(52, 101, 164);

            grid.DefaultCellStyle.SelectionForeColor =
                Color.White;

            grid.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(240, 244, 249);

            // Grid Appearance
            grid.GridColor = Color.FromArgb(220, 225, 232);

            grid.CellBorderStyle =
                DataGridViewCellBorderStyle.SingleHorizontal;

            grid.RowHeadersVisible = false;
            grid.RowTemplate.Height = 32;

            grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void ApplyGridStyles()
        {
            StyleGrid(dgvCategories);
            StyleGrid(dgvSuppliers);
            StyleGrid(dgvProducts);
            StyleGrid(dgvPurchases);
            StyleGrid(dgvPurchaseDetails);
            StyleGrid(dgvDeliveries);
            StyleGrid(dgvDeliveryDetails);
        }

        private void LoadProductCategories()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT CategoryID, CategoryName FROM dbo.tblCategory";

                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataTable table = new DataTable();
                adapter.Fill(table);

                cmbCategory.DataSource = table;
                cmbCategory.DisplayMember = "CategoryName";
                cmbCategory.ValueMember = "CategoryID";
            }
        }

        private void LoadProductSuppliers()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = "SELECT SupplierID, SupplierName FROM dbo.tblSupplier";

                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                DataTable table = new DataTable();
                adapter.Fill(table);

                cmbSupplier.DataSource = table;
                cmbSupplier.DisplayMember = "SupplierName";
                cmbSupplier.ValueMember = "SupplierID";
            }
        }

        private void AddCategory()
        {
            if (txtCategoryName.Text.Trim() == "")
            {
                MessageBox.Show("Please enter a category name.");
                return;
            }

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string query = @"
                        INSERT INTO dbo.tblCategory (CategoryName)
                        VALUES (@CategoryName)";

                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue(
                        "@CategoryName", txtCategoryName.Text.Trim());

                    command.ExecuteNonQuery();

                    MessageBox.Show("Category added successfully!");

                    LoadTable(dgvCategories, "tblCategory");

                    txtCategoryName.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error adding category: " + ex.Message);
                }
            }
        }

        private void btnAddCategory_Click(object sender, EventArgs e)
        {
            AddCategory();
        }

        private void UpdateCategory()
        {
            if (dgvCategories.CurrentRow == null)
            {
                MessageBox.Show("Please select a category to update.");
                return;
            }

            if (txtCategoryName.Text.Trim() == "")
            {
                MessageBox.Show("Please enter a category name.");
                return;
            }

            int categoryID = Convert.ToInt32(
                dgvCategories.CurrentRow.Cells["CategoryID"].Value);

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string query = @"
                        UPDATE dbo.tblCategory
                        SET CategoryName = @CategoryName
                        WHERE CategoryID = @CategoryID";

                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@CategoryID", categoryID);
                    command.Parameters.AddWithValue(
                        "@CategoryName", txtCategoryName.Text.Trim());

                    command.ExecuteNonQuery();

                    MessageBox.Show("Category updated successfully!");

                    LoadTable(dgvCategories, "tblCategory");

                    txtCategoryName.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating category: " + ex.Message);
                }
            }
        }

        private void btnUpdateCategory_Click(object sender, EventArgs e)
        {
            UpdateCategory();
        }

        private void DeleteCategory()
        {
            if (dgvCategories.CurrentRow == null)
            {
                MessageBox.Show("Please select a category to delete.");
                return;
            }

            int categoryID = Convert.ToInt32(
                dgvCategories.CurrentRow.Cells["CategoryID"].Value);

            string categoryName =
                dgvCategories.CurrentRow.Cells["CategoryName"].Value.ToString();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string checkQuery = @"
                        SELECT COUNT(*)
                        FROM dbo.tblProduct
                        WHERE CategoryID = @CategoryID";

                    SqlCommand checkCommand =
                        new SqlCommand(checkQuery, connection);

                    checkCommand.Parameters.AddWithValue("@CategoryID", categoryID);

                    int count = Convert.ToInt32(checkCommand.ExecuteScalar());

                    if (count > 0)
                    {
                        MessageBox.Show(
                            "This category cannot be deleted because it is being used by existing products.",
                            "Cannot Delete",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }

                    DialogResult result = MessageBox.Show(
                        "Are you sure you want to delete " + categoryName + "?",
                        "Confirm Delete",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (result == DialogResult.Yes)
                    {
                        string deleteQuery = @"
                            DELETE FROM dbo.tblCategory
                            WHERE CategoryID = @CategoryID";

                        SqlCommand deleteCommand =
                            new SqlCommand(deleteQuery, connection);

                        deleteCommand.Parameters.AddWithValue(
                            "@CategoryID", categoryID);

                        deleteCommand.ExecuteNonQuery();

                        MessageBox.Show("Category deleted successfully!");

                        LoadTable(dgvCategories, "tblCategory");

                        txtCategoryName.Clear();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting category: " + ex.Message);
                }
            }
        }

        private void btnDeleteCategory_Click(object sender, EventArgs e)
        {
            DeleteCategory();
        }

        private void SearchCategory()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    string query = @"
                        SELECT * FROM dbo.tblCategory
                        WHERE CategoryName LIKE @Search";

                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);

                    adapter.SelectCommand.Parameters.AddWithValue(
                        "@Search", "%" + txtSearchCategory.Text.Trim() + "%");

                    DataTable table = new DataTable();

                    adapter.Fill(table);

                    dgvCategories.DataSource = table;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error searching categories: " + ex.Message);
                }
            }
        }

        private void txtSearchCategory_TextChanged(object sender, EventArgs e)
        {
            SearchCategory();
        }
        // Delivery detail selection
        private void cmbDeliveryDetailDelivery_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            LoadDeliveryDetailDetails();
        }


        // Load purchase details based on selected delivery
        private void LoadDeliveryDetailDetails()
        {
            if (cmbDeliveryDetailDelivery.SelectedValue == null)
                return;

            int deliveryID;

            if (!int.TryParse(
                cmbDeliveryDetailDelivery.SelectedValue.ToString(),
                out deliveryID))
                return;

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                string query = @"
            SELECT PD.DetailID
            FROM dbo.tblPurchaseDetail PD
            INNER JOIN dbo.tblDelivery D
                ON PD.PurchaseID = D.PurchaseID
            WHERE D.DeliveryID = @DeliveryID
            ORDER BY PD.DetailID";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@DeliveryID", deliveryID);

                SqlDataAdapter adapter = new SqlDataAdapter(command);
                DataTable table = new DataTable();

                adapter.Fill(table);

                cmbDeliveryDetailDetail.DataSource = null;
                cmbDeliveryDetailDetail.DisplayMember = "DetailID";
                cmbDeliveryDetailDetail.ValueMember = "DetailID";
                cmbDeliveryDetailDetail.DataSource = table;

                cmbDeliveryDetailDetail.DropDownStyle =
                    ComboBoxStyle.DropDownList;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void btnAddSupplier_Layout(object sender, LayoutEventArgs e)
        {
        }

        private void panelProductInput_Paint(object sender, PaintEventArgs e)
        {
        }

        private void btnCreatePurchase_ClientSizeChanged(object sender, EventArgs e)
        {
        }

        private void lblPurchaseDate_Click(object sender, EventArgs e)
        {
        }


        // Product buttons

        private void btnAddProduct_Click_1(object sender, EventArgs e)
        {
            if (!HasPermission("Inventory Staff"))
            {
                MessageBox.Show("You are not authorized to add products.");
                return;
            }
            AddProduct();
        }

        private void btnDeleteProduct_Click_1(object sender, EventArgs e)
        {
            if (!HasPermission("Inventory Staff"))
            {
                MessageBox.Show("You are not authorized to delete products.");
                return;
            }
            DeleteProduct();
        }

        private void btnUpdateProduct_Click_1(object sender, EventArgs e)
        {
            if (!HasPermission("Inventory Staff"))
            {
                MessageBox.Show("You are not authorized to update products.");
                return;
            }
            UpdateProduct();
        }

        private void txtSearchProduct_TextChanged_1(object sender, EventArgs e)
        {
            SearchProduct();
        }

        private void AddSupplier()
        {
            if (string.IsNullOrWhiteSpace(txtSupplierName.Text) ||
                string.IsNullOrWhiteSpace(txtContactNo.Text) ||
                string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                MessageBox.Show("Please complete all supplier information.");
                return;
            }

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"INSERT INTO dbo.tblSupplier
                         (SupplierName, ContactNo, Address)
                         VALUES
                         (@SupplierName, @ContactNo, @Address)";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue(
                    "@SupplierName", txtSupplierName.Text.Trim());

                command.Parameters.AddWithValue(
                    "@ContactNo", txtContactNo.Text.Trim());

                command.Parameters.AddWithValue(
                    "@Address", txtAddress.Text.Trim());

                connection.Open();
                command.ExecuteNonQuery();
            }

            MessageBox.Show("Supplier added successfully!");

            LoadTable(dgvSuppliers, "tblSupplier");

            txtSupplierName.Clear();
            txtContactNo.Clear();
            txtAddress.Clear();
        }

        private void dgvSuppliers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void btnAddSupplier_Click(object sender, EventArgs e)
        {
            AddSupplier();
        }

        private void UpdateSupplier()
        {
            if (dgvSuppliers.CurrentRow == null)
            {
                MessageBox.Show("Please select a supplier.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSupplierName.Text) ||
                string.IsNullOrWhiteSpace(txtContactNo.Text) ||
                string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                MessageBox.Show("Please complete all supplier information.");
                return;
            }

            int supplierID = Convert.ToInt32(
                dgvSuppliers.CurrentRow.Cells["SupplierID"].Value);

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                string query = @"
                    UPDATE dbo.tblSupplier
                    SET SupplierName = @SupplierName,
                        ContactNo = @ContactNo,
                        Address = @Address
                    WHERE SupplierID = @SupplierID";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue(
                    "@SupplierName", txtSupplierName.Text.Trim());

                command.Parameters.AddWithValue(
                    "@ContactNo", txtContactNo.Text.Trim());

                command.Parameters.AddWithValue(
                    "@Address", txtAddress.Text.Trim());

                command.Parameters.AddWithValue(
                    "@SupplierID", supplierID);

                connection.Open();
                command.ExecuteNonQuery();
            }

            MessageBox.Show("Supplier updated successfully!");

            LoadTable(dgvSuppliers, "tblSupplier");
        }

        private void btnUpdateSupplier_Click(object sender, EventArgs e)
        {
            UpdateSupplier();
        }

        private void DeleteSupplier()
        {
            if (dgvSuppliers.CurrentRow == null)
            {
                MessageBox.Show("Please select a supplier to delete.");
                return;
            }

            int supplierID = Convert.ToInt32(
                dgvSuppliers.CurrentRow.Cells["SupplierID"].Value);

            string supplierName =
                dgvSuppliers.CurrentRow.Cells["SupplierName"].Value.ToString();

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete " + supplierName + "?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                using (SqlConnection connection =
                    new SqlConnection(connectionString))
                {
                    string query = @"
                        DELETE FROM dbo.tblSupplier
                        WHERE SupplierID = @SupplierID";

                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@SupplierID", supplierID);

                    connection.Open();
                    command.ExecuteNonQuery();
                }

                MessageBox.Show("Supplier deleted successfully!");

                LoadTable(dgvSuppliers, "tblSupplier");

                txtSupplierName.Clear();
                txtContactNo.Clear();
                txtAddress.Clear();
            }
        }

        private void btnDeleteSupplier_Click(object sender, EventArgs e)
        {
            DeleteSupplier();
        }

        private void SearchSupplier()
        {
            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT * FROM dbo.tblSupplier
                    WHERE SupplierName LIKE @Search";

                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);

                adapter.SelectCommand.Parameters.AddWithValue(
                    "@Search", "%" + txtSearchSupplier.Text.Trim() + "%");

                DataTable table = new DataTable();
                adapter.Fill(table);

                dgvSuppliers.DataSource = table;
            }
        }

        private void txtSearchSupplier_TextChanged(object sender, EventArgs e)
        {
            SearchSupplier();
        }
        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvProducts.Rows[e.RowIndex];

            txtProductName.Text = row.Cells["ProductName"].Value.ToString();
            txtQuantity.Text = row.Cells["QuantityInStock"].Value.ToString();

            cmbCategory.SelectedValue = row.Cells["CategoryID"].Value;
            cmbSupplier.SelectedValue = row.Cells["SupplierID"].Value;
        }

        private void AddProduct()
        {
            if (txtProductName.Text.Trim() == "" ||
                cmbCategory.SelectedValue == null ||
                cmbSupplier.SelectedValue == null ||
                txtQuantity.Text.Trim() == "")
            {
                MessageBox.Show("Please complete all product information.");
                return;
            }

            int quantity;

            if (!int.TryParse(txtQuantity.Text, out quantity) || quantity < 0)
            {
                MessageBox.Show("Please enter a valid quantity.");
                return;
            }

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string query = @"
                        INSERT INTO dbo.tblProduct
                        (ProductName, CategoryID, SupplierID, QuantityInStock)
                        VALUES
                        (@ProductName, @CategoryID, @SupplierID, @QuantityInStock)";

                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue(
                        "@ProductName", txtProductName.Text.Trim());

                    command.Parameters.AddWithValue(
                        "@CategoryID", cmbCategory.SelectedValue);

                    command.Parameters.AddWithValue(
                        "@SupplierID", cmbSupplier.SelectedValue);

                    command.Parameters.AddWithValue(
                        "@QuantityInStock", quantity);

                    command.ExecuteNonQuery();

                    MessageBox.Show("Product added successfully!");

                    LoadTable(dgvProducts, "tblProduct");

                    txtProductName.Clear();
                    txtQuantity.Clear();

                    cmbCategory.SelectedIndex = -1;
                    cmbSupplier.SelectedIndex = -1;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error adding product: " + ex.Message);
                }
            }
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            AddProduct();
        }

        private void UpdateProduct()
        {
            if (dgvProducts.CurrentRow == null)
            {
                MessageBox.Show("Please select a product from the table.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtProductName.Text) ||
                string.IsNullOrWhiteSpace(txtQuantity.Text) ||
                cmbCategory.SelectedValue == null ||
                cmbSupplier.SelectedValue == null)
            {
                MessageBox.Show("Please complete all product information.");
                return;
            }

            int quantity;

            if (!int.TryParse(txtQuantity.Text, out quantity) || quantity < 0)
            {
                MessageBox.Show("Please enter a valid quantity.");
                return;
            }

            int productID = Convert.ToInt32(
                dgvProducts.CurrentRow.Cells["ProductID"].Value);

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"
                    UPDATE dbo.tblProduct
                    SET ProductName = @ProductName,
                        CategoryID = @CategoryID,
                        SupplierID = @SupplierID,
                        QuantityInStock = @Quantity
                    WHERE ProductID = @ProductID";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue(
                    "@ProductName", txtProductName.Text.Trim());

                command.Parameters.AddWithValue(
                    "@CategoryID", cmbCategory.SelectedValue);

                command.Parameters.AddWithValue(
                    "@SupplierID", cmbSupplier.SelectedValue);

                command.Parameters.AddWithValue("@Quantity", quantity);
                command.Parameters.AddWithValue("@ProductID", productID);

                connection.Open();
                command.ExecuteNonQuery();
            }

            MessageBox.Show("Product updated successfully!");

            LoadTable(dgvProducts, "tblProduct");
        }

        private void btnUpdateProduct_Click(object sender, EventArgs e)
        {
            UpdateProduct();
        }

        private void DeleteProduct()
        {
            if (dgvProducts.CurrentRow == null)
            {
                MessageBox.Show("Please select a product to delete.");
                return;
            }

            int productID = Convert.ToInt32(
                dgvProducts.CurrentRow.Cells["ProductID"].Value);

            string productName =
                dgvProducts.CurrentRow.Cells["ProductName"].Value.ToString();

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete " + productName + "?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query = @"
                        DELETE FROM dbo.tblProduct
                        WHERE ProductID = @ProductID";

                    SqlCommand command = new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@ProductID", productID);

                    connection.Open();
                    command.ExecuteNonQuery();
                }

                MessageBox.Show("Product deleted successfully!");

                LoadTable(dgvProducts, "tblProduct");

                txtProductName.Clear();
                txtQuantity.Clear();

                cmbCategory.SelectedIndex = -1;
                cmbSupplier.SelectedIndex = -1;
            }
        }

        private void btnDeleteProduct_Click(object sender, EventArgs e)
        {
            DeleteProduct();
        }

        private void SearchProduct()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT * FROM dbo.tblProduct
                    WHERE ProductName LIKE @Search";

                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);

                adapter.SelectCommand.Parameters.AddWithValue(
                    "@Search", "%" + txtSearchProduct.Text.Trim() + "%");

                DataTable table = new DataTable();
                adapter.Fill(table);

                dgvProducts.DataSource = table;
            }
        }

        private void txtSearchProduct_TextChanged(object sender, EventArgs e)
        {
            SearchProduct();
        }

        private void LoadPurchaseSuppliers()
        {
            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                string query = @"SELECT SupplierID, SupplierName
                                 FROM dbo.tblSupplier";

                SqlDataAdapter adapter =
                    new SqlDataAdapter(query, connection);

                DataTable table = new DataTable();
                adapter.Fill(table);

                cmbPurchaseSupplier.DataSource = table;
                cmbPurchaseSupplier.DisplayMember = "SupplierName";
                cmbPurchaseSupplier.ValueMember = "SupplierID";
            }
        }

        private void CreatePurchase()
        {
            if (cmbPurchaseSupplier.SelectedValue == null)
            {
                MessageBox.Show("Please select a supplier.");
                return;
            }

            if (cmbPurchaseStatus.SelectedItem == null)
            {
                MessageBox.Show("Please select a purchase status.");
                return;
            }

            int supplierID = Convert.ToInt32(
                cmbPurchaseSupplier.SelectedValue);

            int userID = 1;

            DateTime purchaseDate = dtpPurchaseDate.Value;

            string status =
                cmbPurchaseStatus.SelectedItem.ToString();

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                string query = @"
                    INSERT INTO dbo.tblPurchase
                    (SupplierID, UserID, PurchaseDate, Status)
                    VALUES
                    (@SupplierID, @UserID, @PurchaseDate, @Status)";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@SupplierID", supplierID);
                command.Parameters.AddWithValue("@UserID", userID);
                command.Parameters.AddWithValue("@PurchaseDate", purchaseDate);
                command.Parameters.AddWithValue("@Status", status);

                connection.Open();
                command.ExecuteNonQuery();
            }

            MessageBox.Show("Purchase order created successfully!");

            LoadPurchases();
            LoadDetailPurchases();
        }

        private void UpdatePurchase()
        {
            if (dgvPurchases.CurrentRow == null)
            {
                MessageBox.Show("Please select a purchase to update.");
                return;
            }

            if (cmbPurchaseSupplier.SelectedValue == null ||
                cmbPurchaseStatus.SelectedItem == null)
            {
                MessageBox.Show("Please complete the purchase information.");
                return;
            }

            int purchaseID = Convert.ToInt32(
                dgvPurchases.CurrentRow.Cells["PurchaseID"].Value);

            int supplierID = Convert.ToInt32(
                cmbPurchaseSupplier.SelectedValue);

            DateTime purchaseDate = dtpPurchaseDate.Value;

            string status = cmbPurchaseStatus.SelectedItem.ToString();

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string query = @"
                UPDATE dbo.tblPurchase
                SET SupplierID = @SupplierID,
                    PurchaseDate = @PurchaseDate,
                    Status = @Status
                WHERE PurchaseID = @PurchaseID";

                    SqlCommand command =
                        new SqlCommand(query, connection);

                    command.Parameters.AddWithValue("@SupplierID", supplierID);
                    command.Parameters.AddWithValue("@PurchaseDate", purchaseDate);
                    command.Parameters.AddWithValue("@Status", status);
                    command.Parameters.AddWithValue("@PurchaseID", purchaseID);

                    command.ExecuteNonQuery();

                    MessageBox.Show("Purchase updated successfully!");

                    LoadPurchases();
                    LoadDetailPurchases();
                    LoadDeliveryPurchases();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Error updating purchase: " + ex.Message);
                }
            }
        }

        private void btnUpdatePurchase_Click(object sender, EventArgs e)
        {
            UpdatePurchase();
        }

        private void btnCreatePurchase_Click(object sender, EventArgs e)
        {
            CreatePurchase();
        }

        private void DeletePurchase()
        {
            if (dgvPurchases.CurrentRow == null)
            {
                MessageBox.Show("Please select a purchase.");
                return;
            }

            int purchaseID = Convert.ToInt32(
                dgvPurchases.CurrentRow.Cells["PurchaseID"].Value);

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this purchase?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
                return;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string checkQuery = @"
                SELECT COUNT(*)
                FROM dbo.tblPurchaseDetail
                WHERE PurchaseID = @PurchaseID";

                    SqlCommand checkCommand =
                        new SqlCommand(checkQuery, connection);

                    checkCommand.Parameters.AddWithValue("@PurchaseID", purchaseID);

                    int count = Convert.ToInt32(checkCommand.ExecuteScalar());

                    if (count > 0)
                    {
                        MessageBox.Show(
                            "Cannot delete this purchase because it has purchase details.");
                        return;
                    }

                    string query = @"
                DELETE FROM dbo.tblPurchase
                WHERE PurchaseID = @PurchaseID";

                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@PurchaseID", purchaseID);
                    command.ExecuteNonQuery();

                    MessageBox.Show("Purchase deleted successfully!");

                    LoadPurchases();
                    LoadDetailPurchases();
                    LoadDeliveryPurchases();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting purchase: " + ex.Message);
                }
            }
        }
        private void btnDeletePurchase_Click1(object sender, EventArgs e)
        {
            DeletePurchase();
        }


        private void dgvPurchases_Click(object sender, EventArgs e)
        {

        }
        private void LoadDetailPurchases()
        {
            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                string query = @"
            SELECT PurchaseID
            FROM dbo.tblPurchase
            ORDER BY PurchaseID";

                SqlDataAdapter adapter =
                    new SqlDataAdapter(query, connection);

                DataTable table = new DataTable();
                adapter.Fill(table);

                cmbDetailPurchase.DataSource = null;
                cmbDetailPurchase.DisplayMember = "PurchaseID";
                cmbDetailPurchase.ValueMember = "PurchaseID";
                cmbDetailPurchase.DataSource = table;

                cmbDetailPurchase.DropDownStyle =
                    ComboBoxStyle.DropDownList;
            }
        }

        private void LoadDetailProducts()
        {
            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                string query = @"
            SELECT ProductID, ProductName
            FROM dbo.tblProduct
            ORDER BY ProductID";

                SqlDataAdapter adapter =
                    new SqlDataAdapter(query, connection);

                DataTable table = new DataTable();
                adapter.Fill(table);

                cmbDetailProduct.DataSource = null;
                cmbDetailProduct.DisplayMember = "ProductName";
                cmbDetailProduct.ValueMember = "ProductID";
                cmbDetailProduct.DataSource = table;

                cmbDetailProduct.DropDownStyle =
                    ComboBoxStyle.DropDownList;

                cmbDetailProduct.MaxDropDownItems = 20;
                cmbDetailProduct.DropDownHeight = 300;
            }
        }

        private void AddPurchaseDetail()
        {
            DataRowView purchaseRow =
                cmbDetailPurchase.SelectedItem as DataRowView;

            DataRowView productRow =
                cmbDetailProduct.SelectedItem as DataRowView;

            if (purchaseRow == null || productRow == null)
            {
                MessageBox.Show(
                    "Please select a valid purchase order and product.");
                return;
            }

            int purchaseID =
                Convert.ToInt32(purchaseRow["PurchaseID"]);

            int productID =
                Convert.ToInt32(productRow["ProductID"]);

            int quantity;
            decimal cost;

            if (!int.TryParse(
                txtDetailQuantity.Text.Trim(), out quantity) ||
                quantity <= 0)
            {
                MessageBox.Show("Please enter a valid quantity.");
                txtDetailQuantity.Focus();
                return;
            }

            if (!decimal.TryParse(
                txtDetailCost.Text.Trim(), out cost) ||
                cost < 0)
            {
                MessageBox.Show("Please enter a valid Unit Cost.");
                txtDetailCost.Focus();
                return;
            }

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string query = @"
                INSERT INTO dbo.tblPurchaseDetail
                (PurchaseID, ProductID, Quantity, Cost)
                VALUES
                (@PurchaseID, @ProductID, @Quantity, @Cost)";

                    SqlCommand command =
                        new SqlCommand(query, connection);

                    command.Parameters.AddWithValue(
                        "@PurchaseID", purchaseID);

                    command.Parameters.AddWithValue(
                        "@ProductID", productID);

                    command.Parameters.AddWithValue(
                        "@Quantity", quantity);

                    command.Parameters.AddWithValue(
                        "@Cost", cost);

                    command.ExecuteNonQuery();

                    MessageBox.Show(
                        "Product added to purchase order successfully!");

                    LoadTable(
                        dgvPurchaseDetails, "tblPurchaseDetail");

                    LoadPurchases();

                    txtDetailQuantity.Clear();
                    txtDetailCost.Clear();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Error adding purchase detail: " + ex.Message);
                }
            }
        }

        private void btnAddPurchaseDetail_Click(object sender, EventArgs e)
        {
            AddPurchaseDetail();
        }

        private void UpdatePurchaseDetail()
        {
            if (dgvPurchaseDetails.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select a purchase detail to update.");
                return;
            }

            int detailID = Convert.ToInt32(
                dgvPurchaseDetails.SelectedRows[0]
                    .Cells["DetailID"].Value);

            if (cmbDetailPurchase.SelectedValue == null ||
                cmbDetailProduct.SelectedValue == null)
            {
                MessageBox.Show(
                    "Please select a purchase order and product.");
                return;
            }

            int quantity = 0;
            decimal cost = 0;

            if (!int.TryParse(
                txtDetailQuantity.Text.Trim(), out quantity) ||
                quantity <= 0)
            {
                MessageBox.Show("Please enter a valid quantity.");
                return;
            }

            if (!decimal.TryParse(
                txtDetailCost.Text.Trim(), out cost) || cost < 0)
            {
                MessageBox.Show("Please enter a valid unit cost.");
                return;
            }

            int purchaseID =
                Convert.ToInt32(cmbDetailPurchase.SelectedValue);

            int productID =
                Convert.ToInt32(cmbDetailProduct.SelectedValue);

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                string query = @"
                    UPDATE dbo.tblPurchaseDetail
                    SET PurchaseID = @PurchaseID,
                        ProductID = @ProductID,
                        Quantity = @Quantity,
                        Cost = @Cost
                    WHERE DetailID = @DetailID";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@PurchaseID", purchaseID);
                command.Parameters.AddWithValue("@ProductID", productID);
                command.Parameters.AddWithValue("@Quantity", quantity);
                command.Parameters.AddWithValue("@Cost", cost);
                command.Parameters.AddWithValue("@DetailID", detailID);

                connection.Open();
                command.ExecuteNonQuery();
            }

            MessageBox.Show("Purchase detail updated successfully!");

            LoadPurchaseDetails();
        }

        private void btnUpdatePurchaseDetail_Click(object sender, EventArgs e)
        {
            UpdatePurchaseDetail();
        }

        private void DeletePurchaseDetail()
        {
            if (dgvPurchaseDetails.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select a purchase detail to delete.");
                return;
            }

            int detailID = Convert.ToInt32(
                dgvPurchaseDetails.SelectedRows[0]
                    .Cells["DetailID"].Value);

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                connection.Open();

                string checkQuery = @"
                    SELECT COUNT(*)
                    FROM dbo.tblDeliveryDetail
                    WHERE DetailID = @DetailID";

                SqlCommand checkCommand =
                    new SqlCommand(checkQuery, connection);

                checkCommand.Parameters.AddWithValue(
                    "@DetailID", detailID);

                int count =
                    Convert.ToInt32(checkCommand.ExecuteScalar());

                if (count > 0)
                {
                    MessageBox.Show(
                        "This purchase detail is already used in a delivery and cannot be deleted.",
                        "Cannot Delete",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this purchase detail?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    string deleteQuery = @"
                        DELETE FROM dbo.tblPurchaseDetail
                        WHERE DetailID = @DetailID";

                    SqlCommand deleteCommand =
                        new SqlCommand(deleteQuery, connection);

                    deleteCommand.Parameters.AddWithValue(
                        "@DetailID", detailID);

                    deleteCommand.ExecuteNonQuery();

                    MessageBox.Show(
                        "Purchase detail deleted successfully!");

                    LoadPurchaseDetails();
                }
            }
        }

        private void btnDeletePurchaseDetail_Click(object sender, EventArgs e)
        {
            DeletePurchaseDetail();
        }

        private void SearchPurchaseDetail()
        {
            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT *
                    FROM dbo.tblPurchaseDetail
                    WHERE CAST(DetailID AS VARCHAR) LIKE @Search
                       OR CAST(PurchaseID AS VARCHAR) LIKE @Search
                       OR CAST(ProductID AS VARCHAR) LIKE @Search
                       OR CAST(Quantity AS VARCHAR) LIKE @Search
                       OR CAST(Cost AS VARCHAR) LIKE @Search";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue(
                    "@Search",
                    "%" + txtSearchPurchaseDetail.Text.Trim() + "%");

                SqlDataAdapter adapter =
                    new SqlDataAdapter(command);

                DataTable table = new DataTable();
                adapter.Fill(table);

                dgvPurchaseDetails.DataSource = table;
            }
        }

        private void txtSearchPurchaseDetail_TextChanged(
            object sender, EventArgs e)
        {
            SearchPurchaseDetail();
        }

        private void txtDetailQuantity_TextChanged(
            object sender, EventArgs e)
        {

        }

        private void LoadDeliveryPurchases()
        {
            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                string query =
                    "SELECT PurchaseID FROM dbo.tblPurchase ORDER BY PurchaseID";

                SqlDataAdapter adapter =
                    new SqlDataAdapter(query, connection);

                DataTable table = new DataTable();

                adapter.Fill(table);

                cmbDeliveryPurchase.DataSource = table;
                cmbDeliveryPurchase.DisplayMember = "PurchaseID";
                cmbDeliveryPurchase.ValueMember = "PurchaseID";
                cmbDeliveryPurchase.DropDownStyle =
                    ComboBoxStyle.DropDownList;
            }
        }

        private void AddDelivery()
        {
            if (cmbDeliveryPurchase.SelectedValue == null)
            {
                MessageBox.Show("Please select a purchase order.");
                return;
            }

            int purchaseID =
                Convert.ToInt32(cmbDeliveryPurchase.SelectedValue);

            DateTime deliveryDate = dtpDeliveryDate.Value;

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                string query = @"
                    INSERT INTO dbo.tblDelivery
                    (PurchaseID, DeliveryDate)
                    VALUES
                    (@PurchaseID, @DeliveryDate)";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@PurchaseID", purchaseID);
                command.Parameters.AddWithValue("@DeliveryDate", deliveryDate);

                connection.Open();
                command.ExecuteNonQuery();
            }

            MessageBox.Show("Delivery added successfully!");

            LoadTable(dgvDeliveries, "tblDelivery");
        }

        private void UpdateDelivery()
        {
            if (dgvDeliveries.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select a delivery record to update.");
                return;
            }

            if (cmbDeliveryPurchase.SelectedValue == null)
            {
                MessageBox.Show("Please select a purchase order.");
                return;
            }

            int deliveryID = Convert.ToInt32(
                dgvDeliveries.SelectedRows[0].Cells["DeliveryID"].Value);

            int purchaseID =
                Convert.ToInt32(cmbDeliveryPurchase.SelectedValue);

            DateTime deliveryDate = dtpDeliveryDate.Value;

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                string query = @"
                    UPDATE dbo.tblDelivery
                    SET PurchaseID = @PurchaseID,
                        DeliveryDate = @DeliveryDate
                    WHERE DeliveryID = @DeliveryID";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@PurchaseID", purchaseID);
                command.Parameters.AddWithValue("@DeliveryDate", deliveryDate);
                command.Parameters.AddWithValue("@DeliveryID", deliveryID);

                connection.Open();
                command.ExecuteNonQuery();
            }

            MessageBox.Show("Delivery updated successfully!");

            LoadTable(dgvDeliveries, "tblDelivery");
        }

        private void btnAddDelivery_Click(object sender, EventArgs e)
        {
            AddDelivery();
        }

        private void btnUpdateDelivery_Click(object sender, EventArgs e)
        {
            UpdateDelivery();
        }

        private void DeleteDelivery()
        {
            if (dgvDeliveries.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select a delivery record to delete.");
                return;
            }

            int deliveryID = Convert.ToInt32(
                dgvDeliveries.SelectedRows[0].Cells["DeliveryID"].Value);

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                connection.Open();

                string checkQuery = @"
                    SELECT COUNT(*)
                    FROM dbo.tblDeliveryDetail
                    WHERE DeliveryID = @DeliveryID";

                SqlCommand checkCommand =
                    new SqlCommand(checkQuery, connection);

                checkCommand.Parameters.AddWithValue(
                    "@DeliveryID", deliveryID);

                int count =
                    Convert.ToInt32(checkCommand.ExecuteScalar());

                if (count > 0)
                {
                    MessageBox.Show(
                        "This delivery already has delivery details and cannot be deleted.",
                        "Cannot Delete",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this delivery?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    string deleteQuery = @"
                        DELETE FROM dbo.tblDelivery
                        WHERE DeliveryID = @DeliveryID";

                    SqlCommand deleteCommand =
                        new SqlCommand(deleteQuery, connection);

                    deleteCommand.Parameters.AddWithValue(
                        "@DeliveryID", deliveryID);

                    deleteCommand.ExecuteNonQuery();

                    MessageBox.Show("Delivery deleted successfully!");

                    LoadTable(dgvDeliveries, "tblDelivery");
                }
            }
        }

        private void btnDeleteDelivery_Click(object sender, EventArgs e)
        {
            DeleteDelivery();
        }

        private void SearchDelivery()
        {
            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT *
                    FROM dbo.tblDelivery
                    WHERE CAST(DeliveryID AS VARCHAR) LIKE @Search
                       OR CAST(PurchaseID AS VARCHAR) LIKE @Search
                       OR CONVERT(VARCHAR, DeliveryDate, 101) LIKE @Search";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue(
                    "@Search",
                    "%" + txtSearchDelivery.Text.Trim() + "%");

                SqlDataAdapter adapter = new SqlDataAdapter(command);
                DataTable table = new DataTable();

                adapter.Fill(table);

                dgvDeliveries.DataSource = table;
            }
        }

        private void txtSearchDelivery_TextChanged(
            object sender, EventArgs e)
        {
            SearchDelivery();
        }

        private void LoadDeliveryDetailDeliveries()
        {
            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT DeliveryID
                    FROM dbo.tblDelivery
                    ORDER BY DeliveryID";

                SqlDataAdapter adapter =
                    new SqlDataAdapter(query, connection);

                DataTable table = new DataTable();

                adapter.Fill(table);

                cmbDeliveryDetailDelivery.DataSource = table;
                cmbDeliveryDetailDelivery.DisplayMember = "DeliveryID";
                cmbDeliveryDetailDelivery.ValueMember = "DeliveryID";
                cmbDeliveryDetailDelivery.DropDownStyle =
                    ComboBoxStyle.DropDownList;
            }
        }

        private void AddDeliveryDetail()
        {
            if (cmbDeliveryDetailDelivery.SelectedValue == null ||
                cmbDeliveryDetailDetail.SelectedValue == null)
            {
                MessageBox.Show(
                    "Please select a delivery and purchase detail.");
                return;
            }

            int quantityReceived = 0;

            if (!int.TryParse(
                txtQuantityReceived.Text.Trim(),
                out quantityReceived) || quantityReceived <= 0)
            {
                MessageBox.Show(
                    "Please enter a valid quantity received.");

                txtQuantityReceived.Focus();
                return;
            }

            int deliveryID = Convert.ToInt32(
                cmbDeliveryDetailDelivery.SelectedValue);

            int detailID = Convert.ToInt32(
                cmbDeliveryDetailDetail.SelectedValue);

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                connection.Open();

                SqlTransaction transaction =
                    connection.BeginTransaction();

                try
                {
                    // Check whether the purchase detail belongs to this delivery
                    string checkQuery = @"
                        SELECT PD.ProductID
                        FROM dbo.tblDelivery D
                        INNER JOIN dbo.tblPurchaseDetail PD
                            ON D.PurchaseID = PD.PurchaseID
                        WHERE D.DeliveryID = @DeliveryID
                          AND PD.DetailID = @DetailID";

                    SqlCommand checkCommand = new SqlCommand(
                        checkQuery, connection, transaction);

                    checkCommand.Parameters.AddWithValue(
                        "@DeliveryID", deliveryID);

                    checkCommand.Parameters.AddWithValue(
                        "@DetailID", detailID);

                    object result = checkCommand.ExecuteScalar();

                    if (result == null)
                    {
                        transaction.Rollback();

                        MessageBox.Show(
                            "The selected purchase detail does not belong to this delivery.");

                        return;
                    }

                    int productID = Convert.ToInt32(result);

                    // Insert the delivery detail
                    string insertQuery = @"
                        INSERT INTO dbo.tblDeliveryDetail
                            (DeliveryID, DetailID, QuantityReceived)
                        VALUES
                            (@DeliveryID, @DetailID, @QuantityReceived)";

                    SqlCommand insertCommand = new SqlCommand(
                        insertQuery, connection, transaction);

                    insertCommand.Parameters.AddWithValue(
                        "@DeliveryID", deliveryID);

                    insertCommand.Parameters.AddWithValue(
                        "@DetailID", detailID);

                    insertCommand.Parameters.AddWithValue(
                        "@QuantityReceived", quantityReceived);

                    insertCommand.ExecuteNonQuery();

                    // Automatically increase product stock
                    string updateQuery = @"
                        UPDATE dbo.tblProduct
                        SET QuantityInStock =
                            QuantityInStock + @QuantityReceived
                        WHERE ProductID = @ProductID";

                    SqlCommand updateCommand = new SqlCommand(
                        updateQuery, connection, transaction);

                    updateCommand.Parameters.AddWithValue(
                        "@QuantityReceived", quantityReceived);

                    updateCommand.Parameters.AddWithValue(
                        "@ProductID", productID);

                    updateCommand.ExecuteNonQuery();

                    transaction.Commit();

                    MessageBox.Show(
                        "Delivery detail added successfully! Product stock updated.");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();

                    MessageBox.Show(
                        "Error adding delivery detail: " + ex.Message);
                }
            }

            LoadDeliveryDetails();
            LoadTable(dgvProducts, "tblProduct");

            txtQuantityReceived.Clear();
        }

        private void btnAddDeliveryDetail_Click(
            object sender, EventArgs e)
        {
            AddDeliveryDetail();
        }

        private void UpdateDeliveryDetail()
        {
            if (dgvDeliveryDetails.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select a delivery detail to update.");
                return;
            }

            if (cmbDeliveryDetailDelivery.SelectedValue == null ||
                cmbDeliveryDetailDetail.SelectedValue == null)
            {
                MessageBox.Show(
                    "Please select a delivery and purchase detail.");
                return;
            }

            int quantityReceived;

            if (!int.TryParse(
                txtQuantityReceived.Text.Trim(),
                out quantityReceived) || quantityReceived <= 0)
            {
                MessageBox.Show(
                    "Please enter a valid quantity received.");
                return;
            }

            int deliveryDetailID = Convert.ToInt32(
                dgvDeliveryDetails.SelectedRows[0]
                    .Cells["DeliveryDetailID"].Value);

            int newDeliveryID =
                Convert.ToInt32(cmbDeliveryDetailDelivery.SelectedValue);

            int newDetailID =
                Convert.ToInt32(cmbDeliveryDetailDetail.SelectedValue);

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                connection.Open();

                SqlTransaction transaction =
                    connection.BeginTransaction();

                try
                {
                    // 1. Get the old delivery detail information
                    string oldQuery = @"
                SELECT PD.ProductID, DD.QuantityReceived
                FROM dbo.tblDeliveryDetail DD
                INNER JOIN dbo.tblPurchaseDetail PD
                    ON DD.DetailID = PD.DetailID
                WHERE DD.DeliveryDetailID = @DeliveryDetailID";

                    SqlCommand oldCommand =
                        new SqlCommand(oldQuery, connection, transaction);

                    oldCommand.Parameters.AddWithValue(
                        "@DeliveryDetailID", deliveryDetailID);

                    int oldProductID;
                    int oldQuantity;

                    using (SqlDataReader reader = oldCommand.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            throw new Exception(
                                "The selected delivery detail was not found.");
                        }

                        oldProductID =
                            Convert.ToInt32(reader["ProductID"]);

                        oldQuantity =
                            Convert.ToInt32(reader["QuantityReceived"]);
                    }

                    // 2. Check the new delivery and purchase detail
                    string newQuery = @"
                SELECT PD.ProductID, PD.Quantity
                FROM dbo.tblDelivery D
                INNER JOIN dbo.tblPurchaseDetail PD
                    ON D.PurchaseID = PD.PurchaseID
                WHERE D.DeliveryID = @DeliveryID
                  AND PD.DetailID = @DetailID";

                    SqlCommand newCommand =
                        new SqlCommand(newQuery, connection, transaction);

                    newCommand.Parameters.AddWithValue(
                        "@DeliveryID", newDeliveryID);

                    newCommand.Parameters.AddWithValue(
                        "@DetailID", newDetailID);

                    int newProductID;
                    int orderedQuantity;

                    using (SqlDataReader reader = newCommand.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            throw new Exception(
                                "The selected purchase detail does not belong to this delivery.");
                        }

                        newProductID =
                            Convert.ToInt32(reader["ProductID"]);

                        orderedQuantity =
                            Convert.ToInt32(reader["Quantity"]);
                    }

                    // 3. Calculate the total quantity already received
                    string totalQuery = @"
                SELECT ISNULL(SUM(QuantityReceived), 0)
                FROM dbo.tblDeliveryDetail
                WHERE DetailID = @DetailID
                  AND DeliveryDetailID <> @DeliveryDetailID";

                    SqlCommand totalCommand =
                        new SqlCommand(totalQuery, connection, transaction);

                    totalCommand.Parameters.AddWithValue(
                        "@DetailID", newDetailID);

                    totalCommand.Parameters.AddWithValue(
                        "@DeliveryDetailID", deliveryDetailID);

                    int alreadyReceived =
                        Convert.ToInt32(totalCommand.ExecuteScalar());

                    if (alreadyReceived + quantityReceived > orderedQuantity)
                    {
                        throw new Exception(
                            "The received quantity exceeds the ordered quantity.\n\n" +
                            "Ordered Quantity: " + orderedQuantity +
                            "\nAlready Received: " + alreadyReceived +
                            "\nNew Quantity: " + quantityReceived);
                    }

                    // 4. Subtract the old quantity from the old product stock
                    string subtractQuery = @"
                UPDATE dbo.tblProduct
                SET QuantityInStock =
                    QuantityInStock - @OldQuantity
                WHERE ProductID = @ProductID
                  AND QuantityInStock >= @OldQuantity";

                    SqlCommand subtractCommand =
                        new SqlCommand(subtractQuery, connection, transaction);

                    subtractCommand.Parameters.AddWithValue(
                        "@OldQuantity", oldQuantity);

                    subtractCommand.Parameters.AddWithValue(
                        "@ProductID", oldProductID);

                    int subtractResult =
                        subtractCommand.ExecuteNonQuery();

                    if (subtractResult == 0)
                    {
                        throw new Exception(
                            "The old product stock is insufficient to reverse the previous delivery quantity.");
                    }

                    // 5. Add the new quantity to the new product stock
                    string addStockQuery = @"
                UPDATE dbo.tblProduct
                SET QuantityInStock =
                    QuantityInStock + @NewQuantity
                WHERE ProductID = @ProductID";

                    SqlCommand addStockCommand =
                        new SqlCommand(addStockQuery, connection, transaction);

                    addStockCommand.Parameters.AddWithValue(
                        "@NewQuantity", quantityReceived);

                    addStockCommand.Parameters.AddWithValue(
                        "@ProductID", newProductID);

                    addStockCommand.ExecuteNonQuery();

                    // 6. Update the delivery detail record
                    string updateQuery = @"
                UPDATE dbo.tblDeliveryDetail
                SET DeliveryID = @DeliveryID,
                    DetailID = @DetailID,
                    QuantityReceived = @QuantityReceived
                WHERE DeliveryDetailID = @DeliveryDetailID";

                    SqlCommand updateCommand =
                        new SqlCommand(updateQuery, connection, transaction);

                    updateCommand.Parameters.AddWithValue(
                        "@DeliveryID", newDeliveryID);

                    updateCommand.Parameters.AddWithValue(
                        "@DetailID", newDetailID);

                    updateCommand.Parameters.AddWithValue(
                        "@QuantityReceived", quantityReceived);

                    updateCommand.Parameters.AddWithValue(
                        "@DeliveryDetailID", deliveryDetailID);

                    updateCommand.ExecuteNonQuery();

                    // 7. Save all changes
                    transaction.Commit();

                    MessageBox.Show(
                        "Delivery detail updated successfully!\n" +
                        "Product stock has been adjusted.");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();

                    MessageBox.Show(
                        "Error updating delivery detail:\n" + ex.Message);
                }
            }

            // Refresh the tables
            LoadDeliveryDetails();
            LoadTable(dgvProducts, "tblProduct");

            txtQuantityReceived.Clear();
        }


        private void btnUpdateDeliveryDetail_Click(object sender, EventArgs e)
        {
            UpdateDeliveryDetail();
        }


        private void DeleteDeliveryDetail()
        {
            if (dgvDeliveryDetails.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select a delivery detail to delete.");
                return;
            }

            int deliveryDetailID = Convert.ToInt32(
                dgvDeliveryDetails.SelectedRows[0]
                    .Cells["DeliveryDetailID"].Value);

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this delivery detail?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result != DialogResult.Yes)
            {
                return;
            }

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                connection.Open();

                SqlTransaction transaction =
                    connection.BeginTransaction();

                try
                {
                    // 1. Get the product and received quantity
                    string selectQuery = @"
                SELECT PD.ProductID, DD.QuantityReceived
                FROM dbo.tblDeliveryDetail DD
                INNER JOIN dbo.tblPurchaseDetail PD
                    ON DD.DetailID = PD.DetailID
                WHERE DD.DeliveryDetailID = @DeliveryDetailID";

                    SqlCommand selectCommand =
                        new SqlCommand(selectQuery, connection, transaction);

                    selectCommand.Parameters.AddWithValue(
                        "@DeliveryDetailID", deliveryDetailID);

                    int productID;
                    int quantityReceived;

                    using (SqlDataReader reader =
                        selectCommand.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            throw new Exception(
                                "The selected delivery detail was not found.");
                        }

                        productID =
                            Convert.ToInt32(reader["ProductID"]);

                        quantityReceived =
                            Convert.ToInt32(reader["QuantityReceived"]);
                    }

                    // 2. Subtract the received quantity from product stock
                    string stockQuery = @"
                UPDATE dbo.tblProduct
                SET QuantityInStock =
                    QuantityInStock - @QuantityReceived
                WHERE ProductID = @ProductID
                  AND QuantityInStock >= @QuantityReceived";

                    SqlCommand stockCommand =
                        new SqlCommand(stockQuery, connection, transaction);

                    stockCommand.Parameters.AddWithValue(
                        "@QuantityReceived", quantityReceived);

                    stockCommand.Parameters.AddWithValue(
                        "@ProductID", productID);

                    int stockResult = stockCommand.ExecuteNonQuery();

                    if (stockResult == 0)
                    {
                        throw new Exception(
                            "Product stock is insufficient to reverse this delivery.");
                    }

                    // 3. Delete the delivery detail
                    string deleteQuery = @"
                DELETE FROM dbo.tblDeliveryDetail
                WHERE DeliveryDetailID = @DeliveryDetailID";

                    SqlCommand deleteCommand =
                        new SqlCommand(deleteQuery, connection, transaction);

                    deleteCommand.Parameters.AddWithValue(
                        "@DeliveryDetailID", deliveryDetailID);

                    deleteCommand.ExecuteNonQuery();

                    // 4. Save all changes
                    transaction.Commit();

                    MessageBox.Show(
                        "Delivery detail deleted successfully!\n" +
                        "Product stock has been adjusted.");
                }
                catch (Exception ex)
                {
                    transaction.Rollback();

                    MessageBox.Show(
                        "Error deleting delivery detail:\n" + ex.Message);
                }
            }

            // Refresh tables
            LoadDeliveryDetails();
            LoadTable(dgvProducts, "tblProduct");

            txtQuantityReceived.Clear();
        }


        private void btnDeleteDeliveryDetail_Click(object sender, EventArgs e)
        {
            DeleteDeliveryDetail();
        }

        private void SearchDeliveryDetail()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT *
                    FROM dbo.tblDeliveryDetail
                    WHERE CAST(DeliveryDetailID AS VARCHAR) LIKE @Search
                       OR CAST(DeliveryID AS VARCHAR) LIKE @Search
                       OR CAST(DetailID AS VARCHAR) LIKE @Search
                       OR CAST(QuantityReceived AS VARCHAR) LIKE @Search";

                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);

                adapter.SelectCommand.Parameters.AddWithValue(
                    "@Search", "%" + txtSearchDeliveryDetail.Text.Trim() + "%");

                DataTable table = new DataTable();

                adapter.Fill(table);

                dgvDeliveryDetails.DataSource = table;
            }
        }

        private void txtSearchDeliveryDetail_TextChanged(object sender, EventArgs e)
        {
            SearchDeliveryDetail();
        }

        private void dgvSuppliers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvSuppliers.Rows[e.RowIndex];

            txtSupplierName.Text = row.Cells["SupplierName"].Value.ToString();
            txtContactNo.Text = row.Cells["ContactNo"].Value?.ToString() ?? "";
            txtAddress.Text = row.Cells["Address"].Value?.ToString() ?? "";
        }

        private void dgvCategories_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvCategories.Rows[e.RowIndex];

            txtCategoryName.Text = row.Cells["CategoryName"].Value.ToString();
        }

        private void dgvPurchaseDetails_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvPurchaseDetails.Rows[e.RowIndex];

            cmbDetailPurchase.SelectedValue = row.Cells["PurchaseID"].Value;
            cmbDetailProduct.SelectedValue = row.Cells["ProductID"].Value;

            txtDetailQuantity.Text = row.Cells["Quantity"].Value.ToString();
            txtDetailCost.Text = row.Cells["Cost"].Value.ToString();
        }

        private void dgvDeliveries_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvDeliveries.Rows[e.RowIndex];

            int purchaseID = Convert.ToInt32(row.Cells["PurchaseID"].Value);

            cmbDeliveryPurchase.SelectedValue = purchaseID;

            dtpDeliveryDate.Value =
                Convert.ToDateTime(row.Cells["DeliveryDate"].Value);

            LoadDeliveryProductsForPurchase(purchaseID);
        }

        private void LoadDeliveryProducts()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT ProductID, ProductName
                    FROM dbo.tblProduct
                    ORDER BY ProductName";

                SqlDataAdapter adapter = new SqlDataAdapter(query, connection);

                DataTable table = new DataTable();

                adapter.Fill(table);

                cmbDeliveryProduct.DataSource = null;
                cmbDeliveryProduct.DisplayMember = "ProductName";
                cmbDeliveryProduct.ValueMember = "ProductID";
                cmbDeliveryProduct.DataSource = table;

                cmbDeliveryProduct.DropDownStyle =
                    ComboBoxStyle.DropDownList;
            }
        }

        private void LoadDeliveryProductsForPurchase(int purchaseID)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                string query = @"
                    SELECT PD.ProductID, P.ProductName, PD.Cost
                    FROM dbo.tblPurchaseDetail PD
                    INNER JOIN dbo.tblProduct P
                        ON PD.ProductID = P.ProductID
                    WHERE PD.PurchaseID = @PurchaseID";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@PurchaseID", purchaseID);

                SqlDataAdapter adapter = new SqlDataAdapter(command);

                DataTable table = new DataTable();

                adapter.Fill(table);

                cmbDeliveryProduct.DataSource = null;
                cmbDeliveryProduct.DisplayMember = "ProductName";
                cmbDeliveryProduct.ValueMember = "ProductID";
                cmbDeliveryProduct.DataSource = table;

                if (table.Rows.Count > 0)
                {
                    cmbDeliveryProduct.SelectedIndex = 0;
                    txtUnitCost.Text = table.Rows[0]["Cost"].ToString();
                }
                else
                {
                    txtUnitCost.Clear();
                }
            }
        }

        private void dgvDeliveryDetails_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvDeliveryDetails.Rows[e.RowIndex];

            cmbDeliveryDetailDelivery.SelectedValue =
                row.Cells["DeliveryID"].Value;

            cmbDeliveryDetailDetail.SelectedValue =
                row.Cells["DetailID"].Value;

            txtQuantityReceived.Text =
                row.Cells["QuantityReceived"].Value.ToString();
        }

        private void tabMain_SelectedIndexChanged(object sender, EventArgs e)
        {
        }
        private bool HasPermission(string requiredRole)
        {
            return UserRole == "Admin" || UserRole == requiredRole;
        }

        
        public void ApplyUserPermissions()
        {
            btnAddCategory.Enabled = 
                HasPermission("Inventory Staff");
            btnUpdateCategory.Enabled = 
                HasPermission("Inventory Staff");
            btnDeleteCategory.Enabled = 
                HasPermission("Inventory Staff");

            btnAddSupplier.Enabled = 
                HasPermission("Purchasing Staff");
            btnUpdateSupplier.Enabled = 
                HasPermission("Purchasing Staff");
            btnDeleteSupplier.Enabled = 
                HasPermission("Purchasing Staff");

            btnAddProduct.Enabled =
                HasPermission("Inventory Staff");
            btnUpdateProduct.Enabled = 
                HasPermission("Inventory Staff");
            btnDeleteProduct.Enabled = 
                HasPermission("Inventory Staff");

            btnCreatePurchase.Enabled = 
                HasPermission("Purchasing Staff");
            btnDeletePurchase.Enabled = 
                HasPermission("Purchasing Staff");
            btnUpdatePurchase.Enabled =
                HasPermission("Purchasing Staff");

            btnAddPurchaseDetail.Enabled = 
                HasPermission("Purchasing Staff");
            btnUpdatePurchaseDetail.Enabled = 
                HasPermission("Purchasing Staff");
            btnDeletePurchaseDetail.Enabled = 
                HasPermission("Purchasing Staff");

            btnAddDelivery.Enabled = 
                HasPermission("Warehouse Staff");
            btnUpdateDelivery.Enabled = 
                HasPermission("Warehouse Staff");
            btnDeleteDelivery.Enabled = 
                HasPermission("Warehouse Staff");

            btnAddDeliveryDetail.Enabled = 
                HasPermission("Warehouse Staff");
            btnUpdateDeliveryDetail.Enabled = 
                HasPermission("Warehouse Staff");
            btnDeleteDeliveryDetail.Enabled = 
                HasPermission("Warehouse Staff");
        }

        private int GetSupplierID(string supplierName)
        {
            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                string query = @"
            SELECT SupplierID
            FROM dbo.tblSupplier
            WHERE SupplierName = @SupplierName";

                SqlCommand command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue(
                    "@SupplierName", supplierName);

                connection.Open();

                object result = command.ExecuteScalar();

                return result == null ? -1 : Convert.ToInt32(result);
            }
        }

        private void dgvPurchases_CellClick(
                object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvPurchases.Rows[e.RowIndex];

            cmbPurchaseSupplier.SelectedValue =
                row.Cells["Supplier"].Value == DBNull.Value
                ? -1
                : GetSupplierID(row.Cells["Supplier"].Value.ToString());

            dtpPurchaseDate.Value =
                Convert.ToDateTime(row.Cells["PurchaseDate"].Value);

            cmbPurchaseStatus.SelectedItem =
                row.Cells["Status"].Value.ToString();
        }

        private void btnUpdatePurchase_Click_1(object sender, EventArgs e)
        {
            UpdatePurchase();
        }
    }
}
