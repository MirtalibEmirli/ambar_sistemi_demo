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

public class UpdateWarehouseSectionCommand : IRequest<IResult<DomainSuccess<GetWarehouseSectionDto>, DomainError>>
{
    public int Id { get; set; }
    public int WarehouseId { get; set; }
    public string Name { get; set; } = default!;
    public string Code { get; set; } = default!;
    public bool IsActive { get; set; } = true;
}

public class UpdateWarehouseSectionCommandValidator : AbstractValidator<UpdateWarehouseSectionCommand>
{
    public UpdateWarehouseSectionCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.WarehouseId).GreaterThan(0);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
    }
}

public class UpdateWarehouseSectionCommandHandler
    : IRequestHandler<UpdateWarehouseSectionCommand, IResult<DomainSuccess<GetWarehouseSectionDto>, DomainError>>
{
    private readonly IRepository<WarehouseSection, int> _repository;
    private readonly IRepository<Warehouse, int> _warehouseRepository;
    private readonly ILocalizationService _localizer;

    public UpdateWarehouseSectionCommandHandler(
        IRepository<WarehouseSection, int> repository,
        IRepository<Warehouse, int> warehouseRepository,
        ILocalizationService localizer)
    {
        _repository = repository;
        _warehouseRepository = warehouseRepository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<GetWarehouseSectionDto>, DomainError>> Handle(
        UpdateWarehouseSectionCommand request, CancellationToken cancellationToken)
    {
        var warehouseSection = await _repository.GetFirstAsync(request.Id, cancellationToken);
        if (warehouseSection is null)
            return Result.Failure<DomainSuccess<GetWarehouseSectionDto>, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.WarehouseSectionNotFound)]));

        var warehouseExists = await _warehouseRepository.GetAll()
            .AnyAsync(w => w.Id == request.WarehouseId, cancellationToken);
        if (!warehouseExists)
            return Result.Failure<DomainSuccess<GetWarehouseSectionDto>, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.WarehouseNotFound)]));

        var code = request.Code.Trim();
        var codeTaken = await _repository.GetAll()
            .AnyAsync(x => x.WarehouseId == request.WarehouseId && x.Code == code && x.Id != request.Id, cancellationToken);
        if (codeTaken)
            return Result.Failure<DomainSuccess<GetWarehouseSectionDto>, DomainError>(
                DomainError.Conflict(_localizer[nameof(ResponseMessages.WarehouseSectionAlreadyExists)]));

        warehouseSection.WarehouseId = request.WarehouseId;
        warehouseSection.Name = request.Name.Trim();
        warehouseSection.Code = code;
        warehouseSection.IsActive = request.IsActive;

        _repository.Update(warehouseSection);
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
            DomainSuccess<GetWarehouseSectionDto>.OK(dto,
                _localizer[nameof(ResponseMessages.WarehouseSectionUpdatedSuccessfully)]));
    }
}
