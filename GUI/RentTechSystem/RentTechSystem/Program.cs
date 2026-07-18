using Microsoft.Data.SqlClient;



using System;

// comment for PR Req.

using System.Data;







using System.Drawing;



using System.Linq;



using System.Windows.Forms;







namespace RentTechGUI



{



    // ============================================================================



    // PRICING ENGINE - Dynamic Pricing Logic



    // ============================================================================



    public class PricingEngine



    {



        public enum DemandTier { PURI, AURI, NURI, OnDemand }







        public decimal CalculateAppliedDailyRate(



            decimal baseDailyRate,



            int modelYear,



            string condition,



            DemandTier demandTier,



            int rentalDays)



        {



            decimal price = baseDailyRate;







            // Model Year Factor



            int currentYear = DateTime.Now.Year;



            int age = currentYear - modelYear;



            decimal yearFactor = age switch



            {



                0 => 1.4m,



                1 => 1.3m,



                2 => 1.2m,



                3 => 1.1m,



                4 => 1.0m,



                5 => 0.9m,



                6 => 0.8m,



                7 => 0.7m,



                8 => 0.6m,



                _ => 0.5m



            };



            price *= yearFactor;







            // Condition Factor



            decimal conditionFactor = condition?.ToLower() switch



            {



                "new" => 1.3m,



                "excellent" => 1.2m,



                "good" => 1.0m,



                "fair" => 0.8m,



                "poor" => 0.6m,



                _ => 1.0m



            };



            price *= conditionFactor;







            // Demand Tier Factor



            decimal demandFactor = demandTier switch



            {



                DemandTier.OnDemand => 1.5m,



                DemandTier.NURI => 1.3m,



                DemandTier.AURI => 1.1m,



                DemandTier.PURI => 0.9m,



                _ => 1.0m



            };



            price *= demandFactor;







            // Rental Duration Discount



            decimal durationFactor = rentalDays switch



            {



                >= 30 => 0.7m,



                >= 14 => 0.85m,



                >= 7 => 0.9m,



                >= 3 => 0.95m,



                _ => 1.0m



            };



            price *= durationFactor;







            return Math.Round(price, 2);



        }







        public decimal ApplyPromotion(decimal totalAmount, decimal discountValue)



        {



            decimal discount = totalAmount * (discountValue / 100);



            return Math.Round(totalAmount - discount, 2);



        }



    }







    // ============================================================================



    // DATABASE HELPER



    // ============================================================================



    public static class DatabaseHelper



    {



        // هام: قم بتغيير اسم السيرفر هنا لاسم السيرفر الخاص بك



        // مثال: Server=DESKTOP-XYZ\\SQLEXPRESS



        // أو اتركه (.) إذا كان Localhost



        private static string connectionString =



            @"Server=DESKTOP-VL0PHN1\SQLEXPRESS;Database=RentTechDB;Integrated Security=true;TrustServerCertificate=True;";







        public static SqlConnection GetConnection()



        {



            return new SqlConnection(connectionString);



        }







        public static DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)



        {



            using (var conn = GetConnection())



            {



                using (var cmd = new SqlCommand(query, conn))



                {



                    if (parameters != null)



                        cmd.Parameters.AddRange(parameters);







                    var adapter = new SqlDataAdapter(cmd);



                    var dt = new DataTable();



                    adapter.Fill(dt);



                    return dt;



                }



            }



        }







        public static int ExecuteNonQuery(string query, SqlParameter[] parameters = null)



        {



            using (var conn = GetConnection())



            {



                conn.Open();



                using (var cmd = new SqlCommand(query, conn))



                {



                    if (parameters != null)



                        cmd.Parameters.AddRange(parameters);







                    return cmd.ExecuteNonQuery();



                }



            }



        }



    }







    // ============================================================================



    // MAIN FORM - Dashboard



    // ============================================================================



    public class MainForm : Form



    {



        private MenuStrip menuStrip;



        private StatusStrip statusStrip;



        private Panel mainPanel;







        public MainForm()



        {



            InitializeComponent();



        }







        private void InitializeComponent()



        {



            this.Text = "RentTech - Equipment Rental Management";



            this.Size = new Size(1200, 800);



            this.StartPosition = FormStartPosition.CenterScreen;







            // Menu Strip



            menuStrip = new MenuStrip();







            var equipmentMenu = new ToolStripMenuItem("Equipment");



            equipmentMenu.DropDownItems.Add("Browse Equipment", null, (s, e) =>



                OpenForm(new EquipmentBrowseForm()));



            equipmentMenu.DropDownItems.Add("Add Equipment", null, (s, e) =>



                OpenForm(new EquipmentForm()));



            equipmentMenu.DropDownItems.Add("Maintenance Logs", null, (s, e) =>



                OpenForm(new MaintenanceForm()));







            var ordersMenu = new ToolStripMenuItem("Orders");



            ordersMenu.DropDownItems.Add("New Order", null, (s, e) =>



                OpenForm(new OrderForm()));



            ordersMenu.DropDownItems.Add("View Orders", null, (s, e) =>



                OpenForm(new OrdersListForm()));







            var customersMenu = new ToolStripMenuItem("Customers");



            customersMenu.DropDownItems.Add("Manage Customers", null, (s, e) =>



                OpenForm(new CustomerForm()));







            var promotionsMenu = new ToolStripMenuItem("Promotions");



            promotionsMenu.DropDownItems.Add("Manage Promotions", null, (s, e) =>



                OpenForm(new PromotionForm()));







            var reportsMenu = new ToolStripMenuItem("Reports");



            reportsMenu.DropDownItems.Add("Revenue Report", null, (s, e) =>



                OpenForm(new RevenueReportForm()));



            reportsMenu.DropDownItems.Add("Equipment Usage", null, (s, e) =>



                OpenForm(new EquipmentUsageForm()));







            menuStrip.Items.AddRange(new ToolStripMenuItem[] {



                equipmentMenu, ordersMenu, customersMenu, promotionsMenu, reportsMenu



            });







            // Status Strip



            statusStrip = new StatusStrip();



            statusStrip.Items.Add($"Connected to RentTechDB | User: Admin | {DateTime.Now:yyyy-MM-dd}");







            // Main Panel



            mainPanel = new Panel



            {



                Dock = DockStyle.Fill,



                BackColor = Color.FromArgb(240, 240, 240)



            };







            var welcomeLabel = new Label



            {



                Text = "Welcome to RentTech\nEquipment Rental Management System",



                Font = new Font("Segoe UI", 24, FontStyle.Bold),



                AutoSize = true,



                Location = new Point(50, 100),



                ForeColor = Color.FromArgb(41, 128, 185)



            };



            mainPanel.Controls.Add(welcomeLabel);







            // Dashboard Cards



            AddDashboardCards();







            this.Controls.Add(mainPanel);



            this.Controls.Add(statusStrip);



            this.Controls.Add(menuStrip);



            this.MainMenuStrip = menuStrip;



        }







        private void AddDashboardCards()



        {



            var cardsPanel = new FlowLayoutPanel



            {



                Location = new Point(50, 200),



                Size = new Size(1100, 400),



                FlowDirection = FlowDirection.LeftToRight



            };







            cardsPanel.Controls.Add(CreateCard("Available Equipment", "42", Color.FromArgb(46, 204, 113)));



            cardsPanel.Controls.Add(CreateCard("Active Orders", "18", Color.FromArgb(52, 152, 219)));



            cardsPanel.Controls.Add(CreateCard("Total Revenue", "EGP 294K", Color.FromArgb(155, 89, 182)));



            cardsPanel.Controls.Add(CreateCard("Pending Returns", "5", Color.FromArgb(230, 126, 34)));







            mainPanel.Controls.Add(cardsPanel);



        }







        private Panel CreateCard(string title, string value, Color color)



        {



            var card = new Panel



            {



                Size = new Size(250, 150),



                BackColor = Color.White,



                Margin = new Padding(10)



            };



            card.Paint += (s, e) => {



                e.Graphics.DrawRectangle(new Pen(Color.LightGray, 1),



                    0, 0, card.Width - 1, card.Height - 1);



            };







            var titleLabel = new Label



            {



                Text = title,



                Font = new Font("Segoe UI", 12),



                Location = new Point(15, 15),



                Size = new Size(220, 25),



                ForeColor = Color.Gray



            };







            var valueLabel = new Label



            {



                Text = value,



                Font = new Font("Segoe UI", 28, FontStyle.Bold),



                Location = new Point(15, 50),



                Size = new Size(220, 50),



                ForeColor = color



            };







            card.Controls.Add(titleLabel);



            card.Controls.Add(valueLabel);







            return card;



        }







        private void OpenForm(Form form)



        {



            form.ShowDialog();



        }



    }







    // ============================================================================



    // EQUIPMENT BROWSE FORM



    // ============================================================================



    public class EquipmentBrowseForm : Form



    {



        private DataGridView dgvEquipment;



        private ComboBox cmbCategory;



        private ComboBox cmbDemandTier;



        private NumericUpDown numRentalDays;



        private Button btnCalculatePrice;



        private Label lblCalculatedPrice;



        private PricingEngine pricingEngine;







        public EquipmentBrowseForm()



        {



            pricingEngine = new PricingEngine();



            InitializeComponent();



            LoadEquipment();



        }







        private void InitializeComponent()



        {



            this.Text = "Browse Equipment & Calculate Pricing";



            this.Size = new Size(1000, 700);



            this.StartPosition = FormStartPosition.CenterScreen;







            var lblCategory = new Label



            {



                Text = "Category:",



                Location = new Point(20, 20),



                Size = new Size(100, 25)



            };







            cmbCategory = new ComboBox



            {



                Location = new Point(120, 20),



                Size = new Size(200, 25),



                DropDownStyle = ComboBoxStyle.DropDownList



            };



            cmbCategory.Items.Add("All Categories");



            cmbCategory.SelectedIndex = 0;



            cmbCategory.SelectedIndexChanged += (s, e) => LoadEquipment();







            var pricingPanel = new GroupBox



            {



                Text = "Dynamic Pricing Calculator",



                Location = new Point(20, 60),



                Size = new Size(940, 100)



            };







            var lblDemand = new Label



            {



                Text = "Demand Tier:",



                Location = new Point(10, 30),



                Size = new Size(100, 25)



            };







            cmbDemandTier = new ComboBox



            {



                Location = new Point(110, 30),



                Size = new Size(150, 25),



                DropDownStyle = ComboBoxStyle.DropDownList



            };



            cmbDemandTier.Items.AddRange(new object[] { "PURI", "AURI", "NURI", "OnDemand" });



            cmbDemandTier.SelectedIndex = 0;







            var lblDays = new Label



            {



                Text = "Rental Days:",



                Location = new Point(280, 30),



                Size = new Size(100, 25)



            };







            numRentalDays = new NumericUpDown



            {



                Location = new Point(380, 30),



                Size = new Size(100, 25),



                Minimum = 1,



                Maximum = 365,



                Value = 1



            };







            btnCalculatePrice = new Button



            {



                Text = "Calculate Price",



                Location = new Point(500, 28),



                Size = new Size(120, 30),



                BackColor = Color.FromArgb(52, 152, 219),



                ForeColor = Color.White,



                FlatStyle = FlatStyle.Flat



            };



            btnCalculatePrice.Click += BtnCalculatePrice_Click;







            lblCalculatedPrice = new Label



            {



                Text = "Select equipment to calculate price",



                Location = new Point(10, 65),



                Size = new Size(900, 25),



                Font = new Font("Segoe UI", 11, FontStyle.Bold),



                ForeColor = Color.FromArgb(46, 204, 113)



            };







            pricingPanel.Controls.AddRange(new Control[] {



                lblDemand, cmbDemandTier, lblDays, numRentalDays,



                btnCalculatePrice, lblCalculatedPrice



            });







            dgvEquipment = new DataGridView



            {



                Location = new Point(20, 170),



                Size = new Size(940, 450),



                AllowUserToAddRows = false,



                AllowUserToDeleteRows = false,



                ReadOnly = true,



                SelectionMode = DataGridViewSelectionMode.FullRowSelect,



                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill



            };







            this.Controls.AddRange(new Control[] {



                lblCategory, cmbCategory, pricingPanel, dgvEquipment



            });







            LoadCategories();



        }







        private void LoadCategories()



        {



            var query = "SELECT CategoryId, CategoryName FROM Category";



            var dt = DatabaseHelper.ExecuteQuery(query);







            foreach (DataRow row in dt.Rows)



            {



                cmbCategory.Items.Add($"{row["CategoryName"]} (ID: {row["CategoryId"]})");



            }



        }







        private void LoadEquipment()



        {



            var query = @"



                SELECT 



                    e.EquipId,



                    e.SerialNumber,



                    e.ModelName,



                    e.Description,



                    YEAR(e.PurchaseDate) as ModelYear,



                    e.Condition,



                    e.CurrentStatus,



                    c.CategoryName,



                    c.BaseDailyRate



                FROM Equipment e



                INNER JOIN Category c ON e.CategoryId = c.CategoryId



                WHERE e.CurrentStatus = 'Available'";







            if (cmbCategory.SelectedIndex > 0)



            {



                var categoryId = cmbCategory.SelectedItem.ToString()



                    .Split(new[] { "(ID: ", ")" }, StringSplitOptions.None)[1];



                query += $" AND c.CategoryId = {categoryId}";



            }







            dgvEquipment.DataSource = DatabaseHelper.ExecuteQuery(query);







            if (dgvEquipment.Columns.Count > 0)



            {



                dgvEquipment.Columns["EquipId"].HeaderText = "ID";



                dgvEquipment.Columns["SerialNumber"].HeaderText = "Serial #";



                dgvEquipment.Columns["ModelName"].HeaderText = "Model";



                dgvEquipment.Columns["BaseDailyRate"].HeaderText = "Base Rate (EGP)";



                dgvEquipment.Columns["BaseDailyRate"].DefaultCellStyle.Format = "N2";



            }



        }







        private void BtnCalculatePrice_Click(object sender, EventArgs e)



        {



            if (dgvEquipment.SelectedRows.Count == 0)



            {



                MessageBox.Show("Please select equipment first", "Selection Required",



                    MessageBoxButtons.OK, MessageBoxIcon.Warning);



                return;



            }







            var row = dgvEquipment.SelectedRows[0];



            var baseDailyRate = Convert.ToDecimal(row.Cells["BaseDailyRate"].Value);



            var modelYear = Convert.ToInt32(row.Cells["ModelYear"].Value);



            var condition = row.Cells["Condition"].Value.ToString();



            var demandTier = (PricingEngine.DemandTier)Enum.Parse(



                typeof(PricingEngine.DemandTier), cmbDemandTier.SelectedItem.ToString());



            var rentalDays = (int)numRentalDays.Value;







            var appliedRate = pricingEngine.CalculateAppliedDailyRate(



                baseDailyRate, modelYear, condition, demandTier, rentalDays);



            var totalAmount = appliedRate * rentalDays;







            lblCalculatedPrice.Text = $"Applied Daily Rate: EGP {appliedRate:N2} | " +



                $"Total for {rentalDays} days: EGP {totalAmount:N2} | " +



                $"Base Rate: EGP {baseDailyRate:N2} | " +



                $"Pricing Factors: Year({modelYear}), Condition({condition}), Demand({demandTier})";



        }



    }







    // ============================================================================



    // ORDER FORM



    // ============================================================================



    public class OrderForm : Form



    {



        private ComboBox cmbCustomer;



        private ComboBox cmbEmployee;



        private ComboBox cmbPromotion;



        private DateTimePicker dtpRequiredDate;



        private DataGridView dgvOrderItems;



        private Label lblTotalAmount;



        private Button btnAddItem;



        private Button btnSaveOrder;



        private PricingEngine pricingEngine;







        public OrderForm()



        {



            pricingEngine = new PricingEngine();



            InitializeComponent();



            LoadData();



        }







        private void InitializeComponent()



        {



            this.Text = "Create New Rental Order";



            this.Size = new Size(900, 700);



            this.StartPosition = FormStartPosition.CenterScreen;







            var lblCustomer = new Label



            {



                Text = "Customer:",



                Location = new Point(20, 20),



                Size = new Size(100, 25)



            };







            cmbCustomer = new ComboBox



            {



                Location = new Point(130, 20),



                Size = new Size(300, 25),



                DropDownStyle = ComboBoxStyle.DropDownList



            };







            var lblEmployee = new Label



            {



                Text = "Employee:",



                Location = new Point(20, 60),



                Size = new Size(100, 25)



            };







            cmbEmployee = new ComboBox



            {



                Location = new Point(130, 60),



                Size = new Size(300, 25),



                DropDownStyle = ComboBoxStyle.DropDownList



            };







            var lblDate = new Label



            {



                Text = "Required Date:",



                Location = new Point(20, 100),



                Size = new Size(100, 25)



            };







            dtpRequiredDate = new DateTimePicker



            {



                Location = new Point(130, 100),



                Size = new Size(200, 25),



                MinDate = DateTime.Now



            };







            var lblPromo = new Label



            {



                Text = "Promotion:",



                Location = new Point(20, 140),



                Size = new Size(100, 25)



            };







            cmbPromotion = new ComboBox



            {



                Location = new Point(130, 140),



                Size = new Size(300, 25),



                DropDownStyle = ComboBoxStyle.DropDownList



            };



            cmbPromotion.SelectedIndexChanged += (s, e) => CalculateTotal();







            var lblItems = new Label



            {



                Text = "Order Items:",



                Location = new Point(20, 180),



                Size = new Size(100, 25),



                Font = new Font("Segoe UI", 10, FontStyle.Bold)



            };







            btnAddItem = new Button



            {



                Text = "Add Equipment",



                Location = new Point(700, 178),



                Size = new Size(150, 30),



                BackColor = Color.FromArgb(46, 204, 113),



                ForeColor = Color.White,



                FlatStyle = FlatStyle.Flat



            };



            btnAddItem.Click += BtnAddItem_Click;







            dgvOrderItems = new DataGridView



            {



                Location = new Point(20, 220),



                Size = new Size(830, 300),



                AllowUserToAddRows = false,



                SelectionMode = DataGridViewSelectionMode.FullRowSelect



            };







            dgvOrderItems.Columns.Add("EquipId", "Equipment ID");



            dgvOrderItems.Columns.Add("SerialNumber", "Serial Number");



            dgvOrderItems.Columns.Add("ModelName", "Model");



            dgvOrderItems.Columns.Add("RentalDays", "Rental Days");



            dgvOrderItems.Columns.Add("AppliedRate", "Daily Rate (EGP)");



            dgvOrderItems.Columns.Add("Amount", "Amount (EGP)");







            var btnDelete = new DataGridViewButtonColumn



            {



                HeaderText = "Action",



                Text = "Remove",



                UseColumnTextForButtonValue = true



            };



            dgvOrderItems.Columns.Add(btnDelete);



            dgvOrderItems.CellContentClick += DgvOrderItems_CellContentClick;







            lblTotalAmount = new Label



            {



                Text = "Total Amount: EGP 0.00",



                Location = new Point(20, 540),



                Size = new Size(400, 30),



                Font = new Font("Segoe UI", 14, FontStyle.Bold),



                ForeColor = Color.FromArgb(52, 152, 219)



            };







            btnSaveOrder = new Button



            {



                Text = "Create Order",



                Location = new Point(700, 535),



                Size = new Size(150, 40),



                BackColor = Color.FromArgb(52, 152, 219),



                ForeColor = Color.White,



                FlatStyle = FlatStyle.Flat,



                Font = new Font("Segoe UI", 11, FontStyle.Bold)



            };



            btnSaveOrder.Click += BtnSaveOrder_Click;







            this.Controls.AddRange(new Control[] {



                lblCustomer, cmbCustomer, lblEmployee, cmbEmployee,



                lblDate, dtpRequiredDate, lblPromo, cmbPromotion,



                lblItems, btnAddItem, dgvOrderItems,



                lblTotalAmount, btnSaveOrder



            });



        }







        private void LoadData()



        {



            var customers = DatabaseHelper.ExecuteQuery(



                "SELECT CustId, CompanyName, Email FROM Customer");



            cmbCustomer.DisplayMember = "CompanyName";



            cmbCustomer.ValueMember = "CustId";



            cmbCustomer.DataSource = customers;







            var employees = DatabaseHelper.ExecuteQuery(



                "SELECT EmpId, FName + ' ' + LName as FullName FROM Employee WHERE IsActive = 1");



            cmbEmployee.DisplayMember = "FullName";



            cmbEmployee.ValueMember = "EmpId";



            cmbEmployee.DataSource = employees;







            var promotions = DatabaseHelper.ExecuteQuery(@"



                SELECT PromoId, PromoCode + ' (' + CAST(DisValue as VARCHAR) + '% off)' as Display



                FROM Promotion 



                WHERE IsActive = 1 AND GETDATE() BETWEEN StartDate AND EndDate");







            var dt = new DataTable();



            dt.Columns.Add("PromoId", typeof(int));



            dt.Columns.Add("Display", typeof(string));



            dt.Rows.Add(DBNull.Value, "No Promotion");







            foreach (DataRow row in promotions.Rows)



            {



                dt.Rows.Add(row["PromoId"], row["Display"]);



            }







            cmbPromotion.DisplayMember = "Display";



            cmbPromotion.ValueMember = "PromoId";



            cmbPromotion.DataSource = dt;



        }







        private void BtnAddItem_Click(object sender, EventArgs e)



        {



            using (var selectForm = new EquipmentSelectionForm())



            {



                if (selectForm.ShowDialog() == DialogResult.OK)



                {



                    var equipment = selectForm.SelectedEquipment;



                    var rentalDays = selectForm.RentalDays;



                    var appliedRate = selectForm.AppliedRate;







                    dgvOrderItems.Rows.Add(



                        equipment["EquipId"],



                        equipment["SerialNumber"],



                        equipment["ModelName"],



                        rentalDays,



                        appliedRate.ToString("N2"),



                        (appliedRate * rentalDays).ToString("N2")



                    );







                    CalculateTotal();



                }



            }



        }







        private void DgvOrderItems_CellContentClick(object sender, DataGridViewCellEventArgs e)



        {



            if (e.ColumnIndex == dgvOrderItems.Columns.Count - 1 && e.RowIndex >= 0)



            {



                dgvOrderItems.Rows.RemoveAt(e.RowIndex);



                CalculateTotal();



            }



        }







        private void CalculateTotal()



        {



            decimal total = 0;



            foreach (DataGridViewRow row in dgvOrderItems.Rows)



            {



                if (row.Cells["Amount"].Value != null)



                {



                    total += decimal.Parse(row.Cells["Amount"].Value.ToString());



                }



            }







            if (cmbPromotion.SelectedValue != DBNull.Value)



            {



                var promoId = Convert.ToInt32(cmbPromotion.SelectedValue);



                var promoQuery = $"SELECT DisValue FROM Promotion WHERE PromoId = {promoId}";



                var promoData = DatabaseHelper.ExecuteQuery(promoQuery);







                if (promoData.Rows.Count > 0)



                {



                    var discountValue = Convert.ToDecimal(promoData.Rows[0]["DisValue"]);



                    var discountedTotal = pricingEngine.ApplyPromotion(total, discountValue);



                    lblTotalAmount.Text = $"Total: EGP {total:N2} - Discount: {discountValue}% = EGP {discountedTotal:N2}";



                    return;



                }



            }







            lblTotalAmount.Text = $"Total Amount: EGP {total:N2}";



        }







        private void BtnSaveOrder_Click(object sender, EventArgs e)



        {



            if (dgvOrderItems.Rows.Count == 0)



            {



                MessageBox.Show("Please add at least one equipment item", "Validation Error",



                    MessageBoxButtons.OK, MessageBoxIcon.Warning);



                return;



            }







            try



            {



                decimal total = 0;



                foreach (DataGridViewRow row in dgvOrderItems.Rows)



                {



                    total += decimal.Parse(row.Cells["Amount"].Value.ToString());



                }







                if (cmbPromotion.SelectedValue != DBNull.Value)



                {



                    var promoId = Convert.ToInt32(cmbPromotion.SelectedValue);



                    var promoData = DatabaseHelper.ExecuteQuery(



                        $"SELECT DisValue FROM Promotion WHERE PromoId = {promoId}");







                    if (promoData.Rows.Count > 0)



                    {



                        var discountValue = Convert.ToDecimal(promoData.Rows[0]["DisValue"]);



                        total = pricingEngine.ApplyPromotion(total, discountValue);



                    }



                }







                var addressQuery = $@"



                    SELECT TOP 1 AddressId FROM CustAddress 



                    WHERE CustId = {cmbCustomer.SelectedValue}";



                var addressData = DatabaseHelper.ExecuteQuery(addressQuery);



                var addressId = Convert.ToInt32(addressData.Rows[0]["AddressId"]);







                var orderInsert = @"



                    INSERT INTO RentalOrder 



                    (EmpId, RequiredDate, PromoId, TotalAmount, CustId, OrderStatus, PaymentStatus, AddressId)



                    OUTPUT INSERTED.OrderId



                    VALUES (@EmpId, @RequiredDate, @PromoId, @TotalAmount, @CustId, 'Pending', 'Pending', @AddressId)";







                var orderParams = new SqlParameter[] {



                    new SqlParameter("@EmpId", cmbEmployee.SelectedValue),



                    new SqlParameter("@RequiredDate", dtpRequiredDate.Value),



                    new SqlParameter("@PromoId", cmbPromotion.SelectedValue == DBNull.Value ?



                        (object)DBNull.Value : cmbPromotion.SelectedValue),



                    new SqlParameter("@TotalAmount", total),



                    new SqlParameter("@CustId", cmbCustomer.SelectedValue),



                    new SqlParameter("@AddressId", addressId)



                };







                var orderIdResult = DatabaseHelper.ExecuteQuery(orderInsert, orderParams);



                var orderId = Convert.ToInt32(orderIdResult.Rows[0]["OrderId"]);







                foreach (DataGridViewRow row in dgvOrderItems.Rows)



                {



                    var detailInsert = @"



                        INSERT INTO RentalOrderDetails 



                        (OrderId, EquipId, ReturnDate, AppliedDailyRate, RentStartDate)



                        VALUES (@OrderId, @EquipId, @ReturnDate, @AppliedRate, @StartDate)";







                    var rentalDays = Convert.ToInt32(row.Cells["RentalDays"].Value);



                    var returnDate = DateTime.Now.AddDays(rentalDays);







                    var detailParams = new SqlParameter[] {



                        new SqlParameter("@OrderId", orderId),



                        new SqlParameter("@EquipId", row.Cells["EquipId"].Value),



                        new SqlParameter("@ReturnDate", returnDate),



                        new SqlParameter("@AppliedRate", decimal.Parse(row.Cells["AppliedRate"].Value.ToString())),



                        new SqlParameter("@StartDate", DateTime.Now.Date)



                    };







                    DatabaseHelper.ExecuteNonQuery(detailInsert, detailParams);







                    var updateEquip = $"UPDATE Equipment SET CurrentStatus = 'Rented' WHERE EquipId = {row.Cells["EquipId"].Value}";



                    DatabaseHelper.ExecuteNonQuery(updateEquip);



                }







                MessageBox.Show($"Order #{orderId} created successfully!\nTotal: EGP {total:N2}",



                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);







                this.DialogResult = DialogResult.OK;



                this.Close();



            }



            catch (Exception ex)



            {



                MessageBox.Show($"Error creating order: {ex.Message}", "Error",



                    MessageBoxButtons.OK, MessageBoxIcon.Error);



            }



        }



    }







    // ============================================================================



    // EQUIPMENT SELECTION DIALOG



    // ============================================================================



    public class EquipmentSelectionForm : Form



    {



        private DataGridView dgvEquipment;



        private ComboBox cmbDemandTier;



        private NumericUpDown numRentalDays;



        private Button btnSelect;



        private PricingEngine pricingEngine;







        public DataRow SelectedEquipment { get; private set; }



        public int RentalDays { get; private set; }



        public decimal AppliedRate { get; private set; }







        public EquipmentSelectionForm()



        {



            pricingEngine = new PricingEngine();



            InitializeComponent();



            LoadEquipment();



        }







        private void InitializeComponent()



        {



            this.Text = "Select Equipment";



            this.Size = new Size(900, 600);



            this.StartPosition = FormStartPosition.CenterParent;







            var lblDemand = new Label



            {



                Text = "Demand Tier:",



                Location = new Point(20, 20),



                Size = new Size(100, 25)



            };







            cmbDemandTier = new ComboBox



            {



                Location = new Point(130, 20),



                Size = new Size(150, 25),



                DropDownStyle = ComboBoxStyle.DropDownList



            };



            cmbDemandTier.Items.AddRange(new object[] { "PURI", "AURI", "NURI", "OnDemand" });



            cmbDemandTier.SelectedIndex = 2; // Default to NURI







            var lblDays = new Label



            {



                Text = "Rental Days:",



                Location = new Point(300, 20),



                Size = new Size(100, 25)



            };







            numRentalDays = new NumericUpDown



            {



                Location = new Point(410, 20),



                Size = new Size(100, 25),



                Minimum = 1,



                Maximum = 365,



                Value = 7



            };







            dgvEquipment = new DataGridView



            {



                Location = new Point(20, 60),



                Size = new Size(840, 420),



                AllowUserToAddRows = false,



                AllowUserToDeleteRows = false,



                ReadOnly = true,



                SelectionMode = DataGridViewSelectionMode.FullRowSelect,



                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill



            };







            btnSelect = new Button



            {



                Text = "Select Equipment",



                Location = new Point(700, 500),



                Size = new Size(160, 40),



                BackColor = Color.FromArgb(46, 204, 113),



                ForeColor = Color.White,



                FlatStyle = FlatStyle.Flat,



                Font = new Font("Segoe UI", 11, FontStyle.Bold)



            };



            btnSelect.Click += BtnSelect_Click;







            this.Controls.AddRange(new Control[] {



                lblDemand, cmbDemandTier, lblDays, numRentalDays,



                dgvEquipment, btnSelect



            });



        }







        private void LoadEquipment()



        {



            var query = @"



                SELECT 



                    e.EquipId,



                    e.SerialNumber,



                    e.ModelName,



                    e.Description,



                    YEAR(e.PurchaseDate) as ModelYear,



                    e.Condition,



                    c.CategoryName,



                    c.BaseDailyRate



                FROM Equipment e



                INNER JOIN Category c ON e.CategoryId = c.CategoryId



                WHERE e.CurrentStatus = 'Available'";







            dgvEquipment.DataSource = DatabaseHelper.ExecuteQuery(query);



        }







        private void BtnSelect_Click(object sender, EventArgs e)



        {



            if (dgvEquipment.SelectedRows.Count == 0)



            {



                MessageBox.Show("Please select equipment", "Selection Required",



                    MessageBoxButtons.OK, MessageBoxIcon.Warning);



                return;



            }







            var row = dgvEquipment.SelectedRows[0];



            var baseDailyRate = Convert.ToDecimal(row.Cells["BaseDailyRate"].Value);



            var modelYear = Convert.ToInt32(row.Cells["ModelYear"].Value);



            var condition = row.Cells["Condition"].Value.ToString();



            var demandTier = (PricingEngine.DemandTier)Enum.Parse(



                typeof(PricingEngine.DemandTier), cmbDemandTier.SelectedItem.ToString());







            RentalDays = (int)numRentalDays.Value;



            AppliedRate = pricingEngine.CalculateAppliedDailyRate(



                baseDailyRate, modelYear, condition, demandTier, RentalDays);







            var equipQuery = $@"



                SELECT * FROM Equipment e



                INNER JOIN Category c ON e.CategoryId = c.CategoryId



                WHERE e.EquipId = {row.Cells["EquipId"].Value}";







            var equipData = DatabaseHelper.ExecuteQuery(equipQuery);



            SelectedEquipment = equipData.Rows[0];







            this.DialogResult = DialogResult.OK;



            this.Close();



        }



    }







    // ============================================================================



    // ADDITIONAL FORMS



    // ============================================================================







    public class EquipmentForm : Form



    {



        public EquipmentForm()



        {



            this.Text = "Add/Edit Equipment";



            this.Size = new Size(600, 500);



            this.StartPosition = FormStartPosition.CenterScreen;



            this.Controls.Add(new Label { Text = "Equipment Form Placeholder", Location = new Point(50, 50), AutoSize = true });



        }



    }







    public class MaintenanceForm : Form



    {



        public MaintenanceForm()



        {



            this.Text = "Maintenance Logs";



            this.Size = new Size(800, 600);



            this.StartPosition = FormStartPosition.CenterScreen;



        }



    }







    // ============================================================================

    // ORDERS LIST FORM (تمت إضافته الآن)

    // ============================================================================

    public class OrdersListForm : Form

    {

        private DataGridView dgvOrders;



        public OrdersListForm()

        {

            this.Text = "View All Orders";

            this.Size = new Size(1000, 600);

            this.StartPosition = FormStartPosition.CenterScreen;



            // إنشاء جدول لعرض البيانات

            dgvOrders = new DataGridView

            {

                Dock = DockStyle.Fill, // يملأ الشاشة

                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,

                ReadOnly = true,

                AllowUserToAddRows = false,

                SelectionMode = DataGridViewSelectionMode.FullRowSelect

            };



            this.Controls.Add(dgvOrders);

            LoadOrders();

        }



        private void LoadOrders()

        {

            // استعلام لجلب الطلبات مع أسماء العملاء والموظفين

            string query = @"

                SELECT 

                    r.OrderId, 

                    c.CompanyName as Customer, 

                    e.FName + ' ' + e.LName as Employee, 

                    r.TotalAmount, 

                    r.RequiredDate, 

                    r.OrderStatus,

                    p.PromoCode

                FROM RentalOrder r

                INNER JOIN Customer c ON r.CustId = c.CustId

                INNER JOIN Employee e ON r.EmpId = e.EmpId

                LEFT JOIN Promotion p ON r.PromoId = p.PromoId

                ORDER BY r.OrderId DESC";



            try

            {

                dgvOrders.DataSource = DatabaseHelper.ExecuteQuery(query);

            }

            catch (Exception ex)

            {

                MessageBox.Show("Error loading orders: " + ex.Message);

            }

        }

    }



    public class CustomerForm : Form



    {



        public CustomerForm()



        {



            this.Text = "Customer Management";



            this.Size = new Size(700, 500);



            this.StartPosition = FormStartPosition.CenterScreen;



        }



    }







    public class PromotionForm : Form



    {



        public PromotionForm()



        {



            this.Text = "Promotion Management";



            this.Size = new Size(700, 500);



            this.StartPosition = FormStartPosition.CenterScreen;



        }



    }







    public class RevenueReportForm : Form



    {



        public RevenueReportForm()



        {



            this.Text = "Revenue Report";



            this.Size = new Size(800, 600);



            this.StartPosition = FormStartPosition.CenterScreen;



        }



    }







    public class EquipmentUsageForm : Form



    {



        public EquipmentUsageForm()



        {



            this.Text = "Equipment Usage Report";



            this.Size = new Size(800, 600);



            this.StartPosition = FormStartPosition.CenterScreen;



        }



    }







    // ============================================================================



    // PROGRAM ENTRY POINT



    // ============================================================================



    static class Program



    {



        [STAThread]



        static void Main()



        {



            Application.SetHighDpiMode(HighDpiMode.SystemAware);



            Application.EnableVisualStyles();



            Application.SetCompatibleTextRenderingDefault(false);



            Application.Run(new MainForm());



        }



    }



}