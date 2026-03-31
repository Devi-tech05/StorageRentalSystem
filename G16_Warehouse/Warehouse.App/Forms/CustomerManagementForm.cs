using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
using Warehouse.App.Dialogs;
using Warehouse.DTO.Contracts;
using Warehouse.DTO.Customer;
using Warehouse.DTO.Locations;
using Warehouse.DTO.Lookups;
using Warehouse.DTO.Users;
using Warehouse.Repository.Interfaces;
using Warehouse.Repository.UnitOfWork;
using Warehouse.Service.Services.Contracts;
using Warehouse.Service.Services.Customers;

namespace Warehouse.App.Forms
{
    public class CustomerManagementForm : Form
    {
        private readonly IUnitOfWork _uow;
        private readonly UserDto _currentUser;
        private readonly ContractService _contractService;
        private readonly CustomerService _customerService;

        private string currentSection = "customers";

        // Controls
        private MenuStrip menuStrip = null!;
        private ToolStrip toolStrip = null!;
        private SplitContainer splitContainer = null!;
        private TreeView treeView = null!;
        private TabControl tabControl = null!;
        private DataGridView dataGrid = null!;
        private TextBox searchBox = null!;
        private ComboBox statusFilter = null!;
        private StatusStrip statusStrip = null!;
        private ToolStripStatusLabel statusConnection = null!, statusRecords = null!, statusSelection = null!;
        private ToolStripButton btnAdd = null!;

        // ═══ CONSTRUCTOR ═══
        public CustomerManagementForm(UserDto currentUser, IUnitOfWork uow)
        {
            _uow = uow;
            _currentUser = currentUser;
            _contractService = new ContractService(_uow);
            _customerService = new CustomerService(_uow);
            InitializeForm();
            BuildMenuStrip();
            BuildToolStrip();
            BuildLayout();
            BuildStatusStrip();
            LoadGridForSection("customers");
        }

        private void InitializeForm()
        {
            this.Text = "Warehouse — Customer Management";
            this.Size = new Size(1100, 700);
            this.MinimumSize = new Size(900, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9F);
            this.BackColor = Color.FromArgb(240, 240, 240);
        }

        // ═══ MENU ═══
        private void BuildMenuStrip()
        {
            menuStrip = new MenuStrip { BackColor = Color.FromArgb(245, 245, 245) };

            var fileMenu = new ToolStripMenuItem("File");
            fileMenu.DropDownItems.Add("New", null, (s, e) => OpenAddDialog());
            fileMenu.DropDownItems.Add(new ToolStripSeparator());
            fileMenu.DropDownItems.Add("Exit", null, (s, e) => Close());

            var editMenu = new ToolStripMenuItem("Edit");
            editMenu.DropDownItems.Add("Edit Selected", null, (s, e) => OpenEditDialog());
            editMenu.DropDownItems.Add("Delete Selected", null, (s, e) => DeleteSelected());

            var viewMenu = new ToolStripMenuItem("View");
            viewMenu.DropDownItems.Add("Refresh", null, (s, e) => LoadGridForSection(currentSection));

            var helpMenu = new ToolStripMenuItem("Help");
            helpMenu.DropDownItems.Add("About", null, (s, e) =>
                MessageBox.Show("Warehouse Management v1.0", "About", MessageBoxButtons.OK, MessageBoxIcon.Information));

            menuStrip.Items.AddRange(new ToolStripItem[] { fileMenu, editMenu, viewMenu, helpMenu });
            this.MainMenuStrip = menuStrip;
            this.Controls.Add(menuStrip);
        }

        // ═══ TOOLBAR ═══
        private void BuildToolStrip()
        {
            toolStrip = new ToolStrip { GripStyle = ToolStripGripStyle.Hidden, BackColor = Color.FromArgb(245, 245, 245) };

            btnAdd = new ToolStripButton("  Add Customer") { DisplayStyle = ToolStripItemDisplayStyle.ImageAndText };
            btnAdd.Click += (s, e) => OpenAddDialog();

            var btnEdit = new ToolStripButton("  Edit") { DisplayStyle = ToolStripItemDisplayStyle.ImageAndText };
            btnEdit.Click += (s, e) => OpenEditDialog();

            var btnDelete = new ToolStripButton("  Delete") { DisplayStyle = ToolStripItemDisplayStyle.ImageAndText };
            btnDelete.Click += (s, e) => DeleteSelected();

            var btnRefresh = new ToolStripButton("  Refresh") { DisplayStyle = ToolStripItemDisplayStyle.ImageAndText };
            btnRefresh.Click += (s, e) => LoadGridForSection(currentSection);

            toolStrip.Items.AddRange(new ToolStripItem[] {
                btnAdd, new ToolStripSeparator(), btnEdit, btnDelete, new ToolStripSeparator(), btnRefresh
            });
            this.Controls.Add(toolStrip);
        }

        // ═══ LAYOUT ═══
        private void BuildLayout()
        {
            splitContainer = new SplitContainer
            {
                Dock = DockStyle.Fill,
                SplitterDistance = 10,
                Panel1MinSize = 10,
                BorderStyle = BorderStyle.FixedSingle
            };

            BuildTreeView();
            splitContainer.Panel1.Controls.Add(treeView);

            tabControl = new TabControl { Dock = DockStyle.Top, Height = 30, Font = new Font("Segoe UI", 8.5F) };
            tabControl.SelectedIndexChanged += (s, e) => LoadGridForSection(currentSection);

            var filterPanel = BuildFilterPanel();
            BuildDataGrid();

            var gridPanel = new Panel { Dock = DockStyle.Fill };
            gridPanel.Controls.Add(dataGrid);
            gridPanel.Controls.Add(filterPanel);
            gridPanel.Controls.Add(tabControl);

            splitContainer.Panel2.Controls.Add(gridPanel);
            this.Controls.Add(splitContainer);
            splitContainer.BringToFront();
        }

        private void BuildTreeView()
        {
            treeView = new TreeView
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                ShowLines = false,
                ShowPlusMinus = false,
                ShowRootLines = false,
                Font = new Font("Segoe UI", 9.5F),
                ItemHeight = 30,
                BackColor = Color.White,
                FullRowSelect = true,
                HideSelection = false
            };

            var custNode = treeView.Nodes.Add("customers", "Customers");
            treeView.Nodes.Add("contracts", "Contracts");
            treeView.Nodes.Add("products", "Products");

            if (_currentUser.Username == "admin")
            {
                treeView.Nodes.Add("regions", "Regions");
                treeView.Nodes.Add("cities", "Cities");
                treeView.Nodes.Add("roles", "Roles");
            }

            treeView.SelectedNode = custNode;
            treeView.AfterSelect += TreeView_AfterSelect;
        }

        private Panel BuildFilterPanel()
        {
            var panel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 46,
                Padding = new Padding(10, 10, 10, 6),
                BackColor = Color.FromArgb(245, 245, 245)
            };

            statusFilter = new ComboBox
            {
                Dock = DockStyle.Right,
                Width = 90,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 8.5F)
            };
            statusFilter.Items.AddRange(new object[] { "All", "Active", "Deleted" });
            statusFilter.SelectedIndex = 0;
            statusFilter.SelectedIndexChanged += (s, e) => LoadGridForSection(currentSection);

            searchBox = new TextBox
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 9F),
                PlaceholderText = "Search..."
            };
            searchBox.TextChanged += (s, e) => LoadGridForSection(currentSection);

            var spacer = new Panel { Dock = DockStyle.Right, Width = 6 };
            panel.Controls.Add(searchBox);
            panel.Controls.Add(spacer);
            panel.Controls.Add(statusFilter);
            return panel;
        }

        private void BuildDataGrid()
        {
            dataGrid = new DataGridView
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                BackgroundColor = Color.White,
                GridColor = Color.FromArgb(232, 232, 232),
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 32,
                Font = new Font("Segoe UI", 9F),
                EnableHeadersVisualStyles = false,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    SelectionBackColor = Color.FromArgb(204, 224, 255),
                    SelectionForeColor = Color.Black
                },
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(240, 240, 240),
                    ForeColor = Color.FromArgb(51, 51, 51),
                    Font = new Font("Segoe UI", 8.5F, FontStyle.Bold)
                }
            };
            dataGrid.RowTemplate.Height = 30;
            dataGrid.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) OpenEditDialog(); };
            dataGrid.CellFormatting += DataGrid_CellFormatting;
        }

        private void BuildStatusStrip()
        {
            statusStrip = new StatusStrip { BackColor = Color.FromArgb(232, 232, 232) };
            statusConnection = new ToolStripStatusLabel("● Connected") { ForeColor = Color.FromArgb(39, 174, 96), Font = new Font("Segoe UI", 8.5F) };
            statusRecords = new ToolStripStatusLabel("0 records") { Font = new Font("Segoe UI", 8.5F) };
            statusSelection = new ToolStripStatusLabel("") { Spring = true, TextAlign = ContentAlignment.MiddleRight, Font = new Font("Segoe UI", 8.5F) };
            statusStrip.Items.AddRange(new ToolStripItem[] { statusConnection, statusRecords, statusSelection });
            this.Controls.Add(statusStrip);
        }

        // ═══ TREE VIEW SELECT ═══
        private void TreeView_AfterSelect(object? sender, TreeViewEventArgs e)
        {
            if (e.Node == null) return;
            currentSection = e.Node.Name;
            string label = e.Node.Text;

            btnAdd.Text = $"  Add {label}";
            this.Text = $"Warehouse — {label} Management";

            tabControl.TabPages.Clear();
            switch (currentSection)
            {
                case "customers":
                    tabControl.TabPages.Add("all", "All Customers");
                    tabControl.TabPages.Add("physical", "Physical");
                    tabControl.TabPages.Add("legal", "Legal");
                    break;
                case "contracts":
                    tabControl.TabPages.Add("all", "All Contracts");
                    tabControl.TabPages.Add("pending", "Pending");
                    tabControl.TabPages.Add("active", "Active");
                    tabControl.TabPages.Add("completed", "Completed");
                    break;
                default:
                    tabControl.TabPages.Add("all", $"All {label}");
                    break;
            }
            LoadGridForSection(currentSection);
        }

        // ═══════════════════════════════════════════
        // GENERIC GRID LOADER
        // ═══════════════════════════════════════════
        private void LoadGrid<T>(IEnumerable<T> data, string search, string[]? hideColumns = null) where T : class
        {
            dataGrid.Columns.Clear();
            dataGrid.Rows.Clear();

            var properties = typeof(T).GetProperties()
                .Where(p => hideColumns == null || !hideColumns.Contains(p.Name))
                .ToArray();

            foreach (var prop in properties)
                dataGrid.Columns.Add(prop.Name, FormatHeader(prop.Name));

            if (!string.IsNullOrEmpty(search))
                data = data.Where(item => properties.Any(p =>
                    (p.GetValue(item)?.ToString()?.ToLower() ?? "").Contains(search)));

            foreach (var item in data)
            {
                var values = properties.Select(p =>
                {
                    var val = p.GetValue(item);
                    if (val is DateTime dt) return dt.ToString("yyyy-MM-dd");
                    if (val is bool b) return b ? "Yes" : "No";
                    return val?.ToString() ?? "";
                }).ToArray();
                dataGrid.Rows.Add(values);
            }

            dataGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            statusRecords.Text = $"{dataGrid.Rows.Count} records found";
        }

        private string FormatHeader(string name)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < name.Length; i++)
            {
                if (i > 0 && char.IsUpper(name[i])) sb.Append(' ');
                sb.Append(name[i]);
            }
            return sb.ToString();
        }

        // ═══════════════════════════════════════════
        // LOAD GRID — ბაზიდან
        // ═══════════════════════════════════════════
        private void LoadGridForSection(string section)
        {
            string search = searchBox?.Text?.ToLower() ?? "";
            int tabIdx = tabControl?.SelectedIndex ?? 0;

            try
            {
                switch (section)
                {
                    case "customers":
                        LoadCustomersGrid(search, tabIdx);
                        break;
                    case "contracts":
                        LoadContractsGrid(search, tabIdx);
                        break;
                    case "regions":
                        var regions = _uow.RegionRepository.Load(r => r.IsDeleted == false).ToList();
                        LoadGrid(regions, search, new[] { "UpdateDate" });
                        break;
                    case "cities":
                        var cities = _uow.CityRepository.Load(c => c.IsDeleted == false).ToList();
                        LoadGrid(cities, search, new[] { "UpdateDate" });
                        break;
                    case "roles":
                        var roles = _uow.RoleRepository.Load(r => r.IsDeleted == false).ToList();
                        LoadGrid(roles, search, new[] { "UpdateDate" });
                        break;
                    case "products":
                        var products = _uow.ProductRepository.Load(p => p.IsDeleted == false).ToList();
                        LoadGrid(products, search, new[] { "UpdateDate", "Description" });
                        break;
                }
                statusConnection.Text = "● Connected";
                statusConnection.ForeColor = Color.FromArgb(39, 174, 96);
            }
            catch (Exception ex)
            {
                statusConnection.Text = "● Disconnected";
                statusConnection.ForeColor = Color.FromArgb(183, 28, 28);
                MessageBox.Show($"Database error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ── Customers Grid (3 ტაბლიდან) ──
        private void LoadCustomersGrid(string search, int tabIdx)
        {
            dataGrid.Columns.Clear();
            dataGrid.Rows.Clear();

            dataGrid.Columns.Add("CustomerId", "ID");
            dataGrid.Columns.Add("Type", "Type");
            dataGrid.Columns.Add("Name", "Name");
            dataGrid.Columns.Add("Phone", "Phone");
            dataGrid.Columns.Add("Email", "Email");
            dataGrid.Columns.Add("IdNumber", "Personal / Tax ID");
            dataGrid.Columns.Add("CreateDate", "Created");
            dataGrid.Columns.Add("Status", "Status");

            var customers = _uow.CustomerRepository.Load(c => c.IsDeleted == false).ToList();

            if (tabIdx == 1) customers = customers.Where(c => !c.CustomerType).ToList();
            if (tabIdx == 2) customers = customers.Where(c => c.CustomerType).ToList();

            foreach (var c in customers)
            {
                string name = "", idNumber = "";

                if (!c.CustomerType)
                {
                    var p = _uow.PhysicalCustomerRepository.Get(c.CustomerId ?? 0);
                    if (p != null) { name = $"{p.FirstName} {p.LastName}"; idNumber = p.PersonalId; }
                }
                else
                {
                    var l = _uow.LegalCustomerRepository.Get(c.CustomerId ?? 0);
                    if (l != null) { name = l.Name; }
                }

                if (!string.IsNullOrEmpty(search) &&
                    !name.ToLower().Contains(search) &&
                    !(c.Email?.ToLower().Contains(search) ?? false) &&
                    !(c.Phone?.ToLower().Contains(search) ?? false))
                    continue;

                dataGrid.Rows.Add(c.CustomerId, c.CustomerType ? "Legal" : "Physical",
                    name, c.Phone, c.Email, idNumber,
                    c.CreateDate?.ToString("yyyy-MM-dd"),
                    c.IsDeleted == true ? "Deleted" : "Active");
            }
            statusRecords.Text = $"{dataGrid.Rows.Count} records found";
        }

        // ── Contracts Grid ──
        private void LoadContractsGrid(string search, int tabIdx)
        {
            dataGrid.Columns.Clear();
            dataGrid.Rows.Clear();

            dataGrid.Columns.Add("ContractId", "ID");
            dataGrid.Columns.Add("CustomerId", "Customer ID");
            dataGrid.Columns.Add("EmployeeId", "Employee ID");
            dataGrid.Columns.Add("Status", "Status");
            dataGrid.Columns.Add("CreateDate", "Created");

            var contracts = _uow.ContractRepository.Load(c => c.CustomerId > 0).ToList();

            if (tabIdx == 1) contracts = contracts.Where(c => c.ContractStatus == 1).ToList();
            if (tabIdx == 2) contracts = contracts.Where(c => c.ContractStatus == 2).ToList();
            if (tabIdx == 3) contracts = contracts.Where(c => c.ContractStatus == 3).ToList();

            foreach (var c in contracts)
            {
                string st = c.ContractStatus switch { 1 => "Pending", 2 => "Active", 3 => "Completed", 4 => "Cancelled", _ => "Unknown" };
                if (!string.IsNullOrEmpty(search) && !st.ToLower().Contains(search) && !c.ContractId.ToString()!.Contains(search)) continue;
                dataGrid.Rows.Add(c.ContractId, c.CustomerId, c.EmployeeId, st, c.CreateDate?.ToString("yyyy-MM-dd"));
            }
            statusRecords.Text = $"{dataGrid.Rows.Count} records found";
        }

        // ═══ CELL FORMATTING ═══
        private void DataGrid_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            var col = dataGrid.Columns[e.ColumnIndex].Name;
            var val = e.Value?.ToString();
            if (val == null) return;

            if (col is "Status" or "IsDeleted")
            {
                var (color, bold) = val switch
                {
                    "Active" or "No" => (Color.FromArgb(46, 125, 15), true),
                    "Deleted" or "Yes" or "Cancelled" => (Color.FromArgb(183, 28, 28), true),
                    "Pending" => (Color.FromArgb(200, 150, 0), true),
                    "Completed" => (Color.FromArgb(100, 100, 100), true),
                    _ => (Color.Black, false)
                };
                e.CellStyle!.ForeColor = color;
                if (bold) e.CellStyle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            }
            else if (col is "Type" or "CustomerType")
            {
                e.CellStyle!.ForeColor = val is "Physical" or "No"
                    ? Color.FromArgb(26, 93, 184)
                    : Color.FromArgb(46, 125, 15);
            }
        }

        // ═══════════════════════════════════════════
        // ADD
        // ═══════════════════════════════════════════
        private void OpenAddDialog()
        {
            try
            {
                switch (currentSection)
                {
                    case "customers": AddCustomer(); break;
                    case "contracts": AddContract(); break;
                    case "cities": AddCity(); break;
                    case "products": AddProduct(); break;
                    case "regions": AddSimple("Region", n => _uow.RegionRepository.Insert(new RegionDto { Name = n })); break;
                    case "roles": AddSimple("Role", n => _uow.RoleRepository.Insert(new RoleDto { Name = n })); break;

                }
            }
            catch (Exception ex) { MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void AddCustomer()
        {
            using var dlg = new CustomerFormDialog(null, null, null);
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            _uow.BeginTransaction();
            try
            {
                var customer = new CustomerDto
                {
                    CustomerType = dlg.IsLegal,
                    Phone = dlg.PhoneValue,
                    Email = dlg.EmailValue
                };

                var newId = _customerService.AddCustomer(customer);


                if (!dlg.IsLegal)
                {
                    var physical = new PhysicalCustomerDto
                    { CustomerId = newId, FirstName = dlg.FirstNameValue, LastName = dlg.LastNameValue, PersonalId = dlg.PersonalIdValue };
                    _customerService.AddPhysicalCustomer(physical);
                }
                else
                {
                    var legal = new LegalCustomerDto
                    { CustomerId = newId, Name = dlg.CompanyNameValue, Address = dlg.AddressValue };
                    _customerService.AddLegalCustomer(legal);
                }

                _uow.CommitTransaction();
                LoadGridForSection("customers");
            }
            catch { _uow.RollbackTransaction(); throw; }
        }

        private void AddContract()
        {
            using var dlg = new ContractFormDialog(null, _uow);
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                var contract = new ContractDto
                {
                    CustomerId = dlg.CustomerIdValue,
                    EmployeeId = dlg.EmployeeIdValue,
                    ContractStatus = dlg.StatusValue
                };

                var details = dlg.Details.Select(d => new ContractDetailWithStorageDto
                {
                    StorageId = d.StorageId,
                    Price = d.Price,
                    ProductId = d.ProductId,
                    Quantity = d.Quantity
                }).ToList();

                _contractService.CreateContract(contract, details);
                LoadGridForSection("contracts");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AddCity()
        {
            var regions = _uow.RegionRepository.Load(r => r.IsDeleted == false).ToList();
            using var dlg = new CityFormDialog(null, regions);
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            _uow.CityRepository.Insert(new CityDto { RegionId = dlg.RegionIdValue, Name = dlg.CityNameValue });
            LoadGridForSection("cities");
        }

        private void AddProduct()
        {
            using var dlg = new ProductFormDialog(null);
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            _uow.ProductRepository.Insert(new DTO.Products.ProductDto
            {
                CategoryId = dlg.CategoryIdValue,
                Name = dlg.ProductNameValue,
                SKU = dlg.SKUValue,
                Description = dlg.DescriptionValue
            });
            LoadGridForSection("products");
        }

        private void AddSimple(string entity, Action<string> insert)
        {
            using var dlg = new SimpleNameDialog(entity, null);
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            insert(dlg.NameValue);
            LoadGridForSection(currentSection);
        }

        // ═══════════════════════════════════════════
        // EDIT
        // ═══════════════════════════════════════════
        private void OpenEditDialog()
        {
            if (dataGrid.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dataGrid.SelectedRows[0].Cells[0].Value);

            try
            {
                switch (currentSection)
                {
                    case "customers": EditCustomer(id); break;
                    case "contracts": EditContract(id); break;
                    case "cities": EditCity(id); break;
                    case "products": EditProduct(id); break;
                    case "regions": EditSimple("Region", id, () => _uow.RegionRepository.Get(id), (n) => { var r = _uow.RegionRepository.Get(id)!; r.Name = n; _uow.RegionRepository.Update(r); }); break;
                    case "roles": EditSimple("Role", id, () => _uow.RoleRepository.Get(id), (n) => { var r = _uow.RoleRepository.Get(id)!; r.Name = n; _uow.RoleRepository.Update(r); }); break;
                }
            }
            catch (Exception ex) { MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void EditCustomer(int id)
        {
            var customer = _uow.CustomerRepository.Get(id);
            if (customer == null) return;

            PhysicalCustomerDto? physical = !customer.CustomerType ? _uow.PhysicalCustomerRepository.Get(id) : null;
            LegalCustomerDto? legal = customer.CustomerType ? _uow.LegalCustomerRepository.Get(id) : null;

            using var dlg = new CustomerFormDialog(customer, physical, legal);
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            _uow.BeginTransaction();
            try
            {
                customer.CustomerType = dlg.IsLegal;
                customer.Phone = dlg.PhoneValue;
                customer.Email = dlg.EmailValue;
                _uow.CustomerRepository.Update(customer);

                if (!dlg.IsLegal && physical != null)
                {
                    physical.FirstName = dlg.FirstNameValue;
                    physical.LastName = dlg.LastNameValue;
                    physical.PersonalId = dlg.PersonalIdValue;
                    _uow.PhysicalCustomerRepository.Update(physical);
                }
                else if (dlg.IsLegal && legal != null)
                {
                    legal.Name = dlg.CompanyNameValue;
                    legal.Address = dlg.AddressValue;
                    _uow.LegalCustomerRepository.Update(legal);
                }

                _uow.CommitTransaction();
                LoadGridForSection("customers");
            }
            catch { _uow.RollbackTransaction(); throw; }
        }

        private void EditContract(int id)
        {
            var contract = _uow.ContractRepository.Get(id);
            if (contract == null) return;

            using var dlg = new ContractFormDialog(contract, _uow);
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                contract.CustomerId = dlg.CustomerIdValue;
                contract.EmployeeId = dlg.EmployeeIdValue;
                contract.ContractStatus = dlg.StatusValue;
                _contractService.UpdateContract(contract);
                LoadGridForSection("contracts");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EditCity(int id)
        {
            var city = _uow.CityRepository.Get(id);
            if (city == null) return;

            var regions = _uow.RegionRepository.Load(r => r.IsDeleted == false).ToList();
            using var dlg = new CityFormDialog(city, regions);
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            city.RegionId = dlg.RegionIdValue;
            city.Name = dlg.CityNameValue;
            _uow.CityRepository.Update(city);
            LoadGridForSection("cities");
        }

        private void EditProduct(int id)
        {
            var product = _uow.ProductRepository.Get(id);
            if (product == null) return;

            using var dlg = new ProductFormDialog(product);
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            product.CategoryId = dlg.CategoryIdValue;
            product.Name = dlg.ProductNameValue;
            product.SKU = dlg.SKUValue;
            product.Description = dlg.DescriptionValue;
            _uow.ProductRepository.Update(product);
            LoadGridForSection("products");
        }

        private void EditSimple(string entity, int id, Func<object?> getter, Action<string> updater)
        {
            var obj = getter();
            if (obj == null) return;
            string currentName = obj.GetType().GetProperty("Name")?.GetValue(obj)?.ToString() ?? "";

            using var dlg = new SimpleNameDialog(entity, currentName);
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            updater(dlg.NameValue);
            LoadGridForSection(currentSection);
        }

        // ═══════════════════════════════════════════
        // DELETE
        // ═══════════════════════════════════════════
        private void DeleteSelected()
        {
            if (dataGrid.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dataGrid.SelectedRows[0].Cells[0].Value);

            if (MessageBox.Show("Are you sure?", "Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

            try
            {
                switch (currentSection)
                {
                    case "customers": _uow.CustomerRepository.Delete(id); break;
                    case "contracts": _uow.ContractRepository.Delete(id); break;
                    case "regions": _uow.RegionRepository.Delete(id); break;
                    case "cities": _uow.CityRepository.Delete(id); break;
                    case "roles": _uow.RoleRepository.Delete(id); break;
                    case "products": _uow.ProductRepository.Delete(id); break;
                }
                LoadGridForSection(currentSection);
            }
            catch (Exception ex) { MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}