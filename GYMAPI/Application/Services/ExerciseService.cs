using AutoMapper;
using GYMAPI.Application.Contracts.Persistence;
using GYMAPI.Application.Contracts.Services;
using GYMAPI.Application.DTOs.Exercises;
using GYMAPI.Domain.Entities;

namespace GYMAPI.Application.Services;

public sealed class ExerciseService(IRepository<Exercise> exercises, IMapper mapper)
    : CrudService<Exercise, ExerciseDto, CreateExerciseDto, UpdateExerciseDto>(exercises, mapper), IExerciseService;
