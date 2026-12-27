namespace CurrencyConverterApp
{
    partial class From1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlSidebar1 = new System.Windows.Forms.Panel();
            this.button8 = new System.Windows.Forms.Button();
            this.btnMenu1 = new System.Windows.Forms.Button();
            this.btnConvert1 = new System.Windows.Forms.Button();
            this.btnHistory1 = new System.Windows.Forms.Button();
            this.btnFavorites1 = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.btnLogout1 = new System.Windows.Forms.Button();
            this.pnlContent1 = new System.Windows.Forms.Panel();
            this.pnlWelcome1 = new System.Windows.Forms.Panel();
            this.pnlRates1 = new System.Windows.Forms.Panel();
            this.pnlRuntimeRates1 = new System.Windows.Forms.Panel();
            this.pnlFavorites = new System.Windows.Forms.Panel();
            this.dgvFavorites = new System.Windows.Forms.DataGridView();
            this.FromCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ToCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnDeleteFavorite = new System.Windows.Forms.Button();
            this.btnUseFavorite = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.lblRateInfo = new System.Windows.Forms.Label();
            this.btnConvert2 = new System.Windows.Forms.Button();
            this.btnAddFavorite = new System.Windows.Forms.Button();
            this.txtConvertedAmount = new System.Windows.Forms.TextBox();
            this.labConvertedAmount = new System.Windows.Forms.Label();
            this.cmbToCurrency1 = new System.Windows.Forms.ComboBox();
            this.labToCurrency = new System.Windows.Forms.Label();
            this.button9 = new System.Windows.Forms.Button();
            this.txtAmount1 = new System.Windows.Forms.TextBox();
            this.labAmount = new System.Windows.Forms.Label();
            this.cmbFromCurrency1 = new System.Windows.Forms.ComboBox();
            this.labFromCurrency = new System.Windows.Forms.Label();
            this.lblLatestDate = new System.Windows.Forms.Label();
            this.lblConvertHeader = new System.Windows.Forms.Label();
            this.lblRatesCount = new System.Windows.Forms.Label();
            this.dgvRates1 = new System.Windows.Forms.DataGridView();
            this.colCode1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPerDollar = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnImportJson = new System.Windows.Forms.Button();
            this.cmbRatesDate = new System.Windows.Forms.ComboBox();
            this.lblRatesDate = new System.Windows.Forms.Label();
            this.lblRatesTitle1 = new System.Windows.Forms.Label();
            this.lblHint = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblWelcome1 = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlSidebar1.SuspendLayout();
            this.pnlContent1.SuspendLayout();
            this.pnlWelcome1.SuspendLayout();
            this.pnlRates1.SuspendLayout();
            this.pnlRuntimeRates1.SuspendLayout();
            this.pnlFavorites.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFavorites)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRates1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlSidebar1
            // 
            this.pnlSidebar1.BackColor = System.Drawing.Color.MidnightBlue;
            this.pnlSidebar1.Controls.Add(this.button8);
            this.pnlSidebar1.Controls.Add(this.btnMenu1);
            this.pnlSidebar1.Controls.Add(this.btnConvert1);
            this.pnlSidebar1.Controls.Add(this.btnHistory1);
            this.pnlSidebar1.Controls.Add(this.btnFavorites1);
            this.pnlSidebar1.Controls.Add(this.button7);
            this.pnlSidebar1.Controls.Add(this.btnLogout1);
            this.pnlSidebar1.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar1.Location = new System.Drawing.Point(0, 0);
            this.pnlSidebar1.Name = "pnlSidebar1";
            this.pnlSidebar1.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.pnlSidebar1.Size = new System.Drawing.Size(200, 611);
            this.pnlSidebar1.TabIndex = 0;
            // 
            // button8
            // 
            this.button8.BackColor = System.Drawing.Color.White;
            this.button8.Location = new System.Drawing.Point(25, 40);
            this.button8.Name = "button8";
            this.button8.Padding = new System.Windows.Forms.Padding(4);
            this.button8.Size = new System.Drawing.Size(150, 46);
            this.button8.TabIndex = 6;
            this.button8.Text = "القائمة";
            this.button8.UseVisualStyleBackColor = false;
            // 
            // btnMenu1
            // 
            this.btnMenu1.BackColor = System.Drawing.Color.White;
            this.btnMenu1.Location = new System.Drawing.Point(25, 150);
            this.btnMenu1.Name = "btnMenu1";
            this.btnMenu1.Padding = new System.Windows.Forms.Padding(4);
            this.btnMenu1.Size = new System.Drawing.Size(150, 46);
            this.btnMenu1.TabIndex = 5;
            this.btnMenu1.Text = "أسعار العملات";
            this.btnMenu1.UseVisualStyleBackColor = false;
            this.btnMenu1.Click += new System.EventHandler(this.btnRates_Click);
            // 
            // btnConvert1
            // 
            this.btnConvert1.BackColor = System.Drawing.Color.White;
            this.btnConvert1.Location = new System.Drawing.Point(25, 205);
            this.btnConvert1.Name = "btnConvert1";
            this.btnConvert1.Padding = new System.Windows.Forms.Padding(4);
            this.btnConvert1.Size = new System.Drawing.Size(150, 46);
            this.btnConvert1.TabIndex = 4;
            this.btnConvert1.Text = "تحويل العملات";
            this.btnConvert1.UseVisualStyleBackColor = false;
            this.btnConvert1.Click += new System.EventHandler(this.btnConvert_Click);
            // 
            // btnHistory1
            // 
            this.btnHistory1.BackColor = System.Drawing.Color.White;
            this.btnHistory1.Location = new System.Drawing.Point(25, 260);
            this.btnHistory1.Name = "btnHistory1";
            this.btnHistory1.Padding = new System.Windows.Forms.Padding(4);
            this.btnHistory1.Size = new System.Drawing.Size(150, 46);
            this.btnHistory1.TabIndex = 3;
            this.btnHistory1.Text = "المفضلة";
            this.btnHistory1.UseVisualStyleBackColor = false;
            this.btnHistory1.Click += new System.EventHandler(this.btnFavoritesNav_Click);
            // 
            // btnFavorites1
            // 
            this.btnFavorites1.BackColor = System.Drawing.Color.White;
            this.btnFavorites1.Location = new System.Drawing.Point(25, 315);
            this.btnFavorites1.Name = "btnFavorites1";
            this.btnFavorites1.Padding = new System.Windows.Forms.Padding(4);
            this.btnFavorites1.Size = new System.Drawing.Size(150, 46);
            this.btnFavorites1.TabIndex = 2;
            this.btnFavorites1.Text = "تحليل التاريخي";
            this.btnFavorites1.UseVisualStyleBackColor = false;
            // 
            // button7
            // 
            this.button7.BackColor = System.Drawing.Color.White;
            this.button7.Location = new System.Drawing.Point(29, 370);
            this.button7.Name = "button7";
            this.button7.Padding = new System.Windows.Forms.Padding(4);
            this.button7.Size = new System.Drawing.Size(150, 46);
            this.button7.TabIndex = 1;
            this.button7.Text = "تسجيل الخروج";
            this.button7.UseVisualStyleBackColor = false;
            this.button7.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnLogout1
            // 
            this.btnLogout1.BackColor = System.Drawing.Color.White;
            this.btnLogout1.Location = new System.Drawing.Point(25, 95);
            this.btnLogout1.Name = "btnLogout1";
            this.btnLogout1.Padding = new System.Windows.Forms.Padding(4);
            this.btnLogout1.Size = new System.Drawing.Size(150, 46);
            this.btnLogout1.TabIndex = 0;
            this.btnLogout1.Text = "الرئيسية";
            this.btnLogout1.UseVisualStyleBackColor = false;
            this.btnLogout1.Click += new System.EventHandler(this.btnHome1_Click);
            // 
            // pnlContent1
            // 
            this.pnlContent1.Controls.Add(this.pnlWelcome1);
            this.pnlContent1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent1.Location = new System.Drawing.Point(200, 0);
            this.pnlContent1.Name = "pnlContent1";
            this.pnlContent1.Size = new System.Drawing.Size(834, 611);
            this.pnlContent1.TabIndex = 7;
            // 
            // pnlWelcome1
            // 
            this.pnlWelcome1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnlWelcome1.Controls.Add(this.pnlRates1);
            this.pnlWelcome1.Controls.Add(this.lblHint);
            this.pnlWelcome1.Controls.Add(this.lblSubtitle);
            this.pnlWelcome1.Controls.Add(this.lblWelcome1);
            this.pnlWelcome1.Controls.Add(this.lblTitle);
            this.pnlWelcome1.Location = new System.Drawing.Point(0, 0);
            this.pnlWelcome1.Name = "pnlWelcome1";
            this.pnlWelcome1.Padding = new System.Windows.Forms.Padding(0, 60, 70, 0);
            this.pnlWelcome1.Size = new System.Drawing.Size(834, 611);
            this.pnlWelcome1.TabIndex = 0;
            // 
            // pnlRates1
            // 
            this.pnlRates1.AutoScroll = true;
            this.pnlRates1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnlRates1.Controls.Add(this.pnlRuntimeRates1);
            this.pnlRates1.Controls.Add(this.lblRatesCount);
            this.pnlRates1.Controls.Add(this.dgvRates1);
            this.pnlRates1.Controls.Add(this.btnImportJson);
            this.pnlRates1.Controls.Add(this.cmbRatesDate);
            this.pnlRates1.Controls.Add(this.lblRatesDate);
            this.pnlRates1.Controls.Add(this.lblRatesTitle1);
            this.pnlRates1.Location = new System.Drawing.Point(0, 0);
            this.pnlRates1.Name = "pnlRates1";
            this.pnlRates1.Size = new System.Drawing.Size(834, 611);
            this.pnlRates1.TabIndex = 8;
            this.pnlRates1.Visible = false;
            // 
            // pnlRuntimeRates1
            // 
            this.pnlRuntimeRates1.Controls.Add(this.pnlFavorites);
            this.pnlRuntimeRates1.Controls.Add(this.lblRateInfo);
            this.pnlRuntimeRates1.Controls.Add(this.btnConvert2);
            this.pnlRuntimeRates1.Controls.Add(this.btnAddFavorite);
            this.pnlRuntimeRates1.Controls.Add(this.txtConvertedAmount);
            this.pnlRuntimeRates1.Controls.Add(this.labConvertedAmount);
            this.pnlRuntimeRates1.Controls.Add(this.cmbToCurrency1);
            this.pnlRuntimeRates1.Controls.Add(this.labToCurrency);
            this.pnlRuntimeRates1.Controls.Add(this.button9);
            this.pnlRuntimeRates1.Controls.Add(this.txtAmount1);
            this.pnlRuntimeRates1.Controls.Add(this.labAmount);
            this.pnlRuntimeRates1.Controls.Add(this.cmbFromCurrency1);
            this.pnlRuntimeRates1.Controls.Add(this.labFromCurrency);
            this.pnlRuntimeRates1.Controls.Add(this.lblLatestDate);
            this.pnlRuntimeRates1.Controls.Add(this.lblConvertHeader);
            this.pnlRuntimeRates1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRuntimeRates1.Location = new System.Drawing.Point(0, 0);
            this.pnlRuntimeRates1.Name = "pnlRuntimeRates1";
            this.pnlRuntimeRates1.Size = new System.Drawing.Size(834, 611);
            this.pnlRuntimeRates1.TabIndex = 6;
            // 
            // pnlFavorites
            // 
            this.pnlFavorites.Controls.Add(this.dgvFavorites);
            this.pnlFavorites.Controls.Add(this.btnDeleteFavorite);
            this.pnlFavorites.Controls.Add(this.btnUseFavorite);
            this.pnlFavorites.Controls.Add(this.label1);
            this.pnlFavorites.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlFavorites.ForeColor = System.Drawing.Color.Navy;
            this.pnlFavorites.Location = new System.Drawing.Point(0, 0);
            this.pnlFavorites.Name = "pnlFavorites";
            this.pnlFavorites.Size = new System.Drawing.Size(834, 611);
            this.pnlFavorites.TabIndex = 8;
            // 
            // dgvFavorites
            // 
            this.dgvFavorites.AllowUserToAddRows = false;
            this.dgvFavorites.AllowUserToDeleteRows = false;
            this.dgvFavorites.BackgroundColor = System.Drawing.Color.White;
            this.dgvFavorites.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.MidnightBlue;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvFavorites.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dgvFavorites.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFavorites.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.FromCode,
            this.ToCode});
            this.dgvFavorites.EnableHeadersVisualStyles = false;
            this.dgvFavorites.Location = new System.Drawing.Point(24, 155);
            this.dgvFavorites.MultiSelect = false;
            this.dgvFavorites.Name = "dgvFavorites";
            this.dgvFavorites.ReadOnly = true;
            this.dgvFavorites.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvFavorites.RowHeadersVisible = false;
            this.dgvFavorites.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFavorites.Size = new System.Drawing.Size(616, 350);
            this.dgvFavorites.TabIndex = 7;
            this.dgvFavorites.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvFavorites_CellDoubleClick);
            // 
            // FromCode
            // 
            this.FromCode.HeaderText = "من عملة";
            this.FromCode.Name = "FromCode";
            this.FromCode.ReadOnly = true;
            // 
            // ToCode
            // 
            this.ToCode.HeaderText = "إلى عملة";
            this.ToCode.Name = "ToCode";
            this.ToCode.ReadOnly = true;
            // 
            // btnDeleteFavorite
            // 
            this.btnDeleteFavorite.BackColor = System.Drawing.Color.Red;
            this.btnDeleteFavorite.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteFavorite.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeleteFavorite.ForeColor = System.Drawing.Color.White;
            this.btnDeleteFavorite.Location = new System.Drawing.Point(325, 95);
            this.btnDeleteFavorite.Name = "btnDeleteFavorite";
            this.btnDeleteFavorite.Size = new System.Drawing.Size(150, 42);
            this.btnDeleteFavorite.TabIndex = 2;
            this.btnDeleteFavorite.Text = "حذف المحدد";
            this.btnDeleteFavorite.UseVisualStyleBackColor = false;
            this.btnDeleteFavorite.Click += new System.EventHandler(this.btnDeleteFavorite_Click);
            // 
            // btnUseFavorite
            // 
            this.btnUseFavorite.BackColor = System.Drawing.Color.Blue;
            this.btnUseFavorite.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUseFavorite.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUseFavorite.ForeColor = System.Drawing.Color.White;
            this.btnUseFavorite.Location = new System.Drawing.Point(490, 95);
            this.btnUseFavorite.Name = "btnUseFavorite";
            this.btnUseFavorite.Size = new System.Drawing.Size(150, 42);
            this.btnUseFavorite.TabIndex = 1;
            this.btnUseFavorite.Text = "استخدام الزوج";
            this.btnUseFavorite.UseVisualStyleBackColor = false;
            this.btnUseFavorite.Click += new System.EventHandler(this.btnUseFavorite_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(564, 39);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(222, 33);
            this.label1.TabIndex = 0;
            this.label1.Text = "التحويل المفضلة";
            // 
            // lblRateInfo
            // 
            this.lblRateInfo.AutoSize = true;
            this.lblRateInfo.Location = new System.Drawing.Point(415, 449);
            this.lblRateInfo.Name = "lblRateInfo";
            this.lblRateInfo.Size = new System.Drawing.Size(93, 16);
            this.lblRateInfo.TabIndex = 13;
            this.lblRateInfo.Text = "1 USD = ... ILS";
            // 
            // btnConvert2
            // 
            this.btnConvert2.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnConvert2.ForeColor = System.Drawing.Color.White;
            this.btnConvert2.Location = new System.Drawing.Point(319, 374);
            this.btnConvert2.Name = "btnConvert2";
            this.btnConvert2.Size = new System.Drawing.Size(125, 38);
            this.btnConvert2.TabIndex = 12;
            this.btnConvert2.Text = "تحويل";
            this.btnConvert2.UseVisualStyleBackColor = false;
            this.btnConvert2.Click += new System.EventHandler(this.btnConvert2_Click);
            // 
            // btnAddFavorite
            // 
            this.btnAddFavorite.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnAddFavorite.ForeColor = System.Drawing.Color.White;
            this.btnAddFavorite.Location = new System.Drawing.Point(488, 374);
            this.btnAddFavorite.Name = "btnAddFavorite";
            this.btnAddFavorite.Size = new System.Drawing.Size(125, 38);
            this.btnAddFavorite.TabIndex = 11;
            this.btnAddFavorite.Text = "إضافة للمفضلة";
            this.btnAddFavorite.UseVisualStyleBackColor = false;
            // 
            // txtConvertedAmount
            // 
            this.txtConvertedAmount.Location = new System.Drawing.Point(319, 323);
            this.txtConvertedAmount.Name = "txtConvertedAmount";
            this.txtConvertedAmount.ReadOnly = true;
            this.txtConvertedAmount.Size = new System.Drawing.Size(260, 23);
            this.txtConvertedAmount.TabIndex = 10;
            // 
            // labConvertedAmount
            // 
            this.labConvertedAmount.AutoSize = true;
            this.labConvertedAmount.Location = new System.Drawing.Point(590, 330);
            this.labConvertedAmount.Name = "labConvertedAmount";
            this.labConvertedAmount.Size = new System.Drawing.Size(105, 16);
            this.labConvertedAmount.TabIndex = 9;
            this.labConvertedAmount.Text = "المبلغ بعد التحويل";
            // 
            // cmbToCurrency1
            // 
            this.cmbToCurrency1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbToCurrency1.FormattingEnabled = true;
            this.cmbToCurrency1.Location = new System.Drawing.Point(348, 267);
            this.cmbToCurrency1.Name = "cmbToCurrency1";
            this.cmbToCurrency1.Size = new System.Drawing.Size(250, 24);
            this.cmbToCurrency1.TabIndex = 8;
            // 
            // labToCurrency
            // 
            this.labToCurrency.AutoSize = true;
            this.labToCurrency.Location = new System.Drawing.Point(616, 275);
            this.labToCurrency.Name = "labToCurrency";
            this.labToCurrency.Size = new System.Drawing.Size(56, 16);
            this.labToCurrency.TabIndex = 7;
            this.labToCurrency.Text = "من عملة";
            // 
            // button9
            // 
            this.button9.BackColor = System.Drawing.Color.RoyalBlue;
            this.button9.ForeColor = System.Drawing.Color.White;
            this.button9.Location = new System.Drawing.Point(338, 215);
            this.button9.Name = "button9";
            this.button9.Size = new System.Drawing.Size(260, 36);
            this.button9.TabIndex = 6;
            this.button9.Text = "تبديل العملات";
            this.button9.UseVisualStyleBackColor = false;
            // 
            // txtAmount1
            // 
            this.txtAmount1.Location = new System.Drawing.Point(348, 177);
            this.txtAmount1.Name = "txtAmount1";
            this.txtAmount1.Size = new System.Drawing.Size(250, 23);
            this.txtAmount1.TabIndex = 5;
            // 
            // labAmount
            // 
            this.labAmount.AutoSize = true;
            this.labAmount.Location = new System.Drawing.Point(632, 180);
            this.labAmount.Name = "labAmount";
            this.labAmount.Size = new System.Drawing.Size(40, 16);
            this.labAmount.TabIndex = 4;
            this.labAmount.Text = "المبلغ";
            // 
            // cmbFromCurrency1
            // 
            this.cmbFromCurrency1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbFromCurrency1.FormattingEnabled = true;
            this.cmbFromCurrency1.Location = new System.Drawing.Point(348, 129);
            this.cmbFromCurrency1.Name = "cmbFromCurrency1";
            this.cmbFromCurrency1.Size = new System.Drawing.Size(250, 24);
            this.cmbFromCurrency1.TabIndex = 3;
            // 
            // labFromCurrency
            // 
            this.labFromCurrency.AutoSize = true;
            this.labFromCurrency.Location = new System.Drawing.Point(616, 137);
            this.labFromCurrency.Name = "labFromCurrency";
            this.labFromCurrency.Size = new System.Drawing.Size(56, 16);
            this.labFromCurrency.TabIndex = 2;
            this.labFromCurrency.Text = "من عملة";
            // 
            // lblLatestDate
            // 
            this.lblLatestDate.AutoSize = true;
            this.lblLatestDate.Location = new System.Drawing.Point(580, 96);
            this.lblLatestDate.Name = "lblLatestDate";
            this.lblLatestDate.Size = new System.Drawing.Size(115, 16);
            this.lblLatestDate.TabIndex = 1;
            this.lblLatestDate.Text = "تاريخ أحدث الأسعار:";
            // 
            // lblConvertHeader
            // 
            this.lblConvertHeader.AutoSize = true;
            this.lblConvertHeader.Font = new System.Drawing.Font("Tahoma", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConvertHeader.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblConvertHeader.Location = new System.Drawing.Point(551, 38);
            this.lblConvertHeader.Name = "lblConvertHeader";
            this.lblConvertHeader.Size = new System.Drawing.Size(151, 25);
            this.lblConvertHeader.TabIndex = 0;
            this.lblConvertHeader.Text = "تحويل العملات";
            // 
            // lblRatesCount
            // 
            this.lblRatesCount.AutoSize = true;
            this.lblRatesCount.Location = new System.Drawing.Point(580, 390);
            this.lblRatesCount.Name = "lblRatesCount";
            this.lblRatesCount.Size = new System.Drawing.Size(92, 16);
            this.lblRatesCount.TabIndex = 5;
            this.lblRatesCount.Text = "عدد العملات:11";
            // 
            // dgvRates1
            // 
            this.dgvRates1.AllowUserToAddRows = false;
            this.dgvRates1.AllowUserToDeleteRows = false;
            this.dgvRates1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRates1.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dgvRates1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRates1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCode1,
            this.colName,
            this.colPerDollar});
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle8.Format = "0.0000";
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvRates1.DefaultCellStyle = dataGridViewCellStyle8;
            this.dgvRates1.Location = new System.Drawing.Point(166, 137);
            this.dgvRates1.Name = "dgvRates1";
            this.dgvRates1.ReadOnly = true;
            this.dgvRates1.Size = new System.Drawing.Size(550, 240);
            this.dgvRates1.TabIndex = 4;
            // 
            // colCode1
            // 
            this.colCode1.DataPropertyName = "Code";
            this.colCode1.HeaderText = "الرمز";
            this.colCode1.Name = "colCode1";
            this.colCode1.ReadOnly = true;
            // 
            // colName
            // 
            this.colName.DataPropertyName = "Name";
            this.colName.HeaderText = "العملة";
            this.colName.Name = "colName";
            this.colName.ReadOnly = true;
            // 
            // colPerDollar
            // 
            this.colPerDollar.DataPropertyName = "PerDollar";
            this.colPerDollar.HeaderText = "لكل دولار";
            this.colPerDollar.Name = "colPerDollar";
            this.colPerDollar.ReadOnly = true;
            // 
            // btnImportJson
            // 
            this.btnImportJson.BackColor = System.Drawing.Color.MediumBlue;
            this.btnImportJson.ForeColor = System.Drawing.Color.White;
            this.btnImportJson.Location = new System.Drawing.Point(153, 70);
            this.btnImportJson.Name = "btnImportJson";
            this.btnImportJson.Size = new System.Drawing.Size(120, 32);
            this.btnImportJson.TabIndex = 3;
            this.btnImportJson.Text = "استيراد";
            this.btnImportJson.UseVisualStyleBackColor = false;
            this.btnImportJson.Click += new System.EventHandler(this.LoadRatesFromJsonFile);
            // 
            // cmbRatesDate
            // 
            this.cmbRatesDate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRatesDate.FormattingEnabled = true;
            this.cmbRatesDate.Location = new System.Drawing.Point(510, 75);
            this.cmbRatesDate.Name = "cmbRatesDate";
            this.cmbRatesDate.Size = new System.Drawing.Size(140, 24);
            this.cmbRatesDate.TabIndex = 2;
            // 
            // lblRatesDate
            // 
            this.lblRatesDate.AutoSize = true;
            this.lblRatesDate.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRatesDate.Location = new System.Drawing.Point(656, 80);
            this.lblRatesDate.Name = "lblRatesDate";
            this.lblRatesDate.Size = new System.Drawing.Size(45, 19);
            this.lblRatesDate.TabIndex = 1;
            this.lblRatesDate.Text = "تاريخ:";
            // 
            // lblRatesTitle1
            // 
            this.lblRatesTitle1.AutoSize = true;
            this.lblRatesTitle1.Font = new System.Drawing.Font("Tahoma", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRatesTitle1.Location = new System.Drawing.Point(520, 20);
            this.lblRatesTitle1.Name = "lblRatesTitle1";
            this.lblRatesTitle1.Size = new System.Drawing.Size(178, 29);
            this.lblRatesTitle1.TabIndex = 0;
            this.lblRatesTitle1.Text = " أسعار العملات";
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = true;
            this.lblHint.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblHint.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblHint.Location = new System.Drawing.Point(404, 233);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(246, 18);
            this.lblHint.TabIndex = 7;
            this.lblHint.Text = "اختر إحدى الوظائف من القائمة الجانبية";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitle.ForeColor = System.Drawing.Color.LightSlateGray;
            this.lblSubtitle.Location = new System.Drawing.Point(319, 205);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(340, 19);
            this.lblSubtitle.TabIndex = 2;
            this.lblSubtitle.Text = "إدارة أسعار الصرف وتحويل العملات وتحليلها تاريخياً";
            // 
            // lblWelcome1
            // 
            this.lblWelcome1.AutoSize = true;
            this.lblWelcome1.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcome1.ForeColor = System.Drawing.SystemColors.WindowFrame;
            this.lblWelcome1.Location = new System.Drawing.Point(404, 159);
            this.lblWelcome1.Name = "lblWelcome1";
            this.lblWelcome1.Size = new System.Drawing.Size(270, 23);
            this.lblWelcome1.TabIndex = 1;
            this.lblWelcome1.Text = "مرحباً بك في نظام تحويل العملات";
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Tahoma", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblTitle.Location = new System.Drawing.Point(250, 80);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(450, 35);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "نظام تحويل العملات";
            // 
            // From1
            // 
            this.ClientSize = new System.Drawing.Size(1034, 611);
            this.Controls.Add(this.pnlContent1);
            this.Controls.Add(this.pnlSidebar1);
            this.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "From1";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = "Currency Converter Application";
            this.pnlSidebar1.ResumeLayout(false);
            this.pnlContent1.ResumeLayout(false);
            this.pnlWelcome1.ResumeLayout(false);
            this.pnlWelcome1.PerformLayout();
            this.pnlRates1.ResumeLayout(false);
            this.pnlRates1.PerformLayout();
            this.pnlRuntimeRates1.ResumeLayout(false);
            this.pnlRuntimeRates1.PerformLayout();
            this.pnlFavorites.ResumeLayout(false);
            this.pnlFavorites.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFavorites)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRates1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.Button btnToggleMenu;
        private System.Windows.Forms.Button btnHome;
        private System.Windows.Forms.Button btnRates;
        private System.Windows.Forms.Button btnConverter;
        private System.Windows.Forms.Button btnFavorites;
        private System.Windows.Forms.Button btnHistory;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel PnlContent;
        private System.Windows.Forms.Label lblConvertTitle;
        private System.Windows.Forms.Label pnlConvert;
        private System.Windows.Forms.TextBox txtConverTitle;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.ComboBox cmbFromCurrency;
        private System.Windows.Forms.Button btnConvert;
        private System.Windows.Forms.Label lblFromCurrency;
        private System.Windows.Forms.Label lblToCurrency;
        private System.Windows.Forms.ComboBox cmbToCurrency;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnhom;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Panel pnlHome;
        private System.Windows.Forms.Label lblHomeHeader;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Label lblHomeDesc;
        private System.Windows.Forms.Label lblHomeHint;
        private System.Windows.Forms.Panel pnlRates;
        private System.Windows.Forms.Label lblRateDate;
        private System.Windows.Forms.Label lblRatesTitle;
        private System.Windows.Forms.Button btnRefreshRates;
        private System.Windows.Forms.DateTimePicker dtpRateDate;
        private System.Windows.Forms.DataGridView dgvRates;
        private System.Windows.Forms.Label lblCurrenciesCount;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCurrencyName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRateToUsd;
        private System.Windows.Forms.Button btnImport;
        private System.Windows.Forms.Panel pnlSidebar1;
        private System.Windows.Forms.Button btnLogout1;
        private System.Windows.Forms.Button btnFavorites1;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Button button8;
        private System.Windows.Forms.Button btnMenu1;
        private System.Windows.Forms.Button btnConvert1;
        private System.Windows.Forms.Button btnHistory1;
        private System.Windows.Forms.Panel pnlContent1;
        private System.Windows.Forms.Panel pnlWelcome1;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblWelcome1;
        private System.Windows.Forms.Panel pnlRates1;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Label lblRatesTitle1;
        private System.Windows.Forms.Label lblRatesDate;
        private System.Windows.Forms.ComboBox cmbRatesDate;
        private System.Windows.Forms.Button btnImportJson;
        private System.Windows.Forms.DataGridView dgvRates1;
        private System.Windows.Forms.Label lblRatesCount;
        private System.Windows.Forms.Panel pnlRuntimeRates1;
        private System.Windows.Forms.Label lblConvertHeader;
        private System.Windows.Forms.Label lblLatestDate;
        private System.Windows.Forms.ComboBox cmbFromCurrency1;
        private System.Windows.Forms.Label labFromCurrency;
        private System.Windows.Forms.TextBox txtAmount1;
        private System.Windows.Forms.Label labAmount;
        private System.Windows.Forms.Label labToCurrency;
        private System.Windows.Forms.Button button9;
        private System.Windows.Forms.TextBox txtConvertedAmount;
        private System.Windows.Forms.Label labConvertedAmount;
        private System.Windows.Forms.ComboBox cmbToCurrency1;
        private System.Windows.Forms.Button btnConvert2;
        private System.Windows.Forms.Button btnAddFavorite;
        private System.Windows.Forms.Label lblRateInfo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCode1;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPerDollar;
        private System.Windows.Forms.Panel pnlFavorites;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnDeleteFavorite;
        private System.Windows.Forms.Button btnUseFavorite;
        private System.Windows.Forms.DataGridView dgvFavorites;
        private System.Windows.Forms.DataGridViewTextBoxColumn FromCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn ToCode;
    }
}

