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

public class CreateWarehouseCommand : IRequest<IResult<DomainSuccess<GetWarehouseDto>, DomainError>>
{
    public string Name { get; set; } = default!;
    public string Code { get; set; } = default!;
    public string? Address { get; set; }
    public bool IsActive { get; set; } = true;
}

public class CreateWarehouseCommandValidator : AbstractValidator<CreateWarehouseCommand>
{
    public CreateWarehouseCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
        RuleFor(x => x.Address).MaximumLength(500);
    }
}

public class CreateWarehouseCommandHandler
    : IRequestHandler<CreateWarehouseCommand, IResult<DomainSuccess<GetWarehouseDto>, DomainError>>
{
    private readonly IRepository<Warehouse, int> _repository;
    private readonly ILocalizationService _localizer;

    public CreateWarehouseCommandHandler(IRepository<Warehouse, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<GetWarehouseDto>, DomainError>> Handle(
        CreateWarehouseCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return Result.Failure<DomainSuccess<GetWarehouseDto>, DomainError>(
                DomainError.BadRequest(_localizer[nameof(ResponseMessages.WarehouseNameRequired)]));

        if (string.IsNullOrWhiteSpace(request.Code))
            return Result.Failure<DomainSuccess<GetWarehouseDto>, DomainError>(
                DomainError.BadRequest(_localizer[nameof(ResponseMessages.WarehouseCodeRequired)]));

        var code = request.Code.Trim();
        var exists = await _repository.GetAll()
            .AnyAsync(w => w.Code == code, cancellationToken);
        if (exists)
            return Result.Failure<DomainSuccess<GetWarehouseDto>, DomainError>(
                DomainError.Conflict(_localizer[nameof(ResponseMessages.WarehouseAlreadyExists)]));

        var warehouse = new Warehouse
        {
            Name = request.Name.Trim(),
            Code = code,
            Address = request.Address?.Trim(),
            IsActive = request.IsActive
        };

        await _repository.AddAsync(warehouse, cancellationToken);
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
            DomainSuccess<GetWarehouseDto>.Created(dto,
                _localizer[nameof(ResponseMessages.WarehouseCreatedSuccessfully)]));
    }
}
