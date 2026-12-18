using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CurrencyConverterApp.Interfaces;
using CurrencyConverterApp.Models;

namespace CurrencyConverterApp.Forms
{
    public partial class FavoritesForm : Form
    {
        private readonly IFavoritesService _favoritesService;
        private readonly Action<string, string> _onUsePair;

        public FavoritesForm(IFavoritesService favoritesService, Action<string, string> onUsePair)
        {
            _favoritesService = favoritesService;
            _onUsePair = onUsePair;
            InitializeComponent();
            ConfigureColumns();
        }

        private void ConfigureColumns()
        {
            dgvFavorites.Columns.Clear();

            dgvFavorites.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "FromCurrency",
                HeaderText = "من عملة",
                DataPropertyName = "FromCurrency"
            });

            dgvFavorites.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ToCurrency",
                HeaderText = "إلى عملة",
                DataPropertyName = "ToCurrency"
            });
        }

        private void FavoritesForm_Load(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            IReadOnlyList<CurrencyPair> list = _favoritesService.GetFavorites();
            dgvFavorites.DataSource = null;
            dgvFavorites.DataSource = new List<CurrencyPair>(list);
        }

        private void UseSelectedPair()
        {
            if (dgvFavorites.SelectedRows.Count == 0)
            {
                MessageBox.Show("يرجى تحديد زوج عملات أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            CurrencyPair pair = dgvFavorites.SelectedRows[0].DataBoundItem as CurrencyPair;
            if (pair != null && _onUsePair != null)
            {
                _onUsePair(pair.FromCurrency, pair.ToCurrency);
            }
        }

        private void btnUsePair_Click(object sender, EventArgs e)
        {
            UseSelectedPair();
        }

        private void dgvFavorites_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            CurrencyPair pair = dgvFavorites.Rows[e.RowIndex].DataBoundItem as CurrencyPair;
            if (pair != null && _onUsePair != null)
            {
                _onUsePair(pair.FromCurrency, pair.ToCurrency);
            }
        }

        private void btnDeleteSelected_Click(object sender, EventArgs e)
        {
            if (dgvFavorites.SelectedRows.Count == 0)
            {
                MessageBox.Show("يرجى تحديد صف لحذفه.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            CurrencyPair pair = dgvFavorites.SelectedRows[0].DataBoundItem as CurrencyPair;
            if (pair != null)
            {
                _favoritesService.RemoveFavorite(pair.FromCurrency, pair.ToCurrency);
                RefreshGrid();
            }
        }
    }
}
