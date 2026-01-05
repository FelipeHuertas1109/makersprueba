namespace Loans.Infrastructure.DependencyInjection;

using Loans.Application.Commands.Auth.Login;
using Loans.Application.Commands.Auth.Register;
using Loans.Application.Commands.Loans.ApproveLoan;
using Loans.Application.Commands.Loans.CreateLoan;
using Loans.Application.Commands.Loans.RejectLoan;
using Loans.Application.Interfaces.Auth;
using Loans.Application.Interfaces.Caching;
using Loans.Application.Interfaces.Persistence;
using Loans.Application.Queries.Loans.GetAdminLoans;
using Loans.Application.Queries.Loans.GetMyLoans;
using Loans.Infrastructure.Auth;
using Loans.Infrastructure.Caching;
using Loans.Infrastructure.Data;
using Loans.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

public static class InfrastructureDI
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql("Host=db.vpelfxvoxgxoizfkjdmv.supabase.co;Database=postgres;Username=postgres;Password=$Makers1234$;SSL Mode=Require;Trust Server Certificate=true"));

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ILoanRepository, LoanRepository>();
        services.AddScoped<IUserRepository, UserRepository>();

        services.AddScoped<ITokenService, JwtTokenService>();
        services.AddScoped<IPasswordHasher, PasswordHasher>();

        services.AddMemoryCache();
        services.AddSingleton<ICacheService, MemoryCacheService>();

        services.AddScoped<LoginCommandHandler>();
        services.AddScoped<RegisterCommandHandler>();
        services.AddScoped<CreateLoanCommandHandler>();
        services.AddScoped<ApproveLoanCommandHandler>();
        services.AddScoped<RejectLoanCommandHandler>();

        services.AddScoped<GetMyLoansQueryHandler>();
        services.AddScoped<GetAdminLoansQueryHandler>();

        return services;
    }
}
