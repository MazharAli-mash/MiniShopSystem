using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace MiniShopSystem
{
    // Main Windows Forms UI built in code instead of the drag-and-drop designer
    public partial class Form1 : Form
    {
        private readonly Manager _manager = new Manager();

        private readonly TextBox _txtId = new TextBox();
        private readonly TextBox _txtName = new TextBox();
        private readonly TextBox _txtPrice = new TextBox();
        private readonly Button _btnAdd = new Button();
        private readonly Button _btnUpdate = new Button();
        private readonly Button _btnDelete = new Button();
        private readonly Button _btnRefresh = new Button();
        private readonly Button _btnClear = new Button();
        private readonly Button _btnStatus = new Button();
        private readonly DataGridView _grid = new DataGridView();

        public Form1()
        {
            AutoScaleMode = AutoScaleMode.Dpi;
            InitializeComponent();
            BuildLayout();
            RefreshGrid();
        }

        // Sets up labels, text boxes, buttons, and the product table programmatically
        private void BuildLayout()
        {
            Text = "MiniShopSystem";
            ClientSize = new Size(820, 470);
            StartPosition = FormStartPosition.CenterScreen;

            // FlowLayoutPanel keeps input controls spaced properly across DPI scaling
            var inputPanel = new FlowLayoutPanel
            {
                Location = new Point(16, 14),
                Size = new Size(788, 38),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoSize = false
            };

            var lblId = new Label
            {
                Text = "ID:",
                AutoSize = true,
                Margin = new Padding(0, 6, 4, 0)
            };
            _txtId.Size = new Size(65, 26);
            _txtId.Margin = new Padding(0, 3, 18, 0);

            var lblName = new Label
            {
                Text = "Name:",
                AutoSize = true,
                Margin = new Padding(0, 6, 6, 0)
            };
            _txtName.Size = new Size(210, 26);
            _txtName.Margin = new Padding(0, 3, 18, 0);

            var lblPrice = new Label
            {
                Text = "Price:",
                AutoSize = true,
                Margin = new Padding(0, 6, 6, 0)
            };
            _txtPrice.Size = new Size(100, 26);
            _txtPrice.Margin = new Padding(0, 3, 0, 0);

            inputPanel.Controls.AddRange(new Control[]
            {
                lblId, _txtId,
                lblName, _txtName,
                lblPrice, _txtPrice
            });

            // Row of action buttons for inventory management
            var buttonPanel = new FlowLayoutPanel
            {
                Location = new Point(16, 56),
                Size = new Size(788, 42),
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                AutoSize = false
            };

            _btnAdd.Text = "Add";
            _btnAdd.Size = new Size(95, 32);
            _btnAdd.Margin = new Padding(0, 2, 10, 0);
            _btnAdd.Click += BtnAdd_Click;

            _btnUpdate.Text = "Update";
            _btnUpdate.Size = new Size(95, 32);
            _btnUpdate.Margin = new Padding(0, 2, 10, 0);
            _btnUpdate.Click += BtnUpdate_Click;

            _btnDelete.Text = "Delete";
            _btnDelete.Size = new Size(95, 32);
            _btnDelete.Margin = new Padding(0, 2, 10, 0);
            _btnDelete.Click += BtnDelete_Click;

            _btnRefresh.Text = "Refresh";
            _btnRefresh.Size = new Size(95, 32);
            _btnRefresh.Margin = new Padding(0, 2, 10, 0);
            _btnRefresh.Click += BtnRefresh_Click;

            _btnClear.Text = "Clear";
            _btnClear.Size = new Size(95, 32);
            _btnClear.Margin = new Padding(0, 2, 10, 0);
            _btnClear.Click += BtnClear_Click;

            _btnStatus.Text = "Manager Info";
            _btnStatus.Size = new Size(135, 32);
            _btnStatus.Margin = new Padding(0, 2, 0, 0);
            _btnStatus.Click += BtnStatus_Click;

            buttonPanel.Controls.AddRange(new Control[]
            {
                _btnAdd, _btnUpdate, _btnDelete, _btnRefresh, _btnClear, _btnStatus
            });

            _grid.Location = new Point(16, 106);
            _grid.Size = new Size(788, 344);
            _grid.ReadOnly = true;
            _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _grid.CellClick += Grid_CellClick;

            Controls.AddRange(new Control[]
            {
                inputPanel,
                buttonPanel,
                _grid
            });
        }

        // Accepts both dot and comma decimal separators when parsing price
        private static bool TryParsePrice(string rawText, out decimal price)
        {
            string normalized = rawText.Trim().Replace(',', '.');
            return decimal.TryParse(
                normalized,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out price);
        }

        private void ClearInputs()
        {
            _txtId.Clear();
            _txtName.Clear();
            _txtPrice.Clear();
        }

        // Reloads the DataGridView with the latest product list
        private void RefreshGrid()
        {
            _grid.DataSource = null;
            _grid.DataSource = _manager.ViewInventory();
        }

        // Fills the input boxes when a user clicks a product row in the table
        private void Grid_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || _grid.CurrentRow?.DataBoundItem is not Product selected)
            {
                return;
            }

            _txtId.Text = selected.Id.ToString();
            _txtName.Text = selected.Name;
            _txtPrice.Text = selected.Price.ToString(CultureInfo.InvariantCulture);
        }

        private void BtnAdd_Click(object? sender, EventArgs e)
        {
            string name = _txtName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name) || !TryParsePrice(_txtPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Enter a valid product name and non-negative price.");
                return;
            }

            _manager.AddInventoryItem(name, price);
            ClearInputs();
            RefreshGrid();
        }

        private void BtnUpdate_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(_txtId.Text, out int id))
            {
                MessageBox.Show("Enter a valid numeric ID to update.");
                return;
            }

            if (_manager.ShopInventory.GetProductById(id) == null)
            {
                MessageBox.Show("Product not found.");
                return;
            }

            string name = _txtName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name) || !TryParsePrice(_txtPrice.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Enter a valid name and non-negative price.");
                return;
            }

            bool updated = _manager.EditInventoryItem(id, name, price);
            MessageBox.Show(updated ? "Product updated." : "Could not update product.");
            if (updated)
            {
                ClearInputs();
            }
            RefreshGrid();
        }

        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(_txtId.Text, out int id))
            {
                MessageBox.Show("Enter a valid numeric ID to delete.");
                return;
            }

            bool deleted = _manager.RemoveInventoryItem(id);
            MessageBox.Show(deleted ? "Product deleted." : "Product not found.");
            if (deleted)
            {
                ClearInputs();
            }
            RefreshGrid();
        }

        private void BtnRefresh_Click(object? sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            ClearInputs();
        }

        // Calls the overridden ManageSystem method on Manager
        private void BtnStatus_Click(object? sender, EventArgs e)
        {
            MessageBox.Show(_manager.ManageSystem());
        }
    }
}