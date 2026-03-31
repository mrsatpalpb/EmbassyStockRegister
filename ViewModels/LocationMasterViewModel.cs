using EmbassyStockRegister.Data;
using EmbassyStockRegister.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace EmbassyStockRegister.ViewModels
{
    public class LocationMasterViewModel : BaseViewModel
    {
        private Location? _selectedLocation;
        private string _searchText = string.Empty;
        private bool _isEditing;

        private string _formName = string.Empty;
        private string _formFloor = string.Empty;
        private string _formBlock = string.Empty;
        private string _formDescription = string.Empty;
        private bool _formIsActive = true;

        public ObservableCollection<Location> Locations { get; } = new();

        public Location? SelectedLocation
        {
            get => _selectedLocation;
            set
            {
                SetField(ref _selectedLocation, value);
                if (value != null) LoadForm(value);
            }
        }

        public string SearchText
        {
            get => _searchText;
            set { SetField(ref _searchText, value); _ = LoadAsync(); }
        }

        public bool IsEditing { get => _isEditing; set => SetField(ref _isEditing, value); }
        public string FormName { get => _formName; set => SetField(ref _formName, value); }
        public string FormFloor { get => _formFloor; set => SetField(ref _formFloor, value); }
        public string FormBlock { get => _formBlock; set => SetField(ref _formBlock, value); }
        public string FormDescription { get => _formDescription; set => SetField(ref _formDescription, value); }
        public bool FormIsActive { get => _formIsActive; set => SetField(ref _formIsActive, value); }

        public ICommand AddNewCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand CancelCommand { get; }

        public LocationMasterViewModel()
        {
            AddNewCommand = new RelayCommand(_ => StartNew());
            SaveCommand = new RelayCommand(async _ => await SaveAsync());
            DeleteCommand = new RelayCommand(async _ => await DeleteAsync(), _ => SelectedLocation != null);
            CancelCommand = new RelayCommand(_ => { IsEditing = false; ClearForm(); });
        }

        public async Task LoadAsync()
        {
            using var db = new AppDbContext();
            var q = db.Locations.AsQueryable();
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                var s = SearchText.ToLower();
                q = q.Where(l => l.LocationName.ToLower().Contains(s) ||
                                 l.Floor.ToLower().Contains(s) ||
                                 l.Block.ToLower().Contains(s));
            }
            var locs = await q.OrderBy(l => l.LocationName).ToListAsync();
            Locations.Clear();
            foreach (var l in locs) Locations.Add(l);
        }

        private void StartNew()
        {
            SelectedLocation = null;
            ClearForm();
            IsEditing = true;
        }

        private void ClearForm()
        {
            FormName = string.Empty;
            FormFloor = string.Empty;
            FormBlock = string.Empty;
            FormDescription = string.Empty;
            FormIsActive = true;
        }

        private void LoadForm(Location l)
        {
            FormName = l.LocationName;
            FormFloor = l.Floor;
            FormBlock = l.Block;
            FormDescription = l.Description;
            FormIsActive = l.IsActive;
            IsEditing = true;
        }

        private async Task SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(FormName))
            {
                MessageBox.Show("Location Name is required.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using var db = new AppDbContext();

            if (SelectedLocation == null)
            {
                db.Locations.Add(new Location
                {
                    LocationName = FormName,
                    Floor = FormFloor,
                    Block = FormBlock,
                    Description = FormDescription,
                    IsActive = FormIsActive
                });
            }
            else
            {
                var existing = await db.Locations.FindAsync(SelectedLocation.LocationID);
                if (existing != null)
                {
                    existing.LocationName = FormName;
                    existing.Floor = FormFloor;
                    existing.Block = FormBlock;
                    existing.Description = FormDescription;
                    existing.IsActive = FormIsActive;
                }
            }

            await db.SaveChangesAsync();
            IsEditing = false;
            ClearForm();
            await LoadAsync();
            MessageBox.Show("Location saved successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private async Task DeleteAsync()
        {
            if (SelectedLocation == null) return;
            var result = MessageBox.Show($"Deactivate '{SelectedLocation.LocationName}'?",
                "Confirm", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes) return;

            using var db = new AppDbContext();
            var l = await db.Locations.FindAsync(SelectedLocation.LocationID);
            if (l != null)
            {
                l.IsActive = false;
                await db.SaveChangesAsync();
            }

            IsEditing = false;
            ClearForm();
            SelectedLocation = null;
            await LoadAsync();
        }
    }
}
