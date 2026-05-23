using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;
using HealthcareManagementSystem.Commands;
using HealthcareManagementSystem.Models;
using HealthcareManagementSystem.Services;

namespace HealthcareManagementSystem.ViewModels
{
    public class MedicalRecordViewModel : BaseViewModel
    {
        private readonly DatabaseService _dbService;
        private ObservableCollection<MedicalRecord> _records;
        private ObservableCollection<Patient> _patients;
        private ObservableCollection<Doctor> _doctors;
        private MedicalRecord _selectedRecord;
        private int _selectedPatientId;
        private int _selectedDoctorId;
        private string _diagnosis;
        private string _treatment;
        private string _notes;
        private DateTime _recordDate = DateTime.Now;

        public ObservableCollection<MedicalRecord> Records
        {
            get => _records;
            set => SetProperty(ref _records, value);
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

        public MedicalRecord SelectedRecord
        {
            get => _selectedRecord;
            set
            {
                SetProperty(ref _selectedRecord, value);
                if (value != null)
                {
                    SelectedPatientId = value.PatientID;
                    SelectedDoctorId = value.DoctorID;
                    Diagnosis = value.Diagnosis;
                    Treatment = value.Treatment;
                    Notes = value.Notes;
                    RecordDate = value.RecordDate;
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

        public string Diagnosis
        {
            get => _diagnosis;
            set => SetProperty(ref _diagnosis, value);
        }

        public string Treatment
        {
            get => _treatment;
            set => SetProperty(ref _treatment, value);
        }

        public string Notes
        {
            get => _notes;
            set => SetProperty(ref _notes, value);
        }

        public DateTime RecordDate
        {
            get => _recordDate;
            set => SetProperty(ref _recordDate, value);
        }

        public ICommand AddRecordCommand { get; }
        public ICommand UpdateRecordCommand { get; }
        public ICommand DeleteRecordCommand { get; }
        public ICommand ClearFormCommand { get; }

        public MedicalRecordViewModel()
        {
            _dbService = new DatabaseService();
            Records = new ObservableCollection<MedicalRecord>();
            Patients = new ObservableCollection<Patient>();
            Doctors = new ObservableCollection<Doctor>();

            AddRecordCommand = new RelayCommand(o => AddRecord());
            UpdateRecordCommand = new RelayCommand(o => UpdateRecord(), o => SelectedRecord != null);
            DeleteRecordCommand = new RelayCommand(o => DeleteRecord(), o => SelectedRecord != null);
            ClearFormCommand = new RelayCommand(o => ClearForm());

            LoadData();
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

            // Load medical records
            var records = _dbService.GetAllMedicalRecords();
            Records.Clear();
            foreach (var record in records) Records.Add(record);
        }

        private void AddRecord()
        {
            if (string.IsNullOrWhiteSpace(Diagnosis) || string.IsNullOrWhiteSpace(Treatment))
            {
                MessageBox.Show("Please enter diagnosis and treatment.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (SelectedPatientId == 0 || SelectedDoctorId == 0)
            {
                MessageBox.Show("Please select patient and doctor.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var record = new MedicalRecord
            {
                PatientID = SelectedPatientId,
                DoctorID = SelectedDoctorId,
                Diagnosis = Diagnosis,
                Treatment = Treatment,
                Notes = Notes,
                RecordDate = RecordDate
            };

            // Add to database
            bool success = _dbService.AddMedicalRecord(record);

            if (success)
            {
                MessageBox.Show("Medical record added successfully!", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                LoadData();
                ClearForm();
            }
            else
            {
                MessageBox.Show("Failed to add medical record. Please try again.", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateRecord()
        {
            if (SelectedRecord == null) return;

            if (string.IsNullOrWhiteSpace(Diagnosis) || string.IsNullOrWhiteSpace(Treatment))
            {
                MessageBox.Show("Please enter diagnosis and treatment.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (SelectedPatientId == 0 || SelectedDoctorId == 0)
            {
                MessageBox.Show("Please select patient and doctor.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            SelectedRecord.PatientID = SelectedPatientId;
            SelectedRecord.DoctorID = SelectedDoctorId;
            SelectedRecord.Diagnosis = Diagnosis;
            SelectedRecord.Treatment = Treatment;
            SelectedRecord.Notes = Notes;
            SelectedRecord.RecordDate = RecordDate;

            // Update in database
            bool success = _dbService.UpdateMedicalRecord(SelectedRecord);

            if (success)
            {
                MessageBox.Show("Medical record updated successfully!", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                LoadData();
                ClearForm();
            }
            else
            {
                MessageBox.Show("Failed to update medical record. Please try again.", "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteRecord()
        {
            if (SelectedRecord == null) return;

            var result = MessageBox.Show("Are you sure you want to delete this medical record?",
                "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                // Delete from database
                bool success = _dbService.DeleteMedicalRecord(SelectedRecord.RecordID);

                if (success)
                {
                    MessageBox.Show("Medical record deleted successfully!", "Success",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadData();
                    ClearForm();
                }
                else
                {
                    MessageBox.Show("Failed to delete medical record. Please try again.", "Error",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ClearForm()
        {
            SelectedPatientId = 0;
            SelectedDoctorId = 0;
            Diagnosis = string.Empty;
            Treatment = string.Empty;
            Notes = string.Empty;
            RecordDate = DateTime.Now;
            SelectedRecord = null;
        }
    }
}