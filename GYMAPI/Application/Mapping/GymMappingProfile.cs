using AutoMapper;
using GYMAPI.Application.DTOs.Attendance;
using GYMAPI.Application.DTOs.Exercises;
using GYMAPI.Application.DTOs.Members;
using GYMAPI.Application.DTOs.Memberships;
using GYMAPI.Application.DTOs.Payments;
using GYMAPI.Application.DTOs.Trainers;
using GYMAPI.Application.DTOs.WorkoutPlans;
using GYMAPI.Domain.Entities;

namespace GYMAPI.Application.Mapping;

public sealed class GymMappingProfile : Profile
{
    public GymMappingProfile()
    {
        CreateMap<Member, MemberDto>();
        CreateMap<CreateMemberDto, Member>();
        CreateMap<UpdateMemberDto, Member>();

        CreateMap<Trainer, TrainerDto>();
        CreateMap<CreateTrainerDto, Trainer>();
        CreateMap<UpdateTrainerDto, Trainer>();

        CreateMap<Membership, MembershipDto>();
        CreateMap<CreateMembershipDto, Membership>();
        CreateMap<UpdateMembershipDto, Membership>();

        CreateMap<Exercise, ExerciseDto>();
        CreateMap<CreateExerciseDto, Exercise>();
        CreateMap<UpdateExerciseDto, Exercise>();

        CreateMap<Payment, PaymentDto>();
        CreateMap<CreatePaymentDto, Payment>();
        CreateMap<UpdatePaymentDto, Payment>();

        CreateMap<AttendanceRecord, AttendanceRecordDto>();
        CreateMap<CreateAttendanceRecordDto, AttendanceRecord>();
        CreateMap<UpdateAttendanceRecordDto, AttendanceRecord>();

        CreateMap<WorkoutPlan, WorkoutPlanDto>();
        CreateMap<WorkoutPlanExercise, WorkoutPlanExerciseDto>();
        CreateMap<WorkoutPlanExerciseInputDto, WorkoutPlanExercise>();
        CreateMap<CreateWorkoutPlanDto, WorkoutPlan>()
            .ForMember(plan => plan.Exercises, options => options.Ignore());
        CreateMap<UpdateWorkoutPlanDto, WorkoutPlan>()
            .ForMember(plan => plan.Exercises, options => options.Ignore());
    }
}
