using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using Application.Dtos.WarehouseDtos;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Commands.WarehouseCommands;

public class UpdateWarehouseCommand : IRequest<IResult<DomainSuccess<GetWarehouseDto>, DomainError>>
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string Code { get; set; } = default!;
    public string? Address { get; set; }
    public bool IsActive { get; set; } = true;
}

public class UpdateWarehouseCommandValidator : AbstractValidator<UpdateWarehouseCommand>
{
    public UpdateWarehouseCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Address).MaximumLength(500);
    }
}

public class UpdateWarehouseCommandHandler
    : IRequestHandler<UpdateWarehouseCommand, IResult<DomainSuccess<GetWarehouseDto>, DomainError>>
{
    private readonly IRepository<Warehouse, int> _repository;
    private readonly ILocalizationService _localizer;

    public UpdateWarehouseCommandHandler(IRepository<Warehouse, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<GetWarehouseDto>, DomainError>> Handle(
        UpdateWarehouseCommand request, CancellationToken cancellationToken)
    {
        var warehouse = await _repository.GetFirstAsync(request.Id, cancellationToken);
        if (warehouse is null)
            return Result.Failure<DomainSuccess<GetWarehouseDto>, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.WarehouseNotFound)]));

        var code = request.Code.Trim();
        var codeTaken = await _repository.GetAll()
            .AnyAsync(w => w.Code == code && w.Id != request.Id, cancellationToken);
        if (codeTaken)
            return Result.Failure<DomainSuccess<GetWarehouseDto>, DomainError>(
                DomainError.Conflict(_localizer[nameof(ResponseMessages.WarehouseAlreadyExists)]));

        warehouse.Name = request.Name.Trim();
        warehouse.Code = code;
        warehouse.Address = request.Address?.Trim();
        warehouse.IsActive = request.IsActive;

        _repository.Update(warehouse);
        await _repository.CommitAsync(cancellationToken);

        var dto = new GetWarehouseDto
        {
            Id = warehouse.Id,
            Name = warehouse.Name,
            Code = warehouse.Code,
            Address = warehouse.Address,
            IsActive = warehouse.IsActive,
            CreatedDate = warehouse.CreatedDate,
            LastModifiedDate = warehouse.LastModifiedDate
        };

        return Result.Success<DomainSuccess<GetWarehouseDto>, DomainError>(
            DomainSuccess<GetWarehouseDto>.OK(dto,
                _localizer[nameof(ResponseMessages.WarehouseUpdatedSuccessfully)]));
    }
}
