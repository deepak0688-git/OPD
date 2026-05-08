using AutoMapper;
using OPD.Domain.DTOs;
using OPD.Domain.Entities;
using OPD.Infrastructure.Repositories.Interfaces;
using OPD.Service.Interfaces;

namespace OPD.Service.Services;

/// <summary>
/// Provides prescription business operations.
/// </summary>
public class PrescriptionService : IPrescriptionService
{
    private readonly IPrescriptionRepository _prescriptionRepository;
    private readonly IMapper _mapper;

    public PrescriptionService(IPrescriptionRepository prescriptionRepository, IMapper mapper)
    {
        _prescriptionRepository = prescriptionRepository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<PrescriptionDTO>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var prescriptions = await _prescriptionRepository.GetAllAsync(cancellationToken);
        return _mapper.Map<IReadOnlyList<PrescriptionDTO>>(prescriptions);
    }

    public async Task<PrescriptionDTO?> GetByIdAsync(int prescId, CancellationToken cancellationToken = default)
    {
        var prescription = await _prescriptionRepository.GetByIdAsync(prescId, cancellationToken);
        return prescription is null ? null : _mapper.Map<PrescriptionDTO>(prescription);
    }

    public async Task<PrescriptionDTO> CreateAsync(PrescriptionDTO prescriptionDto, CancellationToken cancellationToken = default)
    {
        var prescription = _mapper.Map<Prescription>(prescriptionDto);
        prescription.PrescId = 0;

        await _prescriptionRepository.AddAsync(prescription, cancellationToken);
        await _prescriptionRepository.SaveChangesAsync(cancellationToken);

        return _mapper.Map<PrescriptionDTO>(prescription);
    }

    public async Task<bool> UpdateAsync(int prescId, PrescriptionDTO prescriptionDto, CancellationToken cancellationToken = default)
    {
        var existingPrescription = await _prescriptionRepository.GetByIdAsync(prescId, cancellationToken);
        if (existingPrescription is null)
        {
            return false;
        }

        _mapper.Map(prescriptionDto, existingPrescription);

        _prescriptionRepository.Update(existingPrescription);
        await _prescriptionRepository.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> DeleteAsync(int prescId, CancellationToken cancellationToken = default)
    {
        var existingPrescription = await _prescriptionRepository.GetByIdAsync(prescId, cancellationToken);
        if (existingPrescription is null)
        {
            return false;
        }

        _prescriptionRepository.Delete(existingPrescription);
        await _prescriptionRepository.SaveChangesAsync(cancellationToken);

        return true;
    }
}
