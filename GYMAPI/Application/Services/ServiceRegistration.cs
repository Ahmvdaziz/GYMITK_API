using GYMAPI.Application.Contracts.Services;
using Microsoft.Extensions.DependencyInjection;

namespace GYMAPI.Application.Services;

public static class ServiceRegistration
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IMemberService, MemberService>();
        services.AddScoped<ITrainerService, TrainerService>();
        services.AddScoped<IMembershipService, MembershipService>();
        services.AddScoped<IExerciseService, ExerciseService>();
        services.AddScoped<IPaymentService, PaymentService>();
        services.AddScoped<IAttendanceService, AttendanceService>();
        services.AddScoped<IWorkoutPlanService, WorkoutPlanService>();
        return services;
    }
}
