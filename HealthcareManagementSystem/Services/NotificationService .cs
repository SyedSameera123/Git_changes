using System;

namespace HealthcareManagementSystem.Services
{
    /// <summary>
    /// Event arguments for notification requests
    /// </summary>
    public class NotificationEventArgs : EventArgs
    {
        public string ModuleName { get; set; }
        public string Action { get; set; }
    }

    /// <summary>
    /// Static service to trigger notifications from anywhere in your application
    /// </summary>
    public static class NotificationService
    {
        public static event EventHandler<NotificationEventArgs> NotificationRequested;

        /// <summary>
        /// Show a notification ribbon with custom message
        /// </summary>
        public static void ShowNotification(string moduleName, string action)
        {
            NotificationRequested?.Invoke(null, new NotificationEventArgs
            {
                ModuleName = moduleName,
                Action = action
            });
        }

        /// <summary>
        /// Show notification for Patient module
        /// </summary>
        public static void NotifyPatientAdded()
        {
            ShowNotification("Patient", "Added");
        }

        public static void NotifyPatientUpdated()
        {
            ShowNotification("Patient", "Updated");
        }

        public static void NotifyPatientDeleted()
        {
            ShowNotification("Patient", "Deleted");
        }

        /// <summary>
        /// Show notification for Doctor module
        /// </summary>
        public static void NotifyDoctorAdded()
        {
            ShowNotification("Doctor", "Added");
        }

        public static void NotifyDoctorUpdated()
        {
            ShowNotification("Doctor", "Updated");
        }

        public static void NotifyDoctorDeleted()
        {
            ShowNotification("Doctor", "Deleted");
        }

        /// <summary>
        /// Show notification for Appointment module
        /// </summary>
        public static void NotifyAppointmentScheduled()
        {
            ShowNotification("Appointment", "Scheduled");
        }

        public static void NotifyAppointmentUpdated()
        {
            ShowNotification("Appointment", "Updated");
        }

        public static void NotifyAppointmentCancelled()
        {
            ShowNotification("Appointment", "Cancelled");
        }

        /// <summary>
        /// Show notification for Prescription module
        /// </summary>
        public static void NotifyPrescriptionCreated()
        {
            ShowNotification("Prescription", "Created");
        }

        public static void NotifyPrescriptionUpdated()
        {
            ShowNotification("Prescription", "Updated");
        }

        /// <summary>
        /// Show notification for Medical Record module
        /// </summary>
        public static void NotifyMedicalRecordAdded()
        {
            ShowNotification("Medical Record", "Added");
        }

        public static void NotifyMedicalRecordUpdated()
        {
            ShowNotification("Medical Record", "Updated");
        }

        /// <summary>
        /// Show notification for Billing module
        /// </summary>
        public static void NotifyBillingProcessed()
        {
            ShowNotification("Billing", "Processed");
        }

        public static void NotifyBillingUpdated()
        {
            ShowNotification("Billing", "Updated");
        }

        public static void NotifyPaymentReceived()
        {
            ShowNotification("Payment", "Received");
        }
    }
}