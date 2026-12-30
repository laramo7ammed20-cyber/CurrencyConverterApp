using System;
using System.Drawing;
using System.Windows.Forms;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class FavoritesForm : Form
    {
        private FavoritesService _favoritesService;
       
        private Action<string, string> _onSelectPair;

        private DataGridView dgvFavorites;
        private Button btnUsePair;
        private Button btnDeleteSelected;

        public FavoritesForm(FavoritesService favoritesService, Action<string, string> onSelectPair)
        {
            InitializeComponent();
            _favoritesService = favoritesService;
            _onSelectPair = onSelectPair;

            SetupCustomUI();
            LoadFavorites();
        }

        private void SetupCustomUI()
        {
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 11);

            Label lblTitle = new Label
            {
                Text = "التحويلات المفضلة",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 41, 59),
                Location = new Point(20, 15),
                AutoSize = true
            };

            btnUsePair = new Button
            {
                Text = "استخدام الزوج",
                Location = new Point(20, 60),
                Size = new Size(170, 38),
                BackColor = Color.FromArgb(29, 78, 137),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnUsePair.FlatAppearance.BorderSize = 0;
            btnUsePair.Click += (s, e) => UseSelectedPair();

            btnDeleteSelected = new Button
            {
                Text = "حذف المحدد",
                Location = new Point(205, 60),
                Size = new Size(170, 38),
                BackColor = Color.FromArgb(51, 85, 119),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnDeleteSelected.FlatAppearance.BorderSize = 0;
            btnDeleteSelected.Click += BtnDeleteSelected_Click;

           
            dgvFavorites = new DataGridView
            {
                Location = new Point(20, 115),
                Size = new Size(660, 320),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            dgvFavorites.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(24, 49, 79);
            dgvFavorites.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvFavorites.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            dgvFavorites.EnableHeadersVisualStyles = false;
            dgvFavorites.ColumnHeadersHeight = 40;
            dgvFavorites.RowTemplate.Height = 36;

            dgvFavorites.Columns.Add(new DataGridViewTextBoxColumn { Name = "FromCurrency", HeaderText = "من عملة" });
            dgvFavorites.Columns.Add(new DataGridViewTextBoxColumn { Name = "ToCurrency", HeaderText = "إلى عملة" });

          
            dgvFavorites.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0) 
                {
                    UseSelectedPair();
                }
            };

            Label lblHint = new Label
            {
                Text = "انقر نقراً مزدوجاً على الصف لاستخدام الزوج",
                Location = new Point(20, 450),
                AutoSize = true,
                ForeColor = Color.FromArgb(71, 85, 105)
            };

            this.Controls.Add(lblTitle);
            this.Controls.Add(btnUsePair);
            this.Controls.Add(btnDeleteSelected);
            this.Controls.Add(dgvFavorites);
            this.Controls.Add(lblHint);
        }

        private void LoadFavorites()
        {
            dgvFavorites.Rows.Clear();
            var list = _favoritesService.GetAll();
            foreach (var pair in list)
            {
                dgvFavorites.Rows.Add(pair.Item1, pair.Item2);
            }
        }

        private void UseSelectedPair()
        {
            if (dgvFavorites.SelectedRows.Count == 0)
            {
                MessageBox.Show("يرجى تحديد زوج من الجدول أولاً.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string fromCurr = dgvFavorites.SelectedRows[0].Cells["FromCurrency"].Value.ToString();
            string toCurr = dgvFavorites.SelectedRows[0].Cells["ToCurrency"].Value.ToString();

           
            _onSelectPair?.Invoke(fromCurr, toCurr);
        }

        private void BtnDeleteSelected_Click(object sender, EventArgs e)
        {
            if (dgvFavorites.SelectedRows.Count == 0)
            {
                MessageBox.Show("يرجى تحديد صف لحذفه.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string fromCurr = dgvFavorites.SelectedRows[0].Cells["FromCurrency"].Value.ToString();
            string toCurr = dgvFavorites.SelectedRows[0].Cells["ToCurrency"].Value.ToString();

            _favoritesService.RemoveFavorite(fromCurr, toCurr);
            LoadFavorites();
        }
    }
}
