using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace MiniShopSystem
{
    /// <summary>
    /// Customer (User) dialog form for browsing/filtering products, inspecting polymorphic
    /// pricing/info, and managing a shopping cart persisted in SQLite.
    /// </summary>
    public partial class CustomerForm : Form
    {
        private readonly IDataRepository _repository;
        private readonly User _customer;

        private readonly DataGridView _gridCatalog = new()
        {
            ReadOnly = true,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            Dock = DockStyle.Fill
        };

        private readonly DataGridView _gridCart = new()
        {
            ReadOnly = true,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            Dock = DockStyle.Fill
        };

        private readonly TextBox _txtSearch = new() { Width = 175 };
        private readonly ComboBox _cmbGroup = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 165 };
        private readonly NumericUpDown _numQty = new() { Minimum = 1, Maximum = 100, Value = 1, Width = 70 };
        private readonly Label _lblTotal = new() { Text = "Cart Total: €0.00", AutoSize = true, Anchor = AnchorStyles.Left };

        public CustomerForm(IDataRepository repository, User customer)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _customer = customer ?? throw new ArgumentNullException(nameof(customer));

            Text = $"MiniShopSystem — Customer ({_customer.FullName})";
            AutoScaleMode = AutoScaleMode.Dpi;
            MinimumSize = new Size(1060, 720);
            Size = new Size(1160, 760);
            StartPosition = FormStartPosition.CenterScreen;
            Padding = new Padding(12);

            BuildUi();
            LoadGroups();
            RefreshCatalog();
            RefreshCart();
        }

        private void BuildUi()
        {
            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 6
            };

            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // Row 0: Role info
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // Row 1: Search & Filter
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 52F));  // Row 2: Catalog grid
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // Row 3: Quantity & Catalog actions
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 48F));  // Row 4: Cart label & Cart grid
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));      // Row 5: Cart total & Cart actions

            // Row 0: Role summary
            mainLayout.Controls.Add(new Label
            {
                Text = _customer.ShowInformation(),
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 6)
            }, 0, 0);

            // Row 1: Search & Filter bar
            var filterBar = new FlowLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Margin = new Padding(0, 0, 0, 8)
            };

            filterBar.Controls.Add(new Label { Text = "Search:", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 5, 4, 0) });
            filterBar.Controls.Add(_txtSearch);

            filterBar.Controls.Add(new Label { Text = "Group:", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(12, 5, 4, 0) });
            filterBar.Controls.Add(_cmbGroup);

            var btnFilter = new Button { Text = "Search / Filter", AutoSize = true, Padding = new Padding(8, 3, 8, 3), Margin = new Padding(12, 0, 0, 0) };
            btnFilter.Click += (_, _) => RefreshCatalog();
            filterBar.Controls.Add(btnFilter);

            mainLayout.Controls.Add(filterBar, 0, 1);

            // Row 2: Catalog Grid
            _gridCatalog.Margin = new Padding(0, 0, 0, 8);
            mainLayout.Controls.Add(_gridCatalog, 0, 2);

            // Row 3: Quantity + Add to Cart + Product Details
            var catalogActions = new FlowLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                Margin = new Padding(0, 0, 0, 10)
            };

            catalogActions.Controls.Add(new Label { Text = "Quantity:", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 5, 4, 0) });
            catalogActions.Controls.Add(_numQty);

            var btnAddCart = new Button { Text = "Add to Cart", AutoSize = true, Padding = new Padding(10, 3, 10, 3), Margin = new Padding(12, 0, 8, 0) };
            btnAddCart.Click += BtnAddCart_Click;
            catalogActions.Controls.Add(btnAddCart);

            var btnDetails = new Button { Text = "Product Details", AutoSize = true, Padding = new Padding(10, 3, 10, 3) };
            btnDetails.Click += BtnDetails_Click;
            catalogActions.Controls.Add(btnDetails);

            mainLayout.Controls.Add(catalogActions, 0, 3);

            // Row 4: Shopping Cart label + grid
            var cartSection = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = new Padding(0, 0, 0, 8)
            };
            cartSection.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            cartSection.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            cartSection.Controls.Add(new Label
            {
                Text = "My Shopping Cart",
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 4)
            }, 0, 0);

            cartSection.Controls.Add(_gridCart, 0, 1);
            mainLayout.Controls.Add(cartSection, 0, 4);

            // Row 5: Cart Total + Cart buttons
            var cartFooter = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                AutoSize = true
            };
            cartFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            cartFooter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));

            cartFooter.Controls.Add(_lblTotal, 0, 0);

            var cartButtons = new FlowLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = true,
                Dock = DockStyle.Right
            };

            var btnCheckout = new Button { Text = "Clear / Checkout Cart", AutoSize = true, Padding = new Padding(10, 4, 10, 4), Margin = new Padding(8, 0, 0, 0) };
            btnCheckout.Click += BtnCheckout_Click;

            var btnRemoveItem = new Button { Text = "Remove Selected", AutoSize = true, Padding = new Padding(10, 4, 10, 4) };
            btnRemoveItem.Click += BtnRemoveItem_Click;

            cartButtons.Controls.Add(btnCheckout);
            cartButtons.Controls.Add(btnRemoveItem);
            cartFooter.Controls.Add(cartButtons, 1, 0);

            mainLayout.Controls.Add(cartFooter, 0, 5);

            Controls.Add(mainLayout);
        }

        private void LoadGroups()
        {
            var items = new List<ProductGroupRecord> { new(0, "All Groups", "All") };
            items.AddRange(_repository.GetAllProductGroups());
            _cmbGroup.DataSource = items;
            _cmbGroup.DisplayMember = nameof(ProductGroupRecord.Name);
            _cmbGroup.ValueMember = nameof(ProductGroupRecord.Id);
        }

        private void RefreshCatalog()
        {
            try
            {
                int? groupId = (_cmbGroup.SelectedValue is int gid && gid > 0) ? gid : null;
                _gridCatalog.DataSource = _repository.GetProducts(_txtSearch.Text, groupId, null);

                if (_gridCatalog.Columns[nameof(ProductRecord.BasePrice)] is DataGridViewColumn priceCol)
                    priceCol.DefaultCellStyle.Format = "0.00";
                if (_gridCatalog.Columns[nameof(ProductRecord.DiscountPercent)] is DataGridViewColumn discCol)
                    discCol.DefaultCellStyle.Format = "0.##";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load catalog: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshCart()
        {
            try
            {
                var cart = _repository.GetCartItems(_customer.Id);
                _gridCart.DataSource = cart;

                if (_gridCart.Columns[nameof(CartItemRecord.UnitPrice)] is DataGridViewColumn unitCol)
                    unitCol.DefaultCellStyle.Format = "0.00";
                if (_gridCart.Columns[nameof(CartItemRecord.DiscountPercent)] is DataGridViewColumn discCol)
                    discCol.DefaultCellStyle.Format = "0.##";

                decimal total = 0m;
                foreach (var item in cart)
                {
                    var p = new Product(item.ProductId, item.ProductName, 0, "", item.UnitPrice, item.DiscountPercent);
                    total += p.CalculatePrice(item.Quantity);
                }

                _lblTotal.Text = $"Cart Total: {total:C}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load cart: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAddCart_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_gridCatalog.CurrentRow?.DataBoundItem is not ProductRecord row)
                {
                    MessageBox.Show("Select a product to add to your cart.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int qty = (int)_numQty.Value;
                if (qty > row.StockQuantity)
                {
                    MessageBox.Show($"Only {row.StockQuantity} unit(s) available in warehouse stock.", "Stock Limit", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _repository.AddToCart(_customer.Id, row.Id, qty);
                RefreshCart();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not add item to cart: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDetails_Click(object? sender, EventArgs e)
        {
            if (_gridCatalog.CurrentRow?.DataBoundItem is not ProductRecord row) return;
            var product = new Product(row.Id, row.Name, row.GroupId, row.GroupName, row.BasePrice, row.DiscountPercent);
            MessageBox.Show(product.ShowInformation(), "Product Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnRemoveItem_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_gridCart.CurrentRow?.DataBoundItem is not CartItemRecord row) return;
                _repository.RemoveFromCart(row.CartItemId);
                RefreshCart();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not remove cart item: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCheckout_Click(object? sender, EventArgs e)
        {
            try
            {
                _repository.ClearCart(_customer.Id);
                RefreshCart();
                MessageBox.Show("Cart cleared / order placed.", "Checkout", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Checkout error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}