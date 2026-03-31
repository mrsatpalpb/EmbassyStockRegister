using EmbassyStockRegister.Data;
using EmbassyStockRegister.Models;
using EmbassyStockRegister.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace EmbassyStockRegister.Views.Masters
{
    public partial class LocationMasterView : UserControl
    {
        private readonly LocationMasterViewModel _vm;
        private int? _editingId;

        public LocationMasterView()
        {
            InitializeComponent();
            _vm = new LocationMasterViewModel();
            chkIsActive.IsChecked = true;

            Loaded += async (s, e) =>
            {
                await _vm.LoadAsync();
                LocationGrid.ItemsSource = _vm.Locations;
                UpdateCount();
            };
        }

        private void UpdateCount()
        {
            txtLocCount.Text = $"{_vm.Locations.Count} location(s)";
        }

        private async void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            _vm.SearchText = txtSearch.Text;
            await _vm.LoadAsync();
            LocationGrid.ItemsSource = _vm.Locations;
            UpdateCount();
        }

        private void LocationGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (LocationGrid.SelectedItem is not Location loc) return;
            _editingId = loc.LocationID;
            txtName.Text = loc.LocationName;
            txtFloor.Text = loc.Floor;
            txtBlock.Text = loc.Block;
            txtDescription.Text = loc.Description;
            chkIsActive.IsChecked = loc.IsActive;
        }

        private void BtnAddNew_Click(object sender, RoutedEventArgs e)
        {
            _editingId = null;
            LocationGrid.SelectedItem = null;
            ClearForm();
        }

        private void ClearForm()
        {
            txtName.Text = string.Empty;
            txtFloor.Text = string.Empty;
            txtBlock.Text = string.Empty;
            txtDescription.Text = string.Empty;
            chkIsActive.IsChecked = true;
            txtName.Focus();
        }

        private async void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Location Name is required.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using var db = new AppDbContext();

            if (_editingId == null)
            {
                db.Locations.Add(new Location
                {
                    LocationName = txtName.Text.Trim(),
                    Floor = txtFloor.Text.Trim(),
                    Block = txtBlock.Text.Trim(),
                    Description = txtDescription.Text.Trim(),
                    IsActive = chkIsActive.IsChecked == true
                });
            }
            else
            {
                var existing = await db.Locations.FindAsync(_editingId);
                if (existing != null)
                {
                    existing.LocationName = txtName.Text.Trim();
                    existing.Floor = txtFloor.Text.Trim();
                    existing.Block = txtBlock.Text.Trim();
                    existing.Description = txtDescription.Text.Trim();
                    existing.IsActive = chkIsActive.IsChecked == true;
                }
            }

            await db.SaveChangesAsync();
            await _vm.LoadAsync();
            LocationGrid.ItemsSource = _vm.Locations;
            UpdateCount();
            ClearForm();
            _editingId = null;
            MessageBox.Show("Location saved!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            _editingId = null;
            LocationGrid.SelectedItem = null;
            ClearForm();
        }
    }
}
