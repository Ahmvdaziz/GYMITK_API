namespace GYMAPI.Application.DTOs.Trainers;

public sealed record TrainerDto(
    int Id,
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber,
    string Specialty,
    DateOnly HireDate,
    bool IsActive);

public sealed record CreateTrainerDto(
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber,
    string Specialty,
    DateOnly HireDate,
    bool IsActive);

public sealed record UpdateTrainerDto(
    string FirstName,
    string LastName,
    string Email,
    string PhoneNumber,
    string Specialty,
    DateOnly HireDate,
    bool IsActive);
