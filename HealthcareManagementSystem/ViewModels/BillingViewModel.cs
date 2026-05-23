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
    public class BillingViewModel : BaseViewModel
    {
        private readonly DatabaseService _dbService;

        // BILLING RECORDS (for DataGrid)
        private ObservableCollection<Billing> _billingRecords;
        public ObservableCollection<Billing> BillingRecords
        {
            get => _billingRecords;
            set
            {
                SetProperty(ref _billingRecords, value);
                UpdateSummaryCards();
            }
        }

        // PATIENTS LIST (for ComboBox)
        private ObservableCollection<Patient> _patients;
        public ObservableCollection<Patient> Patients
        {
            get => _patients;
            set => SetProperty(ref _patients, value);
        }

        // SELECTED PATIENT (for ComboBox binding)
        private Patient _selectedPatient;
        public Patient SelectedPatient
        {
            get => _selectedPatient;
            set => SetProperty(ref _selectedPatient, value);
        }

        // FORM INPUT FIELDS
        private decimal _totalAmount;
        public decimal TotalAmount
        {
            get => _totalAmount;
            set => SetProperty(ref _totalAmount, value);
        }

        private decimal _paidAmount;
        public decimal PaidAmount
        {
            get => _paidAmount;
            set => SetProperty(ref _paidAmount, value);
        }

        private string _paymentStatus = "Pending";
        public string PaymentStatus
        {
            get => _paymentStatus;
            set => SetProperty(ref _paymentStatus, value);
        }

        // SELECTED BILLING (for DataGrid selection)
        private Billing _selectedBilling;
        public Billing SelectedBilling
        {
            get => _selectedBilling;
            set
            {
                SetProperty(ref _selectedBilling, value);
                if (value != null)
                {
                    // Populate form when selecting from grid
                    SelectedPatient = Patients?.FirstOrDefault(p => p.PatientID == value.PatientID);
                    TotalAmount = value.TotalAmount;
                    PaidAmount = value.PaidAmount;
                    PaymentStatus = value.PaymentStatus;
                }
            }
        }

        // SUMMARY CARD PROPERTIES
        private int _totalBills;
        public int TotalBills
        {
            get => _totalBills;
            set => SetProperty(ref _totalBills, value);
        }

        private decimal _totalPaid;
        public decimal TotalPaid
        {
            get => _totalPaid;
            set => SetProperty(ref _totalPaid, value);
        }

        private decimal _totalBalance;
        public decimal TotalBalance
        {
            get => _totalBalance;
            set => SetProperty(ref _totalBalance, value);
        }

        // COMMANDS
        public ICommand CreateBillCommand { get; }
        public ICommand UpdateBillCommand { get; }
        public ICommand DeleteBillCommand { get; }
        public ICommand PlayTutorialCommand { get; }

        public BillingViewModel()
        {
            _dbService = new DatabaseService();

            // Load data from database
            LoadData();

            // Initialize commands
            CreateBillCommand = new RelayCommand(o => CreateBill(), o => CanCreateBill());
            UpdateBillCommand = new RelayCommand(o => UpdateBill(), o => SelectedBilling != null);
            DeleteBillCommand = new RelayCommand(o => DeleteBill(), o => SelectedBilling != null);
            PlayTutorialCommand = new RelayCommand(_ => PlayVideo());
        }

        // Load all data from database
        private void LoadData()
        {
            // Load patients for ComboBox
            Patients = new ObservableCollection<Patient>(_dbService.GetAllPatients());

            // Load billing records for DataGrid
            BillingRecords = new ObservableCollection<Billing>(_dbService.GetAllBillings());

            // Subscribe to collection changes
            BillingRecords.CollectionChanged += (s, e) => UpdateSummaryCards();

            // Initial calculation
            UpdateSummaryCards();
        }

        private bool CanCreateBill()
        {
            return SelectedPatient != null && TotalAmount > 0;
        }

        private void UpdateSummaryCards()
        {
            if (BillingRecords == null || BillingRecords.Count == 0)
            {
                TotalBills = 0;
                TotalPaid = 0;
                TotalBalance = 0;
                return;
            }

            TotalBills = BillingRecords.Count;
            TotalPaid = BillingRecords.Sum(b => b.PaidAmount);
            TotalBalance = BillingRecords.Sum(b => b.TotalAmount - b.PaidAmount);
        }

        private void PlayVideo()
        {
            string videoPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Assets",
                "Videos",
                "billing_tutorial.mp4"
            );

            if (!File.Exists(videoPath))
            {
                MessageBox.Show("Video file not found:\n" + videoPath, "Video Not Found", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            Process.Start(new ProcessStartInfo
            {
                FileName = videoPath,
                UseShellExecute = true
            });
        }

        private void CreateBill()
        {
            if (SelectedPatient == null)
            {
                MessageBox.Show("Please select a patient.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (TotalAmount <= 0)
            {
                MessageBox.Show("Total amount must be greater than zero.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Create new billing record with NULL for AppointmentID instead of 0
            Billing newBilling = new Billing
            {
                PatientID = SelectedPatient.PatientID,
                AppointmentID = 0, // This will be handled as NULL in DatabaseService
                TotalAmount = TotalAmount,
                PaidAmount = PaidAmount,
                PaymentStatus = PaymentStatus ?? "Pending",
                BillingDate = DateTime.Now,
                PatientName = $"{SelectedPatient.FirstName} {SelectedPatient.LastName}"
            };

            // Add to database first
            if (_dbService.AddBilling(newBilling))
            {
                // Reload from database to get the correct BillingID
                LoadData();

                // Clear form
                ClearForm();

                MessageBox.Show("Bill created successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Failed to create bill. Please try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateBill()
        {
            if (SelectedBilling == null)
            {
                MessageBox.Show("Please select a billing record to update.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (SelectedPatient == null || TotalAmount <= 0)
            {
                MessageBox.Show("Please fill all required fields.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Update billing properties
            SelectedBilling.PatientID = SelectedPatient.PatientID;
            SelectedBilling.PatientName = $"{SelectedPatient.FirstName} {SelectedPatient.LastName}";
            SelectedBilling.TotalAmount = TotalAmount;
            SelectedBilling.PaidAmount = PaidAmount;
            SelectedBilling.PaymentStatus = PaymentStatus ?? "Pending";

            // Update in database
            if (_dbService.UpdateBilling(SelectedBilling))
            {
                // Reload data from database
                LoadData();

                // Clear form
                ClearForm();

                MessageBox.Show("Bill updated successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Failed to update bill. Please try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteBill()
        {
            if (SelectedBilling == null)
            {
                MessageBox.Show("Please select a billing record to delete.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Are you sure you want to delete the bill for {SelectedBilling.PatientName}?",
                "Confirm Delete",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question
            );

            if (result == MessageBoxResult.Yes)
            {
                // Delete from database
                if (_dbService.DeleteBilling(SelectedBilling))
                {
                    // Reload data from database
                    LoadData();

                    // Clear form
                    ClearForm();

                    MessageBox.Show("Bill deleted successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Failed to delete bill. Please try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void ClearForm()
        {
            SelectedPatient = null;
            TotalAmount = 0;
            PaidAmount = 0;
            PaymentStatus = "Pending";
            SelectedBilling = null;
        }
    }
}