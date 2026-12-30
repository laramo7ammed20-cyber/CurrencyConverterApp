using System;
using System.Drawing;
using System.Windows.Forms;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class MainForm : Form
    {
        private ExchangeRateService _rateService;
        private FavoritesService _favoritesService;
        private CurrencyConverterService _converterService;

        private Panel pnlSidebar;
        private Panel pnlContent;
        private Button btnToggleMenu;
        private Button btnHome, btnRates, btnConverter, btnFavorites, btnAnalysis, btnLogout;
        private bool isSidebarExpanded = true;

        public MainForm()
        {
            InitializeComponent();

            _rateService = new ExchangeRateService();
            _favoritesService = new FavoritesService();
            _converterService = new CurrencyConverterService();

            try
            {
                _rateService.LoadDefaultFiles();
            }
            catch (Exception ex)
            {
                MessageBox.Show("تنبيه أثناء تحميل الملفات الافتراضية: " + ex.Message,
                    "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            SetupCustomUI();
            ShowHomePage();
        }

        private void SetupCustomUI()
        {
            this.Text = "Currency Converter Application";
            this.Size = new Size(980, 620);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.RightToLeft = RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Font = new Font("Segoe UI", 11);

            pnlSidebar = new Panel
            {
                Dock = DockStyle.Left,
                Width = 220,
                BackColor = Color.FromArgb(24, 49, 79)
            };

            pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(245, 247, 250),
                Padding = new Padding(20)
            };

            btnLogout = CreateNavButton("تسجيل الخروج", (s, e) => Logout());
            btnAnalysis = CreateNavButton("التحليل التاريخي", (s, e) => OpenAnalysisForm());
            btnFavorites = CreateNavButton("المفضلة", (s, e) => OpenFavoritesForm());
            btnConverter = CreateNavButton("تحويل العملات", (s, e) => OpenConverterForm());
            btnRates = CreateNavButton("أسعار العملات", (s, e) => OpenRatesForm());
            btnHome = CreateNavButton("الرئيسية", (s, e) => ShowHomePage());
            btnToggleMenu = CreateNavButton("☰  القائمة", (s, e) => ToggleSidebar());
            btnToggleMenu.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            pnlSidebar.Controls.Add(btnLogout);
            pnlSidebar.Controls.Add(btnAnalysis);
            pnlSidebar.Controls.Add(btnFavorites);
            pnlSidebar.Controls.Add(btnConverter);
            pnlSidebar.Controls.Add(btnRates);
            pnlSidebar.Controls.Add(btnHome);
            pnlSidebar.Controls.Add(btnToggleMenu);

            this.Controls.Add(pnlContent);
            this.Controls.Add(pnlSidebar);
        }

        private Button CreateNavButton(string text, EventHandler onClick)
        {
            Button btn = new Button
            {
                Text = "   " + text,
                Dock = DockStyle.Top,
                Height = 52,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = Color.FromArgb(24, 49, 79),
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.Hand,
                Tag = text
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(41, 82, 128);
            btn.Click += onClick;
            return btn;
        }

        private void ToggleSidebar()
        {
            isSidebarExpanded = !isSidebarExpanded;
            pnlSidebar.Width = isSidebarExpanded ? 220 : 55;

            foreach (Control ctrl in pnlSidebar.Controls)
            {
                if (ctrl is Button btn)
                {
                    if (btn == btnToggleMenu)
                        btn.Text = isSidebarExpanded ? "   ☰  القائمة" : " ☰";
                    else
                        btn.Text = isSidebarExpanded ? "   " + btn.Tag.ToString() : "";
                }
            }
        }

        private void HighlightActiveButton(Button activeBtn)
        {
            foreach (Control ctrl in pnlSidebar.Controls)
            {
                if (ctrl is Button btn)
                    btn.BackColor = Color.FromArgb(24, 49, 79);
            }
            if (activeBtn != null)
                activeBtn.BackColor = Color.FromArgb(46, 107, 158);
        }

        private void LoadChildForm(Form childForm, Button activeBtn)
        {
            HighlightActiveButton(activeBtn);
            pnlContent.Controls.Clear();

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            childForm.RightToLeft = RightToLeft.Yes;
            childForm.RightToLeftLayout = true;

            pnlContent.Controls.Add(childForm);
            childForm.Show();
        }

        private void ShowHomePage()
        {
            HighlightActiveButton(btnHome);
            pnlContent.Controls.Clear();

            Panel welcomeBox = new Panel { Dock = DockStyle.Fill };

            Label lblMain = new Label
            {
                Text = "نظام تحويل العملات",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 80
            };

            Label lblSub = new Label
            {
                Text = "مرحباً بك في نظام تحويل العملات\n\nإدارة أسعار الصرف وتحويل العملات وتحليلها تاريخياً\n\nاختر إحدى الوظائف من القائمة الجانبية",
                Font = new Font("Segoe UI", 13),
                ForeColor = Color.FromArgb(71, 85, 105),
                AutoSize = false,
                TextAlign = ContentAlignment.TopCenter,
                Dock = DockStyle.Fill
            };

            welcomeBox.Controls.Add(lblSub);
            welcomeBox.Controls.Add(lblMain);
            pnlContent.Controls.Add(welcomeBox);
        }

         private void OpenRatesForm()
        {
            LoadChildForm(new RatesForm(_rateService), btnRates);
        }

        private void OpenConverterForm(string fromCurr = null, string toCurr = null)
        {
            LoadChildForm(new ConverterForm(_rateService, _favoritesService, _converterService, fromCurr, toCurr), btnConverter);
        }

        private void OpenFavoritesForm()
        {
            LoadChildForm(new FavoritesForm(_favoritesService, (from, to) => OpenConverterForm(from, to)), btnFavorites);
        }

        private void OpenAnalysisForm()
        {
            LoadChildForm(new AnalysisForm(_rateService), btnAnalysis);
        }


        private void Logout()
        {
            _favoritesService.Clear();
            this.DialogResult = DialogResult.Retry;
            this.Close();
        }
    }
}
