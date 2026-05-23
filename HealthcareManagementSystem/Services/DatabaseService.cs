using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HealthcareManagementSystem.Models;

namespace HealthcareManagementSystem.Services
{
    public class DatabaseService
    {
        private readonly string _connectionString = "Server=DESKTOP-QSP45NF\\SQLEXPRESS;Database=HealthcareDB;Integrated Security=True;";

        // ========== PATIENT OPERATIONS ==========
        public List<Patient> GetAllPatients()
        {
            var patients = new List<Patient>();
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM Patients ORDER BY PatientID DESC";
                    using (var cmd = new SqlCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            patients.Add(new Patient
                            {
                                PatientID = reader.GetInt32(0),
                                FirstName = reader.GetString(1),
                                LastName = reader.GetString(2),
                                DateOfBirth = reader.GetDateTime(3),
                                Gender = reader.IsDBNull(4) ? "" : reader.GetString(4),
                                PhoneNumber = reader.IsDBNull(5) ? "" : reader.GetString(5),
                                Email = reader.IsDBNull(6) ? "" : reader.GetString(6),
                                Address = reader.IsDBNull(7) ? "" : reader.GetString(7),
                                BloodGroup = reader.IsDBNull(8) ? "" : reader.GetString(8),
                                CreatedDate = reader.GetDateTime(9)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error loading patients: {ex.Message}", "Database Error");
            }
            return patients;
        }

        public bool AddPatient(Patient patient)
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO Patients (FirstName, LastName, DateOfBirth, Gender, PhoneNumber, Email, Address, BloodGroup) 
                                    VALUES (@FirstName, @LastName, @DateOfBirth, @Gender, @PhoneNumber, @Email, @Address, @BloodGroup)";
                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@FirstName", patient.FirstName);
                        cmd.Parameters.AddWithValue("@LastName", patient.LastName);
                        cmd.Parameters.AddWithValue("@DateOfBirth", patient.DateOfBirth);
                        cmd.Parameters.AddWithValue("@Gender", patient.Gender ?? "");
                        cmd.Parameters.AddWithValue("@PhoneNumber", patient.PhoneNumber ?? "");
                        cmd.Parameters.AddWithValue("@Email", patient.Email ?? "");
                        cmd.Parameters.AddWithValue("@Address", patient.Address ?? "");
                        cmd.Parameters.AddWithValue("@BloodGroup", patient.BloodGroup ?? "");
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error adding patient: {ex.Message}", "Database Error");
                return false;
            }
        }

        public bool UpdatePatient(Patient patient)
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"UPDATE Patients SET FirstName=@FirstName, LastName=@LastName, DateOfBirth=@DateOfBirth, 
                                    Gender=@Gender, PhoneNumber=@PhoneNumber, Email=@Email, Address=@Address, BloodGroup=@BloodGroup 
                                    WHERE PatientID=@PatientID";
                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@PatientID", patient.PatientID);
                        cmd.Parameters.AddWithValue("@FirstName", patient.FirstName);
                        cmd.Parameters.AddWithValue("@LastName", patient.LastName);
                        cmd.Parameters.AddWithValue("@DateOfBirth", patient.DateOfBirth);
                        cmd.Parameters.AddWithValue("@Gender", patient.Gender ?? "");
                        cmd.Parameters.AddWithValue("@PhoneNumber", patient.PhoneNumber ?? "");
                        cmd.Parameters.AddWithValue("@Email", patient.Email ?? "");
                        cmd.Parameters.AddWithValue("@Address", patient.Address ?? "");
                        cmd.Parameters.AddWithValue("@BloodGroup", patient.BloodGroup ?? "");
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error updating patient: {ex.Message}", "Database Error");
                return false;
            }
        }

        public bool DeletePatient(int patientId)
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM Patients WHERE PatientID=@PatientID";
                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@PatientID", patientId);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error deleting patient: {ex.Message}", "Database Error");
                return false;
            }
        }

        // ========== DOCTOR OPERATIONS ==========
        public List<Doctor> GetAllDoctors()
        {
            var doctors = new List<Doctor>();
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = "SELECT * FROM Doctors ORDER BY DoctorID DESC";
                    using (var cmd = new SqlCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            doctors.Add(new Doctor
                            {
                                DoctorID = reader.GetInt32(0),
                                FirstName = reader.GetString(1),
                                LastName = reader.GetString(2),
                                Specialization = reader.IsDBNull(3) ? "" : reader.GetString(3),
                                PhoneNumber = reader.IsDBNull(4) ? "" : reader.GetString(4),
                                Email = reader.IsDBNull(5) ? "" : reader.GetString(5),
                                LicenseNumber = reader.IsDBNull(6) ? "" : reader.GetString(6),
                                Experience = reader.IsDBNull(7) ? 0 : reader.GetInt32(7),
                                CreatedDate = reader.GetDateTime(8)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error loading doctors: {ex.Message}", "Database Error");
            }
            return doctors;
        }

        public bool AddDoctor(Doctor doctor)
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO Doctors (FirstName, LastName, Specialization, PhoneNumber, Email, LicenseNumber, Experience) 
                                    VALUES (@FirstName, @LastName, @Specialization, @PhoneNumber, @Email, @LicenseNumber, @Experience)";
                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@FirstName", doctor.FirstName);
                        cmd.Parameters.AddWithValue("@LastName", doctor.LastName);
                        cmd.Parameters.AddWithValue("@Specialization", doctor.Specialization ?? "");
                        cmd.Parameters.AddWithValue("@PhoneNumber", doctor.PhoneNumber ?? "");
                        cmd.Parameters.AddWithValue("@Email", doctor.Email ?? "");
                        cmd.Parameters.AddWithValue("@LicenseNumber", doctor.LicenseNumber ?? "");
                        cmd.Parameters.AddWithValue("@Experience", doctor.Experience);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error adding doctor: {ex.Message}", "Database Error");
                return false;
            }
        }

        public bool UpdateDoctor(Doctor doctor)
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"UPDATE Doctors SET FirstName=@FirstName, LastName=@LastName, Specialization=@Specialization, 
                                    PhoneNumber=@PhoneNumber, Email=@Email, LicenseNumber=@LicenseNumber, Experience=@Experience 
                                    WHERE DoctorID=@DoctorID";
                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@DoctorID", doctor.DoctorID);
                        cmd.Parameters.AddWithValue("@FirstName", doctor.FirstName);
                        cmd.Parameters.AddWithValue("@LastName", doctor.LastName);
                        cmd.Parameters.AddWithValue("@Specialization", doctor.Specialization ?? "");
                        cmd.Parameters.AddWithValue("@PhoneNumber", doctor.PhoneNumber ?? "");
                        cmd.Parameters.AddWithValue("@Email", doctor.Email ?? "");
                        cmd.Parameters.AddWithValue("@LicenseNumber", doctor.LicenseNumber ?? "");
                        cmd.Parameters.AddWithValue("@Experience", doctor.Experience);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error updating doctor: {ex.Message}", "Database Error");
                return false;
            }
        }

        public bool DeleteDoctor(int doctorId)
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM Doctors WHERE DoctorID=@DoctorID";
                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@DoctorID", doctorId);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error deleting doctor: {ex.Message}", "Database Error");
                return false;
            }
        }

        // ========== APPOINTMENT OPERATIONS ==========
        public List<Appointment> GetAllAppointments()
        {
            var appointments = new List<Appointment>();
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"SELECT a.*, p.FirstName + ' ' + p.LastName AS PatientName, 
                                    d.FirstName + ' ' + d.LastName AS DoctorName 
                                    FROM Appointments a 
                                    INNER JOIN Patients p ON a.PatientID = p.PatientID 
                                    INNER JOIN Doctors d ON a.DoctorID = d.DoctorID 
                                    ORDER BY a.AppointmentDate DESC";
                    using (var cmd = new SqlCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            appointments.Add(new Appointment
                            {
                                AppointmentID = reader.GetInt32(0),
                                PatientID = reader.GetInt32(1),
                                DoctorID = reader.GetInt32(2),
                                AppointmentDate = reader.GetDateTime(3),
                                Status = reader.GetString(4),
                                Reason = reader.IsDBNull(5) ? "" : reader.GetString(5),
                                CreatedDate = reader.GetDateTime(6),
                                PatientName = reader.GetString(7),
                                DoctorName = reader.GetString(8)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error loading appointments: {ex.Message}", "Database Error");
            }
            return appointments;
        }

        public bool AddAppointment(Appointment appointment)
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO Appointments (PatientID, DoctorID, AppointmentDate, Status, Reason) 
                                    VALUES (@PatientID, @DoctorID, @AppointmentDate, @Status, @Reason)";
                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@PatientID", appointment.PatientID);
                        cmd.Parameters.AddWithValue("@DoctorID", appointment.DoctorID);
                        cmd.Parameters.AddWithValue("@AppointmentDate", appointment.AppointmentDate);
                        cmd.Parameters.AddWithValue("@Status", appointment.Status ?? "Scheduled");
                        cmd.Parameters.AddWithValue("@Reason", appointment.Reason ?? "");
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error adding appointment: {ex.Message}", "Database Error");
                return false;
            }
        }

        public bool UpdateAppointment(Appointment appointment)
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"UPDATE Appointments SET PatientID=@PatientID, DoctorID=@DoctorID, 
                                    AppointmentDate=@AppointmentDate, Status=@Status, Reason=@Reason 
                                    WHERE AppointmentID=@AppointmentID";
                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@AppointmentID", appointment.AppointmentID);
                        cmd.Parameters.AddWithValue("@PatientID", appointment.PatientID);
                        cmd.Parameters.AddWithValue("@DoctorID", appointment.DoctorID);
                        cmd.Parameters.AddWithValue("@AppointmentDate", appointment.AppointmentDate);
                        cmd.Parameters.AddWithValue("@Status", appointment.Status ?? "Scheduled");
                        cmd.Parameters.AddWithValue("@Reason", appointment.Reason ?? "");
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error updating appointment: {ex.Message}", "Database Error");
                return false;
            }
        }

        public bool DeleteAppointment(int appointmentId)
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM Appointments WHERE AppointmentID=@AppointmentID";
                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@AppointmentID", appointmentId);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error deleting appointment: {ex.Message}", "Database Error");
                return false;
            }
        }

        // ========== PRESCRIPTION OPERATIONS ==========
        public List<Prescription> GetAllPrescriptions()
        {
            var prescriptions = new List<Prescription>();
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"SELECT pr.*, p.FirstName + ' ' + p.LastName AS PatientName, 
                                    d.FirstName + ' ' + d.LastName AS DoctorName 
                                    FROM Prescriptions pr
                                    INNER JOIN Patients p ON pr.PatientID = p.PatientID 
                                    INNER JOIN Doctors d ON pr.DoctorID = d.DoctorID 
                                    ORDER BY pr.PrescriptionDate DESC";
                    using (var cmd = new SqlCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            prescriptions.Add(new Prescription
                            {
                                PrescriptionID = reader.GetInt32(0),
                                AppointmentID = reader.GetInt32(1),
                                PatientID = reader.GetInt32(2),
                                DoctorID = reader.GetInt32(3),
                                Medication = reader.IsDBNull(4) ? "" : reader.GetString(4),
                                Dosage = reader.IsDBNull(5) ? "" : reader.GetString(5),
                                Instructions = reader.IsDBNull(6) ? "" : reader.GetString(6),
                                PrescriptionDate = reader.GetDateTime(7),
                                PatientName = reader.GetString(8),
                                DoctorName = reader.GetString(9)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error loading prescriptions: {ex.Message}", "Database Error");
            }
            return prescriptions;
        }

        public bool AddPrescription(Prescription prescription)
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO Prescriptions (AppointmentID, PatientID, DoctorID, Medication, Dosage, Instructions, PrescriptionDate) 
                                    VALUES (@AppointmentID, @PatientID, @DoctorID, @Medication, @Dosage, @Instructions, @PrescriptionDate)";
                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@AppointmentID", prescription.AppointmentID);
                        cmd.Parameters.AddWithValue("@PatientID", prescription.PatientID);
                        cmd.Parameters.AddWithValue("@DoctorID", prescription.DoctorID);
                        cmd.Parameters.AddWithValue("@Medication", prescription.Medication ?? "");
                        cmd.Parameters.AddWithValue("@Dosage", prescription.Dosage ?? "");
                        cmd.Parameters.AddWithValue("@Instructions", prescription.Instructions ?? "");
                        cmd.Parameters.AddWithValue("@PrescriptionDate", prescription.PrescriptionDate);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error adding prescription: {ex.Message}", "Database Error");
                return false;
            }
        }

        public bool UpdatePrescription(Prescription prescription)
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"UPDATE Prescriptions SET AppointmentID=@AppointmentID, PatientID=@PatientID, 
                                    DoctorID=@DoctorID, Medication=@Medication, Dosage=@Dosage, 
                                    Instructions=@Instructions, PrescriptionDate=@PrescriptionDate 
                                    WHERE PrescriptionID=@PrescriptionID";
                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@PrescriptionID", prescription.PrescriptionID);
                        cmd.Parameters.AddWithValue("@AppointmentID", prescription.AppointmentID);
                        cmd.Parameters.AddWithValue("@PatientID", prescription.PatientID);
                        cmd.Parameters.AddWithValue("@DoctorID", prescription.DoctorID);
                        cmd.Parameters.AddWithValue("@Medication", prescription.Medication ?? "");
                        cmd.Parameters.AddWithValue("@Dosage", prescription.Dosage ?? "");
                        cmd.Parameters.AddWithValue("@Instructions", prescription.Instructions ?? "");
                        cmd.Parameters.AddWithValue("@PrescriptionDate", prescription.PrescriptionDate);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error updating prescription: {ex.Message}", "Database Error");
                return false;
            }
        }

        public bool DeletePrescription(int prescriptionId)
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM Prescriptions WHERE PrescriptionID=@PrescriptionID";
                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@PrescriptionID", prescriptionId);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error deleting prescription: {ex.Message}", "Database Error");
                return false;
            }
        }

        // ========== MEDICAL RECORD OPERATIONS ==========
        public List<MedicalRecord> GetAllMedicalRecords()
        {
            var records = new List<MedicalRecord>();
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"SELECT mr.*, p.FirstName + ' ' + p.LastName AS PatientName, 
                                    d.FirstName + ' ' + d.LastName AS DoctorName 
                                    FROM MedicalRecords mr
                                    INNER JOIN Patients p ON mr.PatientID = p.PatientID 
                                    INNER JOIN Doctors d ON mr.DoctorID = d.DoctorID 
                                    ORDER BY mr.RecordDate DESC";
                    using (var cmd = new SqlCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            records.Add(new MedicalRecord
                            {
                                RecordID = reader.GetInt32(0),
                                PatientID = reader.GetInt32(1),
                                DoctorID = reader.GetInt32(2),
                                Diagnosis = reader.IsDBNull(3) ? "" : reader.GetString(3),
                                Treatment = reader.IsDBNull(4) ? "" : reader.GetString(4),
                                Notes = reader.IsDBNull(5) ? "" : reader.GetString(5),
                                RecordDate = reader.GetDateTime(6),
                                PatientName = reader.GetString(7),
                                DoctorName = reader.GetString(8)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error loading medical records: {ex.Message}", "Database Error");
            }
            return records;
        }

        public bool AddMedicalRecord(MedicalRecord record)
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO MedicalRecords (PatientID, DoctorID, Diagnosis, Treatment, Notes, RecordDate) 
                                    VALUES (@PatientID, @DoctorID, @Diagnosis, @Treatment, @Notes, @RecordDate)";
                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@PatientID", record.PatientID);
                        cmd.Parameters.AddWithValue("@DoctorID", record.DoctorID);
                        cmd.Parameters.AddWithValue("@Diagnosis", record.Diagnosis ?? "");
                        cmd.Parameters.AddWithValue("@Treatment", record.Treatment ?? "");
                        cmd.Parameters.AddWithValue("@Notes", record.Notes ?? "");
                        cmd.Parameters.AddWithValue("@RecordDate", record.RecordDate);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error adding medical record: {ex.Message}", "Database Error");
                return false;
            }
        }

        public bool UpdateMedicalRecord(MedicalRecord record)
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"UPDATE MedicalRecords SET PatientID=@PatientID, DoctorID=@DoctorID, 
                                    Diagnosis=@Diagnosis, Treatment=@Treatment, Notes=@Notes, RecordDate=@RecordDate 
                                    WHERE RecordID=@RecordID";
                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@RecordID", record.RecordID);
                        cmd.Parameters.AddWithValue("@PatientID", record.PatientID);
                        cmd.Parameters.AddWithValue("@DoctorID", record.DoctorID);
                        cmd.Parameters.AddWithValue("@Diagnosis", record.Diagnosis ?? "");
                        cmd.Parameters.AddWithValue("@Treatment", record.Treatment ?? "");
                        cmd.Parameters.AddWithValue("@Notes", record.Notes ?? "");
                        cmd.Parameters.AddWithValue("@RecordDate", record.RecordDate);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error updating medical record: {ex.Message}", "Database Error");
                return false;
            }
        }

        public bool DeleteMedicalRecord(int recordId)
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM MedicalRecords WHERE RecordID=@RecordID";
                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@RecordID", recordId);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error deleting medical record: {ex.Message}", "Database Error");
                return false;
            }
        }

        // ========== BILLING OPERATIONS (FIXED FOR NULL HANDLING) ==========
        public List<Billing> GetAllBillings()
        {
            var billings = new List<Billing>();
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"SELECT b.*, p.FirstName + ' ' + p.LastName AS PatientName
                                    FROM Billing b
                                    INNER JOIN Patients p ON b.PatientID = p.PatientID 
                                    ORDER BY b.BillingDate DESC";
                    using (var cmd = new SqlCommand(query, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            billings.Add(new Billing
                            {
                                BillingID = reader.GetInt32(0),
                                PatientID = reader.GetInt32(1),
                                // CRITICAL FIX: Check for NULL before reading AppointmentID
                                AppointmentID = reader.IsDBNull(2) ? 0 : reader.GetInt32(2),
                                TotalAmount = reader.GetDecimal(3),
                                PaidAmount = reader.GetDecimal(4),
                                PaymentStatus = reader.GetString(5),
                                BillingDate = reader.GetDateTime(6),
                                PatientName = reader.GetString(7)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error loading billing records: {ex.Message}", "Database Error");
            }
            return billings;
        }

        public bool AddBilling(Billing billing)
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO Billing (PatientID, AppointmentID, TotalAmount, PaidAmount, PaymentStatus, BillingDate) 
                                    VALUES (@PatientID, @AppointmentID, @TotalAmount, @PaidAmount, @PaymentStatus, @BillingDate)";
                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@PatientID", billing.PatientID);

                        // CRITICAL FIX: Use DBNull.Value when AppointmentID is 0
                        if (billing.AppointmentID == 0)
                        {
                            cmd.Parameters.AddWithValue("@AppointmentID", DBNull.Value);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@AppointmentID", billing.AppointmentID);
                        }

                        cmd.Parameters.AddWithValue("@TotalAmount", billing.TotalAmount);
                        cmd.Parameters.AddWithValue("@PaidAmount", billing.PaidAmount);
                        cmd.Parameters.AddWithValue("@PaymentStatus", billing.PaymentStatus ?? "Pending");
                        cmd.Parameters.AddWithValue("@BillingDate", billing.BillingDate);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error adding billing: {ex.Message}", "Database Error");
                return false;
            }
        }

        public bool UpdateBilling(Billing billing)
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"UPDATE Billing SET PatientID=@PatientID, AppointmentID=@AppointmentID, 
                                    TotalAmount=@TotalAmount, PaidAmount=@PaidAmount, PaymentStatus=@PaymentStatus, 
                                    BillingDate=@BillingDate WHERE BillingID=@BillingID";
                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@BillingID", billing.BillingID);
                        cmd.Parameters.AddWithValue("@PatientID", billing.PatientID);
                        // CRITICAL FIX: Use DBNull.Value when AppointmentID is 0
                        if (billing.AppointmentID == 0)
                        {
                            cmd.Parameters.AddWithValue("@AppointmentID", DBNull.Value);
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@AppointmentID", billing.AppointmentID);
                        }

                        cmd.Parameters.AddWithValue("@TotalAmount", billing.TotalAmount);
                        cmd.Parameters.AddWithValue("@PaidAmount", billing.PaidAmount);
                        cmd.Parameters.AddWithValue("@PaymentStatus", billing.PaymentStatus ?? "Pending");
                        cmd.Parameters.AddWithValue("@BillingDate", billing.BillingDate);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error updating billing: {ex.Message}", "Database Error");
                return false;
            }
        }

        public bool DeleteBilling(Billing billing)
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM Billing WHERE BillingID=@BillingID";
                    using (var cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@BillingID", billing.BillingID);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error deleting billing: {ex.Message}", "Database Error");
                return false;
            }
        }

        public int GetNextBillingID()
        {
            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = "SELECT ISNULL(MAX(BillingID), 0) + 1 FROM Billing";
                    using (var cmd = new SqlCommand(query, conn))
                    {
                        var result = cmd.ExecuteScalar();
                        return Convert.ToInt32(result);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Error getting next billing ID: {ex.Message}", "Database Error");
                return 1;
            }
        }
    }
}