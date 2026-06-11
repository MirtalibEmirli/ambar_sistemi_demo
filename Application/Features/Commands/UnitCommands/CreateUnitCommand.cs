using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using Application.Dtos.UnitDtos;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Commands.UnitCommands;

public class CreateUnitCommand : IRequest<IResult<DomainSuccess<GetUnitDto>, DomainError>>
{
    public string NameAz { get; set; } = default!;
    public string? NameEn { get; set; }
    public string? NameRu { get; set; }
    public string? ShortName { get; set; }
    public bool IsActive { get; set; } = true;
}

public class CreateUnitCommandValidator : AbstractValidator<CreateUnitCommand>
{
    public CreateUnitCommandValidator()
    {
        RuleFor(x => x.NameAz).NotEmpty().MaximumLength(200);
        RuleFor(x => x.NameEn).MaximumLength(200);
        RuleFor(x => x.NameRu).MaximumLength(200);
        RuleFor(x => x.ShortName).MaximumLength(50);
    }
}

public class CreateUnitCommandHandler
    : IRequestHandler<CreateUnitCommand, IResult<DomainSuccess<GetUnitDto>, DomainError>>
{
    private readonly IRepository<Unit, int> _repository;
    private readonly ILocalizationService _localizer;

    public CreateUnitCommandHandler(IRepository<Unit, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<GetUnitDto>, DomainError>> Handle(
        CreateUnitCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.NameAz))
            return Result.Failure<DomainSuccess<GetUnitDto>, DomainError>(
                DomainError.BadRequest(_localizer[nameof(ResponseMessages.UnitNameRequired)]));

        var nameAz = request.NameAz.Trim();
        var exists = await _repository.GetAll()
            .AnyAsync(x => x.NameAz == nameAz, cancellationToken);
        if (exists)
            return Result.Failure<DomainSuccess<GetUnitDto>, DomainError>(
                DomainError.Conflict(_localizer[nameof(ResponseMessages.UnitAlreadyExists)]));

        var unit = new Unit
        {
            NameAz = nameAz,
            NameEn = request.NameEn?.Trim(),
            NameRu = request.NameRu?.Trim(),
            ShortName = request.ShortName?.Trim(),
            IsActive = request.IsActive
        };

        await _repository.AddAsync(unit, cancellationToken);
        await _repository.CommitAsync(cancellationToken);

        var dto = new GetUnitDto
        {
            Id = unit.Id,
            NameAz = unit.NameAz,
            NameEn = unit.NameEn,
            NameRu = unit.NameRu,
            ShortName = unit.ShortName,
            IsActive = unit.IsActive,
            CreatedDate = unit.CreatedDate,
            LastModifiedDate = unit.LastModifiedDate
        };

        return Result.Success<DomainSuccess<GetUnitDto>, DomainError>(
            DomainSuccess<GetUnitDto>.Created(dto,
                _localizer[nameof(ResponseMessages.UnitCreatedSuccessfully)]));
    }
}
