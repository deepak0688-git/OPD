using Microsoft.Extensions.DependencyInjection;
using OPD.Service.Interfaces;
using OPD.Service.Mappings;
using OPD.Service.Services;

namespace OPD.Service.DependencyInjection;

/// <summary>
/// Dependency injection registrations for service-layer services.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers service layer dependencies.
    /// </summary>
    public static IServiceCollection AddserviceLayer(this IServiceCollection services)
    {
        services.AddAutoMapper(typeof(OpdMappingProfile).Assembly);

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IDoctorService, DoctorService>();
        services.AddScoped<IUsersService, UsersService>();
        services.AddScoped<IPatientService, PatientService>();
        services.AddScoped<IAppointmentService, AppointmentService>();
        services.AddScoped<IPrescriptionService, PrescriptionService>();
        services.AddScoped<IPrescriptionDetailsService, PrescriptionDetailsService>();
        services.AddScoped<IMedicineService, MedicineService>();
        services.AddScoped<IBillingService, BillingService>();

        return services;
    }

    /// <summary>
    /// Backward-compatible wrapper for previous naming.
    /// </summary>
    public static IServiceCollection AddServiceServices(this IServiceCollection services)
    {
        return services.AddserviceLayer();
    }
}
