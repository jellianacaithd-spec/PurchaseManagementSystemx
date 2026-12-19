
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace PurchaseManagementSystem
{
    public partial class FrmMain : Form
    {
        private readonly Dictionary<string, string> tables =
            new Dictionary<string, string>
        {
            { "Categories", "dbo.tblCategory" },
            { "Suppliers", "dbo.tblSupplier" },
            { "Products / Inventory", "dbo.tblProduct" },
            { "Purchases", "dbo.tblPurchase" },
            { "Purchase Details", "dbo.tblPurchaseDetail" },
            { "Deliveries", "dbo.tblDelivery" },
            { "Delivery Details", "dbo.tblDeliveryDetail" }
        };

        private string currentTitle = "Dashboard";
        private string currentTable = "";

        private TextBox txtSearch;
        private Label lblLowStockCount;

        private DataGridView dgvActivity, dgvLowStock;
        private Panel pnlToolbar;

        private Button btnArchiveSupplier;

        private readonly Color navy = Color.FromArgb(23, 43, 77);
        private readonly Color gold = Color.FromArgb(249, 185, 0);
        private readonly Color page = Color.FromArgb(241, 245, 250);


        public FrmMain(string username)
        {
            InitializeComponent();

            lblSignedIn.Text = "Signed in as: " + username;

            StyleGrid(dgvRecords);

            Resize += (s, e) => LayoutDashboard();

            Font = new Font("Segoe UI", 10F);

            ShowDashboard();
        }


        private void StyleGrid(DataGridView grid)
        {
            grid.EnableHeadersVisualStyles = false;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = Color.FromArgb(232, 237, 243);

            grid.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(244, 247, 251);

            grid.ColumnHeadersDefaultCellStyle.ForeColor = navy;

            grid.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);

            grid.DefaultCellStyle.Font = new Font("Segoe UI", 10F);

            grid.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(222, 237, 250);

            grid.DefaultCellStyle.SelectionForeColor = navy;

            grid.RowTemplate.Height = 36;
            grid.ColumnHeadersHeight = 42;
            grid.RowHeadersVisible = false;

            grid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            grid.MultiSelect = false;

            grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
        }


        private void ShowDashboard()
        {
            currentTitle = "Dashboard";
            currentTable = "";

            lblPageTitle.Text = "Dashboard";

            pnlDashboard.Visible = true;
            pnlRecords.Visible = false;

            lblProductCount.Text = GetCount("dbo.tblProduct");
            lblCategoryCount.Text = GetCount("dbo.tblCategory");
            lblSupplierCount.Text = GetCount("dbo.tblSupplier");
            lblPurchaseCount.Text = GetCount("dbo.tblPurchase");

            BuildDashboardExtras();
            AddDashboardSearch();

            LayoutDashboard();

            LoadLowStock();
            LoadActivity();
        }


        private void BuildDashboardExtras()
        {
            foreach (Control c in pnlDashboard.Controls
                .Cast<Control>()
                .Where(x => x.Name == "pnlDashboardExtras")
                .ToList())
            {
                pnlDashboard.Controls.Remove(c);
            }

            Panel extras = new Panel
            {
                Name = "pnlDashboardExtras",
                BackColor = page,
                Location = new Point(25, 270),
                Size = new Size(
                    Math.Max(700, pnlDashboard.ClientSize.Width - 50),
                    Math.Max(250, pnlDashboard.ClientSize.Height - 290)
                ),
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Bottom |
                         AnchorStyles.Left |
                         AnchorStyles.Right
            };

            Label lowTitle = new Label
            {
                Text = "LOW STOCK ALERTS",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = navy,
                Location = new Point(0, 0),
                Size = new Size(300, 30)
            };

            lblLowStockCount = new Label
            {
                Text = "0 items need attention",
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.Firebrick,
                Location = new Point(0, 30),
                Size = new Size(300, 24)
            };

            dgvLowStock = new DataGridView
            {
                Location = new Point(0, 58),
                Size = new Size(450, 190),
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Left |
                         AnchorStyles.Bottom,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false
            };

            StyleGrid(dgvLowStock);

            Label activityTitle = new Label
            {
                Text = "RECENT ACTIVITY",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = navy,
                Location = new Point(475, 0),
                Size = new Size(300, 30)
            };

            dgvActivity = new DataGridView
            {
                Location = new Point(475, 30),
                Size = new Size(Math.Max(250, extras.Width - 475), 218),
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Left |
                         AnchorStyles.Right |
                         AnchorStyles.Bottom,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false
            };

            StyleGrid(dgvActivity);

            extras.Controls.Add(lowTitle);
            extras.Controls.Add(lblLowStockCount);
            extras.Controls.Add(dgvLowStock);
            extras.Controls.Add(activityTitle);
            extras.Controls.Add(dgvActivity);

            pnlDashboard.Controls.Add(extras);
            extras.BringToFront();

            extras.Resize += (s, e) =>
                LayoutDashboardExtras(
                    extras,
                    lowTitle,
                    lblLowStockCount,
                    dgvLowStock,
                    activityTitle,
                    dgvActivity
                );

            LayoutDashboardExtras(
                extras,
                lowTitle,
                lblLowStockCount,
                dgvLowStock,
                activityTitle,
                dgvActivity
            );

            lblWelcome.BringToFront();

            cardProducts.BringToFront();
            cardCategories.BringToFront();
            cardSuppliers.BringToFront();
            cardPurchases.BringToFront();
        }


        private void AddDashboardSearch()
        {
            foreach (Control c in pnlDashboard.Controls
                .Cast<Control>()
                .Where(x => x.Name == "pnlDashboardSearch")
                .ToList())
            {
                pnlDashboard.Controls.Remove(c);
            }

            Panel bar = new Panel
            {
                Name = "pnlDashboardSearch",
                BackColor = Color.White,
                Location = new Point(25, 68),
                Size = new Size(430, 38)
            };

            TextBox search = new TextBox
            {
                Name = "txtDashboardSearch",
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 10F),
                Location = new Point(8, 6),
                Size = new Size(300, 26),
                Text = "Search products...",
                ForeColor = Color.Gray
            };

            search.GotFocus += (s, e) =>
            {
                if (search.Text == "Search products...")
                {
                    search.Text = "";
                    search.ForeColor = Color.Black;
                }
            };

            search.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(search.Text))
                {
                    search.Text = "Search products...";
                    search.ForeColor = Color.Gray;
                }
            };

            Button go = ActionButton("Search", gold, 318, 2, 100);
            go.ForeColor = navy;

            go.Click += (s, e) =>
            {
                string term = search.Text.Trim();

                ShowTable("Products / Inventory");

                if (term != "Search products...")
                {
                    txtSearch.Text = term;
                    txtSearch.ForeColor = Color.Black;
                    LoadGrid();
                }
            };

            bar.Controls.Add(search);
            bar.Controls.Add(go);

            pnlDashboard.Controls.Add(bar);
            bar.BringToFront();

            lblWelcome.BringToFront();

            cardProducts.BringToFront();
            cardCategories.BringToFront();
            cardSuppliers.BringToFront();
            cardPurchases.BringToFront();
        }


        private void LayoutDashboard()
        {
            if (pnlDashboard == null || cardProducts == null)
                return;

            int left = 25;
            int gap = 16;

            int usable = Math.Max(
                400,
                pnlDashboard.ClientSize.Width - (left * 2)
            );

            int cardWidth = Math.Max(
                150,
                (usable - (gap * 3)) / 4
            );

            Panel[] cards =
            {
                cardProducts,
                cardCategories,
                cardSuppliers,
                cardPurchases
            };

            for (int i = 0; i < cards.Length; i++)
            {
                cards[i].Location = new Point(
                    left + i * (cardWidth + gap),
                    125
                );

                cards[i].Size = new Size(cardWidth, 125);
            }

            foreach (Control c in pnlDashboard.Controls)
            {
                if (c.Name == "pnlDashboardExtras")
                {
                    c.Location = new Point(25, 275);

                    c.Size = new Size(
                        Math.Max(400, pnlDashboard.ClientSize.Width - 50),
                        Math.Max(220, pnlDashboard.ClientSize.Height - 295)
                    );
                }
            }
        }


        private void LayoutDashboardExtras(
            Panel host,
            Label lowTitle,
            Label lowCount,
            DataGridView lowGrid,
            Label activityTitle,
            DataGridView activityGrid)
        {
            int gap = 24;

            int half = Math.Max(
                220,
                (host.ClientSize.Width - gap) / 2
            );

            int gridHeight = Math.Max(
                130,
                host.ClientSize.Height - 88
            );

            lowTitle.Location = new Point(0, 0);
            lowCount.Location = new Point(0, 30);

            lowGrid.Location = new Point(0, 58);
            lowGrid.Size = new Size(half, gridHeight);

            activityTitle.Location = new Point(half + gap, 0);

            activityGrid.Location = new Point(half + gap, 30);
            activityGrid.Size = new Size(half, gridHeight + 28);
        }


        private string GetCount(string table)
        {
            try
            {
                using (SqlConnection con = Db.CreateConnection())
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM " + table, con))
                {
                    con.Open();

                    return Convert.ToString(cmd.ExecuteScalar());
                }
            }
            catch
            {
                return "—";
            }
        }


        private void LoadLowStock()
        {
            try
            {
                using (SqlConnection con = Db.CreateConnection())
                using (SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT ProductName, QuantityInStock, " +
                    "CASE WHEN QuantityInStock=0 THEN 'OUT OF STOCK' " +
                    "ELSE 'LOW STOCK' END AS StockStatus " +
                    "FROM dbo.tblProduct " +
                    "WHERE QuantityInStock <= 10 " +
                    "ORDER BY QuantityInStock ASC", con))
                {
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvLowStock.DataSource = dt;

                    lblLowStockCount.Text =
                        dt.Rows.Count + " item(s) need attention";
                }
            }
            catch
            {
                dgvLowStock.DataSource = null;

                lblLowStockCount.Text =
                    "Low-stock list unavailable. Check tblProduct columns.";
            }
        }


        private void LoadActivity()
        {
            try
            {
                string sql = @"
                    SELECT TOP 12
                        ActivityDate,
                        Activity,
                        Details,
                        Status
                    FROM
                    (
                        SELECT
                            CAST(PurchaseDate AS datetime) ActivityDate,
                            'Purchase' Activity,
                            'Purchase #' + CAST(PurchaseID AS varchar(20)) Details,
                            Status
                        FROM dbo.tblPurchase

                        UNION ALL

                        SELECT
                            CAST(DeliveryDate AS datetime),
                            'Delivery',
                            'Delivery #' + CAST(DeliveryID AS varchar(20)),
                            'Recorded'
                        FROM dbo.tblDelivery
                    ) A
                    ORDER BY ActivityDate DESC";

                using (SqlConnection con = Db.CreateConnection())
                using (SqlDataAdapter da = new SqlDataAdapter(sql, con))
                {
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvActivity.DataSource = dt;
                }
            }
            catch
            {
                dgvActivity.DataSource = null;
            }
        }


        private void ShowTable(string title)
        {
            currentTitle = title;
            currentTable = tables[title];

            lblPageTitle.Text = title;

            pnlDashboard.Visible = false;
            pnlRecords.Visible = true;

            lblTableHeading.Text = title + " Management";

            AddRecordsToolbar();

            LoadGrid();
        }


        private void AddRecordsToolbar()
        {
            if (pnlToolbar != null &&
                pnlRecords.Controls.Contains(pnlToolbar))
            {
                pnlRecords.Controls.Remove(pnlToolbar);
            }

            pnlToolbar = new Panel
            {
                Name = "pnlRecordsToolbar",
                Location = new Point(22, 62),
                Size = new Size(
                    Math.Max(500, pnlRecords.ClientSize.Width - 44),
                    48
                ),
                Anchor = AnchorStyles.Top |
                         AnchorStyles.Left |
                         AnchorStyles.Right,
                BackColor = Color.White
            };

            txtSearch = new TextBox
            {
                Name = "txtSearchRecords",
                Location = new Point(0, 8),
                Size = new Size(300, 30),
                Font = new Font("Segoe UI", 10F),
                ForeColor = Color.Gray,
                Text = "Search records..."
            };

            txtSearch.GotFocus += (s, e) =>
            {
                if (txtSearch.Text == "Search records...")
                {
                    txtSearch.Text = "";
                    txtSearch.ForeColor = Color.Black;
                }
            };

            txtSearch.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    txtSearch.Text = "Search records...";
                    txtSearch.ForeColor = Color.Gray;
                }
            };

            Button btnSearch = ActionButton("Search", navy, 310, 5, 88);
            btnSearch.Click += (s, e) => LoadGrid();

            Button btnAdd = ActionButton("+ Add New", gold, 0, 5, 112);
            btnAdd.ForeColor = navy;
            btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAdd.Click += (s, e) => EditRecord(null);

            Button btnEdit = ActionButton(
                "Edit Selected",
                Color.FromArgb(52, 112, 170),
                0, 5, 120
            );

            btnEdit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnEdit.Click += (s, e) => EditSelected();

            Button btnDelete = ActionButton(
                "Delete Selected",
                Color.FromArgb(190, 65, 65),
                0, 5, 130
            );

            btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDelete.Click += (s, e) => DeleteSelected();

            pnlToolbar.Controls.AddRange(new Control[]
            {
                txtSearch,
                btnSearch,
                btnAdd,
                btnEdit,
                btnDelete,
                btnArchiveSupplier
            });

            Action layoutToolbar = () =>
            {
                btnDelete.Left = pnlToolbar.ClientSize.Width - btnDelete.Width;

                btnEdit.Left =
                    btnDelete.Left - btnEdit.Width - 8;

                btnAdd.Left =
                    btnEdit.Left - btnAdd.Width - 8;
            };

            layoutToolbar();

            pnlToolbar.Resize += (s, e) => layoutToolbar();

            pnlRecords.Controls.Add(pnlToolbar);
            pnlToolbar.BringToFront();

            dgvRecords.Location = new Point(22, 122);

            dgvRecords.Size = new Size(
                Math.Max(400, pnlRecords.ClientSize.Width - 44),
                Math.Max(180, pnlRecords.ClientSize.Height - 145)
            );

            dgvRecords.Anchor = AnchorStyles.Top |
                                AnchorStyles.Bottom |
                                AnchorStyles.Left |
                                AnchorStyles.Right;

            dgvRecords.CellDoubleClick -= DgvRecords_CellDoubleClick;
            dgvRecords.CellDoubleClick += DgvRecords_CellDoubleClick;
        }


        private Button ActionButton(
            string text,
            Color color,
            int x,
            int y,
            int width)
        {
            Button b = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, 34),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            b.FlatAppearance.BorderSize = 0;

            return b;
        }


        private string GetDisplayQuery()
        {

            if (currentTitle == "Categories")
                return "SELECT CategoryID, CategoryName FROM dbo.tblCategory";

            if (currentTitle == "Suppliers")
                return "SELECT SupplierID, SupplierName, ContactNo, Address FROM dbo.tblSupplier";

            if (currentTitle == "Purchase Details")
                return @"
                    SELECT
                        d.DetailID,
                        d.PurchaseID,
                        d.ProductID,
                        p.ProductName,
                        d.Quantity,
                        d.Cost
                    FROM dbo.tblPurchaseDetail d
                    INNER JOIN dbo.tblProduct p
                        ON p.ProductID = d.ProductID";

            if (currentTitle == "Delivery Details")
                return @"
                    SELECT
                        dd.DeliveryDetailID,
                        dd.DeliveryID,
                        dd.DetailID,
                        p.ProductName,
                        dd.QuantityReceived
                    FROM dbo.tblDeliveryDetail dd
                    INNER JOIN dbo.tblPurchaseDetail pd
                        ON pd.DetailID = dd.DetailID
                    INNER JOIN dbo.tblProduct p
                        ON p.ProductID = pd.ProductID";

            if (currentTitle == "Purchases")
                return @"
                    SELECT
                        pu.PurchaseID,
                        pu.SupplierID,
                        s.SupplierName,
                        STUFF(
                            (
                                SELECT ', ' + pr.ProductName
                                FROM dbo.tblPurchaseDetail pd
                                INNER JOIN dbo.tblProduct pr
                                    ON pr.ProductID = pd.ProductID
                                WHERE pd.PurchaseID = pu.PurchaseID
                                FOR XML PATH(''), TYPE
                            ).value('.', 'nvarchar(max)'),
                            1, 2, ''
                        ) AS Products,
                        pu.PurchaseDate,
                        pu.Status
                    FROM dbo.tblPurchase pu
                    LEFT JOIN dbo.tblSupplier s
                        ON s.SupplierID = pu.SupplierID";

            if (currentTitle == "Deliveries")
                return @"
                    SELECT
                        de.DeliveryID,
                        de.PurchaseID,
                        STUFF(
                            (
                                SELECT ', ' + pr.ProductName
                                FROM dbo.tblDeliveryDetail dd
                                INNER JOIN dbo.tblPurchaseDetail pd
                                    ON pd.DetailID = dd.DetailID
                                INNER JOIN dbo.tblProduct pr
                                    ON pr.ProductID = pd.ProductID
                                WHERE dd.DeliveryID = de.DeliveryID
                                FOR XML PATH(''), TYPE
                            ).value('.', 'nvarchar(max)'),
                            1, 2, ''
                        ) AS Products,
                        de.DeliveryDate
                    FROM dbo.tblDelivery de";

            return "SELECT * FROM " + currentTable;
        }


        private void ArchiveSelectedSupplier()
        {
            DataRow row = SelectedRow();

            if (row == null)
            {
                MessageBox.Show("Select a supplier first.");
                return;
            }

            string supplierName =
                row.Table.Columns.Contains("SupplierName")
                ? Convert.ToString(row["SupplierName"])
                : "this supplier";

            if (MessageBox.Show(
                "Archive '" + supplierName +
                "'?\n\nThe supplier will be hidden from the active supplier list. Existing purchase records will be kept.",
                "Confirm archive supplier",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            ) != DialogResult.Yes)
                return;

            try
            {
                object id = row["SupplierID"];

                using (SqlConnection con = Db.CreateConnection())
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE dbo.tblSupplier SET IsArchived=1 WHERE SupplierID=@id",
                    con))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                LoadGrid();

                MessageBox.Show(
                    "Supplier archived successfully.",
                    "Supplier archived",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not archive supplier. Run the supplied database update script first.\n\n" +
                    ex.Message,
                    "Archive error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        private void LoadGrid()
        {
            if (string.IsNullOrEmpty(currentTable))
                return;

            try
            {
                using (SqlConnection con = Db.CreateConnection())
                using (SqlDataAdapter da = new SqlDataAdapter(
                    GetDisplayQuery(), con))
                {
                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    string term =
                        txtSearch == null ||
                        txtSearch.Text == "Search records..."
                        ? ""
                        : txtSearch.Text.Trim();

                    if (term.Length > 0)
                    {
                        string escaped = term
                            .Replace("'", "''")
                            .Replace("[", "[[]")
                            .Replace("%", "[%]");

                        string filter = string.Join(
                            " OR ",
                            dt.Columns.Cast<DataColumn>()
                                .Where(c =>
                                    c.DataType == typeof(string) ||
                                    c.DataType == typeof(int) ||
                                    c.DataType == typeof(decimal) ||
                                    c.DataType == typeof(DateTime))
                                .Select(c =>
                                    "Convert([" +
                                    c.ColumnName.Replace("]", "]]") +
                                    "], 'System.String') LIKE '%" +
                                    escaped + "%'")
                                .ToArray()
                        );

                        if (!string.IsNullOrEmpty(filter))
                            dt.DefaultView.RowFilter = filter;
                    }

                    dgvRecords.DataSource = dt;
                }

                foreach (DataGridViewColumn c in dgvRecords.Columns)
                {
                    if (c.Name.EndsWith(
                        "ID",
                        StringComparison.OrdinalIgnoreCase) ||
                        c.Name.Equals(
                            "IsArchived",
                            StringComparison.OrdinalIgnoreCase))
                    {
                        c.Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load " + currentTitle +
                    ".\n\n" + ex.Message,
                    "Database error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        private void DgvRecords_CellDoubleClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            EditSelected();
        }


        private DataRow SelectedRow()
        {
            if (dgvRecords.CurrentRow == null)
                return null;

            DataRowView view =
                dgvRecords.CurrentRow.DataBoundItem as DataRowView;

            return view == null ? null : view.Row;
        }


        private void EditSelected()
        {
            DataRow row = SelectedRow();

            if (row == null)
            {
                MessageBox.Show("Select a record first.");
                return;
            }

            EditRecord(row);
        }


        private void DeleteSelected()
        {
            DataRow row = SelectedRow();

            if (row == null)
            {
                MessageBox.Show("Select a record first.");
                return;
            }

            DeleteRecord(row);
        }


        private void EditRecord(DataRow row)
        {
            try
            {
                DataTable schema;

                using (SqlConnection con = Db.CreateConnection())
                using (SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT TOP 0 * FROM " + currentTable, con))
                {
                    schema = new DataTable();
                    da.Fill(schema);
                }

                DataColumn pkCol = schema.Columns
                    .Cast<DataColumn>()
                    .FirstOrDefault(c =>
                        c.AutoIncrement ||
                        c.ColumnName.EndsWith(
                            "ID",
                            StringComparison.OrdinalIgnoreCase));

                Form dialog = new Form
                {
                    Text = (row == null ? "Add " : "Edit ") + currentTitle,
                    StartPosition = FormStartPosition.CenterParent,
                    FormBorderStyle = FormBorderStyle.FixedDialog,
                    MaximizeBox = false,
                    MinimizeBox = false,
                    BackColor = Color.White,
                    Font = new Font("Segoe UI", 9),
                    ClientSize = new Size(540, 560)
                };

                Panel fieldsPanel = new Panel
                {
                    Dock = DockStyle.Fill,
                    AutoScroll = true,
                    Padding = new Padding(22)
                };

                dialog.Controls.Add(fieldsPanel);

                Dictionary<string, Control> editors =
                    new Dictionary<string, Control>();

                int y = 10;

                foreach (DataColumn col in schema.Columns)
                {
                    if (col == pkCol ||
                        col.AutoIncrement ||
                        col.Expression.Length > 0 ||
                        col.ColumnName.Equals(
                            "Subtotal",
                            StringComparison.OrdinalIgnoreCase) ||
                        (currentTitle == "Categories" &&
                         col.ColumnName.Equals(
                            "Description",
                            StringComparison.OrdinalIgnoreCase)))
                    {
                        continue;
                    }

                    Label label = new Label
                    {
                        Text = FriendlyName(col.ColumnName),
                        Location = new Point(5, y),
                        Size = new Size(465, 22),
                        ForeColor = navy,
                        Font = new Font("Segoe UI", 10F, FontStyle.Bold)
                    };

                    fieldsPanel.Controls.Add(label);
                    y += 25;

                    Control editor;

                    if (col.DataType == typeof(DateTime))
                    {
                        DateTimePicker dt = new DateTimePicker
                        {
                            Location = new Point(5, y),
                            Size = new Size(465, 29),
                            Format = DateTimePickerFormat.Short
                        };

                        if (row != null &&
                            row[col.ColumnName] != DBNull.Value)
                        {
                            dt.Value = Convert.ToDateTime(
                                row[col.ColumnName]);
                        }

                        editor = dt;
                    }
                    else if (col.ColumnName.IndexOf(
                        "Status",
                        StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        ComboBox cb = new ComboBox
                        {
                            Location = new Point(5, y),
                            Size = new Size(465, 29),
                            DropDownStyle = ComboBoxStyle.DropDown
                        };

                        cb.Items.AddRange(new object[]
                        {
                            "Pending",
                            "Ordered",
                            "Partially Received",
                            "Received",
                            "In Transit",
                            "Completed",
                            "Cancelled"
                        });

                        if (row != null &&
                            row[col.ColumnName] != DBNull.Value)
                        {
                            cb.Text = Convert.ToString(
                                row[col.ColumnName]);
                        }
                        else
                        {
                            cb.Text = "Pending";
                        }

                        editor = cb;
                    }
                    else
                    {
                        TextBox tb = new TextBox
                        {
                            Location = new Point(5, y),
                            Size = new Size(465, 29),
                            Font = new Font("Segoe UI", 10F)
                        };

                        if (row != null &&
                            row[col.ColumnName] != DBNull.Value)
                        {
                            tb.Text = Convert.ToString(
                                row[col.ColumnName]);
                        }

                        editor = tb;
                    }

                    fieldsPanel.Controls.Add(editor);
                    editors[col.ColumnName] = editor;

                    y += 48;
                }

                Panel footer = new Panel
                {
                    Dock = DockStyle.Bottom,
                    Height = 58,
                    BackColor = Color.FromArgb(246, 248, 251)
                };

                Button save = ActionButton("Save", gold, 300, 12, 95);
                save.ForeColor = navy;

                Button cancel = ActionButton(
                    "Cancel",
                    Color.Gray,
                    405,
                    12,
                    95
                );

                cancel.Click += (s, e) => dialog.Close();

                footer.Controls.Add(save);
                footer.Controls.Add(cancel);

                dialog.Controls.Add(footer);

                save.Click += (s, e) =>
                {
                    try
                    {
                        List<string> fields = editors.Keys.ToList();

                        if (fields.Count == 0)
                        {
                            throw new Exception(
                                "There are no editable columns in this table.");
                        }

                        string sql = row == null
                            ? "INSERT INTO " + currentTable +
                              " (" + string.Join(",", fields.Select(f => "[" + f + "]")) + ")" +
                              " VALUES (" + string.Join(",", fields.Select((f, i) => "@p" + i)) + ")"
                            : "UPDATE " + currentTable +
                              " SET " + string.Join(",", fields.Select((f, i) => "[" + f + "]=@p" + i)) +
                              " WHERE [" + pkCol.ColumnName + "]=@id";

                        using (SqlConnection con = Db.CreateConnection())
                        using (SqlCommand cmd = new SqlCommand(sql, con))
                        {
                            for (int i = 0; i < fields.Count; i++)
                            {
                                string f = fields[i];
                                Control c = editors[f];

                                object value =
                                    c is DateTimePicker
                                    ? (object)((DateTimePicker)c).Value.Date
                                    : c is ComboBox
                                    ? ((ComboBox)c).Text.Trim()
                                    : ((TextBox)c).Text.Trim();

                                if (value is string &&
                                    string.IsNullOrWhiteSpace((string)value))
                                {
                                    value = DBNull.Value;
                                }

                                cmd.Parameters.AddWithValue("@p" + i, value);
                            }

                            if (row != null)
                            {
                                cmd.Parameters.AddWithValue(
                                    "@id",
                                    row[pkCol.ColumnName]
                                );
                            }

                            con.Open();
                            cmd.ExecuteNonQuery();
                        }

                        dialog.DialogResult = DialogResult.OK;
                        dialog.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            "Unable to save. Check required fields and related IDs.\n\n" +
                            ex.Message,
                            "Save error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                };

                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    LoadGrid();

                    if (currentTitle == "Products / Inventory")
                        LoadLowStock();
                }

                dialog.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Form error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        private string FriendlyName(string name)
        {
            return System.Text.RegularExpressions.Regex.Replace(
                name,
                "([a-z])([A-Z])",
                "$1 $2"
            );
        }


        private void DeleteRecord(DataRow row)
        {
            try
            {
                DataTable schema;

                using (SqlConnection con = Db.CreateConnection())
                using (SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT TOP 0 * FROM " + currentTable, con))
                {
                    schema = new DataTable();
                    da.Fill(schema);
                }

                DataColumn pk = schema.Columns
                    .Cast<DataColumn>()
                    .FirstOrDefault(c =>
                        c.AutoIncrement ||
                        c.ColumnName.EndsWith(
                            "ID",
                            StringComparison.OrdinalIgnoreCase));

                if (pk == null)
                {
                    throw new Exception(
                        "No primary key column was found.");
                }

                if (MessageBox.Show(
                    "Delete this record? This action cannot be undone.",
                    "Confirm delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                ) != DialogResult.Yes)
                {
                    return;
                }

                using (SqlConnection con = Db.CreateConnection())
                using (SqlCommand cmd = new SqlCommand(
                    "DELETE FROM " + currentTable +
                    " WHERE [" + pk.ColumnName + "]=@id",
                    con))
                {
                    cmd.Parameters.AddWithValue("@id", row[pk.ColumnName]);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                LoadGrid();

                if (currentTitle == "Products / Inventory")
                    LoadLowStock();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Delete failed. This record may be connected to other records.\n\n" +
                    ex.Message,
                    "Delete error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        private void btnDashboard_Click(object sender, EventArgs e)
        {
            ShowDashboard();
        }

        private void btnCategories_Click(object sender, EventArgs e)
        {
            ShowTable("Categories");
        }

        private void btnSuppliers_Click(object sender, EventArgs e)
        {
            ShowTable("Suppliers");
        }

        private void btnProducts_Click(object sender, EventArgs e)
        {
            ShowTable("Products / Inventory");
        }

        private void btnPurchases_Click(object sender, EventArgs e)
        {
            ShowTable("Purchases");
        }

        private void btnPurchaseDetails_Click(object sender, EventArgs e)
        {
            ShowTable("Purchase Details");
        }

        private void btnDeliveries_Click(object sender, EventArgs e)
        {
            ShowTable("Deliveries");
        }

        private void btnDeliveryDetails_Click(object sender, EventArgs e)
        {
            ShowTable("Delivery Details");
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            if (pnlDashboard.Visible)
                ShowDashboard();
            else
                LoadGrid();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(
                "Are you sure you want to log out?",
                "Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            ) == DialogResult.Yes)
            {
                Close();
            }
        }
    }
}
