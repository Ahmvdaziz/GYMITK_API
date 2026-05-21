using AutoMapper;
using GYMAPI.Application.Contracts.Persistence;
using GYMAPI.Application.Contracts.Services;
using GYMAPI.Application.DTOs.Trainers;
using GYMAPI.Domain.Entities;

namespace GYMAPI.Application.Services;

public sealed class TrainerService(IRepository<Trainer> trainers, IMapper mapper)
    : CrudService<Trainer, TrainerDto, CreateTrainerDto, UpdateTrainerDto>(trainers, mapper), ITrainerService;
