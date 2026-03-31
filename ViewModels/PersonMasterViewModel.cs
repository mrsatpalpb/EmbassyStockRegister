using EmbassyStockRegister.Data;
using EmbassyStockRegister.Helpers;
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
    public class PersonMasterViewModel : BaseViewModel
    {
        private Person? _selectedPerson;
        private string _searchText = string.Empty;
        private bool _isEditing;

        // Form fields
        private string _formFullName = string.Empty;
        private string _formDesignation = string.Empty;
        private string _formDepartment = string.Empty;
        private string _formContact = string.Empty;
        private string _formEmail = string.Empty;
        private DateTime _formJoiningDate = DateTime.Today;
        private bool _formIsActive = true;

        public ObservableCollection<Person> Persons { get; } = new();

        public Person? SelectedPerson
        {
            get => _selectedPerson;
            set
            {
                SetField(ref _selectedPerson, value);
                if (value != null) LoadForm(value);
            }
        }

        public string SearchText
        {
            get => _searchText;
            set { SetField(ref _searchText, value); _ = LoadAsync(); }
        }

        public bool IsEditing { get => _isEditing; set => SetField(ref _isEditing, value); }

        public string FormFullName { get => _formFullName; set => SetField(ref _formFullName, value); }
        public string FormDesignation { get => _formDesignation; set => SetField(ref _formDesignation, value); }
        public string FormDepartment { get => _formDepartment; set => SetField(ref _formDepartment, value); }
        public string FormContact { get => _formContact; set => SetField(ref _formContact, value); }
        public string FormEmail { get => _formEmail; set => SetField(ref _formEmail, value); }
        public DateTime FormJoiningDate { get => _formJoiningDate; set => SetField(ref _formJoiningDate, value); }
        public bool FormIsActive { get => _formIsActive; set => SetField(ref _formIsActive, value); }

        public ICommand AddNewCommand { get; }
        public ICommand SaveCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand CancelCommand { get; }

        public PersonMasterViewModel()
        {
            AddNewCommand = new RelayCommand(_ => StartNew());
            SaveCommand = new RelayCommand(async _ => await SaveAsync());
            DeleteCommand = new RelayCommand(async _ => await DeleteAsync(), _ => SelectedPerson != null);
            CancelCommand = new RelayCommand(_ => { IsEditing = false; ClearForm(); });
        }

        public async Task LoadAsync()
        {
            using var db = new AppDbContext();
            var q = db.Persons.AsQueryable();
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                var s = SearchText.ToLower();
                q = q.Where(p => p.FullName.ToLower().Contains(s) ||
                                 p.Designation.ToLower().Contains(s) ||
                                 p.Department.ToLower().Contains(s));
            }
            var persons = await q.OrderBy(p => p.FullName).ToListAsync();
            Persons.Clear();
            foreach (var p in persons) Persons.Add(p);
        }

        private void StartNew()
        {
            SelectedPerson = null;
            ClearForm();
            IsEditing = true;
        }

        private void ClearForm()
        {
            FormFullName = string.Empty;
            FormDesignation = string.Empty;
            FormDepartment = string.Empty;
            FormContact = string.Empty;
            FormEmail = string.Empty;
            FormJoiningDate = DateTime.Today;
            FormIsActive = true;
        }

        private void LoadForm(Person p)
        {
            FormFullName = p.FullName;
            FormDesignation = p.Designation;
            FormDepartment = p.Department;
            FormContact = p.ContactNo;
            FormEmail = p.Email;
            FormJoiningDate = p.JoiningDate;
            FormIsActive = p.IsActive;
            IsEditing = true;
        }

        private async Task SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(FormFullName))
            {
                MessageBox.Show("Full Name is required.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using var db = new AppDbContext();

            if (SelectedPerson == null)
            {
                var person = new Person
                {
                    FullName = FormFullName,
                    Designation = FormDesignation,
                    Department = FormDepartment,
                    ContactNo = FormContact,
                    Email = FormEmail,
                    JoiningDate = FormJoiningDate,
                    IsActive = FormIsActive
                };
                db.Persons.Add(person);
            }
            else
            {
                var existing = await db.Persons.FindAsync(SelectedPerson.PersonID);
                if (existing != null)
                {
                    existing.FullName = FormFullName;
                    existing.Designation = FormDesignation;
                    existing.Department = FormDepartment;
                    existing.ContactNo = FormContact;
                    existing.Email = FormEmail;
                    existing.JoiningDate = FormJoiningDate;
                    existing.IsActive = FormIsActive;
                }
            }

            await db.SaveChangesAsync();
            IsEditing = false;
            ClearForm();
            await LoadAsync();
            MessageBox.Show("Person saved successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private async Task DeleteAsync()
        {
            if (SelectedPerson == null) return;
            var result = MessageBox.Show($"Are you sure you want to delete '{SelectedPerson.FullName}'?",
                "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes) return;

            using var db = new AppDbContext();
            var p = await db.Persons.FindAsync(SelectedPerson.PersonID);
            if (p != null)
            {
                p.IsActive = false;
                await db.SaveChangesAsync();
            }
            IsEditing = false;
            ClearForm();
            SelectedPerson = null;
            await LoadAsync();
        }
    }
}
