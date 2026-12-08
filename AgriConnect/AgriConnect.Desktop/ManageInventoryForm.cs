using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using ClosedXML.Excel;

namespace AgriConnect.Desktop
{
    public partial class ManageInventoryForm : Form
    {
        public class InventoryItem
        {
            public string ItemId { get; set; }
            public string ItemName { get; set; }
            public string Category { get; set; }
            public int Quantity { get; set; }
            public decimal UnitPrice { get; set; }
            public string SupplierName { get; set; }
        }

        private string excelFilePath;
        private List<InventoryItem> inventoryList = new List<InventoryItem>();
        private int selectedRowIndex = -1;

        private Label lblSub;
        private DataGridView dgvInventory;
        private TextBox txtItemId;
        private TextBox txtItemName;
        private TextBox txtCategory;
        private TextBox txtQuantity;
        private TextBox txtUnitPrice;
        private TextBox txtSupplierName;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private Button btnBrowseExcel;
        private Button btnLoadExcel;
        private Button btnSaveExcel;
        private Button btnSaveAsExcel;
        private Label lblStatus;

        public ManageInventoryForm(string supplierName = "Supplier")
        {
            string dataFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "InventoryData");
            Directory.CreateDirectory(dataFolder);
            excelFilePath = Path.Combine(dataFolder, "SupplierInventory.xlsx");

            InitializeCustomUI(supplierName);
            LoadOrCreateExcelFile(supplierName);
            RefreshGrid();
        }

        private void InitializeCustomUI(string supplierName)
        {
            this.Text = "AgriConnect - Manage Inventory (ClosedXML)";
            this.Size = new Size(1060, 685);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(244, 241, 232); // #f4f1e8
            this.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

            Panel pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 72,
                BackColor = Color.FromArgb(23, 77, 50) // #174d32
            };

            Label lblTitle = new Label
            {
                Text = "Manage Inventory - Excel (ClosedXML)",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                Location = new Point(20, 10),
                AutoSize = true
            };

            lblSub = new Label
            {
                Text = $"Excel File: {excelFilePath}",
                ForeColor = Color.FromArgb(215, 232, 220),
                Font = new Font("Segoe UI", 8.5F),
                Location = new Point(22, 42),
                AutoSize = true
            };

            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(lblSub);

            Panel pnlForm = new Panel
            {
                Location = new Point(20, 88),
                Size = new Size(1005, 125),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblId = CreateInputLabel("Item ID", 15, 14);
            txtItemId = CreateInputTextBox(15, 36, 130);

            Label lblName = CreateInputLabel("Item Name", 160, 14);
            txtItemName = CreateInputTextBox(160, 36, 210);

            Label lblCategory = CreateInputLabel("Category", 385, 14);
            txtCategory = CreateInputTextBox(385, 36, 170);

            Label lblQty = CreateInputLabel("Quantity", 570, 14);
            txtQuantity = CreateInputTextBox(570, 36, 110);

            Label lblPrice = CreateInputLabel("Unit Price (Rs.)", 695, 14);
            txtUnitPrice = CreateInputTextBox(695, 36, 130);

            Label lblSupplier = CreateInputLabel("Supplier Name", 840, 14);
            txtSupplierName = CreateInputTextBox(840, 36, 148);
            txtSupplierName.Text = supplierName;

            // CRUD Buttons
            btnAdd = CreateActionButton("Add Item", Color.FromArgb(23, 77, 50), 15, 72, 120, btnAdd_Click);
            btnUpdate = CreateActionButton("Update Selected", Color.FromArgb(102, 133, 109), 145, 72, 145, btnUpdate_Click);
            btnDelete = CreateActionButton("Delete Selected", Color.FromArgb(175, 45, 45), 300, 72, 140, btnDelete_Click);
            btnClear = CreateActionButton("Clear", Color.FromArgb(110, 115, 112), 450, 72, 90, (s, e) => ClearInputs());

            // Excel File Buttons (Open Manual File, Reload, Save, Save As)
            btnBrowseExcel = CreateActionButton("Open Excel...", Color.FromArgb(30, 110, 145), 560, 72, 110, btnBrowseExcel_Click);
            btnLoadExcel = CreateActionButton("Reload", Color.FromArgb(70, 105, 125), 676, 72, 75, (s, e) => { LoadOrCreateExcelFile(txtSupplierName.Text.Trim()); RefreshGrid(); });
            btnSaveExcel = CreateActionButton("Save to Excel", Color.FromArgb(23, 77, 50), 757, 72, 120, btnSaveExcel_Click);
            btnSaveAsExcel = CreateActionButton("Save As...", Color.FromArgb(40, 120, 75), 883, 72, 105, btnSaveAsExcel_Click);

            pnlForm.Controls.AddRange(new Control[]
            {
                lblId, txtItemId,
                lblName, txtItemName,
                lblCategory, txtCategory,
                lblQty, txtQuantity,
                lblPrice, txtUnitPrice,
                lblSupplier, txtSupplierName,
                btnAdd, btnUpdate, btnDelete, btnClear,
                btnBrowseExcel, btnLoadExcel, btnSaveExcel, btnSaveAsExcel
            });

            dgvInventory = new DataGridView
            {
                Location = new Point(20, 225),
                Size = new Size(1005, 370),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false
            };

            dgvInventory.EnableHeadersVisualStyles = false;
            dgvInventory.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(23, 77, 50);
            dgvInventory.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvInventory.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvInventory.ColumnHeadersHeight = 34;
            dgvInventory.RowTemplate.Height = 28;
            dgvInventory.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 250, 248);

            dgvInventory.CellClick += dgvInventory_CellClick;

            lblStatus = new Label
            {
                Location = new Point(20, 605),
                Size = new Size(1005, 25),
                ForeColor = Color.FromArgb(23, 77, 50),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Text = "Ready."
            };

            this.Controls.AddRange(new Control[] { pnlHeader, pnlForm, dgvInventory, lblStatus });
        }

        private void UpdateExcelPathLabel()
        {
            if (lblSub != null)
            {
                lblSub.Text = $"Excel File: {excelFilePath}";
            }
        }

        private Label CreateInputLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                ForeColor = Color.FromArgb(23, 77, 50),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold)
            };
        }

        private TextBox CreateInputTextBox(int x, int y, int width)
        {
            return new TextBox
            {
                Location = new Point(x, y),
                Size = new Size(width, 28),
                Font = new Font("Segoe UI", 9.5F)
            };
        }

        private Button CreateActionButton(string text, Color backColor, int x, int y, int width, EventHandler clickHandler)
        {
            Button btn = new Button
            {
                Text = text,
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Location = new Point(x, y),
                Size = new Size(width, 36),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += clickHandler;
            return btn;
        }

        private void btnBrowseExcel_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openDialog = new OpenFileDialog())
            {
                openDialog.Title = "Select Manual Inventory Excel File";
                openDialog.Filter = "Excel Workbook (.xlsx)|.xlsx|All Files (.)|.";
                openDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

                if (openDialog.ShowDialog() == DialogResult.OK)
                {
                    excelFilePath = openDialog.FileName;
                    UpdateExcelPathLabel();
                    LoadOrCreateExcelFile(string.IsNullOrWhiteSpace(txtSupplierName.Text) ? "Supplier" : txtSupplierName.Text.Trim());
                    RefreshGrid();
                    ClearInputs();
                }
            }
        }

        private void btnSaveAsExcel_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Title = "Save Inventory As Excel File";
                saveDialog.Filter = "Excel Workbook (.xlsx)|.xlsx";
                saveDialog.DefaultExt = "xlsx";
                saveDialog.FileName = Path.GetFileName(excelFilePath);
                saveDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    excelFilePath = saveDialog.FileName;
                    UpdateExcelPathLabel();
                    btnSaveExcel_Click(sender, e);
                }
            }
        }

        private void LoadOrCreateExcelFile(string defaultSupplier)
        {
            inventoryList.Clear();

            if (!File.Exists(excelFilePath))
            {
                inventoryList = new List<InventoryItem>
                {
                    new InventoryItem { ItemId = "INV-01", ItemName = "NPK Fertilizer (50kg)", Category = "Fertilizer", Quantity = 40, UnitPrice = 6500m, SupplierName = defaultSupplier },
                    new InventoryItem { ItemId = "INV-02", ItemName = "Hybrid Tomato Seeds", Category = "Seeds", Quantity = 120, UnitPrice = 450m, SupplierName = defaultSupplier },
                    new InventoryItem { ItemId = "INV-03", ItemName = "Drip Irrigation Pipe (100m)", Category = "Equipment", Quantity = 15, UnitPrice = 12500m, SupplierName = defaultSupplier }
                };

                WriteInventoryToExcel();
                lblStatus.Text = "Created new Excel inventory file with sample items.";
                return;
            }

            try
            {
                using (var workbook = new XLWorkbook(excelFilePath))
                {
                    var worksheet = workbook.Worksheets.FirstOrDefault();
                    if (worksheet == null)
                    {
                        lblStatus.Text = "Excel worksheet is empty.";
                        return;
                    }

                    int lastRow = worksheet.LastRowUsed()?.RowNumber() ?? 0;
                    if (lastRow == 0)
                    {
                        lblStatus.Text = "Selected Excel file has no rows.";
                        return;
                    }

                    string firstCell = worksheet.Cell(1, 1).GetValue<string>().Trim();
                    int startRow = (firstCell.Equals("Item ID", StringComparison.OrdinalIgnoreCase) ||
                                    firstCell.Equals("ItemId", StringComparison.OrdinalIgnoreCase) ||
                                    firstCell.Equals("ID", StringComparison.OrdinalIgnoreCase)) ? 2 : 1;

                    for (int row = startRow; row <= lastRow; row++)
                    {
                        string id = worksheet.Cell(row, 1).GetValue<string>().Trim();
                        string name = worksheet.Cell(row, 2).GetValue<string>().Trim();

                        if (string.IsNullOrWhiteSpace(id) && string.IsNullOrWhiteSpace(name))
                            continue;

                        int.TryParse(worksheet.Cell(row, 4).GetValue<string>(), out int qty);
                        decimal.TryParse(worksheet.Cell(row, 5).GetValue<string>(), out decimal price);
                        string supplier = worksheet.Cell(row, 6).GetValue<string>().Trim();

                        inventoryList.Add(new InventoryItem
                        {
                            ItemId = id,
                            ItemName = name,
                            Category = worksheet.Cell(row, 3).GetValue<string>().Trim(),
                            Quantity = qty,
                            UnitPrice = price,
                            SupplierName = string.IsNullOrWhiteSpace(supplier) ? defaultSupplier : supplier
                        });
                    }
                }

                lblStatus.Text = $"Loaded {inventoryList.Count} item(s) from '{Path.GetFileName(excelFilePath)}'.";
            }
            catch (IOException)
            {
                MessageBox.Show("Please close the Excel file if it is open in Excel, then click Reload.",
                    "File In Use", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error reading Excel file: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void WriteInventoryToExcel()
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Inventory");

                worksheet.Cell(1, 1).Value = "Item ID";
                worksheet.Cell(1, 2).Value = "Item Name";
                worksheet.Cell(1, 3).Value = "Category";
                worksheet.Cell(1, 4).Value = "Quantity";
                worksheet.Cell(1, 5).Value = "Unit Price";
                worksheet.Cell(1, 6).Value = "Supplier Name";

                var headerRange = worksheet.Range(1, 1, 1, 6);
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#174d32");
                headerRange.Style.Font.FontColor = XLColor.White;

                for (int i = 0; i < inventoryList.Count; i++)
                {
                    int rowNum = i + 2;
                    var item = inventoryList[i];
                    worksheet.Cell(rowNum, 1).Value = item.ItemId;
                    worksheet.Cell(rowNum, 2).Value = item.ItemName;
                    worksheet.Cell(rowNum, 3).Value = item.Category;
                    worksheet.Cell(rowNum, 4).Value = item.Quantity;
                    worksheet.Cell(rowNum, 5).Value = item.UnitPrice;
                    worksheet.Cell(rowNum, 6).Value = item.SupplierName;
                }

                worksheet.Columns().AdjustToContents();
                workbook.SaveAs(excelFilePath);
            }
        }

        private void RefreshGrid()
        {
            dgvInventory.DataSource = null;
            dgvInventory.DataSource = inventoryList.Select(x => new
            {
                x.ItemId,
                x.ItemName,
                x.Category,
                x.Quantity,
                x.UnitPrice,
                x.SupplierName
            }).ToList();

            selectedRowIndex = -1;
        }

        private bool TryReadFormInputs(out InventoryItem item)
        {
            item = null;

            string id = txtItemId.Text.Trim();
            string name = txtItemName.Text.Trim();
            string category = txtCategory.Text.Trim();
            string supplier = string.IsNullOrWhiteSpace(txtSupplierName.Text) ? "Supplier" : txtSupplierName.Text.Trim();

            if (string.IsNullOrWhiteSpace(id) || string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter both Item ID and Item Name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(txtQuantity.Text.Trim(), out int qty) || qty < 0)
            {
                MessageBox.Show("Please enter a valid non-negative Quantity.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(txtUnitPrice.Text.Trim(), out decimal price) || price < 0)
            {
                MessageBox.Show("Please enter a valid non-negative Unit Price.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            item = new InventoryItem
            {
                ItemId = id,
                ItemName = name,
                Category = string.IsNullOrWhiteSpace(category) ? "General" : category,
                Quantity = qty,
                UnitPrice = price,
                SupplierName = supplier
            };

            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!TryReadFormInputs(out InventoryItem newItem))
                return;

            inventoryList.Add(newItem);
            RefreshGrid();
            ClearInputs();
            lblStatus.Text = $"Added '{newItem.ItemName}'. Click 'Save to Excel' to save changes.";
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedRowIndex < 0 || selectedRowIndex >= inventoryList.Count)
            {
                MessageBox.Show("Please select a row from the table to update.", "Select Row", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!TryReadFormInputs(out InventoryItem updatedItem))
                return;

            inventoryList[selectedRowIndex] = updatedItem;
            RefreshGrid();
            ClearInputs();
            lblStatus.Text = $"Updated row {selectedRowIndex + 1}. Click 'Save to Excel' to save.";
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedRowIndex < 0 || selectedRowIndex >= inventoryList.Count)
            {
                MessageBox.Show("Please select a row from the table to delete.", "Select Row", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var removed = inventoryList[selectedRowIndex];
            inventoryList.RemoveAt(selectedRowIndex);
            RefreshGrid();
            ClearInputs();
            lblStatus.Text = $"Removed '{removed.ItemName}'. Click 'Save to Excel' to save.";
        }

        private void btnSaveExcel_Click(object sender, EventArgs e)
        {
            try
            {
                WriteInventoryToExcel();
                lblStatus.Text = $"Saved {inventoryList.Count} item(s) to '{Path.GetFileName(excelFilePath)}' at {DateTime.Now:HH:mm:ss}.";
                MessageBox.Show($"Inventory saved to:\n{excelFilePath}", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (IOException)
            {
                MessageBox.Show("Cannot save because the Excel file is open in another program. Close Excel and try again.",
                    "File Locked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving Excel file: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvInventory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= inventoryList.Count)
                return;

            selectedRowIndex = e.RowIndex;
            var item = inventoryList[selectedRowIndex];

            txtItemId.Text = item.ItemId;
            txtItemName.Text = item.ItemName;
            txtCategory.Text = item.Category;
            txtQuantity.Text = item.Quantity.ToString();
            txtUnitPrice.Text = item.UnitPrice.ToString("0.##");
            txtSupplierName.Text = item.SupplierName;
        }

        private void ClearInputs()
        {
            txtItemId.Clear();
            txtItemName.Clear();
            txtCategory.Clear();
            txtQuantity.Clear();
            txtUnitPrice.Clear();
            selectedRowIndex = -1;
        }

        private void ManageInventoryForm_Load(object sender, EventArgs e)
        {

        }
    }
}