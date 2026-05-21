using FluentValidation;
using GYMAPI.Application.DTOs.Attendance;

namespace GYMAPI.Application.Validation.Attendance;

public sealed class CreateAttendanceRecordDtoValidator : AbstractValidator<CreateAttendanceRecordDto>
{
    public CreateAttendanceRecordDtoValidator()
    {
        RuleFor(record => record.MemberId).GreaterThan(0);
        RuleFor(record => record.CheckInUtc).NotEmpty();
        RuleFor(record => record.CheckOutUtc)
            .GreaterThan(record => record.CheckInUtc)
            .When(record => record.CheckOutUtc.HasValue);
        RuleFor(record => record.Notes).MaximumLength(500);
    }
}

public sealed class UpdateAttendanceRecordDtoValidator : AbstractValidator<UpdateAttendanceRecordDto>
{
    public UpdateAttendanceRecordDtoValidator()
    {
        RuleFor(record => record.MemberId).GreaterThan(0);
        RuleFor(record => record.CheckInUtc).NotEmpty();
        RuleFor(record => record.CheckOutUtc)
            .GreaterThan(record => record.CheckInUtc)
            .When(record => record.CheckOutUtc.HasValue);
        RuleFor(record => record.Notes).MaximumLength(500);
    }
}
