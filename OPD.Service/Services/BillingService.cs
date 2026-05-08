using AutoMapper;
using OPD.Domain.DTOs;
using OPD.Domain.Entities;
using OPD.Infrastructure.Repositories.Interfaces;
using OPD.Service.Interfaces;

namespace OPD.Service.Services;

/// <summary>
/// Provides billing business operations.
/// </summary>
public class BillingService : IBillingService
{
    private readonly IBillingRepository _billingRepository;
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IMapper _mapper;

    public BillingService(IBillingRepository billingRepository, IAppointmentRepository appointmentRepository, IMapper mapper)
    {
        _billingRepository = billingRepository;
        _appointmentRepository = appointmentRepository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<BillingDTO>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var bills = await _billingRepository.GetAllAsync(cancellationToken);
        var billDtos = _mapper.Map<List<BillingDTO>>(bills);

        foreach (var billDto in billDtos)
        {
            var entity = bills.FirstOrDefault(b => b.BillingId == billDto.BillId);
            if (entity is null)
            {
                continue;
            }

            var appointment = await _appointmentRepository.GetByIdAsync(entity.AppointmentId, cancellationToken);
            if (appointment is not null)
            {
                billDto.DoctorId = appointment.DoctorId;
            }
        }

        return billDtos;
    }

    public async Task<BillingDTO?> GetByIdAsync(int billId, CancellationToken cancellationToken = default)
    {
        var bill = await _billingRepository.GetByIdAsync(billId, cancellationToken);
        if (bill is null)
        {
            return null;
        }

        var billingDto = _mapper.Map<BillingDTO>(bill);
        var appointment = await _appointmentRepository.GetByIdAsync(bill.AppointmentId, cancellationToken);
        if (appointment is not null)
        {
            billingDto.DoctorId = appointment.DoctorId;
        }

        return billingDto;
    }

    public async Task<BillingDTO> CreateAsync(BillingDTO billingDto, int quantity, decimal price, CancellationToken cancellationToken = default)
    {
        billingDto.BillAmount = CalculateBillAmount(quantity, price);
        billingDto.DoctorShare = CalculateDoctorShare(billingDto.BillAmount);
        if (billingDto.BillDate == default)
        {
            billingDto.BillDate = DateTime.UtcNow;
        }

        if (billingDto.Status.Equals("Paid", StringComparison.OrdinalIgnoreCase) && billingDto.PaidDate is null)
        {
            billingDto.PaidDate = billingDto.BillDate == default ? DateTime.UtcNow : billingDto.BillDate;
        }

        var billing = _mapper.Map<Billing>(billingDto);
        billing.AppointmentId = await ResolveAppointmentIdAsync(billingDto.PatientId, billingDto.DoctorId, cancellationToken);

        if (billing.AppointmentId == 0)
        {
            throw new InvalidOperationException("No active appointment found for the provided patient and doctor.");
        }

        await _billingRepository.AddAsync(billing, cancellationToken);
        await _billingRepository.SaveChangesAsync(cancellationToken);

        return _mapper.Map<BillingDTO>(billing);
    }

    public async Task<bool> UpdateAsync(int billId, BillingDTO billingDto, int quantity, decimal price, CancellationToken cancellationToken = default)
    {
        var existingBill = await _billingRepository.GetByIdAsync(billId, cancellationToken);
        if (existingBill is null)
        {
            return false;
        }

        existingBill.PatientId = billingDto.PatientId;
        existingBill.Amount = CalculateBillAmount(quantity, price);
        existingBill.DoctorShare = CalculateDoctorShare(existingBill.Amount);
        existingBill.Status = billingDto.Status;
        existingBill.BillingDate = billingDto.BillDate == default ? existingBill.BillingDate : billingDto.BillDate;
        existingBill.PaidDate = billingDto.Status.Equals("Paid", StringComparison.OrdinalIgnoreCase)
            ? billingDto.PaidDate ?? (billingDto.BillDate == default ? DateTime.UtcNow : billingDto.BillDate)
            : null;
        var resolvedAppointmentId = await ResolveAppointmentIdAsync(billingDto.PatientId, billingDto.DoctorId, cancellationToken);
        existingBill.AppointmentId = resolvedAppointmentId != 0 ? resolvedAppointmentId : existingBill.AppointmentId;

        _billingRepository.Update(existingBill);
        await _billingRepository.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> DeleteAsync(int billId, CancellationToken cancellationToken = default)
    {
        var existingBill = await _billingRepository.GetByIdAsync(billId, cancellationToken);
        if (existingBill is null)
        {
            return false;
        }

        _billingRepository.Delete(existingBill);
        await _billingRepository.SaveChangesAsync(cancellationToken);

        return true;
    }

    public decimal CalculateBillAmount(int quantity, decimal price)
    {
        if (quantity < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity cannot be negative.");
        }

        if (price < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(price), "Price cannot be negative.");
        }

        return decimal.Round(quantity * price, 2, MidpointRounding.AwayFromZero);
    }

    public decimal CalculateDoctorShare(decimal billAmount)
    {
        // Doctor gets 60% share of the total bill amount
        return decimal.Round(billAmount * 0.60m, 2, MidpointRounding.AwayFromZero);
    }

    private async Task<int> ResolveAppointmentIdAsync(int patientId, int doctorId, CancellationToken cancellationToken)
    {
        var appointments = await _appointmentRepository.GetAllAsync(cancellationToken);
        var appointment = appointments
            .Where(a => a.PatientId == patientId && a.DoctorId == doctorId && a.Status != "Cancelled")
            .OrderByDescending(a => a.AppointmentDate)
            .FirstOrDefault();

        return appointment?.AppointmentId ?? 0;
    }
}
