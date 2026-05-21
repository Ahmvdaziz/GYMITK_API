using GYMAPI.Application.Contracts.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace GYMAPI.Infrastructure.Repositories;

public static class RepositoryRegistration
{
    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IWorkoutPlanRepository, WorkoutPlanRepository>();
        return services;
    }
}
