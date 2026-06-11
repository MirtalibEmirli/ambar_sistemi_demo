using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using Application.Dtos.WarehouseSectionDtos;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Commands.WarehouseSectionCommands;

public class CreateWarehouseSectionCommand : IRequest<IResult<DomainSuccess<GetWarehouseSectionDto>, DomainError>>
{
    public int WarehouseId { get; set; }
    public string Name { get; set; } = default!;
    public string Code { get; set; } = default!;
    public bool IsActive { get; set; } = true;
}

public class CreateWarehouseSectionCommandValidator : AbstractValidator<CreateWarehouseSectionCommand>
{
    public CreateWarehouseSectionCommandValidator()
    {
        RuleFor(x => x.WarehouseId).GreaterThan(0);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
    }
}

public class CreateWarehouseSectionCommandHandler
    : IRequestHandler<CreateWarehouseSectionCommand, IResult<DomainSuccess<GetWarehouseSectionDto>, DomainError>>
{
    private readonly IRepository<WarehouseSection, int> _repository;
    private readonly IRepository<Warehouse, int> _warehouseRepository;
    private readonly ILocalizationService _localizer;

    public CreateWarehouseSectionCommandHandler(
        IRepository<WarehouseSection, int> repository,
        IRepository<Warehouse, int> warehouseRepository,
        ILocalizationService localizer)
    {
        _repository = repository;
        _warehouseRepository = warehouseRepository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<GetWarehouseSectionDto>, DomainError>> Handle(
        CreateWarehouseSectionCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return Result.Failure<DomainSuccess<GetWarehouseSectionDto>, DomainError>(
                DomainError.BadRequest(_localizer[nameof(ResponseMessages.WarehouseSectionNameRequired)]));

        if (string.IsNullOrWhiteSpace(request.Code))
            return Result.Failure<DomainSuccess<GetWarehouseSectionDto>, DomainError>(
                DomainError.BadRequest(_localizer[nameof(ResponseMessages.WarehouseSectionCodeRequired)]));

        var warehouseExists = await _warehouseRepository.GetAll()
            .AnyAsync(w => w.Id == request.WarehouseId, cancellationToken);
        if (!warehouseExists)
            return Result.Failure<DomainSuccess<GetWarehouseSectionDto>, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.WarehouseNotFound)]));

        var code = request.Code.Trim();
        var exists = await _repository.GetAll()
            .AnyAsync(x => x.WarehouseId == request.WarehouseId && x.Code == code, cancellationToken);
        if (exists)
            return Result.Failure<DomainSuccess<GetWarehouseSectionDto>, DomainError>(
                DomainError.Conflict(_localizer[nameof(ResponseMessages.WarehouseSectionAlreadyExists)]));

        var warehouseSection = new WarehouseSection
        {
            WarehouseId = request.WarehouseId,
            Name = request.Name.Trim(),
            Code = code,
            IsActive = request.IsActive
        };

        await _repository.AddAsync(warehouseSection, cancellationToken);
        await _repository.CommitAsync(cancellationToken);

        var dto = new GetWarehouseSectionDto
        {
            Id = warehouseSection.Id,
            WarehouseId = warehouseSection.WarehouseId,
            Name = warehouseSection.Name,
            Code = warehouseSection.Code,
            IsActive = warehouseSection.IsActive,
            CreatedDate = warehouseSection.CreatedDate,
            LastModifiedDate = warehouseSection.LastModifiedDate
        };

        return Result.Success<DomainSuccess<GetWarehouseSectionDto>, DomainError>(
            DomainSuccess<GetWarehouseSectionDto>.Created(dto,
                _localizer[nameof(ResponseMessages.WarehouseSectionCreatedSuccessfully)]));
    }
}
