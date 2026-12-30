using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using CurrencyConverterApp.Models;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class AnalysisForm : Form
    {
        private ExchangeRateService _rateService;
        private DateTimePicker dtpFrom;
        private DateTimePicker dtpTo;
        private ComboBox cmbCurrency;
        private Button btnShowChart;
        private Chart chartRates;
        private Label lblStats;

        public AnalysisForm(ExchangeRateService rateService)
        {
            InitializeComponent();
            _rateService = rateService;

            SetupCustomUI();
            LoadInitialData();
        }

        private void SetupCustomUI()
        {
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 11);

            Label lblTitle = new Label
            {
                Text = "التحليل التاريخي مقابل الدولار",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Location = new Point(20, 15),
                AutoSize = true
            };

            Label lblFrom = new Label { Text = "من تاريخ:", Location = new Point(20, 62), AutoSize = true };
            dtpFrom = new DateTimePicker
            {
                Location = new Point(100, 59),
                Width = 140,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd-MM-yyyy"
            };

            Label lblTo = new Label { Text = "إلى تاريخ:", Location = new Point(255, 62), AutoSize = true };
            dtpTo = new DateTimePicker
            {
                Location = new Point(335, 59),
                Width = 140,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd-MM-yyyy"
            };

            Label lblCurr = new Label { Text = "العملة:", Location = new Point(20, 105), AutoSize = true };
            cmbCurrency = new ComboBox
            {
                Location = new Point(100, 102),
                Width = 140,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            btnShowChart = new Button
            {
                Text = "عرض الرسم",
                Location = new Point(255, 100),
                Size = new Size(220, 34),
                BackColor = Color.FromArgb(29, 78, 137),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnShowChart.FlatAppearance.BorderSize = 0;
            btnShowChart.Click += (s, e) => GenerateChart();

            chartRates = new Chart
            {
                Location = new Point(20, 150),
                Size = new Size(660, 310),
                BackColor = Color.White
            };

            ChartArea area = new ChartArea("MainArea");
            area.AxisX.MajorGrid.LineColor = Color.LightGray;
            area.AxisY.MajorGrid.LineColor = Color.LightGray;
            area.AxisY.IsStartedFromZero = false;
            area.AxisY.LabelStyle.Format = "F2";
            chartRates.ChartAreas.Add(area);

            Series series = new Series("ExchangeRate")
            {
                ChartType = SeriesChartType.Line,
                BorderWidth = 3,
                Color = Color.FromArgb(29, 78, 137),
                MarkerStyle = MarkerStyle.Circle,
                MarkerSize = 8,
                MarkerColor = Color.FromArgb(29, 78, 137)
            };
            chartRates.Series.Add(series);

            lblStats = new Label
            {
                Text = "",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Location = new Point(20, 475),
                AutoSize = true
            };

            this.Controls.Add(lblTitle);
            this.Controls.Add(lblFrom);
            this.Controls.Add(dtpFrom);
            this.Controls.Add(lblTo);
            this.Controls.Add(dtpTo);
            this.Controls.Add(lblCurr);
            this.Controls.Add(cmbCurrency);
            this.Controls.Add(btnShowChart);
            this.Controls.Add(chartRates);
            this.Controls.Add(lblStats);
        }

        private void LoadInitialData()
        {
            var dates = _rateService.GetAvailableDates();
            if (dates.Count > 0)
            {
                dtpFrom.Value = dates.First();
                dtpTo.Value = dates.Last();
            }

            var latest = _rateService.GetLatestDay();
            if (latest != null)
            {
                foreach (var code in latest.Rates.Keys)
                {
                    if (code != "USD")
                        cmbCurrency.Items.Add(code);
                }

                if (cmbCurrency.Items.Contains("ILS"))
                    cmbCurrency.SelectedItem = "ILS";
                else if (cmbCurrency.Items.Count > 0)
                    cmbCurrency.SelectedIndex = 0;
            }
        }

        private void GenerateChart()
        {
            chartRates.Series["ExchangeRate"].Points.Clear();
            lblStats.Text = "";

            if (cmbCurrency.SelectedItem == null)
            {
                MessageBox.Show("لا توجد عملات متاحة للتحليل.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                MessageBox.Show("تاريخ البداية يجب أن يكون أقدم من أو يساوي تاريخ النهاية!", "خطأ في التواريخ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string selectedCurr = cmbCurrency.SelectedItem.ToString();
            List<ExchangeRateDay> daysInRange = _rateService.GetRatesInRange(dtpFrom.Value, dtpTo.Value);

            List<Tuple<DateTime, decimal>> validPoints = new List<Tuple<DateTime, decimal>>();
            foreach (var day in daysInRange)
            {
                if (day.Rates.ContainsKey(selectedCurr))
                {
                    validPoints.Add(new Tuple<DateTime, decimal>(day.Date, day.Rates[selectedCurr]));
                }
            }

            if (validPoints.Count == 0)
            {
                MessageBox.Show("لا توجد بيانات أسعار متاحة لهذه العملة ضمن الفترة المحددة.", "لا توجد بيانات",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            foreach (var pt in validPoints)
            {
                chartRates.Series["ExchangeRate"].Points.AddXY(pt.Item1.ToString("dd-MM"), pt.Item2);
            }

            int count = validPoints.Count;
            decimal minRate = validPoints.Min(p => p.Item2);
            decimal maxRate = validPoints.Max(p => p.Item2);
            decimal avgRate = validPoints.Average(p => p.Item2);

            lblStats.Text = $"عدد الأيام: {count}   |   أدنى: {minRate:F4}   |   أعلى: {maxRate:F4}   |   المتوسط: {avgRate:F4}";
        }

        private void AnalysisForm_Load(object sender, EventArgs e)
        {

        }
    }
}
