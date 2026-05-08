using AutoMapper;
using OPD.Domain.DTOs;
using OPD.Domain.Entities;
using OPD.Infrastructure.Repositories.Interfaces;
using OPD.Service.Interfaces;

namespace OPD.Service.Services;

/// <summary>
/// Provides prescription detail business operations.
/// </summary>
public class PrescriptionDetailsService : IPrescriptionDetailsService
{
    private readonly IGenericRepository<PrescriptionDetails> _prescriptionDetailsRepository;
    private readonly IMapper _mapper;

    public PrescriptionDetailsService(IGenericRepository<PrescriptionDetails> prescriptionDetailsRepository, IMapper mapper)
    {
        _prescriptionDetailsRepository = prescriptionDetailsRepository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<PrescriptionDetailsDTO>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var details = await _prescriptionDetailsRepository.GetAllAsync(cancellationToken);
        return _mapper.Map<IReadOnlyList<PrescriptionDetailsDTO>>(details);
    }

    public async Task<PrescriptionDetailsDTO?> GetByIdAsync(int prescDetlId, CancellationToken cancellationToken = default)
    {
        var detail = await _prescriptionDetailsRepository.GetByIdAsync(prescDetlId, cancellationToken);
        return detail is null ? null : _mapper.Map<PrescriptionDetailsDTO>(detail);
    }

    public async Task<PrescriptionDetailsDTO> CreateAsync(PrescriptionDetailsDTO prescriptionDetailsDto, CancellationToken cancellationToken = default)
    {
        var detail = _mapper.Map<PrescriptionDetails>(prescriptionDetailsDto);
        detail.PrescDetlId = 0;

        await _prescriptionDetailsRepository.AddAsync(detail, cancellationToken);
        await _prescriptionDetailsRepository.SaveChangesAsync(cancellationToken);

        return _mapper.Map<PrescriptionDetailsDTO>(detail);
    }

    public async Task<bool> UpdateAsync(int prescDetlId, PrescriptionDetailsDTO prescriptionDetailsDto, CancellationToken cancellationToken = default)
    {
        var existingDetail = await _prescriptionDetailsRepository.GetByIdAsync(prescDetlId, cancellationToken);
        if (existingDetail is null)
        {
            return false;
        }

        _mapper.Map(prescriptionDetailsDto, existingDetail);

        _prescriptionDetailsRepository.Update(existingDetail);
        await _prescriptionDetailsRepository.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> DeleteAsync(int prescDetlId, CancellationToken cancellationToken = default)
    {
        var existingDetail = await _prescriptionDetailsRepository.GetByIdAsync(prescDetlId, cancellationToken);
        if (existingDetail is null)
        {
            return false;
        }

        _prescriptionDetailsRepository.Delete(existingDetail);
        await _prescriptionDetailsRepository.SaveChangesAsync(cancellationToken);

        return true;
    }
}
