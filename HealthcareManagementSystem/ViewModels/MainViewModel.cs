using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HealthcareManagementSystem.Commands;
using HealthcareManagementSystem.Views;
using HealthcareManagementSystem.Services;
using System.Windows.Input;

namespace HealthcareManagementSystem.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private object _currentView;
        private string _notificationMessage;
        private bool _showNotification;

        public object CurrentView
        {
            get => _currentView;
            set => SetProperty(ref _currentView, value);
        }

        public string NotificationMessage
        {
            get => _notificationMessage;
            set => SetProperty(ref _notificationMessage, value);
        }

        public bool ShowNotification
        {
            get => _showNotification;
            set => SetProperty(ref _showNotification, value);
        }

        public ICommand NavigateToPatientCommand { get; }
        public ICommand NavigateToDoctorCommand { get; }
        public ICommand NavigateToAppointmentCommand { get; }
        public ICommand NavigateToPrescriptionCommand { get; }
        public ICommand NavigateToMedicalRecordCommand { get; }
        public ICommand NavigateToBillingCommand { get; }

        // NEW: Close notification command
        public ICommand CloseNotificationCommand { get; }

        public MainViewModel()
        {
            NavigateToPatientCommand = new RelayCommand(o => NavigateToPatient());
            NavigateToDoctorCommand = new RelayCommand(o => NavigateToDoctor());
            NavigateToAppointmentCommand = new RelayCommand(o => NavigateToAppointment());
            NavigateToPrescriptionCommand = new RelayCommand(o => NavigateToPrescription());
            NavigateToMedicalRecordCommand = new RelayCommand(o => NavigateToMedicalRecord());
            NavigateToBillingCommand = new RelayCommand(o => NavigateToBilling());

            // NEW: Initialize close notification command
            CloseNotificationCommand = new RelayCommand(o => CloseNotification());

            // NEW: Subscribe to NotificationService events
            NotificationService.NotificationRequested += OnNotificationRequested;

            // Default view
            NavigateToPatient();
        }

        private void NavigateToPatient()
        {
            CurrentView = new PatientView();
        }

        private void NavigateToDoctor()
        {
            CurrentView = new DoctorView();
        }

        private void NavigateToAppointment()
        {
            CurrentView = new AppointmentView();
        }

        private void NavigateToPrescription()
        {
            CurrentView = new PrescriptionView();
        }

        private void NavigateToMedicalRecord()
        {
            CurrentView = new MedicalRecordView();
        }

        private void NavigateToBilling()
        {
            CurrentView = new BillingView();
        }

        public void ShowNotificationMessage(string message)
        {
            NotificationMessage = message;
            ShowNotification = true;
        }

        // NEW: Handle notification requests from NotificationService
        private void OnNotificationRequested(object sender, NotificationEventArgs e)
        {
            ShowNotificationMessage($"{e.Action} {e.ModuleName} successfully!");
        }

        // NEW: Close notification when X button is clicked
        private void CloseNotification()
        {
            ShowNotification = false;
        }
    }
}