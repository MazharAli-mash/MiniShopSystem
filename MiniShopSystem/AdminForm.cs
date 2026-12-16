using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace MiniShopSystem
{
    /// <summary>
    /// Administrator dialog form providing full CRUD over products, warehouse stock,
    /// and users/managers, plus search and filtering.
    /// </summary>
    public partial class AdminForm : Form
    {
        private readonly IDataRepository _repository;
        private readonly Administrator _admin;

        private readonly DataGridView _gridProducts = new()
        {
            ReadOnly = true,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            Dock = DockStyle.Fill
        };

        private readonly DataGridView _gridUsers = new()
        {
            ReadOnly = true,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            Dock = DockStyle.Fill
        };

        private readonly TextBox _txtSearch = new() { Width = 150 };
        private readonly ComboBox _cmbFilterGroup = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 140 };
        private readonly TextBox _txtMaxPrice = new() { Width = 75 };

        private readonly TextBox _txtProdId = new() { ReadOnly = true, Width = 80 };
        private readonly TextBox _txtProdName = new() { Width = 200 };
        private readonly ComboBox _cmbProdGroup = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 200 };
        private readonly TextBox _txtProdPrice = new() { Width = 85 };
        private readonly TextBox _txtProdDiscount = new() { Text = "0", Width = 65 };
        private readonly TextBox _txtProdStock = new() { Text = "10", Width = 85 };
        private readonly TextBox _txtWarehouseLoc = new() { Text = "A1-01", Width = 75 };

        private readonly TextBox _txtUserFirst = new() { Width = 190 };
        private readonly TextBox _txtUserLast = new() { Width = 190 };
        private readonly ComboBox _cmbUserRole = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 190 };

        public AdminForm(IDataRepository repository, Administrator admin)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _admin = admin ?? throw new ArgumentNullException(nameof(admin));

            Text = $"MiniShopSystem — Administrator ({_admin.FullName})";
            AutoScaleMode = AutoScaleMode.Dpi;
            MinimumSize = new Size(1160, 780);
            Size = new Size(1240, 820);
            StartPosition = FormStartPosition.CenterScreen;
            Padding = new Padding(12);

            BuildUi();
            LoadGroups();
            RefreshProducts();
            RefreshUsers();
        }

        private void BuildUi()
        {
            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 3
            };
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));

            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 56F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 44F));

            // Row 0: Role header + Search/Filter bar
            var topPanel = new FlowLayoutPanel
            {
                AutoSize = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 8)
            };

            topPanel.Controls.Add(new Label
            {
                Text = _admin.ShowInformation(),
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 6)
            });

            var filterBar = new FlowLayoutPanel
            {
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false
            };

            filterBar.Controls.Add(new Label { Text = "Search:", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 5, 4, 0) });
            filterBar.Controls.Add(_txtSearch);

            filterBar.Controls.Add(new Label { Text = "Group:", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(10, 5, 4, 0) });
            filterBar.Controls.Add(_cmbFilterGroup);

            filterBar.Controls.Add(new Label { Text = "Max Price:", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(10, 5, 4, 0) });
            filterBar.Controls.Add(_txtMaxPrice);

            var btnSearch = new Button { Text = "Search / Filter", AutoSize = true, Padding = new Padding(6, 2, 6, 2), Margin = new Padding(10, 0, 4, 0) };
            btnSearch.Click += (_, _) => RefreshProducts();
            filterBar.Controls.Add(btnSearch);

            var btnReset = new Button { Text = "Reset", AutoSize = true, Padding = new Padding(6, 2, 6, 2) };
            btnReset.Click += (_, _) =>
            {
                _txtSearch.Clear();
                _txtMaxPrice.Clear();
                if (_cmbFilterGroup.Items.Count > 0) _cmbFilterGroup.SelectedIndex = 0;
                RefreshProducts();
            };
            filterBar.Controls.Add(btnReset);

            topPanel.Controls.Add(filterBar);
            mainLayout.Controls.Add(topPanel, 0, 0);
            mainLayout.SetColumnSpan(topPanel, 2);

            // Row 1 Col 0: Products Grid
            _gridProducts.SelectionChanged += GridProducts_SelectionChanged;
            _gridProducts.Margin = new Padding(0, 0, 10, 8);
            mainLayout.Controls.Add(_gridProducts, 0, 1);

            // Row 1 Col 1: Product & Warehouse CRUD
            var grpProd = new GroupBox
            {
                Text = "Product && Warehouse CRUD",
                Dock = DockStyle.Fill,
                Padding = new Padding(10, 16, 10, 10),
                Margin = new Padding(0, 0, 0, 8)
            };

            var prodTable = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                ColumnCount = 4,
                RowCount = 6,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink
            };
            prodTable.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            prodTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            prodTable.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            prodTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));

            for (int r = 0; r < 6; r++)
            {
                prodTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }

            prodTable.Controls.Add(new Label { Text = "ID:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
            prodTable.Controls.Add(_txtProdId, 1, 0);

            prodTable.Controls.Add(new Label { Text = "Name:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
            _txtProdName.Dock = DockStyle.Fill;
            prodTable.Controls.Add(_txtProdName, 1, 1);
            prodTable.SetColumnSpan(_txtProdName, 3);

            prodTable.Controls.Add(new Label { Text = "Group:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 2);
            _cmbProdGroup.Dock = DockStyle.Fill;
            prodTable.Controls.Add(_cmbProdGroup, 1, 2);
            prodTable.SetColumnSpan(_cmbProdGroup, 3);

            prodTable.Controls.Add(new Label { Text = "Price:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 3);
            _txtProdPrice.Dock = DockStyle.Fill;
            prodTable.Controls.Add(_txtProdPrice, 1, 3);

            prodTable.Controls.Add(new Label { Text = "Disc %:", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(8, 0, 4, 0) }, 2, 3);
            _txtProdDiscount.Dock = DockStyle.Fill;
            prodTable.Controls.Add(_txtProdDiscount, 3, 3);

            prodTable.Controls.Add(new Label { Text = "Stock:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 4);
            _txtProdStock.Dock = DockStyle.Fill;
            prodTable.Controls.Add(_txtProdStock, 1, 4);

            prodTable.Controls.Add(new Label { Text = "Shelf:", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(8, 0, 4, 0) }, 2, 4);
            _txtWarehouseLoc.Dock = DockStyle.Fill;
            prodTable.Controls.Add(_txtWarehouseLoc, 3, 4);

            var prodButtons = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Margin = new Padding(0, 10, 0, 6)
            };

            var btnAddProd = new Button { Text = "Add", AutoSize = true, Padding = new Padding(8, 3, 8, 3) };
            btnAddProd.Click += BtnAddProduct_Click;

            var btnEditProd = new Button { Text = "Update", AutoSize = true, Padding = new Padding(8, 3, 8, 3) };
            btnEditProd.Click += BtnUpdateProduct_Click;

            var btnDelProd = new Button { Text = "Delete", AutoSize = true, Padding = new Padding(8, 3, 8, 3) };
            btnDelProd.Click += BtnDeleteProduct_Click;

            var btnStock = new Button { Text = "Save Stock", AutoSize = true, Padding = new Padding(8, 3, 8, 3) };
            btnStock.Click += BtnSaveStock_Click;

            var btnClearProd = new Button { Text = "Clear", AutoSize = true, Padding = new Padding(8, 3, 8, 3) };
            btnClearProd.Click += (_, _) => ClearProductInputs();

            prodButtons.Controls.AddRange(new Control[] { btnAddProd, btnEditProd, btnDelProd, btnStock, btnClearProd });
            prodTable.Controls.Add(prodButtons, 0, 5);
            prodTable.SetColumnSpan(prodButtons, 4);

            grpProd.Controls.Add(prodTable);
            mainLayout.Controls.Add(grpProd, 1, 1);

            // Row 2 Col 0: Users Grid
            _gridUsers.Margin = new Padding(0, 0, 10, 0);
            mainLayout.Controls.Add(_gridUsers, 0, 2);

            // Row 2 Col 1: Users & Managers panel
            var grpUsers = new GroupBox
            {
                Text = "Users && Managers (Auto Login = First / Last)",
                Dock = DockStyle.Fill,
                Padding = new Padding(10, 16, 10, 10)
            };

            var userTable = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                ColumnCount = 2,
                RowCount = 4,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink
            };
            userTable.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            userTable.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            for (int r = 0; r < 4; r++)
            {
                userTable.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }

            userTable.Controls.Add(new Label { Text = "First Name:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
            _txtUserFirst.Dock = DockStyle.Fill;
            userTable.Controls.Add(_txtUserFirst, 1, 0);

            userTable.Controls.Add(new Label { Text = "Last Name:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
            _txtUserLast.Dock = DockStyle.Fill;
            userTable.Controls.Add(_txtUserLast, 1, 1);

            userTable.Controls.Add(new Label { Text = "Role:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 2);
            _cmbUserRole.Items.AddRange(new object[] { "User", "Manager" });
            _cmbUserRole.SelectedIndex = 0;
            _cmbUserRole.Dock = DockStyle.Fill;
            userTable.Controls.Add(_cmbUserRole, 1, 2);

            var userButtons = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Margin = new Padding(0, 10, 0, 6)
            };

            var btnCreateUser = new Button { Text = "Create Account", AutoSize = true, Padding = new Padding(8, 3, 8, 3) };
            btnCreateUser.Click += BtnCreateUser_Click;

            var btnDeleteUser = new Button { Text = "Delete Selected", AutoSize = true, Padding = new Padding(8, 3, 8, 3) };
            btnDeleteUser.Click += BtnDeleteUser_Click;

            userButtons.Controls.AddRange(new Control[] { btnCreateUser, btnDeleteUser });
            userTable.Controls.Add(userButtons, 0, 3);
            userTable.SetColumnSpan(userButtons, 2);

            grpUsers.Controls.Add(userTable);
            mainLayout.Controls.Add(grpUsers, 1, 2);

            Controls.Add(mainLayout);
        }

        private void LoadGroups()
        {
            var groups = _repository.GetAllProductGroups();

            _cmbProdGroup.DataSource = groups;
            _cmbProdGroup.DisplayMember = nameof(ProductGroupRecord.Name);
            _cmbProdGroup.ValueMember = nameof(ProductGroupRecord.Id);

            var filterItems = new List<ProductGroupRecord>
            {
                new(0, "All Groups", "All")
            };
            filterItems.AddRange(groups);

            _cmbFilterGroup.DataSource = filterItems;
            _cmbFilterGroup.DisplayMember = nameof(ProductGroupRecord.Name);
            _cmbFilterGroup.ValueMember = nameof(ProductGroupRecord.Id);
        }

        private void RefreshProducts()
        {
            try
            {
                int? groupId = (_cmbFilterGroup.SelectedValue is int gid && gid > 0) ? gid : null;
                decimal? maxPrice = null;

                if (!string.IsNullOrWhiteSpace(_txtMaxPrice.Text))
                {
                    if (!decimal.TryParse(_txtMaxPrice.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal parsedMax) || parsedMax < 0)
                    {
                        MessageBox.Show("Enter a valid non-negative maximum price filter.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    maxPrice = parsedMax;
                }

                _gridProducts.DataSource = _repository.GetProducts(_txtSearch.Text, groupId, maxPrice);

                if (_gridProducts.Columns[nameof(ProductRecord.BasePrice)] is DataGridViewColumn priceCol)
                    priceCol.DefaultCellStyle.Format = "0.00";
                if (_gridProducts.Columns[nameof(ProductRecord.DiscountPercent)] is DataGridViewColumn discCol)
                    discCol.DefaultCellStyle.Format = "0.##";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading products: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshUsers()
        {
            try
            {
                _gridUsers.DataSource = _repository.GetAllUsers();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading users: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GridProducts_SelectionChanged(object? sender, EventArgs e)
        {
            if (_gridProducts.CurrentRow?.DataBoundItem is not ProductRecord row) return;

            _txtProdId.Text = row.Id.ToString();
            _txtProdName.Text = row.Name;
            _cmbProdGroup.SelectedValue = row.GroupId;
            _txtProdPrice.Text = row.BasePrice.ToString("0.00", CultureInfo.InvariantCulture);
            _txtProdDiscount.Text = row.DiscountPercent.ToString("0.##", CultureInfo.InvariantCulture);
            _txtProdStock.Text = row.StockQuantity.ToString();
            _txtWarehouseLoc.Text = row.WarehouseLocation;
        }

        private bool TryReadProductInputs(out string name, out int groupId, out decimal price, out decimal discount, out int stock)
        {
            name = _txtProdName.Text.Trim();
            groupId = _cmbProdGroup.SelectedValue is int gid ? gid : 1;
            price = 0;
            discount = 0;
            stock = 0;

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Product name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(_txtProdPrice.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out price) || price < 0)
            {
                MessageBox.Show("Enter a valid non-negative product price.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(_txtProdDiscount.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out discount) || discount < 0 || discount > 90)
            {
                MessageBox.Show("Discount percentage must be between 0 and 90.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(_txtProdStock.Text.Trim(), out stock) || stock < 0)
            {
                MessageBox.Show("Stock quantity must be a non-negative whole number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void BtnAddProduct_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!TryReadProductInputs(out string name, out int groupId, out decimal price, out decimal discount, out int stock))
                    return;

                _repository.AddProduct(name, groupId, price, stock, discount);
                RefreshProducts();
                ClearProductInputs();
                MessageBox.Show("Product added to database.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to add product: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnUpdateProduct_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(_txtProdId.Text, out int id))
                {
                    MessageBox.Show("Select a product row first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!TryReadProductInputs(out string name, out int groupId, out decimal price, out decimal discount, out _))
                    return;

                if (_repository.UpdateProduct(id, name, groupId, price, discount))
                {
                    RefreshProducts();
                    MessageBox.Show("Product updated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to update product: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDeleteProduct_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(_txtProdId.Text, out int id))
                {
                    MessageBox.Show("Select a product row first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (_repository.DeleteProduct(id))
                {
                    RefreshProducts();
                    ClearProductInputs();
                    MessageBox.Show("Product deleted.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to delete product: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSaveStock_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(_txtProdId.Text, out int id))
                {
                    MessageBox.Show("Select a product row first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(_txtProdStock.Text.Trim(), out int qty) || qty < 0 || string.IsNullOrWhiteSpace(_txtWarehouseLoc.Text))
                {
                    MessageBox.Show("Enter a valid stock quantity (>= 0) and shelf location.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _repository.UpdateWarehouseStock(id, qty, _txtWarehouseLoc.Text.Trim());
                RefreshProducts();
                MessageBox.Show("Warehouse stock updated.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to update warehouse stock: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCreateUser_Click(object? sender, EventArgs e)
        {
            try
            {
                string first = _txtUserFirst.Text.Trim();
                string last = _txtUserLast.Text.Trim();

                if (string.IsNullOrWhiteSpace(first) || string.IsNullOrWhiteSpace(last))
                {
                    MessageBox.Show("Enter both first name and last name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string role = _cmbUserRole.SelectedItem?.ToString() ?? "User";
                _repository.RegisterUser(first, last, role, role == "Manager" ? 1 : null);
                _txtUserFirst.Clear();
                _txtUserLast.Clear();
                RefreshUsers();

                MessageBox.Show($"Created {role} ({first} {last}) with Login = '{first}' and Password = '{last}'.", "User Created", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not create user: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDeleteUser_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_gridUsers.CurrentRow?.DataBoundItem is not UserRecord row)
                {
                    MessageBox.Show("Select a user row to delete.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (row.Role == "Administrator")
                {
                    MessageBox.Show("Administrator accounts cannot be deleted here.", "Protected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (_repository.DeleteUser(row.Id))
                {
                    RefreshUsers();
                    MessageBox.Show("User account removed.", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not delete user: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearProductInputs()
        {
            _txtProdId.Clear();
            _txtProdName.Clear();
            _txtProdPrice.Clear();
            _txtProdDiscount.Text = "0";
            _txtProdStock.Text = "10";
            _txtWarehouseLoc.Text = "A1-01";
        }
    }
}