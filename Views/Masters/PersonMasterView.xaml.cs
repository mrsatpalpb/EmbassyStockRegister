using EmbassyStockRegister.Models;
using EmbassyStockRegister.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace EmbassyStockRegister.Views.Masters
{
    public partial class PersonMasterView : UserControl
    {
        private readonly PersonMasterViewModel _vm;
        private int? _editingId;

        public PersonMasterView()
        {
            InitializeComponent();
            _vm = new PersonMasterViewModel();
            dpJoining.SelectedDate = System.DateTime.Today;
            chkIsActive.IsChecked = true;

            Loaded += async (s, e) =>
            {
                await _vm.LoadAsync();
                PersonGrid.ItemsSource = _vm.Persons;
                UpdateCount();
            };
        }

        private void UpdateCount()
        {
            txtPersonCount.Text = $"{_vm.Persons.Count} person(s) found";
        }

        private async void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            _vm.SearchText = txtSearch.Text;
            await _vm.LoadAsync();
            PersonGrid.ItemsSource = _vm.Persons;
            UpdateCount();
        }

        private void PersonGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (PersonGrid.SelectedItem is not Person p) return;
            _editingId = p.PersonID;

            txtFullName.Text = p.FullName;
            txtDesignation.Text = p.Designation;
            txtDepartment.Text = p.Department;
            txtContact.Text = p.ContactNo;
            txtEmail.Text = p.Email;
            dpJoining.SelectedDate = p.JoiningDate;
            chkIsActive.IsChecked = p.IsActive;
        }

        private void BtnAddNew_Click(object sender, RoutedEventArgs e)
        {
            _editingId = null;
            PersonGrid.SelectedItem = null;
            ClearForm();
        }

        private void ClearForm()
        {
            txtFullName.Text = string.Empty;
            txtDesignation.Text = string.Empty;
            txtDepartment.Text = string.Empty;
            txtContact.Text = string.Empty;
            txtEmail.Text = string.Empty;
            dpJoining.SelectedDate = System.DateTime.Today;
            chkIsActive.IsChecked = true;
            txtFullName.Focus();
        }

        private async void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Full Name is required.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using var db = new EmbassyStockRegister.Data.AppDbContext();

            if (_editingId == null)
            {
                db.Persons.Add(new Person
                {
                    FullName = txtFullName.Text.Trim(),
                    Designation = txtDesignation.Text.Trim(),
                    Department = txtDepartment.Text.Trim(),
                    ContactNo = txtContact.Text.Trim(),
                    Email = txtEmail.Text.Trim(),
                    JoiningDate = dpJoining.SelectedDate ?? System.DateTime.Today,
                    IsActive = chkIsActive.IsChecked == true
                });
            }
            else
            {
                var existing = await db.Persons.FindAsync(_editingId);
                if (existing != null)
                {
                    existing.FullName = txtFullName.Text.Trim();
                    existing.Designation = txtDesignation.Text.Trim();
                    existing.Department = txtDepartment.Text.Trim();
                    existing.ContactNo = txtContact.Text.Trim();
                    existing.Email = txtEmail.Text.Trim();
                    existing.JoiningDate = dpJoining.SelectedDate ?? System.DateTime.Today;
                    existing.IsActive = chkIsActive.IsChecked == true;
                }
            }

            await db.SaveChangesAsync();
            await _vm.LoadAsync();
            PersonGrid.ItemsSource = _vm.Persons;
            UpdateCount();
            ClearForm();
            _editingId = null;
            MessageBox.Show("Person saved successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            _editingId = null;
            PersonGrid.SelectedItem = null;
            ClearForm();
        }
    }
}
