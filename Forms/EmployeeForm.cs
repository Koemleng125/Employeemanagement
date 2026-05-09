using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using EmployeeMNM.BLL;
using EmployeeMNM.Models;

namespace EmployeeMNM.Forms
{
    // ============================================================
    // Employee Management Form
    // FIX: Grid columns built manually (same fix as OtherForms).
    //      AutoSizeColumnsMode = None to prevent column hiding bugs.
    // ============================================================
    public class EmployeeForm : Form
    {
        // ── Services ──────────────────────────────────────────────
        private readonly EmployeeService _empService = new EmployeeService();
        private readonly DepartmentService _deptService = new DepartmentService();
        private readonly PositionService _posService = new PositionService();

        // ── Input controls ────────────────────────────────────────
        private TextBox txtName, txtPhone, txtAddress, txtSearch;
        private ComboBox cmbGender, cmbDepartment, cmbPosition;
        private DateTimePicker dtpHireDate;

        // ── Buttons ───────────────────────────────────────────────
        private Button btnAdd, btnUpdate, btnDelete, btnClear, btnSearch, btnRefresh;

        // ── Grid & status ─────────────────────────────────────────
        private DataGridView dgv;
        private Label lblTitle, lblStatus;

        // ── State ─────────────────────────────────────────────────
        private int _selectedEmployeeId = -1;
        private List<Employee> _currentList = new List<Employee>();

        public EmployeeForm()
        {
            BuildUI();
            LoadDropdowns();
            LoadEmployees();
        }

        // ============================================================
        // UI Construction
        // ============================================================
        private void BuildUI()
        {
            this.Text = "Employee Management";
            this.Size = new Size(1130, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(243, 244, 246);
            this.Font = new Font("Segoe UI", 9.5f);
            this.MinimumSize = new Size(1000, 620);

            // ── Header ────────────────────────────────────────────
            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 58,
                BackColor = Color.FromArgb(37, 99, 235)
            };
            lblTitle = new Label
            {
                Text = "Employee Management",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 15)
            };
            pnlHeader.Controls.Add(lblTitle);

            // ── Left input panel ──────────────────────────────────
            var pnlInput = new Panel
            {
                Location = new Point(12, 68),
                Size = new Size(355, 590),
                BackColor = Color.White
            };
            StylePanel(pnlInput);

            int y = 16;

            // Section header
            pnlInput.Controls.Add(SectionLabel("Employee Details", 15, y,
                Color.FromArgb(37, 99, 235))); y += 34;

            // Full Name
            pnlInput.Controls.Add(FieldLabel("Full Name *", 15, y)); y += 21;
            txtName = InputBox(pnlInput, 15, y, 323); y += 36;

            // Gender
            pnlInput.Controls.Add(FieldLabel("Gender *", 15, y)); y += 21;
            cmbGender = new ComboBox
            {
                Location = new Point(15, y),
                Size = new Size(323, 27),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5f)
            };
            cmbGender.Items.AddRange(new[] { "Male", "Female", "Other" });
            cmbGender.SelectedIndex = 0;
            pnlInput.Controls.Add(cmbGender); y += 36;

            // Phone
            pnlInput.Controls.Add(FieldLabel("Phone", 15, y)); y += 21;
            txtPhone = InputBox(pnlInput, 15, y, 323); y += 36;

            // Address
            pnlInput.Controls.Add(FieldLabel("Address", 15, y)); y += 21;
            txtAddress = new TextBox
            {
                Location = new Point(15, y),
                Size = new Size(323, 60),
                Multiline = true,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9.5f)
            };
            pnlInput.Controls.Add(txtAddress); y += 68;

            // Department
            pnlInput.Controls.Add(FieldLabel("Department *", 15, y)); y += 21;
            cmbDepartment = new ComboBox
            {
                Location = new Point(15, y),
                Size = new Size(323, 27),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5f)
            };
            pnlInput.Controls.Add(cmbDepartment); y += 36;

            // Position
            pnlInput.Controls.Add(FieldLabel("Position *", 15, y)); y += 21;
            cmbPosition = new ComboBox
            {
                Location = new Point(15, y),
                Size = new Size(323, 27),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5f)
            };
            pnlInput.Controls.Add(cmbPosition); y += 36;

            // Hire Date
            pnlInput.Controls.Add(FieldLabel("Hire Date *", 15, y)); y += 21;
            dtpHireDate = new DateTimePicker
            {
                Location = new Point(15, y),
                Size = new Size(323, 27),
                Format = DateTimePickerFormat.Short,
                Font = new Font("Segoe UI", 9.5f)
            };
            pnlInput.Controls.Add(dtpHireDate); y += 44;

            // ── Action buttons ────────────────────────────────────
            btnAdd = MkBtn("Add", Color.FromArgb(37, 99, 235));
            btnUpdate = MkBtn("Update", Color.FromArgb(5, 150, 105));
            btnDelete = MkBtn("Delete", Color.FromArgb(220, 38, 38));
            btnClear = MkBtn("Clear", Color.FromArgb(107, 114, 128));

            int bx = 15;
            foreach (var b in new[] { btnAdd, btnUpdate, btnDelete, btnClear })
            {
                b.Location = new Point(bx, y);
                b.Size = new Size(74, 38);
                pnlInput.Controls.Add(b);
                bx += 80;
            }

            btnAdd.Click += (s, e) => DoAdd();
            btnUpdate.Click += (s, e) => DoUpdate();
            btnDelete.Click += (s, e) => DoDelete();
            btnClear.Click += (s, e) => ClearForm();

            // ── Right panel (search bar + grid) ───────────────────
            var pnlRight = new Panel
            {
                Location = new Point(380, 68),
                Size = new Size(730, 590),
                BackColor = Color.White
            };
            StylePanel(pnlRight);

            // Search bar
            var pnlSearch = new Panel
            {
                Location = new Point(10, 10),
                Size = new Size(708, 42),
                BackColor = Color.Transparent
            };

            txtSearch = new TextBox
            {
                Location = new Point(0, 6),
                Size = new Size(530, 30),
                Font = new Font("Segoe UI", 10f),
                BorderStyle = BorderStyle.FixedSingle,
            };

            btnSearch = MkBtn("Search", Color.FromArgb(37, 99, 235));
            btnRefresh = MkBtn("Refresh", Color.FromArgb(107, 114, 128));
            btnSearch.Location = new Point(538, 4);
            btnRefresh.Location = new Point(622, 4);
            btnSearch.Size = btnRefresh.Size = new Size(80, 34);

            pnlSearch.Controls.AddRange(new Control[] { txtSearch, btnSearch, btnRefresh });
            pnlRight.Controls.Add(pnlSearch);

            btnSearch.Click += (s, e) => SearchEmployees();
            btnRefresh.Click += (s, e) => LoadEmployees();
            txtSearch.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) SearchEmployees(); };

            // DataGridView
            dgv = new DataGridView
            {
                Location = new Point(10, 60),
                Size = new Size(750, 520),
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AllowUserToAddRows = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                // KEY FIX: must be None when building columns manually
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
                Font = new Font("Segoe UI", 9f)
            };
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(37, 99, 235);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 32;
            dgv.RowTemplate.Height = 26;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251);
            dgv.CellClick += DgvEmployees_CellClick;
            pnlRight.Controls.Add(dgv);

            // ── Status bar ────────────────────────────────────────
            lblStatus = new Label
            {
                Location = new Point(12, 672),
                AutoSize = true,
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 8.5f)
            };

            this.Controls.AddRange(new Control[] { pnlHeader, pnlInput, pnlRight, lblStatus });
        }

        // ============================================================
        // Data Operations
        // ============================================================

        private void LoadDropdowns()
        {
            try
            {
                // Departments
                var depts = _deptService.GetAll();
                cmbDepartment.DataSource = depts;
                cmbDepartment.DisplayMember = "DepartmentName";
                cmbDepartment.ValueMember = "DepartmentID";

                // Positions
                var positions = _posService.GetAll();
                cmbPosition.DataSource = positions;
                cmbPosition.DisplayMember = "PositionName";
                cmbPosition.ValueMember = "PositionID";
            }
            catch (Exception ex) { SetStatus("Could not load dropdowns: " + ex.Message, false); }
        }

        private void LoadEmployees()
        {
            try
            {
                _currentList = _empService.GetAll();
                BindGrid(_currentList);
                SetStatus($"  {_currentList.Count} employee(s) loaded.", true);
            }
            catch (Exception ex) { SetStatus("  " + ex.Message, false); }
        }

        private void SearchEmployees()
        {
            try
            {
                var results = _empService.Search(txtSearch.Text.Trim());
                BindGrid(results);
                SetStatus($"  {results.Count} result(s) found for \"{txtSearch.Text.Trim()}\".", true);
            }
            catch (Exception ex) { SetStatus("  " + ex.Message, false); }
        }

        /// <summary>
        /// Rebuilds the DataGridView columns and rows from scratch every time.
        /// This is the reliable approach — no DataSource binding, no AutoSize conflicts.
        /// </summary>
        private void BindGrid(List<Employee> list)
        {
            dgv.DataSource = null;
            dgv.Columns.Clear();

            // Define columns explicitly
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "EmployeeID", HeaderText = "ID", Width = 45 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Name", HeaderText = "Full Name", Width = 155 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Gender", HeaderText = "Gender", Width = 70 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Phone", HeaderText = "Phone", Width = 110 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "DepartmentName", HeaderText = "Department", Width = 130 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "PositionName", HeaderText = "Position", Width = 130 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "HireDate", HeaderText = "Hire Date", Width = 90 });

            dgv.Columns["EmployeeID"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
            dgv.Columns["Gender"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;
            dgv.Columns["HireDate"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            // Populate rows
            dgv.Rows.Clear();
            foreach (var emp in list)
            {
                dgv.Rows.Add(
                    emp.EmployeeID,
                    emp.Name,
                    emp.Gender,
                    emp.Phone,
                    emp.DepartmentName,
                    emp.PositionName,
                    emp.HireDate.ToString("MM/dd/yyyy")
                );
            }
        }

        // ============================================================
        // Grid click → populate input form
        // ============================================================
        private void DgvEmployees_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgv.Rows[e.RowIndex];
            _selectedEmployeeId = Convert.ToInt32(row.Cells["EmployeeID"].Value);

            // Find the full employee object from the cached list
            var emp = _currentList.Find(x => x.EmployeeID == _selectedEmployeeId);
            if (emp == null) return;

            txtName.Text = emp.Name;
            txtPhone.Text = emp.Phone ?? "";
            txtAddress.Text = emp.Address ?? "";
            dtpHireDate.Value = emp.HireDate;

            // Set gender combo
            for (int i = 0; i < cmbGender.Items.Count; i++)
                if (cmbGender.Items[i].ToString() == emp.Gender)
                { cmbGender.SelectedIndex = i; break; }

            // Set department & position combos by value
            if (emp.DepartmentID > 0)
                cmbDepartment.SelectedValue = emp.DepartmentID;
            if (emp.PositionID > 0)
                cmbPosition.SelectedValue = emp.PositionID;
        }

        // ============================================================
        // CRUD
        // ============================================================
        private void DoAdd()
        {
            if (!ValidateInputs()) return;
            try
            {
                _empService.Add(
                    txtName.Text.Trim(),
                    cmbGender.Text,
                    txtPhone.Text.Trim(),
                    txtAddress.Text.Trim(),
                    (int)cmbDepartment.SelectedValue,
                    (int)cmbPosition.SelectedValue,
                    dtpHireDate.Value);
                SetStatus("  Employee added successfully.", true);
                LoadEmployees();
                ClearForm();
            }
            catch (Exception ex) { SetStatus("  " + ex.Message, false); }
        }

        private void DoUpdate()
        {
            if (_selectedEmployeeId < 0)
            { SetStatus("  Please select an employee to update.", false); return; }
            if (!ValidateInputs()) return;
            try
            {
                _empService.Update(
                    _selectedEmployeeId,
                    txtName.Text.Trim(),
                    cmbGender.Text,
                    txtPhone.Text.Trim(),
                    txtAddress.Text.Trim(),
                    (int)cmbDepartment.SelectedValue,
                    (int)cmbPosition.SelectedValue,
                    dtpHireDate.Value);
                SetStatus("  Employee updated successfully.", true);
                LoadEmployees();
                ClearForm();
            }
            catch (Exception ex) { SetStatus("  " + ex.Message, false); }
        }

        private void DoDelete()
        {
            if (_selectedEmployeeId < 0)
            { SetStatus("  Please select an employee to delete.", false); return; }

            var emp = _currentList.Find(x => x.EmployeeID == _selectedEmployeeId);
            string name = emp?.Name ?? "this employee";

            if (MessageBox.Show($"Delete employee \"{name}\"?", "Confirm Delete",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                _empService.Delete(_selectedEmployeeId);
                SetStatus($"  Employee \"{name}\" deleted.", true);
                LoadEmployees();
                ClearForm();
            }
            catch (Exception ex) { SetStatus("  " + ex.Message, false); }
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            { SetStatus("  Full name is required.", false); txtName.Focus(); return false; }
            if (cmbDepartment.SelectedValue == null)
            { SetStatus("  Please select a department.", false); return false; }
            if (cmbPosition.SelectedValue == null)
            { SetStatus("  Please select a position.", false); return false; }
            return true;
        }

        private void ClearForm()
        {
            _selectedEmployeeId = -1;
            txtName.Clear();
            txtPhone.Clear();
            txtAddress.Clear();
            txtSearch.Clear();
            cmbGender.SelectedIndex = 0;
            if (cmbDepartment.Items.Count > 0) cmbDepartment.SelectedIndex = 0;
            if (cmbPosition.Items.Count > 0) cmbPosition.SelectedIndex = 0;
            dtpHireDate.Value = DateTime.Today;
            dgv.ClearSelection();
        }

        // ============================================================
        // UI Helpers
        // ============================================================
        private Label SectionLabel(string text, int x, int y, Color color)
            => new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = color
            };

        private Label FieldLabel(string text, int x, int y)
            => new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 65, 81)
            };

        private TextBox InputBox(Panel parent, int x, int y, int width)
        {
            var tb = new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(width, 27),
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9.5f)
            };
            parent.Controls.Add(tb);
            return tb;
        }

        private Button MkBtn(string text, Color color)
        {
            var b = new Button
            {
                Text = text,
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private void StylePanel(Panel p)
        {
            p.Paint += (s, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(209, 213, 219), 1))
                    e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
            };
        }

        private void SetStatus(string msg, bool ok)
        {
            lblStatus.ForeColor = ok ? Color.FromArgb(5, 150, 105) : Color.FromArgb(220, 38, 38);
            lblStatus.Text = msg;
        }
    }
}
