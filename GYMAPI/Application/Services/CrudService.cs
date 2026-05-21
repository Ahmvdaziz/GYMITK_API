using AutoMapper;
using GYMAPI.Application.Contracts.Persistence;
using GYMAPI.Application.Contracts.Services;
using GYMAPI.Application.Exceptions;
using GYMAPI.Domain.Common;

namespace GYMAPI.Application.Services;

public abstract class CrudService<TEntity, TReadDto, TCreateDto, TUpdateDto>(
    IRepository<TEntity> repository,
    IMapper mapper)
    : ICrudService<TReadDto, TCreateDto, TUpdateDto>
    where TEntity : BaseEntity
{
    protected IRepository<TEntity> Repository { get; } = repository;
    protected IMapper Mapper { get; } = mapper;

    public virtual async Task<IReadOnlyCollection<TReadDto>> ListAsync(CancellationToken cancellationToken = default)
    {
        var entities = await Repository.ListAsync(cancellationToken);
        return Mapper.Map<IReadOnlyCollection<TReadDto>>(entities);
    }

    public virtual async Task<TReadDto> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await GetEntityAsync(id, cancellationToken);
        return Mapper.Map<TReadDto>(entity);
    }

    public virtual async Task<TReadDto> CreateAsync(TCreateDto dto, CancellationToken cancellationToken = default)
    {
        await ValidateCreateAsync(dto, cancellationToken);

        var entity = Mapper.Map<TEntity>(dto);
        await Repository.AddAsync(entity, cancellationToken);
        await Repository.SaveChangesAsync(cancellationToken);

        return Mapper.Map<TReadDto>(entity);
    }

    public virtual async Task<TReadDto> UpdateAsync(int id, TUpdateDto dto, CancellationToken cancellationToken = default)
    {
        var entity = await GetEntityAsync(id, cancellationToken);
        await ValidateUpdateAsync(dto, cancellationToken);

        Mapper.Map(dto, entity);
        Repository.Update(entity);
        await Repository.SaveChangesAsync(cancellationToken);

        return Mapper.Map<TReadDto>(entity);
    }

    public virtual async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await GetEntityAsync(id, cancellationToken);
        Repository.Remove(entity);
        await Repository.SaveChangesAsync(cancellationToken);
    }

    protected virtual Task ValidateCreateAsync(TCreateDto dto, CancellationToken cancellationToken) =>
        Task.CompletedTask;

    protected virtual Task ValidateUpdateAsync(TUpdateDto dto, CancellationToken cancellationToken) =>
        Task.CompletedTask;

    protected async Task<TEntity> GetEntityAsync(int id, CancellationToken cancellationToken) =>
        await Repository.GetByIdAsync(id, cancellationToken)
        ?? throw new NotFoundException($"{typeof(TEntity).Name} with id {id} was not found.");
}
