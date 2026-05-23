using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.IO;
using System.Threading.Tasks;
using HealthcareManagementSystem.Commands;
using HealthcareManagementSystem.Models;
using System.Windows.Input;
using System.Windows;
using System.Windows.Controls;
using HealthcareManagementSystem.Services;
using System.Diagnostics;

namespace HealthcareManagementSystem.ViewModels
{
    public class PatientViewModel : BaseViewModel
    {
        private readonly DatabaseService _dbService;
        private ObservableCollection<Patient> _patients;
        private Patient _selectedPatient;
        private string _firstName;
        private string _lastName;
        private DateTime _dateOfBirth = DateTime.Now.AddYears(-30);
        private object _gender; // Changed from string to object to handle ComboBoxItem
        private string _phoneNumber;
        private string _email;
        private string _address;
        private string _bloodGroup;

        public ObservableCollection<Patient> Patients
        {
            get => _patients;
            set
            {
                _patients = value;
                OnPropertyChanged();
                UpdateCounts();
            }
        }

        private void UpdateCounts()
        {
            if (Patients == null) return;

            TotalPatients = Patients.Count;

            MalePatients = Patients.Count(p =>
                p.Gender != null &&
                p.Gender.Equals("Male", StringComparison.OrdinalIgnoreCase));

            FemalePatients = Patients.Count(p =>
                p.Gender != null &&
                p.Gender.Equals("Female", StringComparison.OrdinalIgnoreCase));
        }

        public Patient SelectedPatient
        {
            get => _selectedPatient;
            set
            {
                SetProperty(ref _selectedPatient, value);
                if (value != null)
                {
                    FirstName = value.FirstName;
                    LastName = value.LastName;
                    DateOfBirth = value.DateOfBirth;
                    Gender = value.Gender; // This will set the string value
                    PhoneNumber = value.PhoneNumber;
                    Email = value.Email;
                    Address = value.Address;
                    BloodGroup = value.BloodGroup;
                }
            }
        }

        public string FirstName
        {
            get => _firstName;
            set => SetProperty(ref _firstName, value);
        }

        public string LastName
        {
            get => _lastName;
            set => SetProperty(ref _lastName, value);
        }

        public DateTime DateOfBirth
        {
            get => _dateOfBirth;
            set => SetProperty(ref _dateOfBirth, value);
        }

        // Fixed Gender property to handle both ComboBoxItem and string
        public object Gender
        {
            get => _gender;
            set
            {
                if (SetProperty(ref _gender, value))
                {
                    OnPropertyChanged(nameof(GenderString));
                }
            }
        }

        // Helper property to get the actual string value
        public string GenderString
        {
            get
            {
                if (_gender == null)
                    return string.Empty;

                // If it's a ComboBoxItem, extract the Content
                if (_gender is ComboBoxItem item)
                    return item.Content?.ToString() ?? string.Empty;

                // Otherwise, just convert to string
                return _gender.ToString();
            }
        }

        private int _totalPatients;
        public int TotalPatients
        {
            get => _totalPatients;
            set { _totalPatients = value; OnPropertyChanged(); }
        }

        private int _malePatients;
        public int MalePatients
        {
            get => _malePatients;
            set { _malePatients = value; OnPropertyChanged(); }
        }

        private int _femalePatients;
        public int FemalePatients
        {
            get => _femalePatients;
            set { _femalePatients = value; OnPropertyChanged(); }
        }

        public string PhoneNumber
        {
            get => _phoneNumber;
            set => SetProperty(ref _phoneNumber, value);
        }

        public string Email
        {
            get => _email;
            set => SetProperty(ref _email, value);
        }

        public string Address
        {
            get => _address;
            set => SetProperty(ref _address, value);
        }

        public string BloodGroup
        {
            get => _bloodGroup;
            set => SetProperty(ref _bloodGroup, value);
        }

        public ICommand AddPatientCommand { get; }
        public ICommand UpdatePatientCommand { get; }
        public ICommand DeletePatientCommand { get; }
        public ICommand ClearFormCommand { get; }
        public ICommand OpenVideoTutorialCommand { get; }

        public PatientViewModel()
        {
            _dbService = new DatabaseService();
            Patients = new ObservableCollection<Patient>();

            AddPatientCommand = new RelayCommand(o => AddPatient());
            UpdatePatientCommand = new RelayCommand(o => UpdatePatient(), o => SelectedPatient != null);
            DeletePatientCommand = new RelayCommand(o => DeletePatient(), o => SelectedPatient != null);
            ClearFormCommand = new RelayCommand(o => ClearForm());
            OpenVideoTutorialCommand = new RelayCommand(OpenVideoTutorial);
            LoadPatients();
        }

        private void OpenVideoTutorial(object obj)
        {
            string videoPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Assets",
                "Videos",
                "patient_tutorial.mp4"
            );

            if (!File.Exists(videoPath))
            {
                MessageBox.Show("Video file not found:\n" + videoPath);
                return;
            }

            Process.Start(new ProcessStartInfo
            {
                FileName = videoPath,
                UseShellExecute = true
            });
        }

        private void LoadPatients()
        {
            var patients = _dbService.GetAllPatients();
            Patients.Clear();

            foreach (var patient in patients)
            {
                Patients.Add(patient);
            }
            UpdateCounts();
        }

        private void AddPatient()
        {
            if (string.IsNullOrWhiteSpace(FirstName) || string.IsNullOrWhiteSpace(LastName))
            {
                MessageBox.Show("Please enter first and last name.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var patient = new Patient
            {
                FirstName = FirstName,
                LastName = LastName,
                DateOfBirth = DateOfBirth,
                Gender = GenderString, // Use GenderString to get the actual string value
                PhoneNumber = PhoneNumber,
                Email = Email,
                Address = Address,
                BloodGroup = BloodGroup
            };

            if (_dbService.AddPatient(patient))
            {
                MessageBox.Show("Patient added successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadPatients();
                ClearForm();
            }
        }

        private void UpdatePatient()
        {
            if (SelectedPatient == null) return;

            SelectedPatient.FirstName = FirstName;
            SelectedPatient.LastName = LastName;
            SelectedPatient.DateOfBirth = DateOfBirth;
            SelectedPatient.Gender = GenderString; // Use GenderString
            SelectedPatient.PhoneNumber = PhoneNumber;
            SelectedPatient.Email = Email;
            SelectedPatient.Address = Address;
            SelectedPatient.BloodGroup = BloodGroup;

            if (_dbService.UpdatePatient(SelectedPatient))
            {
                MessageBox.Show("Patient updated successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                LoadPatients();
                ClearForm();
            }
        }

        private void DeletePatient()
        {
            if (SelectedPatient == null) return;

            var result = MessageBox.Show($"Are you sure you want to delete patient {SelectedPatient.FullName}?",
                "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                if (_dbService.DeletePatient(SelectedPatient.PatientID))
                {
                    MessageBox.Show("Patient deleted successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadPatients();
                    ClearForm();
                }
            }
        }

        private void ClearForm()
        {
            FirstName = string.Empty;
            LastName = string.Empty;
            DateOfBirth = DateTime.Now.AddYears(-30);
            Gender = null; // Clear the gender selection
            PhoneNumber = string.Empty;
            Email = string.Empty;
            Address = string.Empty;
            BloodGroup = string.Empty;
            SelectedPatient = null;
        }
    }
}