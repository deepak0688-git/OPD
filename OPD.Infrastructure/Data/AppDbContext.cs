using Microsoft.EntityFrameworkCore;
using OPD.Domain.Constants;
using OPD.Domain.DTOs;
using OPD.Domain.Entities;

namespace OPD.Infrastructure.Data;

/// <summary>
/// Central EF Core DbContext configured for code-first workflows.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// Gets or sets user records.
    /// </summary>
    public DbSet<User> Users => Set<User>();

    /// <summary>
    /// Gets or sets doctor records.
    /// </summary>
    public DbSet<Doctor> Doctors => Set<Doctor>();

    /// <summary>
    /// Gets or sets patient records.
    /// </summary>
    public DbSet<Patient> Patients => Set<Patient>();

    /// <summary>
    /// Gets or sets appointment records.
    /// </summary>
    public DbSet<Appointment> Appointments => Set<Appointment>();

    /// <summary>
    /// Gets or sets billing records.
    /// </summary>
    public DbSet<Billing> Billings => Set<Billing>();

    /// <summary>
    /// Gets or sets prescription records.
    /// </summary>
    public DbSet<Prescription> Prescriptions => Set<Prescription>();

    /// <summary>
    /// Gets or sets prescription detail records.
    /// </summary>
    public DbSet<PrescriptionDetails> PrescriptionDetails => Set<PrescriptionDetails>();

    /// <summary>
    /// Gets or sets medicine records.
    /// </summary>
    public DbSet<Medicine> Medicines => Set<Medicine>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId);
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(50);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Password).IsRequired().HasMaxLength(100);
            entity.Property(e => e.UserType)
                .IsRequired()
                .HasMaxLength(30)
                .HasDefaultValue(UserTypes.Receptionist);

            entity.HasIndex(e => e.Email).IsUnique();
        });

        modelBuilder.Entity<Doctor>(entity =>
        {
            entity.HasKey(e => e.DoctorId);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Mobile).IsRequired().HasMaxLength(15);
            entity.Property(e => e.Specialty).IsRequired().HasMaxLength(100);

            entity.HasIndex(e => e.Specialty);

            entity.HasOne(e => e.User)
                .WithMany(e => e.Doctors)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasMany(e => e.Patients)
                .WithOne(e => e.Doctor)
                .HasForeignKey(e => e.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Patient>(entity =>
        {
            entity.HasKey(e => e.PatientId);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Mobile).IsRequired().HasMaxLength(15);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(150);
            entity.Property(e => e.City).IsRequired().HasMaxLength(100);

            entity.HasIndex(e => e.Name);
            entity.HasIndex(e => e.Mobile);

            entity.HasOne(e => e.User)
                .WithMany(e => e.Patients)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.HasKey(e => e.AppointmentId);
            entity.Property(e => e.AppointmentDate).IsRequired();
            entity.Property(e => e.Timeslot)
                .IsRequired()
                .HasConversion<int>()
                .HasDefaultValue(AppointmentTimeslot.Slot0900);
            entity.Property(e => e.Status)
                .IsRequired()
                .HasMaxLength(20)
                .HasDefaultValue("Scheduled");

            entity.HasIndex(e => new { e.DoctorId, e.AppointmentDate, e.Timeslot, e.Status });

            entity.HasOne(e => e.Patient)
                .WithMany(e => e.Appointments)
                .HasForeignKey(e => e.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Doctor)
                .WithMany(e => e.Appointments)
                .HasForeignKey(e => e.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Prescription>(entity =>
        {
            entity.HasKey(e => e.PrescId);
            entity.Property(e => e.Diagnosis).IsRequired().HasMaxLength(500);
            entity.Property(e => e.Treatment).IsRequired().HasMaxLength(1000);

            entity.HasOne(e => e.Patient)
                .WithMany(e => e.Prescriptions)
                .HasForeignKey(e => e.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Doctor)
                .WithMany(e => e.Prescriptions)
                .HasForeignKey(e => e.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<PrescriptionDetails>(entity =>
        {
            entity.HasKey(e => e.PrescDetlId);
            entity.Property(e => e.Medicinename).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Dose).IsRequired().HasMaxLength(100);

            entity.HasOne(e => e.Prescription)
                .WithMany(e => e.PrescriptionDetails)
                .HasForeignKey(e => e.PrescId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Medicine>(entity =>
        {
            entity.HasKey(e => e.MedId);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(150);
            entity.Property(e => e.MfgDate).IsRequired();
            entity.Property(e => e.ExpDate).IsRequired();
            entity.Property(e => e.Quantity).IsRequired().HasDefaultValue(0);
            entity.Property(e => e.Price).HasPrecision(18, 2);

            entity.HasOne(e => e.Patient)
                .WithMany(e => e.Medicines)
                .HasForeignKey(e => e.PatientId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Billing>(entity =>
        {
            entity.HasKey(e => e.BillingId);
            entity.Property(e => e.BillingId).ValueGeneratedOnAdd();
            entity.Property(e => e.Amount).HasPrecision(18, 2);
            entity.Property(e => e.BillingDate).IsRequired();
            entity.Property(e => e.Status)
                .IsRequired()
                .HasMaxLength(20)
                .HasDefaultValue("Pending");

            entity.HasOne(e => e.Patient)
                .WithMany(e => e.Billings)
                .HasForeignKey(e => e.PatientId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Appointment)
                .WithMany(e => e.Billings)
                .HasForeignKey(e => e.AppointmentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasData(
            new User { UserId = 1, FirstName = "Amit", LastName = "Sharma", Email = "amit.sharma@opd.com", Password = "Pass@1234", UserType = UserTypes.Doctor },
            new User { UserId = 2, FirstName = "Neha", LastName = "Verma", Email = "neha.verma@opd.com", Password = "Pass@1234", UserType = UserTypes.Doctor },
            new User { UserId = 3, FirstName = "Rahul", LastName = "Nair", Email = "rahul.nair@opd.com", Password = "Pass@1234", UserType = UserTypes.Staff },
            new User { UserId = 4, FirstName = "Pooja", LastName = "Mishra", Email = "pooja.mishra@opd.com", Password = "Pass@1234", UserType = UserTypes.Doctor },
            new User { UserId = 5, FirstName = "Kunal", LastName = "Joshi", Email = "kunal.joshi@opd.com", Password = "Pass@1234", UserType = UserTypes.Doctor },
            new User { UserId = 6, FirstName = "System", LastName = "Admin", Email = "admin@opd.com", Password = "Pass@1234", UserType = UserTypes.Admin });

        modelBuilder.Entity<Doctor>().HasData(
            new Doctor { DoctorId = 1, Name = "Dr. Aakash Shah", Email = "aakash.shah@opd.com", Mobile = "9876500001", Specialty = "General Medicine", UserId = 1 },
            new Doctor { DoctorId = 2, Name = "Dr. Meera Joshi", Email = "meera.joshi@opd.com", Mobile = "9876500002", Specialty = "Neurology", UserId = 2 },
            new Doctor { DoctorId = 3, Name = "Dr. Rohan Patel", Email = "rohan.patel@opd.com", Mobile = "9876500003", Specialty = "Gastroenterology", UserId = null },
            new Doctor { DoctorId = 4, Name = "Dr. Nisha Rao", Email = "nisha.rao@opd.com", Mobile = "9876500004", Specialty = "Allergy", UserId = 4 },
            new Doctor { DoctorId = 5, Name = "Dr. Kiran Singh", Email = "kiran.singh@opd.com", Mobile = "9876500005", Specialty = "Nutrition", UserId = 5 });

        modelBuilder.Entity<Patient>().HasData(
            new Patient { PatientId = 1, Name = "Aarav Mehta", Mobile = "9011100001", Email = "aarav.mehta@mail.com", City = "Pune", DoctorId = 1, UserId = 1 },
            new Patient { PatientId = 2, Name = "Siya Kulkarni", Mobile = "9011100002", Email = "siya.k@mail.com", City = "Mumbai", DoctorId = 2, UserId = 2 },
            new Patient { PatientId = 3, Name = "Vihaan Desai", Mobile = "9011100003", Email = "vihaan.desai@mail.com", City = "Nashik", DoctorId = 3, UserId = 3 },
            new Patient { PatientId = 4, Name = "Anaya Iyer", Mobile = "9011100004", Email = "anaya.iyer@mail.com", City = "Nagpur", DoctorId = 4, UserId = 4 },
            new Patient { PatientId = 5, Name = "Kabir Verma", Mobile = "9011100005", Email = "kabir.verma@mail.com", City = "Aurangabad", DoctorId = 5, UserId = 5 });

        modelBuilder.Entity<Appointment>().HasData(
            new Appointment { AppointmentId = 1, PatientId = 1, DoctorId = 1, AppointmentDate = new DateTime(2026, 4, 1, 9, 0, 0), Timeslot = AppointmentTimeslot.Morning, Status = "Scheduled" },
            new Appointment { AppointmentId = 2, PatientId = 2, DoctorId = 2, AppointmentDate = new DateTime(2026, 4, 2, 18, 0, 0), Timeslot = AppointmentTimeslot.Evening, Status = "Cancelled" },
            new Appointment { AppointmentId = 3, PatientId = 3, DoctorId = 3, AppointmentDate = new DateTime(2026, 4, 3, 10, 0, 0), Timeslot = AppointmentTimeslot.Morning, Status = "Scheduled" },
            new Appointment { AppointmentId = 4, PatientId = 2, DoctorId = 2, AppointmentDate = new DateTime(2026, 4, 6, 9, 0, 0), Timeslot = AppointmentTimeslot.Morning, Status = "Rescheduled", RescheduledFromAppointmentId = 2 },
            new Appointment { AppointmentId = 5, PatientId = 5, DoctorId = 5, AppointmentDate = new DateTime(2026, 4, 5, 11, 0, 0), Timeslot = AppointmentTimeslot.Morning, Status = "Scheduled" });

        modelBuilder.Entity<Prescription>().HasData(
            new Prescription { PrescId = 1, PatientId = 1, DoctorId = 1, Diagnosis = "Seasonal flu", Treatment = "Hydration and rest" },
            new Prescription { PrescId = 2, PatientId = 2, DoctorId = 2, Diagnosis = "Migraine", Treatment = "Pain management and sleep hygiene" },
            new Prescription { PrescId = 3, PatientId = 3, DoctorId = 3, Diagnosis = "Gastritis", Treatment = "Antacid therapy for 7 days" },
            new Prescription { PrescId = 4, PatientId = 4, DoctorId = 4, Diagnosis = "Allergic rhinitis", Treatment = "Antihistamine course" },
            new Prescription { PrescId = 5, PatientId = 5, DoctorId = 5, Diagnosis = "Vitamin deficiency", Treatment = "Supplementation and diet plan" });

        modelBuilder.Entity<PrescriptionDetails>().HasData(
            new PrescriptionDetails { PrescDetlId = 1, PrescId = 1, Medicinename = "Paracetamol", Dose = "500mg twice daily" },
            new PrescriptionDetails { PrescDetlId = 2, PrescId = 2, Medicinename = "Sumatriptan", Dose = "50mg as needed" },
            new PrescriptionDetails { PrescDetlId = 3, PrescId = 3, Medicinename = "Pantoprazole", Dose = "40mg before breakfast" },
            new PrescriptionDetails { PrescDetlId = 4, PrescId = 4, Medicinename = "Cetirizine", Dose = "10mg at night" },
            new PrescriptionDetails { PrescDetlId = 5, PrescId = 5, Medicinename = "Vitamin D3", Dose = "60,000 IU weekly" });

        modelBuilder.Entity<Medicine>().HasData(
            new Medicine { MedId = 1, Name = "Paracetamol", MfgDate = new DateTime(2026, 1, 10), ExpDate = new DateTime(2028, 1, 9), Quantity = 100, Price = 25.50m, PatientId = 1 },
            new Medicine { MedId = 2, Name = "Sumatriptan", MfgDate = new DateTime(2026, 1, 15), ExpDate = new DateTime(2028, 1, 14), Quantity = 50, Price = 120.00m, PatientId = 2 },
            new Medicine { MedId = 3, Name = "Pantoprazole", MfgDate = new DateTime(2026, 2, 1), ExpDate = new DateTime(2028, 1, 31), Quantity = 75, Price = 85.75m, PatientId = 3 },
            new Medicine { MedId = 4, Name = "Cetirizine", MfgDate = new DateTime(2026, 2, 10), ExpDate = new DateTime(2028, 2, 9), Quantity = 120, Price = 18.00m, PatientId = 4 },
            new Medicine { MedId = 5, Name = "Vitamin D3", MfgDate = new DateTime(2026, 3, 5), ExpDate = new DateTime(2028, 3, 4), Quantity = 90, Price = 95.25m, PatientId = 5 });

        modelBuilder.Entity<Billing>().HasData(
            new Billing { BillingId = 1, PatientId = 1, AppointmentId = 1, Amount = 350.00m, BillingDate = new DateTime(2026, 4, 1), Status = "Paid" },
            new Billing { BillingId = 2, PatientId = 2, AppointmentId = 2, Amount = 500.00m, BillingDate = new DateTime(2026, 4, 2), Status = "Pending" },
            new Billing { BillingId = 3, PatientId = 3, AppointmentId = 3, Amount = 420.75m, BillingDate = new DateTime(2026, 4, 3), Status = "Paid" },
            new Billing { BillingId = 4, PatientId = 4, AppointmentId = 4, Amount = 390.50m, BillingDate = new DateTime(2026, 4, 4), Status = "Pending" },
            new Billing { BillingId = 5, PatientId = 5, AppointmentId = 5, Amount = 610.00m, BillingDate = new DateTime(2026, 4, 5), Status = "Paid" });
    }
}
