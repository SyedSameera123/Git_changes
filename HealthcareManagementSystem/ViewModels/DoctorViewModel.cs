using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using HealthcareManagementSystem.Commands;
using HealthcareManagementSystem.Models;
using HealthcareManagementSystem.Services;
using System.IO;

namespace HealthcareManagementSystem.ViewModels
{
    public class DoctorViewModel : BaseViewModel
    {
        private readonly DatabaseService _dbService;

        private ObservableCollection<Doctor> _doctors;
        private Doctor _selectedDoctor;

        private string _firstName;
        private string _lastName;
        private string _specialization;
        private string _phoneNumber;
        private string _email;
        private string _licenseNumber;
        private int _experience;

        #region Collections & Selected Item

        public ObservableCollection<Doctor> Doctors
        {
            get => _doctors;
            set
            {
                SetProperty(ref _doctors, value);
                UpdateSummaryCards();
            }
        }

        public Doctor SelectedDoctor
        {
            get => _selectedDoctor;
            set
            {
                SetProperty(ref _selectedDoctor, value);
                OnPropertyChanged(nameof(IsDoctorSelected));

                if (value != null)
                {
                    FirstName = value.FirstName;
                    LastName = value.LastName;
                    Specialization = value.Specialization;
                    PhoneNumber = value.PhoneNumber;
                    Email = value.Email;
                    LicenseNumber = value.LicenseNumber;
                    Experience = value.Experience;
                }
            }
        }

        #endregion

        #region Doctor Properties (Form + Summary UI)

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

        public string Specialization
        {
            get => _specialization;
            set => SetProperty(ref _specialization, value);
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

        public string LicenseNumber
        {
            get => _licenseNumber;
            set => SetProperty(ref _licenseNumber, value);
        }

        public int Experience
        {
            get => _experience;
            set => SetProperty(ref _experience, value);
        }

        // Helper for middle summary UI
        public bool IsDoctorSelected => SelectedDoctor != null;

        #endregion

        #region Summary Card Properties

        private int _totalDoctors;
        public int TotalDoctors
        {
            get => _totalDoctors;
            set => SetProperty(ref _totalDoctors, value);
        }

        private int _totalSpecializations;
        public int TotalSpecializations
        {
            get => _totalSpecializations;
            set => SetProperty(ref _totalSpecializations, value);
        }

        private double _averageExperience;
        public double AverageExperience
        {
            get => _averageExperience;
            set => SetProperty(ref _averageExperience, value);
        }

        #endregion

        #region Commands

        public ICommand AddDoctorCommand { get; }
        public ICommand UpdateDoctorCommand { get; }
        public ICommand DeleteDoctorCommand { get; }
        public ICommand ClearFormCommand { get; }
        public ICommand PlayTutorialCommand { get; }

        #endregion

        #region Constructor

        public DoctorViewModel()
        {
            _dbService = new DatabaseService();
            Doctors = new ObservableCollection<Doctor>();

            AddDoctorCommand = new RelayCommand(o => AddDoctor());
            UpdateDoctorCommand = new RelayCommand(o => UpdateDoctor(), o => SelectedDoctor != null);
            DeleteDoctorCommand = new RelayCommand(o => DeleteDoctor(), o => SelectedDoctor != null);
            ClearFormCommand = new RelayCommand(o => ClearForm());
            PlayTutorialCommand = new RelayCommand(_ => PlayVideo());

            LoadDoctors();

            // Subscribe to collection changes
            Doctors.CollectionChanged += (s, e) => UpdateSummaryCards();

            // Initial calculation
            UpdateSummaryCards();
        }
        #endregion

        #region Private Methods

        private void UpdateSummaryCards()
        {
            if (Doctors == null || Doctors.Count == 0)
            {
                TotalDoctors = 0;
                TotalSpecializations = 0;
                AverageExperience = 0;
                return;
            }

            TotalDoctors = Doctors.Count;

            // Count unique specializations
            TotalSpecializations = Doctors
                .Where(d => !string.IsNullOrWhiteSpace(d.Specialization))
                .Select(d => d.Specialization)
                .Distinct()
                .Count();

            // Calculate average experience
            var doctorsWithExperience = Doctors.Where(d => d.Experience > 0).ToList();
            AverageExperience = doctorsWithExperience.Any()
                ? Math.Round(doctorsWithExperience.Average(d => d.Experience), 1)
                : 0;
        }

        private void PlayVideo()
        {
            string videoPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Assets",
                "Videos",
                "doctor_tutorial.mp4"
            );

            if (!File.Exists(videoPath))
            {
                MessageBox.Show("Video file not found:\n" + videoPath, "Video Not Found",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = videoPath,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error playing video: {ex.Message}", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadDoctors()
        {
            var doctors = _dbService.GetAllDoctors();
            Doctors.Clear();

            foreach (var doctor in doctors)
            {
                Doctors.Add(doctor);
            }
        }

        private void AddDoctor()
        {
            if (string.IsNullOrWhiteSpace(FirstName) || string.IsNullOrWhiteSpace(LastName))
            {
                MessageBox.Show("Please enter first and last name.",
                    "Validation Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            var doctor = new Doctor
            {
                FirstName = FirstName,
                LastName = LastName,
                Specialization = Specialization,
                PhoneNumber = PhoneNumber,
                Email = Email,
                LicenseNumber = LicenseNumber,
                Experience = Experience
            };

            if (_dbService.AddDoctor(doctor))
            {
                MessageBox.Show("Doctor added successfully!",
                    "Success",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                LoadDoctors();
                ClearForm();
            }
        }

        private void UpdateDoctor()
        {
            if (SelectedDoctor == null) return;

            SelectedDoctor.FirstName = FirstName;
            SelectedDoctor.LastName = LastName;
            SelectedDoctor.Specialization = Specialization;
            SelectedDoctor.PhoneNumber = PhoneNumber;
            SelectedDoctor.Email = Email;
            SelectedDoctor.LicenseNumber = LicenseNumber;
            SelectedDoctor.Experience = Experience;

            if (_dbService.UpdateDoctor(SelectedDoctor))
            {
                MessageBox.Show("Doctor updated successfully!",
                    "Success",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                LoadDoctors();
                ClearForm();
            }
        }

        private void DeleteDoctor()
        {
            if (SelectedDoctor == null) return;

            var result = MessageBox.Show(
                $"Are you sure you want to delete Dr. {SelectedDoctor.FullName}?",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                if (_dbService.DeleteDoctor(SelectedDoctor.DoctorID))
                {
                    MessageBox.Show("Doctor deleted successfully!",
                        "Success",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    LoadDoctors();
                    ClearForm();
                }
            }
        }

        private void ClearForm()
        {
            FirstName = string.Empty;
            LastName = string.Empty;
            Specialization = string.Empty;
            PhoneNumber = string.Empty;
            Email = string.Empty;
            LicenseNumber = string.Empty;
            Experience = 0;
            SelectedDoctor = null;
        }

        #endregion
    }
}