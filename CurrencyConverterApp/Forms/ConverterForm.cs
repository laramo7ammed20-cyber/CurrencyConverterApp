using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CurrencyConverterApp.Models;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class ConverterForm : Form
    {
        private ExchangeRateService _rateService;
        private FavoritesService _favoritesService;
        private ICurrencyConverter _converterService;
        private ExchangeRateDay _latestDay;

        private Label lblLatestDate;
        private ComboBox cmbFrom;
        private ComboBox cmbTo;
        private TextBox txtAmount;
        private TextBox txtResult;
        private Button btnSwap;
        private Button btnConvert;
        private Button btnAddFavorite;
        private Label lblUnitRate;

        public ConverterForm(ExchangeRateService rateService, FavoritesService favoritesService,
            ICurrencyConverter converterService, string defaultFrom = null, string defaultTo = null)
        {
            InitializeComponent();
            _rateService = rateService;
            _favoritesService = favoritesService;
            _converterService = converterService;

            SetupCustomUI();
            LoadCurrencies(defaultFrom, defaultTo);
        }

        private void SetupCustomUI()
        {
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 11);

            Label lblTitle = new Label
            {
                Text = "تحويل العملات",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Location = new Point(20, 15),
                AutoSize = true
            };

            lblLatestDate = new Label
            {
                Text = "أحدث تاريخ للأسعار: --",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.FromArgb(71, 85, 105),
                Location = new Point(20, 50),
                AutoSize = true
            };

            Label lblFrom = new Label { Text = "من عملة:", Location = new Point(20, 95), AutoSize = true };
            cmbFrom = new ComboBox
            {
                Location = new Point(170, 92),
                Width = 280,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbFrom.SelectedIndexChanged += (s, e) => CalculateConversion();

            Label lblAmount = new Label { Text = "المبلغ:", Location = new Point(20, 140), AutoSize = true };
            txtAmount = new TextBox
            {
                Location = new Point(170, 137),
                Width = 280,
                Text = "100"
            };
            txtAmount.TextChanged += (s, e) => CalculateConversion();

            btnSwap = new Button
            {
                Text = "تبديل العملات ⇅",
                Location = new Point(170, 180),
                Size = new Size(280, 34),
                BackColor = Color.FromArgb(51, 85, 119),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnSwap.FlatAppearance.BorderSize = 0;
            btnSwap.Click += BtnSwap_Click;

            Label lblTo = new Label { Text = "إلى عملة:", Location = new Point(20, 230), AutoSize = true };
            cmbTo = new ComboBox
            {
                Location = new Point(170, 227),
                Width = 280,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbTo.SelectedIndexChanged += (s, e) => CalculateConversion();

            Label lblRes = new Label { Text = "المبلغ بعد التحويل:", Location = new Point(20, 275), AutoSize = true };
            txtResult = new TextBox
            {
                Location = new Point(170, 272),
                Width = 280,
                ReadOnly = true,
                BackColor = Color.FromArgb(235, 240, 245),
                Font = new Font("Segoe UI", 11, FontStyle.Bold)
            };

            btnConvert = new Button
            {
                Text = "تحويل",
                Location = new Point(20, 325),
                Size = new Size(205, 40),
                BackColor = Color.FromArgb(29, 78, 137),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnConvert.FlatAppearance.BorderSize = 0;
            btnConvert.Click += (s, e) => CalculateConversion(showErrorMessage: true);

            btnAddFavorite = new Button
            {
                Text = "إضافة للمفضلة",
                Location = new Point(245, 325),
                Size = new Size(205, 40),
                BackColor = Color.FromArgb(46, 107, 158),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnAddFavorite.FlatAppearance.BorderSize = 0;
            btnAddFavorite.Click += BtnAddFavorite_Click;

            lblUnitRate = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Location = new Point(20, 385),
                AutoSize = true
            };

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblLatestDate);
            this.Controls.Add(lblFrom);
            this.Controls.Add(cmbFrom);
            this.Controls.Add(lblAmount);
            this.Controls.Add(txtAmount);
            this.Controls.Add(btnSwap);
            this.Controls.Add(lblTo);
            this.Controls.Add(cmbTo);
            this.Controls.Add(lblRes);
            this.Controls.Add(txtResult);
            this.Controls.Add(btnConvert);
            this.Controls.Add(btnAddFavorite);
            this.Controls.Add(lblUnitRate);
        }

        private void LoadCurrencies(string defaultFrom, string defaultTo)
        {
            _latestDay = _rateService.GetLatestDay();
            if (_latestDay == null)
            {
                lblLatestDate.Text = "لا توجد ملفات أسعار محملة!";
                btnConvert.Enabled = false;
                btnAddFavorite.Enabled = false;
                return;
            }

            lblLatestDate.Text = $"أحدث تاريخ للأسعار: {_latestDay.Date:dd-MM-yyyy}";
            var codes = _latestDay.Rates.Keys.ToArray();

            cmbFrom.Items.AddRange(codes);
            cmbTo.Items.AddRange(codes);

            if (!string.IsNullOrEmpty(defaultFrom) && cmbFrom.Items.Contains(defaultFrom))
                cmbFrom.SelectedItem = defaultFrom;
            else if (cmbFrom.Items.Contains("USD"))
                cmbFrom.SelectedItem = "USD";
            else if (cmbFrom.Items.Count > 0)
                cmbFrom.SelectedIndex = 0;

            if (!string.IsNullOrEmpty(defaultTo) && cmbTo.Items.Contains(defaultTo))
                cmbTo.SelectedItem = defaultTo;
            else if (cmbTo.Items.Contains("ILS"))
                cmbTo.SelectedItem = "ILS";
            else if (cmbTo.Items.Count > 1)
                cmbTo.SelectedIndex = 1;

            CalculateConversion();
        }

        private void BtnSwap_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null) return;
            object temp = cmbFrom.SelectedItem;
            cmbFrom.SelectedItem = cmbTo.SelectedItem;
            cmbTo.SelectedItem = temp;
            CalculateConversion();
        }

        private void CalculateConversion(bool showErrorMessage = false)
        {
            if (_latestDay == null || cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null)
                return;

            string fromCode = cmbFrom.SelectedItem.ToString();
            string toCode = cmbTo.SelectedItem.ToString();
            decimal fromRate = _latestDay.Rates[fromCode];
            decimal toRate = _latestDay.Rates[toCode];

            decimal unitRate = _converterService.Convert(1m, fromRate, toRate);
            lblUnitRate.Text = $"1 {fromCode} = {unitRate:F6} {toCode}";

            if (!decimal.TryParse(txtAmount.Text, out decimal amount) || amount < 0)
            {
                txtResult.Text = "";
                if (showErrorMessage)
                {
                    MessageBox.Show("يرجى إدخال مبلغ رقمي صحيح غير سالب.", "تنبيه",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                return;
            }

            decimal converted = _converterService.Convert(amount, fromRate, toRate);
            txtResult.Text = $"{converted:F4} {toCode}";
        }

        private void BtnAddFavorite_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null) return;

            string fromCode = cmbFrom.SelectedItem.ToString();
            string toCode = cmbTo.SelectedItem.ToString();

            bool added = _favoritesService.AddFavorite(fromCode, toCode);
            if (added)
            {
                MessageBox.Show($"تمت إضافة الزوج ({fromCode} -> {toCode}) إلى المفضلة.", "تمت الإضافة",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("هذا الزوج موجود بالفعل في قائمة المفضلة!", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
