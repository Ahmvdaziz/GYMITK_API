namespace GYMAPI.Application.DTOs.Members;

public sealed record MemberDto(
    int Id,
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber,
    DateOnly DateOfBirth,
    DateOnly JoinedOn,
    bool IsActive,
    int? AssignedTrainerId);

public sealed record CreateMemberDto(
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber,
    DateOnly DateOfBirth,
    DateOnly JoinedOn,
    bool IsActive,
    int? AssignedTrainerId);

public sealed record UpdateMemberDto(
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber,
    DateOnly DateOfBirth,
    DateOnly JoinedOn,
    bool IsActive,
    int? AssignedTrainerId);

public sealed record AssignTrainerDto(int? TrainerId);
