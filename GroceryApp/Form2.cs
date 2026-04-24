using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace GroceryApp
{
    public partial class Form2 : Form
    {
        private List<int> _itemIds = new List<int>();
        private int? _editingId = null;
        private Dictionary<string, int> _categoryMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        public Form2()
        {
            InitializeComponent();
            // sample suggestions
            var samples = new object[] { "Apples", "Bananas", "Milk", "Eggs" };
            cmbProduct.Items.AddRange(samples);
            // also set product name suggestions
            var ac = new AutoCompleteStringCollection();
            foreach (var s in samples) ac.Add(s.ToString());
            txtProductName.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            txtProductName.AutoCompleteSource = AutoCompleteSource.CustomSource;
            txtProductName.AutoCompleteCustomSource = ac;
            UpdateCount();
            this.Load += (s, e) => cmbProduct.Focus();

            // load categories and items from DB
            LoadDataFromDatabase();

            // add Register button at runtime that opens the Register form (connected to DB)
            try
            {
                var btnRegister = new Button();
                btnRegister.Name = "btnRegister";
                btnRegister.Text = "Register";
                btnRegister.Size = new System.Drawing.Size(100, 30);
                // position near Sign Out button if present, otherwise default position
                if (this.Controls.ContainsKey("btnSignOut") && btnSignOut != null)
                {
                    // place to the left of Sign Out
                    var x = btnSignOut.Location.X - btnRegister.Width - 8;
                    var y = btnSignOut.Location.Y;
                    btnRegister.Location = new System.Drawing.Point(Math.Max(8, x), y);
                }
                else
                {
                    btnRegister.Location = new System.Drawing.Point(24, 260);
                }

                btnRegister.Click += (s, e) =>
                {
                    using (var rf = new RegisterForm())
                    {
                        rf.ShowDialog(this);
                    }
                };

                this.Controls.Add(btnRegister);
            }
            catch
            {
                // ignore if runtime UI modification fails
            }
        }

        private void LoadDataFromDatabase()
        {
            var cs = ConfigurationManager.ConnectionStrings["GroceryDBConnection"];
            if (cs == null || string.IsNullOrWhiteSpace(cs.ConnectionString)) return;

            try
            {
                using (var conn = new SqlConnection(cs.ConnectionString))
                {
                    conn.Open();
                    // ensure required tables exist
                    var createCat = new SqlCommand(@"IF OBJECT_ID('dbo.CategoryT','U') IS NULL
BEGIN
    CREATE TABLE dbo.CategoryT(
        CategoryId INT IDENTITY PRIMARY KEY,
        CategoryName NVARCHAR(200) NOT NULL,
        CategoryDescription NVARCHAR(500) NULL
    )
END", conn);
                    createCat.ExecuteNonQuery();

                    var createItems = new SqlCommand(@"IF OBJECT_ID('dbo.GroceryItemT','U') IS NULL
BEGIN
    CREATE TABLE dbo.GroceryItemT(
        ProductId INT IDENTITY PRIMARY KEY,
        CategoryId INT NULL,
        ProdName NVARCHAR(200) NOT NULL,
        Quantity INT NULL,
        Price DECIMAL(18,2) NULL,
        FOREIGN KEY(CategoryId) REFERENCES dbo.CategoryT(CategoryId)
    )
END", conn);
                    createItems.ExecuteNonQuery();

                    // load categories
                    cmbCategory.Items.Clear();
                    _categoryMap.Clear();
                    var catCmd = new SqlCommand("SELECT CategoryId, CategoryName FROM dbo.CategoryT ORDER BY CategoryName", conn);
                    using (var rdr = catCmd.ExecuteReader())
                    {
                        while (rdr.Read())
                        {
                            var id = rdr.GetInt32(0);
                            var name = rdr.GetString(1);
                            cmbCategory.Items.Add(name);
                            if (!_categoryMap.ContainsKey(name)) _categoryMap[name] = id;
                        }
                    }

                    // load grocery items
                    RefreshListFromDb(conn);
                }
            }
            catch
            {
                // ignore DB errors here
            }
        }

        private void RefreshListFromDb(SqlConnection existingConn = null)
        {
            var cs = ConfigurationManager.ConnectionStrings["GroceryDBConnection"];
            if (cs == null || string.IsNullOrWhiteSpace(cs.ConnectionString)) return;

            var useExternal = existingConn != null;
            using (var conn = useExternal ? existingConn : new SqlConnection(cs.ConnectionString))
            {
                if (!useExternal) conn.Open();
                listBoxGroceries.Items.Clear();
                _itemIds.Clear();
                var cmd = new SqlCommand(@"SELECT g.ProductId, g.ProdName, c.CategoryName, g.Price
FROM dbo.GroceryItemT g
LEFT JOIN dbo.CategoryT c ON g.CategoryId = c.CategoryId
ORDER BY g.ProdName", conn);
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        var id = rdr.GetInt32(0);
                        var name = rdr.IsDBNull(1) ? string.Empty : rdr.GetString(1);
                        var cat = rdr.IsDBNull(2) ? string.Empty : rdr.GetString(2);
                        var price = rdr.IsDBNull(3) ? (decimal?)null : rdr.GetDecimal(3);
                        var display = name;
                        if (!string.IsNullOrEmpty(cat)) display += $" [{cat}]";
                        if (price.HasValue) display += $" - ${price.Value:0.##}";
                        listBoxGroceries.Items.Add(display);
                        _itemIds.Add(id);
                    }
                }
                if (!useExternal) conn.Close();
            }
            UpdateCount();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var name = txtProductName.Text.Trim();
            var category = cmbCategory.Text.Trim();
            var priceText = txtPrice.Text.Trim();
            var qty = (int)nudQuantity.Value;
            if (string.IsNullOrEmpty(name)) return;

            var cs = ConfigurationManager.ConnectionStrings["GroceryDBConnection"];
            if (cs == null || string.IsNullOrWhiteSpace(cs.ConnectionString))
            {
                // fallback to in-memory
                var display = name;
                if (!string.IsNullOrEmpty(category)) display += $" [{category}]";
                if (!string.IsNullOrEmpty(priceText)) display += $" - ${priceText}";
                listBoxGroceries.Items.Add(display);
                cmbProduct.Text = string.Empty;
                txtPrice.Text = string.Empty;
                UpdateCount();
                return;
            }

            try
            {
                using (var conn = new SqlConnection(cs.ConnectionString))
                {
                    conn.Open();
                    int? categoryId = null;
                    if (!string.IsNullOrEmpty(category))
                    {
                        if (_categoryMap.TryGetValue(category, out var existingId)) categoryId = existingId;
                        else
                        {
                            var ins = new SqlCommand("INSERT INTO dbo.CategoryT (CategoryName) OUTPUT INSERTED.CategoryId VALUES(@n)", conn);
                            ins.Parameters.AddWithValue("@n", category);
                            categoryId = (int)ins.ExecuteScalar();
                            _categoryMap[category] = categoryId.Value;
                            cmbCategory.Items.Add(category);
                        }
                    }

                    var insert = new SqlCommand("INSERT INTO dbo.GroceryItemT (CategoryId, ProdName, Quantity, Price) VALUES (@c,@n,@q,@p);", conn);
                    insert.Parameters.AddWithValue("@c", (object?)categoryId ?? DBNull.Value);
                    insert.Parameters.AddWithValue("@n", name);
                    insert.Parameters.AddWithValue("@q", qty);
                    if (decimal.TryParse(priceText, out var p)) insert.Parameters.AddWithValue("@p", p); else insert.Parameters.AddWithValue("@p", DBNull.Value);
                    insert.ExecuteNonQuery();
                }
            }
            catch
            {
                // ignore DB errors
            }

            // refresh
            RefreshListFromDb();
            txtProductName.Text = string.Empty;
            cmbProduct.Text = string.Empty;
            txtPrice.Text = string.Empty;
            nudQuantity.Value = 1;
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (listBoxGroceries.SelectedIndex < 0) return;
            var idx = listBoxGroceries.SelectedIndex;
            _editingId = (idx >= 0 && idx < _itemIds.Count) ? _itemIds[idx] : (int?)null;
            var s = listBoxGroceries.SelectedItem?.ToString() ?? string.Empty;
            // parse simple format: Name [Category] - $Price
            var name = s;
            var category = string.Empty;
            var price = string.Empty;
            var qty = 1;
            var idxCat = s.IndexOf("[");
            if (idxCat >= 0)
            {
                var idxEnd = s.IndexOf("]", idxCat);
                if (idxEnd > idxCat)
                {
                    category = s.Substring(idxCat + 1, idxEnd - idxCat - 1);
                    name = s.Substring(0, idxCat).Trim();
                    var after = s.Substring(idxEnd + 1).Trim();
                    // parse optional (xN) and - $Price
                    var qtyIdx = after.IndexOf("(x");
                    if (qtyIdx >= 0)
                    {
                        var end = after.IndexOf(')', qtyIdx);
                        if (end > qtyIdx)
                        {
                            var num = after.Substring(qtyIdx + 2, end - qtyIdx - 2);
                            if (int.TryParse(num, out var q)) qty = q;
                        }
                    }
                    var dash = after.IndexOf("-");
                    if (dash >= 0)
                    {
                        price = after.Substring(dash + 1).Replace("$", string.Empty).Trim();
                    }
                }
            }
            cmbProduct.Text = name;
            txtProductName.Text = name;
            cmbCategory.Text = category;
            txtPrice.Text = price;
            nudQuantity.Value = Math.Max(1, qty);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_editingId == null) return;
            var id = _editingId.Value;
            var name = txtProductName.Text.Trim();
            var category = cmbCategory.Text.Trim();
            var priceText = txtPrice.Text.Trim();
            var qty = (int)nudQuantity.Value;
            if (string.IsNullOrEmpty(name)) return;

            var cs = ConfigurationManager.ConnectionStrings["GroceryDBConnection"];
            if (cs != null && !string.IsNullOrWhiteSpace(cs.ConnectionString))
            {
                try
                {
                    using (var conn = new SqlConnection(cs.ConnectionString))
                    {
                        conn.Open();
                        int? categoryId = null;
                        if (!string.IsNullOrEmpty(category))
                        {
                            if (_categoryMap.TryGetValue(category, out var existingId)) categoryId = existingId;
                            else
                            {
                                var ins = new SqlCommand("INSERT INTO dbo.CategoryT (CategoryName) OUTPUT INSERTED.CategoryId VALUES(@n)", conn);
                                ins.Parameters.AddWithValue("@n", category);
                                categoryId = (int)ins.ExecuteScalar();
                                _categoryMap[category] = categoryId.Value;
                                cmbCategory.Items.Add(category);
                            }
                        }

                        var upd = new SqlCommand("UPDATE dbo.GroceryItemT SET ProdName=@n, CategoryId=@c, Quantity=@q, Price=@p WHERE ProductId=@id", conn);
                        upd.Parameters.AddWithValue("@n", name);
                        upd.Parameters.AddWithValue("@c", (object?)categoryId ?? DBNull.Value);
                        upd.Parameters.AddWithValue("@q", qty);
                        if (decimal.TryParse(priceText, out var p)) upd.Parameters.AddWithValue("@p", p); else upd.Parameters.AddWithValue("@p", DBNull.Value);
                        upd.Parameters.AddWithValue("@id", id);
                        upd.ExecuteNonQuery();
                    }
                }
                catch
                {
                    // ignore
                }
            }

            _editingId = null;
            RefreshListFromDb();
            txtProductName.Text = string.Empty;
            cmbProduct.Text = string.Empty;
            txtPrice.Text = string.Empty;
            nudQuantity.Value = 1;
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (listBoxGroceries.SelectedIndex >= 0)
            {
                var idx = listBoxGroceries.SelectedIndex;
                int? id = (idx >= 0 && idx < _itemIds.Count) ? _itemIds[idx] : (int?)null;
                if (id != null)
                {
                    var cs = ConfigurationManager.ConnectionStrings["GroceryDBConnection"];
                    if (cs != null && !string.IsNullOrWhiteSpace(cs.ConnectionString))
                    {
                        try
                        {
                            using (var conn = new SqlConnection(cs.ConnectionString))
                            {
                                conn.Open();
                                var del = new SqlCommand("DELETE FROM dbo.GroceryItemT WHERE ProductId=@id", conn);
                                del.Parameters.AddWithValue("@id", id.Value);
                                del.ExecuteNonQuery();
                            }
                        }
                        catch
                        {
                            // ignore
                        }
                    }
                }

                RefreshListFromDb();
            }
        }

        private void btnSignOut_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void UpdateCount()
        {
            var totalItems = listBoxGroceries.Items.Count;
            lblCount.Text = $"Items: {totalItems}";
        }


    }
}
