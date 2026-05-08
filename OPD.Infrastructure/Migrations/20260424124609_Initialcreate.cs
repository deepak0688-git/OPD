using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace OPD.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Initialcreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Password = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    UserType = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false, defaultValue: "Receptionist")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "Doctors",
                columns: table => new
                {
                    DoctorId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Mobile = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Specialty = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Doctors", x => x.DoctorId);
                    table.ForeignKey(
                        name: "FK_Doctors_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Patients",
                columns: table => new
                {
                    PatientId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Mobile = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    City = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DoctorId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Patients", x => x.PatientId);
                    table.ForeignKey(
                        name: "FK_Patients_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "DoctorId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Patients_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Appointments",
                columns: table => new
                {
                    AppointmentId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientId = table.Column<int>(type: "int", nullable: false),
                    DoctorId = table.Column<int>(type: "int", nullable: false),
                    AppointmentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Timeslot = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "Scheduled"),
                    RescheduledFromAppointmentId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Appointments", x => x.AppointmentId);
                    table.ForeignKey(
                        name: "FK_Appointments_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "DoctorId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Appointments_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Medicines",
                columns: table => new
                {
                    MedId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    MfgDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    Price = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PatientId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Medicines", x => x.MedId);
                    table.ForeignKey(
                        name: "FK_Medicines_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Prescriptions",
                columns: table => new
                {
                    PrescId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientId = table.Column<int>(type: "int", nullable: false),
                    DoctorId = table.Column<int>(type: "int", nullable: false),
                    Diagnosis = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Treatment = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Prescriptions", x => x.PrescId);
                    table.ForeignKey(
                        name: "FK_Prescriptions_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "DoctorId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Prescriptions_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Billings",
                columns: table => new
                {
                    BillingId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PatientId = table.Column<int>(type: "int", nullable: false),
                    AppointmentId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    BillingDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "Pending")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Billings", x => x.BillingId);
                    table.ForeignKey(
                        name: "FK_Billings_Appointments_AppointmentId",
                        column: x => x.AppointmentId,
                        principalTable: "Appointments",
                        principalColumn: "AppointmentId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Billings_Patients_PatientId",
                        column: x => x.PatientId,
                        principalTable: "Patients",
                        principalColumn: "PatientId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PrescriptionDetails",
                columns: table => new
                {
                    PrescDetlId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PrescId = table.Column<int>(type: "int", nullable: false),
                    Medicinename = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Dose = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PrescriptionDetails", x => x.PrescDetlId);
                    table.ForeignKey(
                        name: "FK_PrescriptionDetails_Prescriptions_PrescId",
                        column: x => x.PrescId,
                        principalTable: "Prescriptions",
                        principalColumn: "PrescId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Doctors",
                columns: new[] { "DoctorId", "Email", "Mobile", "Name", "Specialty", "UserId" },
                values: new object[] { 3, "rohan.patel@opd.com", "9876500003", "Dr. Rohan Patel", "Gastroenterology", null });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "Email", "FirstName", "LastName", "Password", "UserType" },
                values: new object[,]
                {
                    { 1, "amit.sharma@opd.com", "Amit", "Sharma", "Pass@1234", "Doctor" },
                    { 2, "neha.verma@opd.com", "Neha", "Verma", "Pass@1234", "Doctor" },
                    { 3, "rahul.nair@opd.com", "Rahul", "Nair", "Pass@1234", "Staff" },
                    { 4, "pooja.mishra@opd.com", "Pooja", "Mishra", "Pass@1234", "Doctor" },
                    { 5, "kunal.joshi@opd.com", "Kunal", "Joshi", "Pass@1234", "Doctor" }
                });

            migrationBuilder.InsertData(
                table: "Doctors",
                columns: new[] { "DoctorId", "Email", "Mobile", "Name", "Specialty", "UserId" },
                values: new object[,]
                {
                    { 1, "aakash.shah@opd.com", "9876500001", "Dr. Aakash Shah", "General Medicine", 1 },
                    { 2, "meera.joshi@opd.com", "9876500002", "Dr. Meera Joshi", "Neurology", 2 },
                    { 4, "nisha.rao@opd.com", "9876500004", "Dr. Nisha Rao", "Allergy", 4 },
                    { 5, "kiran.singh@opd.com", "9876500005", "Dr. Kiran Singh", "Nutrition", 5 }
                });

            migrationBuilder.InsertData(
                table: "Patients",
                columns: new[] { "PatientId", "City", "DoctorId", "Email", "Mobile", "Name", "UserId" },
                values: new object[] { 3, "Nashik", 3, "vihaan.desai@mail.com", "9011100003", "Vihaan Desai", 3 });

            migrationBuilder.InsertData(
                table: "Appointments",
                columns: new[] { "AppointmentId", "AppointmentDate", "DoctorId", "PatientId", "RescheduledFromAppointmentId", "Status", "Timeslot" },
                values: new object[] { 3, new DateTime(2026, 4, 3, 10, 0, 0, 0, DateTimeKind.Unspecified), 3, 3, null, "Scheduled", 1 });

            migrationBuilder.InsertData(
                table: "Medicines",
                columns: new[] { "MedId", "ExpDate", "MfgDate", "Name", "PatientId", "Price", "Quantity" },
                values: new object[] { 3, new DateTime(2028, 1, 31, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 2, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Pantoprazole", 3, 85.75m, 75 });

            migrationBuilder.InsertData(
                table: "Patients",
                columns: new[] { "PatientId", "City", "DoctorId", "Email", "Mobile", "Name", "UserId" },
                values: new object[,]
                {
                    { 1, "Pune", 1, "aarav.mehta@mail.com", "9011100001", "Aarav Mehta", 1 },
                    { 2, "Mumbai", 2, "siya.k@mail.com", "9011100002", "Siya Kulkarni", 2 },
                    { 4, "Nagpur", 4, "anaya.iyer@mail.com", "9011100004", "Anaya Iyer", 4 },
                    { 5, "Aurangabad", 5, "kabir.verma@mail.com", "9011100005", "Kabir Verma", 5 }
                });

            migrationBuilder.InsertData(
                table: "Prescriptions",
                columns: new[] { "PrescId", "Diagnosis", "DoctorId", "PatientId", "Treatment" },
                values: new object[] { 3, "Gastritis", 3, 3, "Antacid therapy for 7 days" });

            migrationBuilder.InsertData(
                table: "Appointments",
                columns: new[] { "AppointmentId", "AppointmentDate", "DoctorId", "PatientId", "RescheduledFromAppointmentId", "Status", "Timeslot" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 4, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), 1, 1, null, "Scheduled", 1 },
                    { 2, new DateTime(2026, 4, 2, 18, 0, 0, 0, DateTimeKind.Unspecified), 2, 2, null, "Cancelled", 2 },
                    { 4, new DateTime(2026, 4, 6, 9, 0, 0, 0, DateTimeKind.Unspecified), 2, 2, 2, "Rescheduled", 1 },
                    { 5, new DateTime(2026, 4, 5, 11, 0, 0, 0, DateTimeKind.Unspecified), 5, 5, null, "Scheduled", 1 }
                });

            migrationBuilder.InsertData(
                table: "Billings",
                columns: new[] { "BillingId", "Amount", "AppointmentId", "BillingDate", "PatientId", "Status" },
                values: new object[] { 3, 420.75m, 3, new DateTime(2026, 4, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, "Paid" });

            migrationBuilder.InsertData(
                table: "Medicines",
                columns: new[] { "MedId", "ExpDate", "MfgDate", "Name", "PatientId", "Price", "Quantity" },
                values: new object[,]
                {
                    { 1, new DateTime(2028, 1, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Paracetamol", 1, 25.50m, 100 },
                    { 2, new DateTime(2028, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 1, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Sumatriptan", 2, 120.00m, 50 },
                    { 4, new DateTime(2028, 2, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 2, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Cetirizine", 4, 18.00m, 120 },
                    { 5, new DateTime(2028, 3, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), new DateTime(2026, 3, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), "Vitamin D3", 5, 95.25m, 90 }
                });

            migrationBuilder.InsertData(
                table: "PrescriptionDetails",
                columns: new[] { "PrescDetlId", "Dose", "Medicinename", "PrescId" },
                values: new object[] { 3, "40mg before breakfast", "Pantoprazole", 3 });

            migrationBuilder.InsertData(
                table: "Prescriptions",
                columns: new[] { "PrescId", "Diagnosis", "DoctorId", "PatientId", "Treatment" },
                values: new object[,]
                {
                    { 1, "Seasonal flu", 1, 1, "Hydration and rest" },
                    { 2, "Migraine", 2, 2, "Pain management and sleep hygiene" },
                    { 4, "Allergic rhinitis", 4, 4, "Antihistamine course" },
                    { 5, "Vitamin deficiency", 5, 5, "Supplementation and diet plan" }
                });

            migrationBuilder.InsertData(
                table: "Billings",
                columns: new[] { "BillingId", "Amount", "AppointmentId", "BillingDate", "PatientId", "Status" },
                values: new object[,]
                {
                    { 1, 350.00m, 1, new DateTime(2026, 4, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, "Paid" },
                    { 2, 500.00m, 2, new DateTime(2026, 4, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, "Pending" },
                    { 4, 390.50m, 4, new DateTime(2026, 4, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, "Pending" },
                    { 5, 610.00m, 5, new DateTime(2026, 4, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, "Paid" }
                });

            migrationBuilder.InsertData(
                table: "PrescriptionDetails",
                columns: new[] { "PrescDetlId", "Dose", "Medicinename", "PrescId" },
                values: new object[,]
                {
                    { 1, "500mg twice daily", "Paracetamol", 1 },
                    { 2, "50mg as needed", "Sumatriptan", 2 },
                    { 4, "10mg at night", "Cetirizine", 4 },
                    { 5, "60,000 IU weekly", "Vitamin D3", 5 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_DoctorId_AppointmentDate_Timeslot_Status",
                table: "Appointments",
                columns: new[] { "DoctorId", "AppointmentDate", "Timeslot", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_Appointments_PatientId",
                table: "Appointments",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_Billings_AppointmentId",
                table: "Billings",
                column: "AppointmentId");

            migrationBuilder.CreateIndex(
                name: "IX_Billings_PatientId",
                table: "Billings",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_Doctors_Specialty",
                table: "Doctors",
                column: "Specialty");

            migrationBuilder.CreateIndex(
                name: "IX_Doctors_UserId",
                table: "Doctors",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Medicines_PatientId",
                table: "Medicines",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_Patients_DoctorId",
                table: "Patients",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_Patients_Mobile",
                table: "Patients",
                column: "Mobile");

            migrationBuilder.CreateIndex(
                name: "IX_Patients_Name",
                table: "Patients",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_Patients_UserId",
                table: "Patients",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_PrescriptionDetails_PrescId",
                table: "PrescriptionDetails",
                column: "PrescId");

            migrationBuilder.CreateIndex(
                name: "IX_Prescriptions_DoctorId",
                table: "Prescriptions",
                column: "DoctorId");

            migrationBuilder.CreateIndex(
                name: "IX_Prescriptions_PatientId",
                table: "Prescriptions",
                column: "PatientId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Billings");

            migrationBuilder.DropTable(
                name: "Medicines");

            migrationBuilder.DropTable(
                name: "PrescriptionDetails");

            migrationBuilder.DropTable(
                name: "Appointments");

            migrationBuilder.DropTable(
                name: "Prescriptions");

            migrationBuilder.DropTable(
                name: "Patients");

            migrationBuilder.DropTable(
                name: "Doctors");

            migrationBuilder.DropTable(
                name: "Users");
        }
    }
}
