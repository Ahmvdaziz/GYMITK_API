using GYMAPI.Application.DTOs.Attendance;
using GYMAPI.Application.DTOs.Exercises;
using GYMAPI.Application.DTOs.Members;
using GYMAPI.Application.DTOs.Memberships;
using GYMAPI.Application.DTOs.Payments;
using GYMAPI.Application.DTOs.Trainers;
using GYMAPI.Application.DTOs.WorkoutPlans;

namespace GYMAPI.Application.Contracts.Services;

public interface ICrudService<TReadDto, in TCreateDto, in TUpdateDto>
{
    Task<IReadOnlyCollection<TReadDto>> ListAsync(CancellationToken cancellationToken = default);
    Task<TReadDto> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<TReadDto> CreateAsync(TCreateDto dto, CancellationToken cancellationToken = default);
    Task<TReadDto> UpdateAsync(int id, TUpdateDto dto, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}

public interface IMemberService : ICrudService<MemberDto, CreateMemberDto, UpdateMemberDto>
{
    Task<MemberDto> AssignTrainerAsync(int memberId, AssignTrainerDto dto, CancellationToken cancellationToken = default);
}

public interface ITrainerService : ICrudService<TrainerDto, CreateTrainerDto, UpdateTrainerDto>
{
}

public interface IMembershipService : ICrudService<MembershipDto, CreateMembershipDto, UpdateMembershipDto>
{
}

public interface IExerciseService : ICrudService<ExerciseDto, CreateExerciseDto, UpdateExerciseDto>
{
}

public interface IPaymentService : ICrudService<PaymentDto, CreatePaymentDto, UpdatePaymentDto>
{
}

public interface IAttendanceService : ICrudService<AttendanceRecordDto, CreateAttendanceRecordDto, UpdateAttendanceRecordDto>
{
}

public interface IWorkoutPlanService : ICrudService<WorkoutPlanDto, CreateWorkoutPlanDto, UpdateWorkoutPlanDto>
{
}
