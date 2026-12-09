using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TerminoBooking.Application.Abstractions;
using TerminoBooking.Infrastructure.Persistence;
using TerminoBooking.Infrastructure.Persistence.Repositories;
using TerminoBooking.Infrastructure.Time;

namespace TerminoBooking.Infrastructure
{
    public static class DependencyInjection
    {
        // Jedan poziv (npr. iz API-ja) registrira sve iz Infrastructure sloja:
        // "kad netko traži IAppointmentRepository, daj mu AppointmentRepository" itd.
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("Connection string je obavezan.", nameof(connectionString));

            services.AddDbContext<TerminoBookingDbContext>(options => options.UseNpgsql(connectionString));

            services.AddScoped<IAppointmentRepository, AppointmentRepository>();
            services.AddScoped<ITimeBlockRepository, TimeBlockRepository>();
            services.AddScoped<IStaffMemberRepository, StaffMemberRepository>();
            services.AddScoped<IServiceRepository, ServiceRepository>();
            services.AddScoped<IClientRepository, ClientRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddSingleton<IClock, SystemClock>();

            return services;
        }
    }
}
