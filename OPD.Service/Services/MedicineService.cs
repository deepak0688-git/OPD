using AutoMapper;
using OPD.Domain.DTOs;
using OPD.Domain.Entities;
using OPD.Infrastructure.Repositories.Interfaces;
using OPD.Service.Interfaces;

namespace OPD.Service.Services;

/// <summary>
/// Provides medicine business operations.
/// </summary>
public class MedicineService : IMedicineService
{
    private readonly IMedicineRepository _medicineRepository;
    private readonly IPatientRepository _patientRepository;
    private readonly IMapper _mapper;

    public MedicineService(IMedicineRepository medicineRepository, IPatientRepository patientRepository, IMapper mapper)
    {
        _medicineRepository = medicineRepository;
        _patientRepository = patientRepository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<MedicineDTO>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var medicines = await _medicineRepository.GetAllAsync(cancellationToken);
        return _mapper.Map<IReadOnlyList<MedicineDTO>>(medicines);
    }

    public async Task<MedicineDTO?> GetByIdAsync(int medId, CancellationToken cancellationToken = default)
    {
        var medicine = await _medicineRepository.GetByIdAsync(medId, cancellationToken);
        return medicine is null ? null : _mapper.Map<MedicineDTO>(medicine);
    }

    public async Task<MedicineDTO> CreateAsync(MedicineDTO medicineDto, CancellationToken cancellationToken = default)
    {
        var medicine = _mapper.Map<Medicine>(medicineDto);
        medicine.PatientId = await ResolvePatientIdAsync(cancellationToken);

        await _medicineRepository.AddAsync(medicine, cancellationToken);
        await _medicineRepository.SaveChangesAsync(cancellationToken);

        return _mapper.Map<MedicineDTO>(medicine);
    }

    public async Task<bool> UpdateAsync(int medId, MedicineDTO medicineDto, CancellationToken cancellationToken = default)
    {
        var existingMedicine = await _medicineRepository.GetByIdAsync(medId, cancellationToken);
        if (existingMedicine is null)
        {
            return false;
        }

        existingMedicine.Name = medicineDto.Name;
        existingMedicine.MfgDate = medicineDto.MfgDate;
        existingMedicine.ExpDate = medicineDto.ExpDate;
        existingMedicine.Quantity = medicineDto.Quantity;
        existingMedicine.Price = medicineDto.Price;

        _medicineRepository.Update(existingMedicine);
        await _medicineRepository.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> DeleteAsync(int medId, CancellationToken cancellationToken = default)
    {
        var existingMedicine = await _medicineRepository.GetByIdAsync(medId, cancellationToken);
        if (existingMedicine is null)
        {
            return false;
        }

        _medicineRepository.Delete(existingMedicine);
        await _medicineRepository.SaveChangesAsync(cancellationToken);

        return true;
    }

    private async Task<int> ResolvePatientIdAsync(CancellationToken cancellationToken)
    {
        var patients = await _patientRepository.GetAllAsync(cancellationToken);
        var patient = patients.FirstOrDefault() ?? throw new InvalidOperationException("At least one patient is required before creating medicine records.");
        return patient.PatientId;
    }
}
