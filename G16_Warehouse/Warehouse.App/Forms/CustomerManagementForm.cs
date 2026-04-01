using System.Text;
using Warehouse.App.Dialogs;
using Warehouse.DTO.Contracts;
using Warehouse.DTO.Customer;
using Warehouse.DTO.Locations;
using Warehouse.DTO.Lookups;
using Warehouse.DTO.Products;
using Warehouse.DTO.Storage;
using Warehouse.DTO.Users;
using Warehouse.Repository.UnitOfWork;
using Warehouse.Service.Abstracts;
using Warehouse.Service.Services.Contracts;
using Warehouse.Service.Services.Factory;

namespace Warehouse.App.Forms
{
    public class CustomerManagementForm : Form
    {
        #region Fields

        private readonly IUnitOfWork _uow;
        private readonly UserDto _currentUser;
        private readonly IServiceFactory _serviceFactory;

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

        #endregion

        #region Constructor

        public CustomerManagementForm(UserDto currentUser, IUnitOfWork uow, IServiceFactory serviceFactory)
        {
            _uow = uow;
            _currentUser = currentUser;
            _serviceFactory = serviceFactory;
            InitializeForm();
            BuildMenuStrip();
            BuildToolStrip();
            BuildLayout();
            BuildStatusStrip();
            LoadGridForSection("customers");
        }

        #endregion

        #region Form Setup
        private void InitializeForm()
        {
            this.Text = "Warehouse — Customer Management";
            this.Size = new Size(1100, 700);
            this.MinimumSize = new Size(900, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9F);
            this.BackColor = Color.FromArgb(240, 240, 240);
        }

        #endregion

        #region Menu Strip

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

        #endregion

        #region Tool Strip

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

        #endregion

        #region Layout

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
                treeView.Nodes.Add("employees", "Employees");
                treeView.Nodes.Add("categories", "Categories");
                treeView.Nodes.Add("regions", "Regions");
                treeView.Nodes.Add("cities", "Cities");
                treeView.Nodes.Add("permissions", "Permissions");
                treeView.Nodes.Add("roles", "Roles");
                treeView.Nodes.Add("storages", "Storages");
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

        #endregion

        #region Tree View Selection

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
                case "employees":
                    tabControl.TabPages.Add("all", "All Employees");
                    break;
                case "categories":
                    tabControl.TabPages.Add("all", "All Categories");
                    break;
                case "permissions":
                    tabControl.TabPages.Add("all", "All Permissions");
                    break;
                case "storages":
                    tabControl.TabPages.Add("all", "All Storages");
                    tabControl.TabPages.Add("available", "Available");
                    tabControl.TabPages.Add("rented", "Rented");
                    tabControl.TabPages.Add("maintenance", "Maintenance");
                    break;
                default:
                    tabControl.TabPages.Add("all", $"All {label}");
                    break;
            }
            LoadGridForSection(currentSection);
        }

        #endregion

        #region Generic Grid Loader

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

        #endregion

        #region Load Grid For Section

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
                    case "employees":
                        var employees = _uow.EmployeeRepository.Load(e => e.IsDeleted == false).ToList();
                        LoadGrid(employees, search, new[] { "UpdateDate" });
                        break;
                    case "categories":
                        var categories = _uow.CategoryRepository.Load(c => c.IsDeleted == false).ToList();
                        LoadGrid(categories, search, new[] { "UpdateDate" });
                        break;
                    case "permissions":
                        var permissions = _uow.PermissionRepository.Load(p => p.IsDeleted == false).ToList();
                        LoadGrid(permissions, search, new[] { "UpdateDate" });
                        break;
                    case "storages":
                        LoadStoragesGrid(search, tabIdx);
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

        #endregion

        #region Custom Grid Loaders (Customers, Contracts, Storages)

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
            if (_currentUser.Username == "admin") dataGrid.Columns.Add("Status", "Status");

            var customers = _currentUser.Username != "admin"
                ? _uow.CustomerRepository.Load(c => c.IsDeleted == false).ToList()
                : _uow.CustomerRepository.Load(c => c.CustomerId > 0).ToList();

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

        private void LoadStoragesGrid(string search, int tabIdx)
        {
            dataGrid.Columns.Clear();
            dataGrid.Rows.Clear();

            dataGrid.Columns.Add("StorageId", "ID");
            dataGrid.Columns.Add("Name", "Name");
            dataGrid.Columns.Add("Status", "Status");
            dataGrid.Columns.Add("City", "City");
            dataGrid.Columns.Add("Address", "Address");
            dataGrid.Columns.Add("Capacity", "Capacity");
            dataGrid.Columns.Add("Price", "Price");
            dataGrid.Columns.Add("CreateDate", "Created");

            var storages = _uow.StorageRepository.Load(s => s.IsDeleted == false).ToList();

            if (tabIdx == 1) storages = storages.Where(s => s.Status == 1).ToList();
            if (tabIdx == 2) storages = storages.Where(s => s.Status == 2).ToList();
            if (tabIdx == 3) storages = storages.Where(s => s.Status == 3).ToList();

            foreach (var s in storages)
            {
                string statusName = s.Status switch { 1 => "Available", 2 => "Rented", 3 => "Maintenance", _ => "Unknown" };

                string cityName = "";
                try { var city = _uow.CityRepository.Get(s.CityId); cityName = city?.Name ?? s.CityId.ToString(); }
                catch { cityName = s.CityId.ToString(); }

                if (!string.IsNullOrEmpty(search) &&
                    !s.Name.ToLower().Contains(search) &&
                    !statusName.ToLower().Contains(search) &&
                    !cityName.ToLower().Contains(search) &&
                    !s.Address.ToLower().Contains(search))
                    continue;

                dataGrid.Rows.Add(s.StorageId, s.Name, statusName, cityName, s.Address, s.Capacity, s.Price, s.CreateDate?.ToString("yyyy-MM-dd"));
            }
            statusRecords.Text = $"{dataGrid.Rows.Count} records found";
        }

        #endregion

        #region Cell Formatting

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

        #endregion

        #region Add Operations

        private void OpenAddDialog()
        {
            try
            {
                switch (currentSection)
                {
                    case "customers": AddCustomer(); break;
                    case "contracts": AddContract(); break;
                    case "regions":
                        GenericAdd<RegionDto>("regions", "Region", e => _uow.RegionRepository.Insert(e),
                        () => new RegionDto()); break;
                    case "cities":
                        GenericAdd<CityDto>("cities", "City", e => _uow.CityRepository.Insert(e),
                        () => new CityDto()); break;
                    case "roles":
                        GenericAdd<RoleDto>("roles", "Role", e => _uow.RoleRepository.Insert(e),
                        () => new RoleDto()); break;
                    case "employees":
                        GenericAdd<EmployeeDto>("employees", "Employee", e => _uow.EmployeeRepository.Insert(e),
                        () => new EmployeeDto()
                        {
                            PersonalId = "",
                            FirstName = "",
                            LastName = "",
                            Phone = "",
                            Email = ""
                        }); break;
                    case "products":
                        GenericAdd<ProductDto>("products", "Product", e => _uow.ProductRepository.Insert(e),
                        () => new ProductDto()); break;
                    case "storages":
                        GenericAdd<StorageDto>("storages", "Storage", e => _uow.StorageRepository.Insert(e),
                        () => new StorageDto()); break;
                    case "categories":
                        GenericAdd<CategoryDto>("categories", "Category", e => _uow.CategoryRepository.Insert(e),
                        () => new CategoryDto()); break;
                    case "permissions":
                        GenericAdd<PermissionDto>("permissions", "Permission", e => _uow.PermissionRepository.Insert(e),
                        () => new PermissionDto()); break;
                }
            }
            catch (Exception ex) { MessageBox.Show($"Error: {ex.Message}"); }
        }

        private void AddCustomer()
        {
            var service = _serviceFactory.GetOrCreate<ICustomerService>();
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

                var newId = service.AddCustomer(customer);

                if (!dlg.IsLegal)
                {
                    var physical = new PhysicalCustomerDto
                    { CustomerId = newId, FirstName = dlg.FirstNameValue, LastName = dlg.LastNameValue, PersonalId = dlg.PersonalIdValue };
                    service.AddPhysicalCustomer(physical);
                }
                else
                {
                    var legal = new LegalCustomerDto
                    { CustomerId = newId, Name = dlg.CompanyNameValue, Address = dlg.AddressValue };
                    service.AddLegalCustomer(legal);
                }

                _uow.CommitTransaction();
                LoadGridForSection("customers");
            }
            catch { _uow.RollbackTransaction(); throw; }
        }

        private void AddContract()
        {
            var service = _serviceFactory.GetOrCreate<IContractService>();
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

                service.CreateContract(contract, details);
                LoadGridForSection("contracts");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Edit Operations

        private void OpenEditDialog()
        {
            if (dataGrid.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dataGrid.SelectedRows[0].Cells[0].Value);

            switch (currentSection)
            {
                case "customers": EditCustomer(id); break;
                case "contracts": EditContract(id); break;
                case "regions":
                    GenericEdit("regions", "Region", i => _uow.RegionRepository.Get(i), e => _uow.RegionRepository.Update(e)); break;
                case "cities":
                    GenericEdit("cities", "City", i => _uow.CityRepository.Get(i), e => _uow.CityRepository.Update(e)); break;
                case "roles":
                    GenericEdit("roles", "Role", i => _uow.RoleRepository.Get(i), e => _uow.RoleRepository.Update(e)); break;
                case "employees":
                    GenericEdit("employees", "Employee", i => _uow.EmployeeRepository.Get(i), e => _uow.EmployeeRepository.Update(e)); break;
                case "products":
                    GenericEdit("products", "Product", i => _uow.ProductRepository.Get(i), e => _uow.ProductRepository.Update(e)); break;
                case "storages":
                    GenericEdit("storages", "Storage", i => _uow.StorageRepository.Get(i), e => _uow.StorageRepository.Update(e)); break;
                case "categories":
                    GenericEdit("categories", "Category", i => _uow.CategoryRepository.Get(i), e => _uow.CategoryRepository.Update(e)); break;
                case "permissions":
                    GenericEdit("permissions", "Permission", i => _uow.PermissionRepository.Get(i), e => _uow.PermissionRepository.Update(e)); break;
            }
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
            catch
            {
                _uow.RollbackTransaction();
                MessageBox.Show($"Error: An error occurred while updating the customer.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EditContract(int id)
        {
            var service = _serviceFactory.GetOrCreate<IContractService>();
            var contract = _uow.ContractRepository.Get(id);
            if (contract == null) return;

            using var dlg = new ContractFormDialog(contract, _uow);
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                contract.CustomerId = dlg.CustomerIdValue;
                contract.EmployeeId = dlg.EmployeeIdValue;
                contract.ContractStatus = dlg.StatusValue;
                service.UpdateContract(contract);
                LoadGridForSection("contracts");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region Delete Operations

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
                    case "employees": _uow.EmployeeRepository.Delete(id); break;
                    case "categories": _uow.CategoryRepository.Delete(id); break;
                    case "permissions": _uow.PermissionRepository.Delete(id); break;
                    case "storages": _uow.StorageRepository.Delete(id); break;
                }
                LoadGridForSection(currentSection);
            }
            catch (Exception ex) { MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        #endregion

        #region Generic Add / Edit Helpers

        private void GenericEdit<T>(string section, string entityName, Func<int, T?> getter, Action<T> updater) where T : class
        {
            if (dataGrid.SelectedRows.Count == 0) return;
            int id = Convert.ToInt32(dataGrid.SelectedRows[0].Cells[0].Value);

            var entity = getter(id);
            if (entity == null) return;

            using var dlg = new DynamicEditDialog(entityName, entity, typeof(T));
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                dlg.ApplyTo(entity);
                updater(entity);
                LoadGridForSection(section);
            }
            catch (Exception ex) { MessageBox.Show($"Error: {ex.Message}"); }
        }

        private void GenericAdd<T>(string section, string entityName, Action<T> inserter, Func<T> createInstance) where T : class
        {
            using var dlg = new DynamicEditDialog(entityName, null, typeof(T));
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                var entity = createInstance();
                dlg.ApplyTo(entity);
                inserter(entity);
                LoadGridForSection(section);
            }
            catch (Exception ex) { MessageBox.Show($"Error: {ex.Message}"); }
        }

        #endregion
    }
}