using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using EmployeeMNM.BLL;
using EmployeeMNM.Models;

namespace EmployeeMNM.Forms
{
    
    public class DepartmentForm : Form
    {
        private readonly DepartmentService _service = new DepartmentService();

        private DataGridView dgv;
        private TextBox txtName, txtDesc;
        private Button btnAdd, btnUpdate, btnDelete, btnClear;
        private Label lblStatus;
        private int _selectedId = -1;

        public DepartmentForm()
        {
            BuildUI();
            LoadData();
        }

        private void BuildUI()
        {
            this.Text = "Department Management";
            this.Size = new Size(760, 560);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 9.5f);

            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Color.FromArgb(37, 99, 235)
            };
            pnlHeader.Controls.Add(new Label
            {
                Text = "  Department Management",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 14)
            });

            // Input panel
            var pnlInput = new Panel
            {
                Location = new Point(15, 70),
                Size = new Size(320, 390),
                BackColor = Color.White
            };
            StylePanel(pnlInput);

            int y = 20;
            pnlInput.Controls.Add(new Label
            {
                Text = "Department Details",
                Location = new Point(15, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(37, 99, 235)
            }); y += 35;

            pnlInput.Controls.Add(FL("Department Name *", 15, y)); y += 22;
            txtName = new TextBox
            {
                Location = new Point(15, y),
                Size = new Size(288, 26),
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9.5f)
            };
            pnlInput.Controls.Add(txtName); y += 38;

            pnlInput.Controls.Add(FL("Description", 15, y)); y += 22;
            txtDesc = new TextBox
            {
                Location = new Point(15, y),
                Size = new Size(288, 80),
                Multiline = true,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9.5f)
            };
            pnlInput.Controls.Add(txtDesc); y += 92;

            btnAdd = MkBtn("Add", Color.FromArgb(37, 99, 235));
            btnUpdate = MkBtn("Update", Color.FromArgb(5, 150, 105));
            btnDelete = MkBtn("Delete", Color.FromArgb(220, 38, 38));
            btnClear = MkBtn("Clear", Color.FromArgb(107, 114, 128));
            int bx = 15;
            foreach (var b in new[] { btnAdd, btnUpdate, btnDelete, btnClear })
            { b.Location = new Point(bx, y); b.Size = new Size(64, 36); pnlInput.Controls.Add(b); bx += 70; }

            btnAdd.Click += (s, e) => DoAdd();
            btnUpdate.Click += (s, e) => DoUpdate();
            btnDelete.Click += (s, e) => DoDelete();
            btnClear.Click += (s, e) => ClearForm();

            // Grid panel
            var pnlGrid = new Panel
            {
                Location = new Point(350, 70),
                Size = new Size(395, 390),
                BackColor = Color.White
            };
            StylePanel(pnlGrid);
            dgv = MkGrid(pnlGrid, Color.FromArgb(37, 99, 235));

            lblStatus = new Label
            {
                Location = new Point(15, 475),
                AutoSize = true,
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 8.5f)
            };

            this.Controls.AddRange(new Control[] { pnlHeader, pnlInput, pnlGrid, lblStatus });
        }

        private void LoadData()
        {
            try
            {
                var list = _service.GetAll();

                // Rebuild columns manually every time — reliable and no binding glitches
                dgv.DataSource = null;
                dgv.Columns.Clear();
                dgv.Columns.Add(new DataGridViewTextBoxColumn
                { Name = "DepartmentID", HeaderText = "ID", Width = 50 });
                dgv.Columns.Add(new DataGridViewTextBoxColumn
                { Name = "DepartmentName", HeaderText = "Name", Width = 155 });
                dgv.Columns.Add(new DataGridViewTextBoxColumn
                { Name = "Description", HeaderText = "Description", Width = 170 });

                dgv.Columns["DepartmentID"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;

                dgv.Rows.Clear();
                foreach (var d in list)
                    dgv.Rows.Add(d.DepartmentID, d.DepartmentName, d.Description);

                SetStatus($"  {list.Count} department(s) loaded.", true);
            }
            catch (Exception ex) { SetStatus("  " + ex.Message, false); }
        }

        private void DoAdd()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            { SetStatus("  Department name is required.", false); return; }
            try
            {
                _service.Add(txtName.Text.Trim(), txtDesc.Text.Trim());
                SetStatus("  Department added.", true);
                LoadData(); ClearForm();
            }
            catch (Exception ex) { SetStatus("  " + ex.Message, false); }
        }

        private void DoUpdate()
        {
            if (_selectedId < 0) { SetStatus("  Select a department first.", false); return; }
            if (string.IsNullOrWhiteSpace(txtName.Text))
            { SetStatus("  Department name is required.", false); return; }
            try
            {
                _service.Update(_selectedId, txtName.Text.Trim(), txtDesc.Text.Trim());
                SetStatus("  Department updated.", true);
                LoadData(); ClearForm();
            }
            catch (Exception ex) { SetStatus("  " + ex.Message, false); }
        }

        private void DoDelete()
        {
            if (_selectedId < 0) { SetStatus("  Select a department first.", false); return; }
            if (MessageBox.Show("Delete this department?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                _service.Delete(_selectedId);
                SetStatus("  Department deleted.", true);
                LoadData(); ClearForm();
            }
            catch (Exception ex) { SetStatus("  " + ex.Message, false); }
        }

        private void DgvCellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgv.Rows[e.RowIndex];
            _selectedId = Convert.ToInt32(row.Cells["DepartmentID"].Value);
            txtName.Text = row.Cells["DepartmentName"].Value?.ToString() ?? "";
            txtDesc.Text = row.Cells["Description"].Value?.ToString() ?? "";
        }

        private void ClearForm()
        {
            _selectedId = -1;
            txtName.Clear(); txtDesc.Clear();
            dgv.ClearSelection();
        }

        private void SetStatus(string msg, bool ok)
        {
            lblStatus.ForeColor = ok ? Color.FromArgb(5, 150, 105) : Color.FromArgb(220, 38, 38);
            lblStatus.Text = msg;
        }

        // ── Helpers shared within form ────────────────────────────
        private Label FL(string t, int x, int y)
            => new Label
            {
                Text = t,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 65, 81)
            };

        private Button MkBtn(string t, Color c)
        {
            var b = new Button
            {
                Text = t,
                BackColor = c,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        /// <summary>
        /// Creates a DataGridView with manually-defined columns.
        /// KEY FIX: AutoSizeColumnsMode = None prevents the grid from
        /// overriding column widths we set manually.
        /// </summary>
        private DataGridView MkGrid(Panel parent, Color headerColor)
        {
            var g = new DataGridView
            {
                Location = new Point(8, 8),
                Size = new Size(parent.Width - 16, parent.Height - 16),
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AllowUserToAddRows = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                // IMPORTANT: must be None when setting column widths manually
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
                Font = new Font("Segoe UI", 9f)
            };
            g.ColumnHeadersDefaultCellStyle.BackColor = headerColor;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            g.ColumnHeadersHeight = 32;
            g.RowTemplate.Height = 26;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251);
            g.CellClick += DgvCellClick;
            parent.Controls.Add(g);
            return g;
        }

        private void StylePanel(Panel p)
        {
            p.Paint += (s, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(209, 213, 219), 1))
                    e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
            };
        }
    }

    // ============================================================
    // Position Management Form
    // ============================================================
    public class PositionForm : Form
    {
        private readonly PositionService _service = new PositionService();

        private DataGridView dgv;
        private TextBox txtName, txtSalary;
        private Button btnAdd, btnUpdate, btnDelete, btnClear;
        private Label lblStatus;
        private int _selectedId = -1;

        public PositionForm()
        {
            BuildUI();
            LoadData();
        }

        private void BuildUI()
        {
            this.Text = "Position Management";
            this.Size = new Size(760, 520);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 9.5f);

            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Color.FromArgb(124, 58, 237)
            };
            pnlHeader.Controls.Add(new Label
            {
                Text = "  Position Management",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 14)
            });

            var pnlInput = new Panel
            {
                Location = new Point(15, 70),
                Size = new Size(320, 330),
                BackColor = Color.White
            };
            StylePanel(pnlInput);

            int y = 20;
            pnlInput.Controls.Add(new Label
            {
                Text = "Position Details",
                Location = new Point(15, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(124, 58, 237)
            }); y += 35;

            pnlInput.Controls.Add(FL("Position Name *", 15, y)); y += 22;
            txtName = new TextBox
            {
                Location = new Point(15, y),
                Size = new Size(288, 26),
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9.5f)
            };
            pnlInput.Controls.Add(txtName); y += 38;

            pnlInput.Controls.Add(FL("Base Salary ($) *", 15, y)); y += 22;
            txtSalary = new TextBox
            {
                Location = new Point(15, y),
                Size = new Size(288, 26),
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9.5f)
            };
            pnlInput.Controls.Add(txtSalary); y += 48;

            btnAdd = MkBtn("Add", Color.FromArgb(124, 58, 237));
            btnUpdate = MkBtn("Update", Color.FromArgb(5, 150, 105));
            btnDelete = MkBtn("Delete", Color.FromArgb(220, 38, 38));
            btnClear = MkBtn("Clear", Color.FromArgb(107, 114, 128));
            int bx = 15;
            foreach (var b in new[] { btnAdd, btnUpdate, btnDelete, btnClear })
            { b.Location = new Point(bx, y); b.Size = new Size(64, 36); pnlInput.Controls.Add(b); bx += 70; }

            btnAdd.Click += (s, e) => DoAdd();
            btnUpdate.Click += (s, e) => DoUpdate();
            btnDelete.Click += (s, e) => DoDelete();
            btnClear.Click += (s, e) => ClearForm();

            var pnlGrid = new Panel
            {
                Location = new Point(350, 70),
                Size = new Size(395, 330),
                BackColor = Color.White
            };
            StylePanel(pnlGrid);
            dgv = MkGrid(pnlGrid, Color.FromArgb(124, 58, 237));

            lblStatus = new Label
            {
                Location = new Point(15, 420),
                AutoSize = true,
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 8.5f)
            };

            this.Controls.AddRange(new Control[] { pnlHeader, pnlInput, pnlGrid, lblStatus });
        }

        private void LoadData()
        {
            try
            {
                var list = _service.GetAll();

                dgv.DataSource = null;
                dgv.Columns.Clear();
                dgv.Columns.Add(new DataGridViewTextBoxColumn
                { Name = "PositionID", HeaderText = "ID", Width = 50 });
                dgv.Columns.Add(new DataGridViewTextBoxColumn
                { Name = "PositionName", HeaderText = "Position", Width = 175 });
                dgv.Columns.Add(new DataGridViewTextBoxColumn
                { Name = "BaseSalary", HeaderText = "Base Salary ($)", Width = 120 });

                dgv.Columns["PositionID"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleCenter;
                dgv.Columns["BaseSalary"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;
                dgv.Columns["BaseSalary"].DefaultCellStyle.Format = "N2";

                dgv.Rows.Clear();
                foreach (var p in list)
                    dgv.Rows.Add(p.PositionID, p.PositionName, p.BaseSalary);

                SetStatus($"  {list.Count} position(s) loaded.", true);
            }
            catch (Exception ex) { SetStatus("  " + ex.Message, false); }
        }

        private void DoAdd()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            { SetStatus("  Position name is required.", false); return; }
            if (!decimal.TryParse(txtSalary.Text, out decimal sal))
            { SetStatus("  Enter a valid salary (numbers only).", false); return; }
            try
            {
                _service.Add(txtName.Text.Trim(), sal);
                SetStatus("  Position added.", true);
                LoadData(); ClearForm();
            }
            catch (Exception ex) { SetStatus("  " + ex.Message, false); }
        }

        private void DoUpdate()
        {
            if (_selectedId < 0) { SetStatus("  Select a position first.", false); return; }
            if (!decimal.TryParse(txtSalary.Text, out decimal sal))
            { SetStatus("  Enter a valid salary.", false); return; }
            try
            {
                _service.Update(_selectedId, txtName.Text.Trim(), sal);
                SetStatus("  Position updated.", true);
                LoadData(); ClearForm();
            }
            catch (Exception ex) { SetStatus("  " + ex.Message, false); }
        }

        private void DoDelete()
        {
            if (_selectedId < 0) { SetStatus("  Select a position first.", false); return; }
            if (MessageBox.Show("Delete this position?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                _service.Delete(_selectedId);
                SetStatus("  Position deleted.", true);
                LoadData(); ClearForm();
            }
            catch (Exception ex) { SetStatus("  " + ex.Message, false); }
        }

        private void DgvCellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgv.Rows[e.RowIndex];
            _selectedId = Convert.ToInt32(row.Cells["PositionID"].Value);
            txtName.Text = row.Cells["PositionName"].Value?.ToString() ?? "";
            txtSalary.Text = row.Cells["BaseSalary"].Value?.ToString() ?? "";
        }

        private void ClearForm()
        {
            _selectedId = -1;
            txtName.Clear(); txtSalary.Clear();
            dgv.ClearSelection();
        }

        private void SetStatus(string m, bool ok)
        {
            lblStatus.ForeColor = ok ? Color.FromArgb(5, 150, 105) : Color.FromArgb(220, 38, 38);
            lblStatus.Text = m;
        }

        private Label FL(string t, int x, int y)
            => new Label
            {
                Text = t,
                Location = new Point(x, y),
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(55, 65, 81)
            };

        private Button MkBtn(string t, Color c)
        {
            var b = new Button
            {
                Text = t,
                BackColor = c,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private DataGridView MkGrid(Panel parent, Color headerColor)
        {
            var g = new DataGridView
            {
                Location = new Point(8, 8),
                Size = new Size(parent.Width - 16, parent.Height - 16),
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AllowUserToAddRows = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
                Font = new Font("Segoe UI", 9f)
            };
            g.ColumnHeadersDefaultCellStyle.BackColor = headerColor;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            g.ColumnHeadersHeight = 32;
            g.RowTemplate.Height = 26;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251);
            g.CellClick += DgvCellClick;
            parent.Controls.Add(g);
            return g;
        }

        private void StylePanel(Panel p)
        {
            p.Paint += (s, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(209, 213, 219), 1))
                    e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
            };
        }
    }

    // ============================================================
    // Salary Management Form
    // ============================================================
    public class SalaryForm : Form
    {
        private readonly SalaryService _salService = new SalaryService();
        private readonly EmployeeService _empService = new EmployeeService();

        private DataGridView dgv;
        private ComboBox cmbEmployee, cmbMonth, cmbYear;
        private TextBox txtBasic, txtBonus, txtDeduction, txtTotal;
        private Button btnAdd, btnUpdate, btnDelete, btnClear, btnCalc;
        private Label lblStatus;
        private int _selectedId = -1;

        public SalaryForm()
        {
            BuildUI();
            LoadEmployeeDropdown();
            LoadData();
        }

        private void BuildUI()
        {
            this.Text = "Salary Management";
            this.Size = new Size(1080, 660);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 9.5f);

            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Color.FromArgb(5, 150, 105)
            };
            pnlHeader.Controls.Add(new Label
            {
                Text = "  Salary Management",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 14)
            });

            var pnlInput = new Panel
            {
                Location = new Point(15, 70),
                Size = new Size(375, 510),
                BackColor = Color.White
            };
            StylePanel(pnlInput);

            int y = 20;
            pnlInput.Controls.Add(SL("Salary Details", 15, y, true,
                Color.FromArgb(5, 150, 105))); y += 35;

            pnlInput.Controls.Add(SL("Employee *", 15, y)); y += 22;
            cmbEmployee = new ComboBox
            {
                Location = new Point(15, y),
                Size = new Size(343, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5f)
            };
            pnlInput.Controls.Add(cmbEmployee); y += 38;

            pnlInput.Controls.Add(SL("Month / Year *", 15, y)); y += 22;
            cmbMonth = new ComboBox
            {
                Location = new Point(15, y),
                Size = new Size(165, 26),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbYear = new ComboBox
            {
                Location = new Point(188, y),
                Size = new Size(170, 26),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            for (int m = 1; m <= 12; m++) cmbMonth.Items.Add(m);
            for (int yr = DateTime.Now.Year; yr >= 2020; yr--) cmbYear.Items.Add(yr);
            cmbMonth.SelectedItem = DateTime.Now.Month;
            cmbYear.SelectedItem = DateTime.Now.Year;
            pnlInput.Controls.Add(cmbMonth);
            pnlInput.Controls.Add(cmbYear); y += 38;

            pnlInput.Controls.Add(SL("Basic Salary ($) *", 15, y)); y += 22;
            txtBasic = STB(pnlInput, 15, y); y += 38;

            pnlInput.Controls.Add(SL("Bonus ($)", 15, y)); y += 22;
            txtBonus = STB(pnlInput, 15, y); y += 38;

            pnlInput.Controls.Add(SL("Deduction ($)", 15, y)); y += 22;
            txtDeduction = STB(pnlInput, 15, y); y += 44;

            btnCalc = new Button
            {
                Text = "Calculate Total",
                Location = new Point(15, y),
                Size = new Size(145, 34),
                BackColor = Color.FromArgb(245, 158, 11),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };
            btnCalc.FlatAppearance.BorderSize = 0;
            pnlInput.Controls.Add(btnCalc); y += 44;

            btnCalc.Click += (s, e) =>
            {
                decimal b = decimal.TryParse(txtBasic.Text, out decimal bv) ? bv : 0;
                decimal bon = decimal.TryParse(txtBonus.Text, out decimal bov) ? bov : 0;
                decimal ded = decimal.TryParse(txtDeduction.Text, out decimal dv) ? dv : 0;
                txtTotal.Text = (b + bon - ded).ToString("N2");
            };

            pnlInput.Controls.Add(SL("Total Salary (auto-computed)", 15, y)); y += 22;
            txtTotal = new TextBox
            {
                Location = new Point(15, y),
                Size = new Size(343, 30),
                BorderStyle = BorderStyle.FixedSingle,
                ReadOnly = true,
                BackColor = Color.FromArgb(236, 253, 245),
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = Color.FromArgb(5, 150, 105)
            };
            pnlInput.Controls.Add(txtTotal); y += 44;

            btnAdd = MkBtn("Add", Color.FromArgb(37, 99, 235));
            btnUpdate = MkBtn("Update", Color.FromArgb(5, 150, 105));
            btnDelete = MkBtn("Delete", Color.FromArgb(220, 38, 38));
            btnClear = MkBtn("Clear", Color.FromArgb(107, 114, 128));
            int bx = 15;
            foreach (var b in new[] { btnAdd, btnUpdate, btnDelete, btnClear })
            { b.Location = new Point(bx, y); b.Size = new Size(80, 36); pnlInput.Controls.Add(b); bx += 86; }

            btnAdd.Click += (s, e) => DoAdd();
            btnUpdate.Click += (s, e) => DoUpdate();
            btnDelete.Click += (s, e) => DoDelete();
            btnClear.Click += (s, e) => ClearForm();

            var pnlGrid = new Panel
            {
                Location = new Point(405, 70),
                Size = new Size(638, 510),
                BackColor = Color.White
            };
            StylePanel(pnlGrid);
            dgv = MkGrid(pnlGrid, Color.FromArgb(5, 150, 105));

            lblStatus = new Label
            {
                Location = new Point(15, 595),
                AutoSize = true,
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 8.5f)
            };

            this.Controls.AddRange(new Control[] { pnlHeader, pnlInput, pnlGrid, lblStatus });
        }

        private void LoadEmployeeDropdown()
        {
            try
            {
                var emps = _empService.GetAll();
                cmbEmployee.DataSource = emps;
                cmbEmployee.DisplayMember = "Name";
                cmbEmployee.ValueMember = "EmployeeID";
            }
            catch (Exception ex) { SetStatus("  " + ex.Message, false); }
        }

        private void LoadData()
        {
            try
            {
                var list = _salService.GetAll();

                dgv.DataSource = null;
                dgv.Columns.Clear();
                dgv.Columns.Add(new DataGridViewTextBoxColumn
                { Name = "SalaryID", HeaderText = "ID", Width = 45 });
                dgv.Columns.Add(new DataGridViewTextBoxColumn
                { Name = "EmpName", HeaderText = "Employee", Width = 145 });
                dgv.Columns.Add(new DataGridViewTextBoxColumn
                { Name = "BasicSalary", HeaderText = "Basic ($)", Width = 88 });
                dgv.Columns.Add(new DataGridViewTextBoxColumn
                { Name = "Bonus", HeaderText = "Bonus ($)", Width = 80 });
                dgv.Columns.Add(new DataGridViewTextBoxColumn
                { Name = "Deduction", HeaderText = "Deduct ($)", Width = 85 });
                dgv.Columns.Add(new DataGridViewTextBoxColumn
                { Name = "TotalSalary", HeaderText = "Total ($)", Width = 95 });
                dgv.Columns.Add(new DataGridViewTextBoxColumn
                { Name = "Month", HeaderText = "Mo.", Width = 44 });
                dgv.Columns.Add(new DataGridViewTextBoxColumn
                { Name = "Year", HeaderText = "Year", Width = 44 });

                // Number alignment
                foreach (var col in new[] { "SalaryID", "BasicSalary", "Bonus", "Deduction", "TotalSalary", "Month", "Year" })
                    dgv.Columns[col].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                foreach (var col in new[] { "BasicSalary", "Bonus", "Deduction", "TotalSalary" })
                    dgv.Columns[col].DefaultCellStyle.Format = "N2";

                dgv.Rows.Clear();
                foreach (var s in list)
                    dgv.Rows.Add(s.SalaryID, s.EmployeeName,
                                 s.BasicSalary, s.Bonus, s.Deduction,
                                 s.TotalSalary, s.Month, s.Year);

                // Green total
                dgv.CellFormatting += (sender, e) =>
                {
                    if (e.RowIndex >= 0 && dgv.Columns.Contains("TotalSalary") &&
                        e.ColumnIndex == dgv.Columns["TotalSalary"].Index)
                    {
                        e.CellStyle.ForeColor = Color.FromArgb(5, 150, 105);
                        e.CellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
                    }
                };

                SetStatus($"  {list.Count} salary record(s) loaded.", true);
            }
            catch (Exception ex) { SetStatus("  " + ex.Message, false); }
        }

        private void DoAdd()
        {
            if (cmbEmployee.SelectedValue == null)
            { SetStatus("  Select an employee.", false); return; }
            if (!decimal.TryParse(txtBasic.Text, out decimal basic))
            { SetStatus("  Enter a valid basic salary.", false); return; }
            decimal bonus = decimal.TryParse(txtBonus.Text, out decimal bv) ? bv : 0;
            decimal ded = decimal.TryParse(txtDeduction.Text, out decimal dv) ? dv : 0;
            try
            {
                _salService.Add((int)cmbEmployee.SelectedValue, basic, bonus, ded,
                    (int)cmbMonth.SelectedItem, (int)cmbYear.SelectedItem);
                SetStatus("  Salary record added.", true);
                LoadData(); ClearForm();
            }
            catch (Exception ex) { SetStatus("  " + ex.Message, false); }
        }

        private void DoUpdate()
        {
            if (_selectedId < 0) { SetStatus("  Select a salary record.", false); return; }
            if (!decimal.TryParse(txtBasic.Text, out decimal basic))
            { SetStatus("  Invalid basic salary.", false); return; }
            decimal bonus = decimal.TryParse(txtBonus.Text, out decimal bv) ? bv : 0;
            decimal ded = decimal.TryParse(txtDeduction.Text, out decimal dv) ? dv : 0;
            try
            {
                _salService.Update(_selectedId, basic, bonus, ded);
                SetStatus("  Salary updated.", true);
                LoadData(); ClearForm();
            }
            catch (Exception ex) { SetStatus("  " + ex.Message, false); }
        }

        private void DoDelete()
        {
            if (_selectedId < 0) { SetStatus("  Select a record.", false); return; }
            if (MessageBox.Show("Delete this salary record?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                _salService.Delete(_selectedId);
                SetStatus("  Deleted.", true);
                LoadData(); ClearForm();
            }
            catch (Exception ex) { SetStatus("  " + ex.Message, false); }
        }

        private void DgvCellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgv.Rows[e.RowIndex];
            _selectedId = Convert.ToInt32(row.Cells["SalaryID"].Value);
            txtBasic.Text = row.Cells["BasicSalary"].Value?.ToString() ?? "";
            txtBonus.Text = row.Cells["Bonus"].Value?.ToString() ?? "";
            txtDeduction.Text = row.Cells["Deduction"].Value?.ToString() ?? "";
            txtTotal.Text = row.Cells["TotalSalary"].Value?.ToString() ?? "";
        }

        private void ClearForm()
        {
            _selectedId = -1;
            txtBasic.Clear(); txtBonus.Clear();
            txtDeduction.Clear(); txtTotal.Clear();
            if (cmbEmployee.Items.Count > 0) cmbEmployee.SelectedIndex = 0;
            cmbMonth.SelectedItem = DateTime.Now.Month;
            cmbYear.SelectedItem = DateTime.Now.Year;
            dgv.ClearSelection();
        }

        private void SetStatus(string m, bool ok)
        {
            lblStatus.ForeColor = ok ? Color.FromArgb(5, 150, 105) : Color.FromArgb(220, 38, 38);
            lblStatus.Text = m;
        }

        private Label SL(string t, int x, int y, bool big = false, Color? col = null)
            => new Label
            {
                Text = t,
                Location = new Point(x, y),
                AutoSize = true,
                Font = big ? new Font("Segoe UI", 10f, FontStyle.Bold)
                           : new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = col ?? Color.FromArgb(55, 65, 81)
            };

        private TextBox STB(Panel p, int x, int y)
        {
            var tb = new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(343, 26),
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9.5f)
            };
            p.Controls.Add(tb);
            return tb;
        }

        private Button MkBtn(string t, Color c)
        {
            var b = new Button
            {
                Text = t,
                BackColor = c,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private DataGridView MkGrid(Panel parent, Color headerColor)
        {
            var g = new DataGridView
            {
                Location = new Point(8, 8),
                Size = new Size(parent.Width+30, parent.Height - 16),
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AllowUserToAddRows = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
                Font = new Font("Segoe UI", 9f)
            };
            g.ColumnHeadersDefaultCellStyle.BackColor = headerColor;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            g.ColumnHeadersHeight = 32;
            g.RowTemplate.Height = 26;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251);
            g.CellClick += DgvCellClick;
            parent.Controls.Add(g);
            return g;
        }

        private void StylePanel(Panel p)
        {
            p.Paint += (s, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(209, 213, 219), 1))
                    e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
            };
        }
    }

    // ============================================================
    // Attendance Management Form
    // ============================================================
    public class AttendanceForm : Form
    {
        private readonly AttendanceService _attService = new AttendanceService();
        private readonly EmployeeService _empService = new EmployeeService();

        private DataGridView dgv;
        private ComboBox cmbEmployee, cmbStatus;
        private DateTimePicker dtpDate, dtpFilter;
        private Button btnAdd, btnUpdate, btnDelete, btnClear, btnFilterDate, btnShowAll;
        private Label lblStatus;
        private int _selectedId = -1;

        public AttendanceForm()
        {
            BuildUI();
            LoadEmployeeDropdown();
            LoadData();
        }

        private void BuildUI()
        {
            this.Text = "Attendance Management";
            this.Size = new Size(1060, 660);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 9.5f);

            var pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 55,
                BackColor = Color.FromArgb(245, 158, 11)
            };
            pnlHeader.Controls.Add(new Label
            {
                Text = "  Attendance Management",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(20, 14)
            });

            var pnlInput = new Panel
            {
                Location = new Point(15, 70),
                Size = new Size(355, 510),
                BackColor = Color.White
            };
            StylePanel(pnlInput);

            int y = 20;
            pnlInput.Controls.Add(AL("Record Attendance", 15, y, true,
                Color.FromArgb(245, 158, 11))); y += 35;

            pnlInput.Controls.Add(AL("Employee *", 15, y)); y += 22;
            cmbEmployee = new ComboBox
            {
                Location = new Point(15, y),
                Size = new Size(323, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5f)
            };
            pnlInput.Controls.Add(cmbEmployee); y += 38;

            pnlInput.Controls.Add(AL("Date *", 15, y)); y += 22;
            dtpDate = new DateTimePicker
            {
                Location = new Point(15, y),
                Size = new Size(323, 26),
                Format = DateTimePickerFormat.Short,
                Font = new Font("Segoe UI", 9.5f)
            };
            pnlInput.Controls.Add(dtpDate); y += 38;

            pnlInput.Controls.Add(AL("Status *", 15, y)); y += 22;
            cmbStatus = new ComboBox
            {
                Location = new Point(15, y),
                Size = new Size(323, 26),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9.5f)
            };
            cmbStatus.Items.AddRange(new[] { "Present", "Absent", "Late" });
            cmbStatus.SelectedIndex = 0;
            pnlInput.Controls.Add(cmbStatus); y += 48;

            // Legend
            var legend = new Panel
            {
                Location = new Point(15, y),
                Size = new Size(323, 40),
                BackColor = Color.FromArgb(255, 251, 235)
            };
            legend.Paint += (s, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(253, 230, 138), 1))
                    e.Graphics.DrawRectangle(pen, 0, 0, legend.Width - 1, legend.Height - 1);
            };

            btnAdd = MkBtn("Add", Color.FromArgb(37, 99, 235));
            btnUpdate = MkBtn("Update", Color.FromArgb(5, 150, 105));
            btnDelete = MkBtn("Delete", Color.FromArgb(220, 38, 38));
            btnClear = MkBtn("Clear", Color.FromArgb(107, 114, 128));
            int bx = 15;
            foreach (var b in new[] { btnAdd, btnUpdate, btnDelete, btnClear })
            { b.Location = new Point(bx, y); b.Size = new Size(74, 36); pnlInput.Controls.Add(b); bx += 80; }

            btnAdd.Click += (s, e) => DoAdd();
            btnUpdate.Click += (s, e) => DoUpdate();
            btnDelete.Click += (s, e) => DoDelete();
            btnClear.Click += (s, e) => ClearForm();

            // Filter section
            y += 50;
            pnlInput.Controls.Add(AL("Filter records by date:", 15, y)); y += 22;
            dtpFilter = new DateTimePicker
            {
                Location = new Point(15, y),
                Size = new Size(195, 26),
                Format = DateTimePickerFormat.Short
            };
            pnlInput.Controls.Add(dtpFilter);

            btnFilterDate = MkBtn("Filter", Color.FromArgb(245, 158, 11));
            btnFilterDate.Location = new Point(218, y);
            btnFilterDate.Size = new Size(62, 28);
            pnlInput.Controls.Add(btnFilterDate);

            btnShowAll = MkBtn("All", Color.FromArgb(107, 114, 128));
            btnShowAll.Location = new Point(286, y);
            btnShowAll.Size = new Size(52, 28);
            pnlInput.Controls.Add(btnShowAll);

            btnFilterDate.Click += (s, e) =>
            {
                var result = _attService.GetByDate(dtpFilter.Value);
                BindGrid(result);
                SetStatus($"  {result.Count} record(s) for {dtpFilter.Value:MM/dd/yyyy}.", true);
            };
            btnShowAll.Click += (s, e) => LoadData();

            // Grid
            var pnlGrid = new Panel
            {
                Location = new Point(385, 70),
                Size = new Size(658, 510),
                BackColor = Color.White
            };
            StylePanel(pnlGrid);
            dgv = MkGrid(pnlGrid, Color.FromArgb(245, 158, 11));

            lblStatus = new Label
            {
                Location = new Point(15, 595),
                AutoSize = true,
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 8.5f)
            };

            this.Controls.AddRange(new Control[] { pnlHeader, pnlInput, pnlGrid, lblStatus });
        }

        private void LoadEmployeeDropdown()
        {
            try
            {
                var emps = _empService.GetAll();
                cmbEmployee.DataSource = emps;
                cmbEmployee.DisplayMember = "Name";
                cmbEmployee.ValueMember = "EmployeeID";
            }
            catch (Exception ex) { SetStatus("  " + ex.Message, false); }
        }

        private void LoadData()
        {
            try
            {
                var list = _attService.GetAll();
                BindGrid(list);
                SetStatus($"  {list.Count} attendance record(s) loaded.", true);
            }
            catch (Exception ex) { SetStatus("  " + ex.Message, false); }
        }

        private void BindGrid(List<Attendance> list)
        {
            dgv.DataSource = null;
            dgv.Columns.Clear();
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "AttendanceID", HeaderText = "ID", Width = 55 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "EmployeeName", HeaderText = "Employee", Width = 210 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "Date", HeaderText = "Date", Width = 105 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn
            { Name = "Status", HeaderText = "Status", Width = 100 });

            dgv.Columns["AttendanceID"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.Columns["Date"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgv.Columns["Status"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgv.Rows.Clear();
            foreach (var a in list)
                dgv.Rows.Add(a.AttendanceID, a.EmployeeName,
                             a.Date.ToString("MM/dd/yyyy"), a.Status);

            // Color-code status column
            dgv.CellFormatting += (sender, e) =>
            {
                if (e.RowIndex < 0) return;
                if (!dgv.Columns.Contains("Status")) return;
                if (e.ColumnIndex != dgv.Columns["Status"].Index) return;
                string val = e.Value?.ToString();
                if (val == "Present")
                {
                    e.CellStyle.ForeColor = Color.FromArgb(5, 150, 105);
                    e.CellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
                }
                else if (val == "Absent")
                {
                    e.CellStyle.ForeColor = Color.FromArgb(220, 38, 38);
                    e.CellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
                }
                else if (val == "Late")
                {
                    e.CellStyle.ForeColor = Color.FromArgb(217, 119, 6);
                    e.CellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
                }
            };
        }

        private void DoAdd()
        {
            if (cmbEmployee.SelectedValue == null)
            { SetStatus("  Select an employee.", false); return; }
            try
            {
                _attService.Add((int)cmbEmployee.SelectedValue, dtpDate.Value, cmbStatus.Text);
                SetStatus("  Attendance recorded.", true);
                LoadData(); ClearForm();
            }
            catch (Exception ex) { SetStatus("  " + ex.Message, false); }
        }

        private void DoUpdate()
        {
            if (_selectedId < 0) { SetStatus("  Select a record.", false); return; }
            try
            {
                _attService.Update(_selectedId, cmbStatus.Text);
                SetStatus("  Attendance updated.", true);
                LoadData();
            }
            catch (Exception ex) { SetStatus("  " + ex.Message, false); }
        }

        private void DoDelete()
        {
            if (_selectedId < 0) { SetStatus("  Select a record.", false); return; }
            if (MessageBox.Show("Delete this attendance record?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try
            {
                _attService.Delete(_selectedId);
                SetStatus("  Deleted.", true);
                LoadData(); ClearForm();
            }
            catch (Exception ex) { SetStatus("  " + ex.Message, false); }
        }

        private void DgvCellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgv.Rows[e.RowIndex];
            _selectedId = Convert.ToInt32(row.Cells["AttendanceID"].Value);
            string status = row.Cells["Status"].Value?.ToString();
            if (status != null && cmbStatus.Items.Contains(status))
                cmbStatus.SelectedItem = status;
        }

        private void ClearForm()
        {
            _selectedId = -1;
            if (cmbEmployee.Items.Count > 0) cmbEmployee.SelectedIndex = 0;
            dtpDate.Value = DateTime.Today;
            cmbStatus.SelectedIndex = 0;
            dgv.ClearSelection();
        }

        private void SetStatus(string m, bool ok)
        {
            lblStatus.ForeColor = ok ? Color.FromArgb(5, 150, 105) : Color.FromArgb(220, 38, 38);
            lblStatus.Text = m;
        }

        private Label AL(string t, int x, int y, bool big = false, Color? col = null)
            => new Label
            {
                Text = t,
                Location = new Point(x, y),
                AutoSize = true,
                Font = big ? new Font("Segoe UI", 10f, FontStyle.Bold)
                           : new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = col ?? Color.FromArgb(55, 65, 81)
            };

        private Button MkBtn(string t, Color c)
        {
            var b = new Button
            {
                Text = t,
                BackColor = c,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 9f, FontStyle.Bold)
            };
            b.FlatAppearance.BorderSize = 0;
            return b;
        }

        private DataGridView MkGrid(Panel parent, Color headerColor)
        {
            var g = new DataGridView
            {
                Location = new Point(8, 8),
                Size = new Size(parent.Width - 16, parent.Height - 16),
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AllowUserToAddRows = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None,
                Font = new Font("Segoe UI", 9f)
            };
            g.ColumnHeadersDefaultCellStyle.BackColor = headerColor;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            g.ColumnHeadersHeight = 32;
            g.RowTemplate.Height = 26;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 250, 251);
            g.CellClick += DgvCellClick;
            parent.Controls.Add(g);
            return g;
        }

        private void StylePanel(Panel p)
        {
            p.Paint += (s, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(209, 213, 219), 1))
                    e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
            };
        }
    }
}
