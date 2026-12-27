using CurrencyConverterApp.Models;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using static CurrencyConverterApp.From1;
using static CurrencyConverterApp.Models.DailyRateRecord;



namespace CurrencyConverterApp
{

    public partial class From1 : Form
    {
        internal static class Program
        {
            [STAThread]
            static void Main()
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                while (true)
                {
                    using (var login = new LoginForm())
                    {
                        if (login.ShowDialog() != DialogResult.OK) return;
                    }
                    using (var main = new From1())
                    {
                        if (main.ShowDialog() != DialogResult.Retry) return;
                    }
                }
            }
        }
        public class CurrencyItem
        {
            public string Code { get; set; }
            public string NameAr { get; set; }
            public double RateToUsd { get; set; }
        }
        public class FavoritePair
        {
            public string FromCode { get; set; }
            public string ToCode { get; set; }
        }


        private List<CurrencyItem> currencies = new List<CurrencyItem>();
        private readonly string jsonPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "rates.json");
        private List<FavoritePair> favoritePairs = new List<FavoritePair>();
        private string FavoritesFilePath =>
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "favorites.json");
        
        public From1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
            btnHistory1.Click -= btnFavoritesNav_Click;
            btnHistory1.Click += btnFavoritesNav_Click;

            btnAddFavorite.Click -= btnAddFavorite_Click;
            btnAddFavorite.Click += btnAddFavorite_Click;

            InitFavoritesFeature();

            btnFavorites1.Click += btnHistoryAnalysis_Click;
            btnFavorites1.Text = "التحليل التاريخي";
        }
        private class RatesFileModel
        {
            public string Date { get; set; }
            public List<DailyRateRecord> Rates { get; set; } = new List<DailyRateRecord>();
        }

        private void LoadSampleJson()
        {
            string sampleJson = @"
            {
               ""Date"": ""17-12-2026"",
               ""Rates"": [
                { ""Code"": ""USD"", ""Name"": ""دولار أمريكي"", ""PerDollar"": 1.0000 },
                 { ""Code"": ""ILS"", ""Name"": ""شيكل"", ""PerDollar"": 3.2839 }
                   ]
                  }";

            // تحويل النص إلى الكلاس
            var data = JsonConvert.DeserializeObject<DailyRatesPayload>(sampleJson);
            // أو باستخدام Newtonsoft.Json:
            // var data = Newtonsoft.Json.JsonConvert.DeserializeObject<DailyRatesPayload>(sampleJson);

            if (data == null || data.Rates == null) return;

            // تحديث التاريخ
            if (!string.IsNullOrWhiteSpace(data.Date) && !cmbRatesDate.Items.Contains(data.Date))
            {
                cmbRatesDate.Items.Add(data.Date);
            }
            cmbRatesDate.SelectedItem = data.Date;
            
        // ربط الجدول بتنسيق 0.0000
        dgvRates1.DataSource = null;
            dgvRates1.AutoGenerateColumns = false;
            dgvRates1.Columns.Clear();

            dgvRates1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Code",
                HeaderText = "الرمز",
                DataPropertyName = "Code"
            });

            dgvRates1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Name",
                HeaderText = "العملة",
                DataPropertyName = "Name"
            });

            var perDollarCol = new DataGridViewTextBoxColumn
            {
                Name = "PerDollar",
                HeaderText = "لكل دولار",
                DataPropertyName = "PerDollar"
            };
            perDollarCol.DefaultCellStyle.Format = "0.0000";
            dgvRates1.Columns.Add(perDollarCol);

            dgvRates1.DataSource = data.Rates;

            // تحديث العداد
            lblRatesCount.Text = $"عدد العملات: {data.Rates.Count}";
        }


        private void PnlContent_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadInitialCurrencies();
            BindRatesGrid();
            PopulateCurrencyCombos();
        }
        private Panel pnlRuntimeRates;
        private Panel pnlRuntimeConvert;

        public object ratesByDate { get; private set; }

        private void EnsurePanelsCreated()
        {
            if (pnlRuntimeRates == null)
            {
                pnlRuntimeRates = new Panel
                {
                    Name = "pnlRuntimeRates",
                    Dock = DockStyle.Fill,
                    BackColor = Color.White,
                    Visible = false,
                    AutoScroll = true
                };

                var lblTitle = new Label
                {
                    Text = "أسعار العملات",
                    Font = new Font("Segoe UI", 16, FontStyle.Bold),
                    AutoSize = true,
                    Location = new Point(24, 20)
                };
                pnlRuntimeRates.Controls.Add(lblTitle);

                Control[] ratesControls =
                {
                   lblRatesDate,
                    cmbRatesDate,
                     btnImportJson,
                     dgvRates1
                };

                int y = 70;
                foreach (var ctrl in ratesControls)
                {
                    if (ctrl != null)
                    {
                        ctrl.Parent = pnlRuntimeRates;
                        ctrl.Visible = true;
                        ctrl.Enabled = true;

                        if (ctrl is DataGridView)
                        {
                            ctrl.Location = new Point(24, y);
                            ctrl.Size = new Size(Math.Max(400, pnlRuntimeRates.ClientSize.Width - 48), 320);
                            ctrl.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
                        }
                        else
                        {
                            ctrl.Location = new Point(24, y);
                            y += ctrl.Height + 12;
                        }
                    }
                }

                this.Controls.Add(pnlRuntimeRates);
            }
            if (pnlRuntimeConvert == null)
            {
                pnlRuntimeConvert = new Panel
                {
                    Name = "pnlRuntimeConvert",
                    Dock = DockStyle.Fill,
                    BackColor = Color.White,
                    Visible = false,
                    AutoScroll = true
                };

                var lblTitle = new Label
                {
                    Text = "تحويل العملات",
                    Font = new Font("Segoe UI", 16, FontStyle.Bold),
                    AutoSize = true,
                    Location = new Point(24, 20)
                };
                pnlRuntimeConvert.Controls.Add(lblTitle);

                Control[] convertControls =
                {
                     labAmount,
                  txtAmount1,
                   labFromCurrency,
                   cmbFromCurrency1,
                   labToCurrency,
                   cmbToCurrency1,
                    btnConvert2,
                    btnAddFavorite,
                    button9,
                     labConvertedAmount,
                    txtConvertedAmount,
                      lblRateInfo
                };

                int y = 70;
                foreach (var ctrl in convertControls)
                {
                    if (ctrl != null)
                    {
                        ctrl.Parent = pnlRuntimeConvert;
                        ctrl.Visible = true;
                        ctrl.Enabled = true;
                        ctrl.Location = new Point(24, y);
                        y += ctrl.Height + 12;
                    }
                }

                this.Controls.Add(pnlRuntimeConvert);
            }
        }
        private void ShowPanel(Panel targetPanel)
        {
             EnsurePanelsCreated();
            if (targetPanel == null) return;

            Panel[] panels = { pnlRuntimeRates, pnlRuntimeConvert };
            foreach (var p in panels)
            {
                if (p != null)
                    p.Visible = (p == targetPanel);
            }

            if (pnlFavorites.Parent == this) pnlFavorites.Visible = false;
            if (pnlHistoryScreen != null) pnlHistoryScreen.Visible = false;

            targetPanel.Visible = true;
            targetPanel.BringToFront();

            if (pnlSidebar != null)
                pnlSidebar.BringToFront();
        }
        private void RefreshDataViews()
        {
           
            if (currencies != null && currencies.Count > 0)
            {
                var codes = currencies.Select(c => c.Code).Distinct().ToList();

                cmbFromCurrency1.DataSource = null;
                cmbFromCurrency1.DataSource = codes.ToList();

                cmbToCurrency1.DataSource = null;
                cmbToCurrency1.DataSource = codes.ToList();

                if (cmbToCurrency1.Items.Count > 1)
                    cmbToCurrency1.SelectedIndex = 1;
            }

            BindRatesGrid();
            MessageBox.Show($"currencies={currencies?.Count ?? -1}, rows={dgvRates1.Rows.Count}, cmbFrom={cmbFromCurrency1.Items.Count}");
        }


        private void LoadInitialCurrencies()
        {

            if (File.Exists(jsonPath))
            {
                try
                {
                    string content = File.ReadAllText(jsonPath);
                    var loaded = JsonConvert.DeserializeObject<List<CurrencyItem>>(content);
                    if (loaded != null && loaded.Count > 0)
                    {
                        currencies = loaded
                            .Where(c => !string.IsNullOrWhiteSpace(c.Code) && c.RateToUsd > 0)
                            .Select(c => new CurrencyItem
                            {
                                Code = c.Code.Trim().ToUpper(),
                                NameAr = string.IsNullOrWhiteSpace(c.NameAr) ? c.Code.Trim().ToUpper() : c.NameAr.Trim(),
                                RateToUsd = c.RateToUsd
                            })
                            .ToList();
                        return;
                    }
                }
                catch
                {
                    // الرجوع إلى القائمة الافتراضية إذا كان الملف تالفاً أو بصيغة مختلفة
                }
            }

            currencies = new List<CurrencyItem>
            {
                new CurrencyItem { Code = "USD", NameAr = "دولار أمريكي", RateToUsd = 1.0 },
                new CurrencyItem { Code = "ILS", NameAr = "شيكل", RateToUsd = 3.2839 },
                new CurrencyItem { Code = "JOD", NameAr = "دينار أردني", RateToUsd = 0.7090 },
                new CurrencyItem { Code = "EGP", NameAr = "جنيه مصري", RateToUsd = 53.7800 },
                new CurrencyItem { Code = "KWD", NameAr = "دينار كويتي", RateToUsd = 0.3141 },
                new CurrencyItem { Code = "TRY", NameAr = "ليرة تركية", RateToUsd = 50.9700 }
            };

            SaveCurrencies();
        }
        private void btnImportJson_Click(object sender, EventArgs e)
        {
           
        }
        private void SaveCurrencies()
        {
            try
            {
                string json = JsonConvert.SerializeObject(currencies, Formatting.Indented);
                File.WriteAllText(jsonPath, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"تعذر حفظ ملف الأسعار:\n{ex.Message}",
                    "خطأ في الحفظ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void BindRatesGrid()
        {
            if (dgvRates == null)
                return;

            dgvRates.AutoGenerateColumns = false;

            if (dgvRates.Columns["colCode"] != null)
                dgvRates.Columns["colCode"].DataPropertyName = "Code";

            if (dgvRates.Columns["colCurrencyName"] != null)
                dgvRates.Columns["colCurrencyName"].DataPropertyName = "NameAr";

            if (dgvRates.Columns["colRateToUsd"] != null)
                dgvRates.Columns["colRateToUsd"].DataPropertyName = "RateToUsd";

            dgvRates.DataSource = null;
            dgvRates.DataSource = currencies;

            if (lblCurrenciesCount != null)
                lblCurrenciesCount.Text = $"عدد العملات: {currencies.Count}";
        }
        private void PopulateCurrencyCombos()
        {
            var codes = currencies.Select(c => c.Code).ToList();

            if (cmbFromCurrency != null)
            {
                cmbFromCurrency.DataSource = null;
                cmbFromCurrency.DataSource = new List<string>(codes);
                if (codes.Contains("USD"))
                    cmbFromCurrency.SelectedItem = "USD";
            }

            if (cmbToCurrency != null)
            {
                cmbToCurrency.DataSource = null;
                cmbToCurrency.DataSource = new List<string>(codes);
                if (codes.Contains("ILS"))
                    cmbToCurrency.SelectedItem = "ILS";
            }
        }
        private void BindRatesGrid(List<DailyRateRecord> rows)
        {


            if (dgvRates1 == null) return;

            dgvRates1.DataSource = null;
            dgvRates1.AutoGenerateColumns = false;
            dgvRates1.Columns.Clear();

            dgvRates1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Code",
                HeaderText = "الرمز",
                DataPropertyName = "Code"
            });

            dgvRates1.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Name",
                HeaderText = "العملة",
                DataPropertyName = "Name"
            });

            var perDollarCol = new DataGridViewTextBoxColumn
            {
                Name = "PerDollar",
                HeaderText = "لكل دولار",
                DataPropertyName = "PerDollar"
            };
            perDollarCol.DefaultCellStyle.Format = "0.0000";
            dgvRates1.Columns.Add(perDollarCol);

            dgvRates1.DataSource = rows;
        
        }
        private void btnImport_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "اختر ملف أسعار العملات (JSON)";
                ofd.Filter = "JSON Files (*.json)|*.json|All Files (*.*)|*.*";
                ofd.Multiselect = true;

                if (ofd.ShowDialog() != DialogResult.OK)
                    return;

                int importedCount = 0;

                foreach (string file in ofd.FileNames)
                {
                    try
                    {
                        string content = File.ReadAllText(file);
                        var incoming = JsonConvert.DeserializeObject<List<CurrencyItem>>(content);

                        if (incoming == null || incoming.Count == 0)
                            continue;

                        foreach (var item in incoming)
                        {
                            if (string.IsNullOrWhiteSpace(item.Code) || item.RateToUsd <= 0)
                                continue;

                            string code = item.Code.Trim().ToUpper();
                            string nameAr = string.IsNullOrWhiteSpace(item.NameAr) ? code : item.NameAr.Trim();

                            var existing = currencies.FirstOrDefault(c =>
                                c.Code.Equals(code, StringComparison.OrdinalIgnoreCase));

                            if (existing != null)
                            {
                                existing.RateToUsd = item.RateToUsd;
                                existing.NameAr = nameAr;
                            }
                            else
                            {
                                currencies.Add(new CurrencyItem
                                {
                                    Code = code,
                                    NameAr = nameAr,
                                    RateToUsd = item.RateToUsd
                                });
                            }

                            importedCount++;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"تعذر قراءة الملف ({Path.GetFileName(file)}):\n{ex.Message}",
                            "خطأ في الملف", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }

                if (importedCount > 0)
                {
                    SaveCurrencies();
                    BindRatesGrid();
                    PopulateCurrencyCombos();
                    MessageBox.Show($"تم استيراد وتحديث {importedCount} سجل عملة بنجاح.",
                        "تم الاستيراد", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("لم يتم العثور على بيانات عملات صالحة في الملف المختار.",
                        "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
        private void btnRefreshRates_Click(object sender, EventArgs e)
        {
            LoadInitialCurrencies();
            BindRatesGrid();
            PopulateCurrencyCombos();
        }
        private void btnConvert_Click(object sender, EventArgs e)
        {
            RefreshDataViews();
            MessageBox.Show("Convert clicked"); // مؤقت للاختبار
            ShowPanel(pnlContent1); // أو pnlConvert حسب اسمها في Designer
            ShowPanel(pnlRuntimeConvert);


            if (txtAmount == null || cmbFromCurrency == null || cmbToCurrency == null || lblResult == null)
                return;
            string rawAmount = txtAmount.Text.Trim().Replace(',', '.');

            if (!double.TryParse(rawAmount,
        System.Globalization.NumberStyles.Any,
        System.Globalization.CultureInfo.InvariantCulture,
        out double amount) || amount < 0)
            {
                MessageBox.Show("أدخلي مبلغاً صحيحاً.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string fromCode = (cmbFromCurrency.SelectedItem as CurrencyItem)?.Code
                              ?? cmbFromCurrency.SelectedValue?.ToString()
                              ?? cmbFromCurrency.Text?.Trim();

            string toCode = (cmbToCurrency.SelectedItem as CurrencyItem)?.Code
                            ?? cmbToCurrency.SelectedValue?.ToString()
                            ?? cmbToCurrency.Text?.Trim();

            if (string.IsNullOrEmpty(fromCode) || string.IsNullOrEmpty(toCode))
                return;

            var fromItem = currencies?.FirstOrDefault(c => c.Code == fromCode);
            var toItem = currencies?.FirstOrDefault(c => c.Code == toCode);

            if (fromItem == null || toItem == null || fromItem.RateToUsd <= 0 || toItem.RateToUsd <= 0)
            {
                MessageBox.Show("تأكدي من استيراد الأسعار واختيار العملتين.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double result = (amount / fromItem.RateToUsd) * toItem.RateToUsd;
            lblResult.Text = $"النتيجة: {result:F4} {toCode}";
        }
        

        private void btnHome1_Click(object sender, EventArgs e)
        {
            ShowScreen(pnlContent1);

        }
        private void btnRates_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Rates clicked"); // مؤقت للاختبار
            ShowPanel(pnlRates);
            ShowPanel(pnlRuntimeRates);
            MessageBox.Show("Inside click");
            RefreshDataViews();
        }
        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Retry;
            this.Close();
          
        }
        private void btnConvert2_Click(object sender, EventArgs e)
        {

            string rawAmount = txtAmount1.Text.Trim().Replace(',', '.');
            if (!double.TryParse(
                    rawAmount,
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out double amount) || amount < 0)
            {
                MessageBox.Show("اكتبي رقماً صحيحاً في خانة المبلغ.");
                return;
            }

            string fromCode = (cmbFromCurrency1.SelectedItem as CurrencyItem)?.Code
                              ?? cmbFromCurrency1.SelectedValue?.ToString()
                              ?? (cmbFromCurrency1.Text ?? "").Split(' ')[0].Trim();

            string toCode = (cmbToCurrency1.SelectedItem as CurrencyItem)?.Code
                            ?? cmbToCurrency1.SelectedValue?.ToString()
                            ?? (cmbToCurrency1.Text ?? "").Split(' ')[0].Trim();

            var fromItem = currencies?.FirstOrDefault(c => string.Equals(c.Code, fromCode, StringComparison.OrdinalIgnoreCase));
            var toItem = currencies?.FirstOrDefault(c => string.Equals(c.Code, toCode, StringComparison.OrdinalIgnoreCase));

            if (fromItem == null || toItem == null || fromItem.RateToUsd <= 0 || toItem.RateToUsd <= 0)
            {
                MessageBox.Show("تأكدي من اختيار العملتين وتحميل الأسعار.");
                return;
            }

            double result = (amount / fromItem.RateToUsd) * toItem.RateToUsd;

            txtConvertedAmount.Text = result.ToString("0.0000");
            labConvertedAmount.Text = $"{result:0.0000} {toItem.Code}";
            labConvertedAmount.Visible = true;
            labConvertedAmount.BringToFront();


        }
        private void cmbRatesDate_SelectedIndexChanged(object sender, EventArgs e)
        {

            string selectedDate = cmbRatesDate.SelectedItem?.ToString();
            if (string.IsNullOrWhiteSpace(selectedDate)) return;

            if (ratesByDate is Dictionary<string, List<DailyRateRecord>> dict &&
                dict.TryGetValue(selectedDate, out var listForDate))
            {
                currencies = listForDate.Select(r => new CurrencyItem
                {
                    Code = r.Code,
                    NameAr = r.Name,
                    RateToUsd = (double)r.PerDollar
                }).ToList();

                BindRatesGrid(listForDate);
            }
            else
            {
                currencies = null;
                BindRatesGrid(null);
            }
        }

        private void LoadRatesFromJsonFile(object sender, EventArgs e)
        {
            try
            {
                string jsonPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "rates.json");
                if (!File.Exists(jsonPath))
                {
                    MessageBox.Show("مش لاقي الملف: " + jsonPath);
                    return;
                }
                string jsonText = System.IO.File.ReadAllText(jsonPath, System.Text.Encoding.UTF8).Trim();
                var token = Newtonsoft.Json.Linq.JToken.Parse(jsonText);

                string dateText = DateTime.Now.ToString("dd-MM-yyyy");
                Newtonsoft.Json.Linq.JArray ratesArray;

                if (token is Newtonsoft.Json.Linq.JArray arr)
                {
                    ratesArray = arr;
                }
                else
                {
                    var root = (Newtonsoft.Json.Linq.JObject)token;
                    dateText = root["Date"]?.ToString() ?? dateText;
                    ratesArray = root["Rates"] as Newtonsoft.Json.Linq.JArray;
                }

                

                if (ratesArray == null || ratesArray.Count == 0)
                {
                    MessageBox.Show("ملف JSON لا يحتوي على Rates.");
                    return;
                }

                var dt = new DataTable();
                dt.Columns.Add("Code", typeof(string));
                dt.Columns.Add("Name", typeof(string));
                dt.Columns.Add("PerDollar", typeof(decimal));

                var list = new List<CurrencyItem>();
                MessageBox.Show(ratesArray[0].ToString());

                foreach (var item in ratesArray)
                {
                    string code = (item["Code"] ?? item["code"])?.ToString()?.Trim() ?? "";
                    string name = (item["NameAr"] ?? item["Name"] ?? item["name"])?.ToString()?.Trim() ?? "";

                    var rateToken = item["RateToUsd"] ?? item["rateToUsd"] ?? item["PerDollar"] ?? item["perDollar"];
                    decimal perDollar = 0m;
                    if (rateToken != null && rateToken.Type != Newtonsoft.Json.Linq.JTokenType.Null)
                    {
                        decimal.TryParse(
                            rateToken.ToString(),
                            System.Globalization.NumberStyles.Any,
                            System.Globalization.CultureInfo.InvariantCulture,
                            out perDollar
                        );
                    }

                    dt.Rows.Add(code, name, perDollar);
                    list.Add(new CurrencyItem
                    {
                        Code = code,
                        NameAr = name,
                        RateToUsd = (double)perDollar
                    });
                }

                currencies = list;

                cmbRatesDate.DataSource = null;
                cmbRatesDate.Items.Clear();
                cmbRatesDate.Items.Add(dateText);
                cmbRatesDate.SelectedIndex = 0;

                dgvRates1.DataSource = null;
                dgvRates1.AutoGenerateColumns = true;
                dgvRates1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("الخطأ الفعلي: " + ex.Message);
            }

        }
        private void InitFavoritesFeature()
        {
            SetupFavoritesGrid();
            ApplyFavoritesStyle();
            HookFavoritesEvents();
            LoadFavorites();
            BinFavoritesGrid();

        }
        private void HookFavoritesEvents()
        {
            dgvFavorites.CellDoubleClick -= dgvFavorites_CellDoubleClick;
            dgvFavorites.CellDoubleClick += dgvFavorites_CellDoubleClick;

            btnUseFavorite.Click -= btnUseFavorite_Click;
            btnUseFavorite.Click += btnUseFavorite_Click;

            btnDeleteFavorite.Click -=btnDeleteFavorite_Click;
            btnDeleteFavorite.Click += btnDeleteFavorite_Click;


        }
        private void SetupFavoritesGrid()
        {
            dgvFavorites.AutoGenerateColumns = false;
            dgvFavorites.ReadOnly = true;
            dgvFavorites.AllowUserToAddRows = false;
            dgvFavorites.AllowUserToDeleteRows = false;
            dgvFavorites.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFavorites.MultiSelect = false;
            dgvFavorites.RowHeadersVisible = false;

            dgvFavorites.Columns["FromCode"].DataPropertyName = "FromCode";
            dgvFavorites.Columns["ToCode"].DataPropertyName = "ToCode";

            if(dgvFavorites.Columns.Count == 0)
            {
                dgvFavorites.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = "FromCode",
                    HeaderText ="من عملة",
                    DataPropertyName ="FromCode"

                } );

                dgvFavorites.Columns.Add(new DataGridViewTextBoxColumn {
                    Name = "ToCode",
                    HeaderText = "إلى عملة",
                    DataPropertyName = "ToCode"
                });
            }
                   
                 
                
        }
        private void BindFavoritesGrid()
        {
            string path = Path.Combine(Application.StartupPath, "favorites.json");
            var list = new List<FavoritePair>();
            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);
                list = Newtonsoft.Json.JsonConvert.DeserializeObject<List<FavoritePair>>(json)
                       ?? new List<FavoritePair>();
            }
            dgvFavorites.DataSource = null;
            dgvFavorites.AutoGenerateColumns = false;
            dgvFavorites.Columns.Clear();
            dgvFavorites.Columns.Add("FromCode", "من عملة");
            dgvFavorites.Columns.Add("ToCode", "إلى عملة");
            dgvFavorites.Rows.Clear();
            foreach (var pair in list)
            {
                dgvFavorites.Rows.Add(pair.FromCode, pair.ToCode);
            }

        }
        private void ApplyFavoritesStyle()
        {
            dgvFavorites.BackgroundColor = Color.White;
            dgvFavorites.BorderStyle = BorderStyle.FixedSingle;
            dgvFavorites.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvFavorites.EnableHeadersVisualStyles = false;
            dgvFavorites.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFavorites.RowTemplate.Height = 36;

            dgvFavorites.ColumnHeadersHeight = 40;
            dgvFavorites.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 41, 59);
            dgvFavorites.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvFavorites.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI ", 10.5f, FontStyle.Bold);

            dgvFavorites.DefaultCellStyle.BackColor = Color.White;
            dgvFavorites.DefaultCellStyle.ForeColor = Color.FromArgb(17, 24, 39);
            dgvFavorites.DefaultCellStyle.Font = new Font("Segoe UI", 10.5f, FontStyle.Regular);
            dgvFavorites.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dgvFavorites.DefaultCellStyle.SelectionForeColor = Color.FromArgb(30, 58, 138);
        }
        private void LoadFavorites()
        {
            try
            {
                if (!File.Exists(FavoritesFilePath))
                {
                    favoritePairs = new List<FavoritePair>();
                    return;
                }

                string json = File.ReadAllText(FavoritesFilePath);
                favoritePairs = Newtonsoft.Json.JsonConvert.DeserializeObject<List<FavoritePair>>(json)
                                ?? new List<FavoritePair>();
            }
            catch
            {
                favoritePairs = new List<FavoritePair>();
            }
        }

        private void SaveFavorites()
        {
            string json = Newtonsoft.Json.JsonConvert.SerializeObject(favoritePairs, Newtonsoft.Json.Formatting.Indented);
            File.WriteAllText(FavoritesFilePath, json);
        }
        private void BinFavoritesGrid()
        {
            dgvFavorites.DataSource = null;
            dgvFavorites.DataSource = favoritePairs.Select(p => new { p.FromCode, p.ToCode }).ToList();
            dgvFavorites.Refresh();
        }
        private void AddCurrentPairToFavorites()
        {
            string fromCode = (cmbFromCurrency1.SelectedItem as CurrencyItem)?.Code
                              ?? (cmbFromCurrency1.Text ?? "").Split(' ')[0].Trim();
            string toCode = (cmbToCurrency1.SelectedItem as CurrencyItem)?.Code
                            ?? (cmbToCurrency1.Text ?? "").Split(' ')[0].Trim();

            if (string.IsNullOrWhiteSpace(fromCode) || string.IsNullOrWhiteSpace(toCode))
            {
                MessageBox.Show("اختاري العملتين أولاً.");
                return;
            }

            if (string.Equals(fromCode, toCode, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("العملتان متطابقتان.");
                return;
            }

            bool exists = favoritePairs.Any(p =>
                string.Equals(p.FromCode, fromCode, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(p.ToCode, toCode, StringComparison.OrdinalIgnoreCase));

            if (exists)
            {
                MessageBox.Show("هذا الزوج موجود مسبقاً في المفضلة.");
                return;
            }

            favoritePairs.Add(new FavoritePair
            {
                FromCode = fromCode.ToUpper(),
                ToCode = toCode.ToUpper()
            });

            SaveFavorites();
            BinFavoritesGrid();
            MessageBox.Show("تمت الإضافة إلى المفضلة.");
        }
        private void UseSelectedFavoritePair()
        {
            if (dgvFavorites.CurrentRow == null) return;

            string fromCode = dgvFavorites.CurrentRow.Cells["FromCode"]?.Value?.ToString();
            string toCode = dgvFavorites.CurrentRow.Cells["ToCode"]?.Value?.ToString();
            if (string.IsNullOrWhiteSpace(fromCode) || string.IsNullOrWhiteSpace(toCode)) return;

            SelectCurrencyInCombo(cmbFromCurrency1, fromCode);
            SelectCurrencyInCombo(cmbToCurrency1, toCode);

            ShowPanel(pnlRuntimeConvert);

            if (!string.IsNullOrWhiteSpace(txtAmount1.Text))
                btnConvert2_Click(this, EventArgs.Empty);
        }

        private void SelectCurrencyInCombo(ComboBox cmb, string code)
        {
            for (int i = 0; i < cmb.Items.Count; i++)
            {
                if (cmb.Items[i] is CurrencyItem item &&
                    string.Equals(item.Code, code, StringComparison.OrdinalIgnoreCase))
                {
                    cmb.SelectedIndex = i;
                    return;
                }

                if (cmb.Items[i]?.ToString()?.StartsWith(code, StringComparison.OrdinalIgnoreCase) == true)
                {
                    cmb.SelectedIndex = i;
                    return;
                }
            }
            cmb.Text = code;
        }
        private Panel pnlHistoryScreen;
        private DateTimePicker dtpFrom, dtpTo;
        private Chart chartHistory;
        private Label lblHistoryStats;
        private ComboBox cmbHistoryCode;

        // يعرض شاشة واحدة بجانب القائمة ويخفي الباقي
        private void ShowScreen(Panel screen)
        {
            if (screen.Parent != this)
                this.Controls.Add(screen);

            foreach (Panel p in this.Controls.OfType<Panel>())
            {
                if (p != pnlSidebar1)
                    p.Visible = (p == screen);
            }

            screen.Dock = DockStyle.Fill;
            screen.BringToFront();
        }

        private void btnFavoritesNav_Click(object sender, EventArgs e)
        {
            ShowScreen(pnlFavorites);
            BinFavoritesGrid();
        }

        private void btnHistoryAnalysis_Click(object sender, EventArgs e)
        {
            if (pnlHistoryScreen == null)
                BuildHistoryScreen();
            ShowScreen(pnlHistoryScreen);
        }

        private void BuildHistoryScreen()
        {
            var blue = Color.FromArgb(36, 107, 163);
            var font = new Font("Segoe UI", 11);
            pnlHistoryScreen = new Panel { BackColor = Color.FromArgb(244, 246, 249), Size = new Size(834, 611), Font = font };

            var title = new Label
            {
                Text = "التحليل التاريخي مقابل الدولار",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Location = new Point(330, 25), Size = new Size(480, 45),
                TextAlign = ContentAlignment.MiddleRight, RightToLeft = RightToLeft.Yes
            };
            var lblFrom = new Label { Text = "من تاريخ", Location = new Point(720, 90), Size = new Size(90, 28) };
            var lblTo = new Label { Text = "إلى تاريخ", Location = new Point(720, 135), Size = new Size(90, 28) };
            var lblCode = new Label { Text = "العملة", Location = new Point(320, 90), Size = new Size(70, 28) };

            dtpFrom = new DateTimePicker
            {
                Location = new Point(500, 88), Width = 200,
                Format = DateTimePickerFormat.Custom, CustomFormat = "dd-MM-yyyy",
                Value = new DateTime(2026, 12, 1)
            };
            dtpTo = new DateTimePicker
            {
                Location = new Point(500, 133), Width = 200,
                Format = DateTimePickerFormat.Custom, CustomFormat = "dd-MM-yyyy",
                Value = new DateTime(2026, 12, 5)
            };
            cmbHistoryCode = new ComboBox { Location = new Point(60, 88), Width = 240, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbHistoryCode.Items.AddRange(new object[]
                { "ILS", "JOD", "EGP", "SAR", "AED", "KWD", "QAR", "BHD", "OMR", "TRY" });
            cmbHistoryCode.SelectedIndex = 0;

            var btnShow = new Button
            {
                Text = "عرض الرسم", Location = new Point(60, 130), Size = new Size(240, 38),
                BackColor = blue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat
            };
            btnShow.Click += (o, a) => DrawHistory();

            chartHistory = new Chart
            {
                Location = new Point(30, 190), Size = new Size(780, 340), BackColor = Color.White,
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            var area = new ChartArea();
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisX.Interval = 1;
            area.AxisY.MajorGrid.LineColor = Color.Gainsboro;
            area.AxisY.LabelStyle.Format = "0.00##";
            area.AxisY.IsStartedFromZero = false;
            chartHistory.ChartAreas.Add(area);

            lblHistoryStats = new Label
            {
                Location = new Point(230, 550), Size = new Size(580, 30),
                RightToLeft = RightToLeft.Yes, Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };

            pnlHistoryScreen.Controls.AddRange(new Control[]
                { title, lblFrom, lblTo, lblCode, dtpFrom, dtpTo, cmbHistoryCode, btnShow, chartHistory, lblHistoryStats });

            DrawHistory();
        }

        private void DrawHistory()
        {
            chartHistory.Series.Clear();
            lblHistoryStats.Text = "";

            DateTime from = dtpFrom.Value.Date, to = dtpTo.Value.Date;
            if (from > to)
            {
                MessageBox.Show("تاريخ البداية لازم يكون قبل تاريخ النهاية.");
                return;
            }

            string path = Path.Combine(Application.StartupPath, "rates_history.json");
            if (!File.Exists(path))
            {
                MessageBox.Show("مش لاقي الملف: " + path);
                return;
            }

            string code = cmbHistoryCode.SelectedItem.ToString();
            // قراءة متسامحة لأن الملف الحالي ليس JSON صحيحاً
            var blocks = System.Text.RegularExpressions.Regex.Matches(File.ReadAllText(path),
                "\"date\"\\s*:\\s*\"([^\"]+)\"[^{}]*\"rates\"\\s*:\\s*\\{([^}]*)\\}");

            var points = new SortedDictionary<DateTime, double>();
            foreach (System.Text.RegularExpressions.Match block in blocks)
            {
                var m = System.Text.RegularExpressions.Regex.Match(block.Groups[2].Value,
                    "\"" + code + "\"\\s*:\\s*([0-9.]+)");
                DateTime date;
                if (!m.Success || !DateTime.TryParse(block.Groups[1].Value,
                        System.Globalization.CultureInfo.InvariantCulture,
                        System.Globalization.DateTimeStyles.None, out date))
                    continue;

                if (date >= from && date <= to)
                    points[date] = double.Parse(m.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture);
            }

            if (points.Count == 0)
            {
                lblHistoryStats.Text = "لا توجد بيانات في هذه الفترة.";
                return;
            }

            var series = new Series
            {
                ChartType = SeriesChartType.Line, BorderWidth = 3,
                Color = Color.FromArgb(36, 107, 163),
                MarkerStyle = MarkerStyle.Circle, MarkerSize = 9
            };
            foreach (var p in points)
                series.Points.AddXY(p.Key.ToString("dd-MM"), p.Value);
            chartHistory.Series.Add(series);

            double min = points.Values.Min(), max = points.Values.Max();
            double margin = Math.Max((max - min) * 0.2, max * 0.002);
            chartHistory.ChartAreas[0].AxisY.Minimum = Math.Round(min - margin, 4);
            chartHistory.ChartAreas[0].AxisY.Maximum = Math.Round(max + margin, 4);

            lblHistoryStats.Text = $"عدد الأيام: {points.Count}   |   أدنى: {min:0.0000}   |   أعلى: {max:0.0000}";
        }

        private void btnDeleteFavorite_Click(object sender, EventArgs e)
        {
            if (dgvFavorites.CurrentRow == null) return;

            int idx = dgvFavorites.CurrentRow.Index;
            if (idx < 0 || idx >= favoritePairs.Count) return;

            favoritePairs.RemoveAt(idx);
            SaveFavorites();
            BinFavoritesGrid();
        }

        private void dgvFavorites_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                UseSelectedFavoritePair();
        }

        private void btnUseFavorite_Click(object sender, EventArgs e)
        {
            UseSelectedFavoritePair();
        }
        private void btnAddFavorite_Click(object sender, EventArgs e)
        {
            AddCurrentPairToFavorites();
        }

    }
}
