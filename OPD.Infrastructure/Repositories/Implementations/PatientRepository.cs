using Microsoft.EntityFrameworkCore;
using OPD.Domain.Entities;
using OPD.Infrastructure.Data;
using OPD.Infrastructure.Repositories.Interfaces;
using OPD.Infrastructure.Repositories.Models;

namespace OPD.Infrastructure.Repositories.Implementations;

/// <summary>
/// Patient repository implementation.
/// </summary>
public class PatientRepository : GenericRepository<Patient>, IPatientRepository
{
    public PatientRepository(AppDbContext context)
        : base(context)
    {
    }

    public async Task<IReadOnlyList<Patient>> FindByNameOrPhoneAsync(string searchText, int take = 25, CancellationToken cancellationToken = default)
    {
        var normalized = searchText.Trim();

        return await Context.Patients
            .AsNoTracking()
            .Where(p => p.Name.Contains(normalized) || p.Mobile.Contains(normalized))
            .OrderBy(p => p.Name)
            .Take(take)
            .ToListAsync(cancellationToken);
    }

    public async Task<PatientSecureView?> GetPatientBasicInfoWithAccessControlAsync(int patientId, int requesterUserId, CancellationToken cancellationToken = default)
    {
        var patient = await Context.Patients
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.PatientId == patientId, cancellationToken);

        if (patient is null)
        {
            return null;
        }

        var requester = await Context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.UserId == requesterUserId, cancellationToken);

        if (requester is null)
        {
            return null;
        }

        var assignedDoctorUserId = await Context.Doctors
            .AsNoTracking()
            .Where(d => d.DoctorId == patient.DoctorId)
            .Select(d => d.UserId)
            .FirstOrDefaultAsync(cancellationToken);

        var canViewClinicalNotes = requester.UserType.Equals("Doctor", StringComparison.OrdinalIgnoreCase)
            && assignedDoctorUserId.HasValue
            && assignedDoctorUserId.Value == requesterUserId;

        var latestDiagnosis = canViewClinicalNotes
            ? await Context.Prescriptions
                .AsNoTracking()
                .Where(pr => pr.PatientId == patientId)
                .OrderByDescending(pr => pr.PrescId)
                .Select(pr => pr.Diagnosis)
                .FirstOrDefaultAsync(cancellationToken)
            : null;

        return new PatientSecureView
        {
            PatientId = patient.PatientId,
            Name = patient.Name,
            Mobile = patient.Mobile,
            Email = patient.Email,
            City = patient.City,
            DoctorId = patient.DoctorId,
            CanViewClinicalNotes = canViewClinicalNotes,
            ClinicalConsultationNotes = latestDiagnosis
        };
    }
}
