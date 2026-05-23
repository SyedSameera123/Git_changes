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
    public class AppointmentViewModel : BaseViewModel
    {
        private readonly DatabaseService _dbService;
        private ObservableCollection<Appointment> _appointments;
        private ObservableCollection<Patient> _patients;
        private ObservableCollection<Doctor> _doctors;
        private Appointment _selectedAppointment;
        private int _selectedPatientId;
        private int _selectedDoctorId;
        private DateTime _appointmentDate = DateTime.Now;
        private string _status = "Scheduled";
        private string _reason;

        public ObservableCollection<Appointment> Appointments
        {
            get => _appointments;
            set => SetProperty(ref _appointments, value);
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

        public Appointment SelectedAppointment
        {
            get => _selectedAppointment;
            set
            {
                SetProperty(ref _selectedAppointment, value);
                if (value != null)
                {
                    SelectedPatientId = value.PatientID;
                    SelectedDoctorId = value.DoctorID;
                    AppointmentDate = value.AppointmentDate;
                    Status = value.Status;
                    Reason = value.Reason;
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

        public DateTime AppointmentDate
        {
            get => _appointmentDate;
            set => SetProperty(ref _appointmentDate, value);
        }

        public string Status
        {
            get => _status;
            set => SetProperty(ref _status, value);
        }

        public string Reason
        {
            get => _reason;
            set => SetProperty(ref _reason, value);
        }

        public ICommand AddAppointmentCommand { get; }
        public ICommand UpdateAppointmentCommand { get; }
        public ICommand DeleteAppointmentCommand { get; }
        public ICommand ClearFormCommand { get; }
        public ICommand PlayTutorialCommand { get; }

        public AppointmentViewModel()
        {
            _dbService = new DatabaseService();
            Appointments = new ObservableCollection<Appointment>();
            Patients = new ObservableCollection<Patient>();
            Doctors = new ObservableCollection<Doctor>();

            AddAppointmentCommand = new RelayCommand(o => AddAppointment());
            UpdateAppointmentCommand = new RelayCommand(o => UpdateAppointment(), o => SelectedAppointment != null);
            DeleteAppointmentCommand = new RelayCommand(o => DeleteAppointment(), o => SelectedAppointment != null);
            ClearFormCommand = new RelayCommand(o => ClearForm());
            PlayTutorialCommand = new RelayCommand(_ => PlayVideo());

            LoadData();
        }

        private void PlayVideo()
        {
            string videoPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Assets",
                "Videos",
                "appointment_tutorial.mp4"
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

        public int ScheduledCount =>
    Appointments.Count(a => a.Status == "Scheduled");

        public int CompletedCount =>
            Appointments.Count(a => a.Status == "Completed");




        private void LoadData()
        {
            var patients = _dbService.GetAllPatients();
            Patients.Clear();
            foreach (var patient in patients) Patients.Add(patient);

            var doctors = _dbService.GetAllDoctors();
            Doctors.Clear();
            foreach (var doctor in doctors) Doctors.Add(doctor);

            var appointments = _dbService.GetAllAppointments();
            Appointments.Clear();
            foreach (var appointment in appointments) Appointments.Add(appointment);


            // 🔔 IMPORTANT: Notify UI here
            OnPropertyChanged(nameof(ScheduledCount));
            OnPropertyChanged(nameof(CompletedCount));
        }

        private void AddAppointment()
        {
            if (SelectedPatientId == 0 || SelectedDoctorId == 0)
            {
                MessageBox.Show("Please select both patient and doctor.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var appointment = new Appointment
            {
                PatientID = SelectedPatientId,
                DoctorID = SelectedDoctorId,
                AppointmentDate = AppointmentDate,
                Status = Status,
                Reason = Reason
            };

            if (_dbService.AddAppointment(appointment))
            {
                MessageBox.Show("Appointment scheduled successfully!", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                LoadData();
                ClearForm();
            }
        }

        private void UpdateAppointment()
        {
            if (SelectedAppointment == null) return;

            SelectedAppointment.PatientID = SelectedPatientId;
            SelectedAppointment.DoctorID = SelectedDoctorId;
            SelectedAppointment.AppointmentDate = AppointmentDate;
            SelectedAppointment.Status = Status;
            SelectedAppointment.Reason = Reason;

            if (_dbService.UpdateAppointment(SelectedAppointment))
            {
                MessageBox.Show("Appointment updated successfully!", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                LoadData();
                ClearForm();
            }
        }

        private void DeleteAppointment()
        {
            if (SelectedAppointment == null) return;

            var result = MessageBox.Show("Are you sure you want to delete this appointment?",
                "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                if (_dbService.DeleteAppointment(SelectedAppointment.AppointmentID))
                {
                    MessageBox.Show("Appointment deleted successfully!", "Success",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    LoadData();
                    ClearForm();
                }
            }
        }

        private void ClearForm()
        {
            SelectedPatientId = 0;
            SelectedDoctorId = 0;
            AppointmentDate = DateTime.Now;
            Status = "Scheduled";
            Reason = string.Empty;
            SelectedAppointment = null;
        }
    }
}