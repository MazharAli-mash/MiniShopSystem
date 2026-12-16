using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace MiniShopSystem
{
    /// <summary>
    /// Manager dialog form for managing product names, price adjustments, discounts,
    /// promotional offers, search/filtering, and polymorphic price previews.
    /// </summary>
    public partial class ManagerForm : Form
    {
        private readonly IDataRepository _repository;
        private readonly Manager _manager;

        private readonly DataGridView _grid = new()
        {
            ReadOnly = true,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            Dock = DockStyle.Fill
        };

        private readonly TextBox _txtSearch = new() { Width = 170 };
        private readonly ComboBox _cmbGroup = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 165 };
        private readonly TextBox _txtName = new() { Width = 210 };
        private readonly TextBox _txtPrice = new() { Width = 95 };
        private readonly TextBox _txtDiscount = new() { Width = 75 };
        private readonly TextBox _txtPromoExtra = new() { Text = "10", Width = 75 };

        public ManagerForm(IDataRepository repository, Manager manager)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _manager = manager ?? throw new ArgumentNullException(nameof(manager));

            Text = $"MiniShopSystem — Manager ({_manager.FullName})";
            AutoScaleMode = AutoScaleMode.Dpi;
            MinimumSize = new Size(1020, 620);
            Size = new Size(1080, 650);
            StartPosition = FormStartPosition.CenterScreen;
            Padding = new Padding(12);

            BuildUi();
            LoadGroups();
            RefreshProducts();
        }

        private void BuildUi()
        {
            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3
            };
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // Row 0: Role header + Search/Filter bar
            var topPanel = new FlowLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Margin = new Padding(0, 0, 0, 8)
            };

            topPanel.Controls.Add(new Label
            {
                Text = _manager.ShowInformation(),
                AutoSize = true,
                Margin = new Padding(0, 0, 0, 6)
            });

            var filterBar = new FlowLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false
            };

            filterBar.Controls.Add(new Label { Text = "Search Product:", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 5, 4, 0) });
            filterBar.Controls.Add(_txtSearch);

            filterBar.Controls.Add(new Label { Text = "Group:", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(12, 5, 4, 0) });
            filterBar.Controls.Add(_cmbGroup);

            var btnFilter = new Button { Text = "Filter", AutoSize = true, Padding = new Padding(8, 3, 8, 3), Margin = new Padding(12, 0, 0, 0) };
            btnFilter.Click += (_, _) => RefreshProducts();
            filterBar.Controls.Add(btnFilter);

            topPanel.Controls.Add(filterBar);
            mainLayout.Controls.Add(topPanel, 0, 0);

            // Row 1: Products Grid
            _grid.SelectionChanged += Grid_SelectionChanged;
            _grid.Margin = new Padding(0, 0, 0, 10);
            mainLayout.Controls.Add(_grid, 0, 1);

            // Row 2: Price Adjustment, Discounts & Offers
            var grpEdit = new GroupBox
            {
                Text = "Price Adjustment, Discounts && Offers",
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Padding = new Padding(12, 16, 12, 12),
                Dock = DockStyle.Fill
            };

            var editFlow = new FlowLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false
            };

            var fieldsRow = new FlowLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                Margin = new Padding(0, 0, 0, 10)
            };

            fieldsRow.Controls.Add(new Label { Text = "Product Name:", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 5, 4, 0) });
            fieldsRow.Controls.Add(_txtName);

            fieldsRow.Controls.Add(new Label { Text = "New Price:", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(12, 5, 4, 0) });
            fieldsRow.Controls.Add(_txtPrice);

            fieldsRow.Controls.Add(new Label { Text = "Discount %:", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(12, 5, 4, 0) });
            fieldsRow.Controls.Add(_txtDiscount);

            fieldsRow.Controls.Add(new Label { Text = "Extra Offer %:", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(12, 5, 4, 0) });
            fieldsRow.Controls.Add(_txtPromoExtra);

            var buttonsRow = new FlowLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true
            };

            var btnSaveChanges = new Button { Text = "Apply Price && Discount", AutoSize = true, Padding = new Padding(10, 4, 10, 4), Margin = new Padding(0, 0, 8, 0) };
            btnSaveChanges.Click += BtnSaveChanges_Click;

            var btnOfferPreview = new Button { Text = "Calculate Promo Offer", AutoSize = true, Padding = new Padding(10, 4, 10, 4), Margin = new Padding(0, 0, 8, 0) };
            btnOfferPreview.Click += BtnOfferPreview_Click;

            var btnInfo = new Button { Text = "Show Product Info", AutoSize = true, Padding = new Padding(10, 4, 10, 4) };
            btnInfo.Click += BtnInfo_Click;

            buttonsRow.Controls.AddRange(new Control[] { btnSaveChanges, btnOfferPreview, btnInfo });

            editFlow.Controls.Add(fieldsRow);
            editFlow.Controls.Add(buttonsRow);
            grpEdit.Controls.Add(editFlow);
            mainLayout.Controls.Add(grpEdit, 0, 2);

            Controls.Add(mainLayout);
        }

        private void LoadGroups()
        {
            var items = new List<ProductGroupRecord> { new(0, "All Groups", "All") };
            items.AddRange(_repository.GetAllProductGroups());
            _cmbGroup.DataSource = items;
            _cmbGroup.DisplayMember = nameof(ProductGroupRecord.Name);
            _cmbGroup.ValueMember = nameof(ProductGroupRecord.Id);

            if (_manager.AssignedGroupId.HasValue)
            {
                _cmbGroup.SelectedValue = _manager.AssignedGroupId.Value;
            }
        }

        private void RefreshProducts()
        {
            try
            {
                int? groupId = (_cmbGroup.SelectedValue is int gid && gid > 0) ? gid : null;
                _grid.DataSource = _repository.GetProducts(_txtSearch.Text, groupId, null);

                if (_grid.Columns[nameof(ProductRecord.BasePrice)] is DataGridViewColumn priceCol)
                    priceCol.DefaultCellStyle.Format = "0.00";
                if (_grid.Columns[nameof(ProductRecord.DiscountPercent)] is DataGridViewColumn discCol)
                    discCol.DefaultCellStyle.Format = "0.##";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading products: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Grid_SelectionChanged(object? sender, EventArgs e)
        {
            if (_grid.CurrentRow?.DataBoundItem is not ProductRecord row) return;
            _txtName.Text = row.Name;
            _txtPrice.Text = row.BasePrice.ToString("0.00", CultureInfo.InvariantCulture);
            _txtDiscount.Text = row.DiscountPercent.ToString("0.##", CultureInfo.InvariantCulture);
        }

        private void BtnSaveChanges_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_grid.CurrentRow?.DataBoundItem is not ProductRecord row)
                {
                    MessageBox.Show("Select a product first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string newName = _txtName.Text.Trim();
                if (string.IsNullOrWhiteSpace(newName))
                {
                    MessageBox.Show("Product name cannot be empty.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(_txtPrice.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal price) || price < 0)
                {
                    MessageBox.Show("Enter a valid non-negative price.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(_txtDiscount.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal discount) || discount < 0 || discount > 90)
                {
                    MessageBox.Show("Discount must be between 0% and 90%.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (_repository.UpdateProduct(row.Id, newName, row.GroupId, price, discount))
                {
                    RefreshProducts();
                    MessageBox.Show("Product pricing and offer updated.", "Updated", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to update product: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnOfferPreview_Click(object? sender, EventArgs e)
        {
            try
            {
                if (_grid.CurrentRow?.DataBoundItem is not ProductRecord row)
                {
                    MessageBox.Show("Select a product first.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(_txtPromoExtra.Text.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal extraPromo) || extraPromo < 0 || extraPromo > 50)
                {
                    MessageBox.Show("Extra offer percentage must be between 0% and 50%.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Product promo = new PromotionalProduct(
                    row.Id, row.Name, row.GroupId, row.GroupName, row.BasePrice, row.DiscountPercent, extraPromo);

                MessageBox.Show(
                    $"Polymorphic Offer Price (1 unit): {promo.CalculatePrice(1):C}\n{promo.ShowInformation()}",
                    "Special Offer Calculation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Offer calculation error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnInfo_Click(object? sender, EventArgs e)
        {
            if (_grid.CurrentRow?.DataBoundItem is not ProductRecord row) return;

            Product item = new Product(row.Id, row.Name, row.GroupId, row.GroupName, row.BasePrice, row.DiscountPercent);
            MessageBox.Show(item.ShowInformation(), "Product Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}