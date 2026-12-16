using System;
using System.Drawing;
using System.Windows.Forms;

namespace MiniShopSystem
{
    public partial class LoginForm : Form
    {
        private readonly IDataRepository _repository;

        private readonly TextBox _txtLogin = new() { Dock = DockStyle.Fill };
        private readonly TextBox _txtPassword = new() { Dock = DockStyle.Fill, UseSystemPasswordChar = true };
        private readonly Button _btnLogin = new() { Text = "Login", AutoSize = true, Padding = new Padding(8, 4, 8, 4) };
        private readonly Button _btnHint = new() { Text = "Fill Admin Demo", AutoSize = true, Padding = new Padding(8, 4, 8, 4) };

        private readonly TextBox _txtRegFirstName = new() { Dock = DockStyle.Fill };
        private readonly TextBox _txtRegLastName = new() { Dock = DockStyle.Fill };
        private readonly ComboBox _cmbRegRole = new() { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly ComboBox _cmbRegGroup = new() { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly Button _btnRegister = new() { Text = "Register (Auto Login)", AutoSize = true, Padding = new Padding(8, 4, 8, 4) };

        public LoginForm(IDataRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));

            Text = "MiniShopSystem — Login";
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Padding = new Padding(14);

            BuildUi();
            LoadGroupOptions();
        }

        private void BuildUi()
        {
            var root = new TableLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 1,
                RowCount = 2,
                Dock = DockStyle.Fill
            };

            // Sign In GroupBox
            var grpLogin = new GroupBox
            {
                Text = "Sign In",
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Padding = new Padding(12),
                Dock = DockStyle.Fill
            };

            var loginGrid = new TableLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 2,
                RowCount = 3
            };
            loginGrid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            loginGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 260));

            loginGrid.Controls.Add(new Label { Text = "Login Name (First Name):", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 6, 10, 6) }, 0, 0);
            loginGrid.Controls.Add(_txtLogin, 1, 0);

            loginGrid.Controls.Add(new Label { Text = "Password (Last Name):", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 6, 10, 6) }, 0, 1);
            loginGrid.Controls.Add(_txtPassword, 1, 1);

            var loginButtons = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.LeftToRight, Margin = new Padding(0, 8, 0, 0) };
            _btnLogin.Click += BtnLogin_Click;
            _btnHint.Click += (_, _) =>
            {
                _txtLogin.Text = "Admin";
                _txtPassword.Text = "Root";
            };
            loginButtons.Controls.Add(_btnLogin);
            loginButtons.Controls.Add(_btnHint);
            loginGrid.Controls.Add(loginButtons, 1, 2);

            grpLogin.Controls.Add(loginGrid);
            root.Controls.Add(grpLogin, 0, 0);

            // Register GroupBox
            var grpRegister = new GroupBox
            {
                Text = "Register Manager / User",
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Padding = new Padding(12),
                Margin = new Padding(0, 12, 0, 0),
                Dock = DockStyle.Fill
            };

            var regGrid = new TableLayoutPanel
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 4,
                RowCount = 4
            };
            regGrid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            regGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160));
            regGrid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            regGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 160));

            regGrid.Controls.Add(new Label { Text = "First Name:", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 6, 8, 6) }, 0, 0);
            regGrid.Controls.Add(_txtRegFirstName, 1, 0);

            regGrid.Controls.Add(new Label { Text = "Last Name:", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(12, 6, 8, 6) }, 2, 0);
            regGrid.Controls.Add(_txtRegLastName, 3, 0);

            regGrid.Controls.Add(new Label { Text = "Role:", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(0, 6, 8, 6) }, 0, 1);
            _cmbRegRole.Items.AddRange(new object[] { "User", "Manager" });
            _cmbRegRole.SelectedIndex = 0;
            regGrid.Controls.Add(_cmbRegRole, 1, 1);

            regGrid.Controls.Add(new Label { Text = "Group (Manager):", AutoSize = true, Anchor = AnchorStyles.Left, Margin = new Padding(12, 6, 8, 6) }, 2, 1);
            regGrid.Controls.Add(_cmbRegGroup, 3, 1);

            var lblRule = new Label
            {
                Text = "Rule: Login Name = First Name and Password = Last Name automatically.",
                AutoSize = true,
                Margin = new Padding(0, 8, 0, 8)
            };
            regGrid.Controls.Add(lblRule, 0, 2);
            regGrid.SetColumnSpan(lblRule, 4);

            _btnRegister.Click += BtnRegister_Click;
            regGrid.Controls.Add(_btnRegister, 0, 3);
            regGrid.SetColumnSpan(_btnRegister, 2);

            grpRegister.Controls.Add(regGrid);
            root.Controls.Add(grpRegister, 0, 1);

            Controls.Add(root);
            AcceptButton = _btnLogin;
        }

        private void LoadGroupOptions()
        {
            try
            {
                var groups = _repository.GetAllProductGroups();
                _cmbRegGroup.DataSource = groups;
                _cmbRegGroup.DisplayMember = nameof(ProductGroupRecord.Name);
                _cmbRegGroup.ValueMember = nameof(ProductGroupRecord.Id);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not load product groups: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnLogin_Click(object? sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_txtLogin.Text) || string.IsNullOrWhiteSpace(_txtPassword.Text))
                {
                    MessageBox.Show("Please enter both login name and password.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                User? authenticatedUser = _repository.AuthenticateUser(_txtLogin.Text, _txtPassword.Text);
                if (authenticatedUser == null)
                {
                    MessageBox.Show("Invalid credentials. Remember: Login = First Name, Password = Last Name.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                MessageBox.Show(authenticatedUser.ShowInformation(), "Authenticated", MessageBoxButtons.OK, MessageBoxIcon.Information);

                Hide();
                Form nextForm = authenticatedUser switch
                {
                    Administrator admin => new AdminForm(_repository, admin),
                    Manager manager => new ManagerForm(_repository, manager),
                    _ => new CustomerForm(_repository, authenticatedUser)
                };

                nextForm.FormClosed += (_, _) =>
                {
                    _txtPassword.Clear();
                    Show();
                };
                nextForm.Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Login error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnRegister_Click(object? sender, EventArgs e)
        {
            try
            {
                string first = _txtRegFirstName.Text.Trim();
                string last = _txtRegLastName.Text.Trim();

                if (string.IsNullOrWhiteSpace(first) || string.IsNullOrWhiteSpace(last))
                {
                    MessageBox.Show("First name and last name are required to generate login credentials.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string role = _cmbRegRole.SelectedItem?.ToString() ?? "User";
                int? groupId = role == "Manager" && _cmbRegGroup.SelectedValue is int gid ? gid : null;

                _repository.RegisterUser(first, last, role, groupId);

                _txtLogin.Text = first;
                _txtPassword.Text = last;
                _txtRegFirstName.Clear();
                _txtRegLastName.Clear();

                MessageBox.Show(
                    $"Registered {role}: {first} {last}\nAuto-generated Login: {first}\nAuto-generated Password: {last}",
                    "Registration Complete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Registration failed: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}