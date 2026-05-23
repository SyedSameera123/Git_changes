using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using HealthcareManagementSystem.Commands;
using HealthcareManagementSystem.Models;
using HealthcareManagementSystem.Services;

namespace HealthcareManagementSystem.ViewModels
{
    public class PrescriptionViewModel : BaseViewModel
    {
        private readonly DatabaseService _dbService;
        private ObservableCollection<Prescription> _prescriptions;
        private ObservableCollection<Patient> _patients;
        private ObservableCollection<Doctor> _doctors;
        private ObservableCollection<Appointment> _appointments;
        private Prescription _selectedPrescription;
        private int _selectedPatientId;
        private int _selectedDoctorId;
        private int _selectedAppointmentId;
        private string _medication;
        private string _dosage;
        private string _instructions;
        private DateTime _prescriptionDate = DateTime.Now;

        public ObservableCollection<Prescription> Prescriptions
        {
            get => _prescriptions;
            set
            {
                SetProperty(ref _prescriptions, value);
                UpdateSummaryCards();
            }
        }

        public ObservableCollection<Patient> Patients
        {
            get => _patients;
            set => SetProperty(ref _patients, value);
        }

        public ObservableCollection<Doctor> Doctors
        {
            get => _doctors;
            set => SetProperty(ref _doctors, value);
        }

        public ObservableCollection<Appointment> Appointments
        {
            get => _appointments;
            set => SetProperty(ref _appointments, value);
        }

        public Prescription SelectedPrescription
        {
            get => _selectedPrescription;
            set
            {
                SetProperty(ref _selectedPrescription, value);
                if (value != null)
                {
                    SelectedPatientId = value.PatientID;
                    SelectedDoctorId = value.DoctorID;
                    SelectedAppointmentId = value.AppointmentID;
                    Medication = value.Medication;
                    Dosage = value.Dosage;
                    Instructions = value.Instructions;
                    PrescriptionDate = value.PrescriptionDate;
                }
            }
        }

        public int SelectedPatientId
        {
            get => _selectedPatientId;
            set => SetProperty(ref _selectedPatientId, value);
        }

        public int SelectedDoctorId
        {
            get => _selectedDoctorId;
            set => SetProperty(ref _selectedDoctorId, value);
        }

        public int SelectedAppointmentId
        {
            get => _selectedAppointmentId;
            set => SetProperty(ref _selectedAppointmentId, value);
        }

        public string Medication
        {
            get => _medication;
            set => SetProperty(ref _medication, value);
        }

        public string Dosage
        {
            get => _dosage;
            set => SetProperty(ref _dosage, value);
        }

        public string Instructions
        {
            get => _instructions;
            set => SetProperty(ref _instructions, value);
        }

        public DateTime PrescriptionDate
        {
            get => _prescriptionDate;
            set => SetProperty(ref _prescriptionDate, value);
        }

        // Summary Card Properties
        private int _totalPrescriptions;
        public int TotalPrescriptions
        {
            get => _totalPrescriptions;
            set => SetProperty(ref _totalPrescriptions, value);
        }

        private int _activePrescriptions;
        public int ActivePrescriptions
        {
            get => _activePrescriptions;
            set => SetProperty(ref _activePrescriptions, value);
        }

        private int _thisMonthPrescriptions;
        public int ThisMonthPrescriptions
        {
            get => _thisMonthPrescriptions;
            set => SetProperty(ref _thisMonthPrescriptions, value);
        }

        public ICommand AddPrescriptionCommand { get; }
        public ICommand UpdatePrescriptionCommand { get; }
        public ICommand DeletePrescriptionCommand { get; }
        public ICommand ClearFormCommand { get; }
        public ICommand PlayTutorialCommand { get; }

        public PrescriptionViewModel()
        {
            _dbService = new DatabaseService();
            Prescriptions = new ObservableCollection<Prescription>();
            Patients = new ObservableCollection<Patient>();
            Doctors = new ObservableCollection<Doctor>();
            Appointments = new ObservableCollection<Appointment>();

            AddPrescriptionCommand = new RelayCommand(o => AddPrescription());
            UpdatePrescriptionCommand = new RelayCommand(o => UpdatePrescription(), o => SelectedPrescription != null);
            DeletePrescriptionCommand = new RelayCommand(o => DeletePrescription(), o => SelectedPrescription != null);
            ClearFormCommand = new RelayCommand(o => ClearForm());
            PlayTutorialCommand = new RelayCommand(_ => PlayVideo());

            LoadData();
        }

        private void UpdateSummaryCards()
        {
            if (Prescriptions == null || Prescriptions.Count == 0)
            {
                TotalPrescriptions = 0;
                ActivePrescriptions = 0;
                ThisMonthPrescriptions = 0;
                return;
            }

            TotalPrescriptions = Prescriptions.Count;

            // Active prescriptions (prescriptions from last 30 days)
            var thirtyDaysAgo = DateTime.Now.AddDays(-30);
            ActivePrescriptions = Prescriptions.Count(p => p.PrescriptionDate >= thirtyDaysAgo);

            // This month's prescriptions
            var firstDayOfMonth = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            ThisMonthPrescriptions = Prescriptions.Count(p => p.PrescriptionDate >= firstDayOfMonth);
        }

        private void PlayVideo()
        {
            string videoPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Assets",
                "Videos",
                "prescription_tutorial.mp4"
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

        private void LoadData()
        {
            // Load patients
            var patients = _dbService.GetAllPatients();
            Patients.Clear();
            foreach (var patient in patients) Patients.Add(patient);

            // Load doctors
            var doctors = _dbService.GetAllDoctors();
            Doctors.Clear();
            foreach (var doctor in doctors) Doctors.Add(doctor);

            // Load appointments
            var appointments = _dbService.GetAllAppointments();
            Appointments.Clear();
            foreach (var appointment in appointments) Appointments.Add(appointment);

            // Load prescriptions
            LoadPrescriptions();
        }

        private void LoadPrescriptions()
        {
            var prescriptions = _dbService.GetAllPrescriptions();
            Prescriptions.Clear();
            foreach (var prescription in prescriptions)
            {
                Prescriptions.Add(prescription);
            }
            UpdateSummaryCards();
        }

        private void AddPrescription()
        {
            if (string.IsNullOrWhiteSpace(Medication) || string.IsNullOrWhiteSpace(Dosage))
            {
                MessageBox.Show("Please enter medication name and dosage.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (SelectedPatientId == 0 || SelectedDoctorId == 0)
            {
                MessageBox.Show("Please select patient and doctor.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var prescription = new Prescription
            {
                PatientID = SelectedPatientId,
                DoctorID = SelectedDoctorId,
                AppointmentID = SelectedAppointmentId > 0 ? SelectedAppointmentId : 0,
                Medication = Medication,
                Dosage = Dosage,
                Instructions = Instructions,
                PrescriptionDate = PrescriptionDate
            };

            // Actually save to database
            if (_dbService.AddPrescription(prescription))
            {
                MessageBox.Show("Prescription added successfully!", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                LoadPrescriptions(); // Reload from database
                ClearForm();
            }
            else
            {
                MessageBox.Show("Failed to add prescription.", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdatePrescription()
        {
            if (SelectedPrescription == null) return;

            if (string.IsNullOrWhiteSpace(Medication) || string.IsNullOrWhiteSpace(Dosage))
            {
                MessageBox.Show("Please enter medication name and dosage.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (SelectedPatientId == 0 || SelectedDoctorId == 0)
            {
                MessageBox.Show("Please select patient and doctor.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            SelectedPrescription.PatientID = SelectedPatientId;
            SelectedPrescription.DoctorID = SelectedDoctorId;
            SelectedPrescription.AppointmentID = SelectedAppointmentId;
            SelectedPrescription.Medication = Medication;
            SelectedPrescription.Dosage = Dosage;
            SelectedPrescription.Instructions = Instructions;
            SelectedPrescription.PrescriptionDate = PrescriptionDate;

            if (_dbService.UpdatePrescription(SelectedPrescription))
            {
                MessageBox.Show("Prescription updated successfully!", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                LoadPrescriptions(); // Reload from database
                ClearForm();
            }
            else
            {
                MessageBox.Show("Failed to update prescription.", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeletePrescription()
        {
            if (SelectedPrescription == null) return;

            var result = MessageBox.Show("Are you sure you want to delete this prescription?",
                "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                if (_dbService.DeletePrescription(SelectedPrescription.PrescriptionID))
                {
                    MessageBox.Show("Prescription deleted successfully!", "Success",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadPrescriptions(); // Reload from database
                    ClearForm();
                }
                else
                {
                    MessageBox.Show("Failed to delete prescription.", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ClearForm()
        {
            SelectedPatientId = 0;
            SelectedDoctorId = 0;
            SelectedAppointmentId = 0;
            Medication = string.Empty;
            Dosage = string.Empty;
            Instructions = string.Empty;
            PrescriptionDate = DateTime.Now;
            SelectedPrescription = null;
        }
    }
}