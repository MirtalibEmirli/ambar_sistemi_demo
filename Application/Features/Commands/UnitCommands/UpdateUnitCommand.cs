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

public class UpdateUnitCommand : IRequest<IResult<DomainSuccess<GetUnitDto>, DomainError>>
{
    public int Id { get; set; }
    public string NameAz { get; set; } = default!;
    public string? NameEn { get; set; }
    public string? NameRu { get; set; }
    public string? ShortName { get; set; }
    public bool IsActive { get; set; }
}

public class UpdateUnitCommandValidator : AbstractValidator<UpdateUnitCommand>
{
    public UpdateUnitCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.NameAz).NotEmpty().MaximumLength(200);
        RuleFor(x => x.NameEn).MaximumLength(200);
        RuleFor(x => x.NameRu).MaximumLength(200);
        RuleFor(x => x.ShortName).MaximumLength(50);
    }
}

public class UpdateUnitCommandHandler
    : IRequestHandler<UpdateUnitCommand, IResult<DomainSuccess<GetUnitDto>, DomainError>>
{
    private readonly IRepository<Unit, int> _repository;
    private readonly ILocalizationService _localizer;

    public UpdateUnitCommandHandler(IRepository<Unit, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<GetUnitDto>, DomainError>> Handle(
        UpdateUnitCommand request, CancellationToken cancellationToken)
    {
        var unit = await _repository.GetFirstAsync(request.Id, cancellationToken);
        if (unit is null)
            return Result.Failure<DomainSuccess<GetUnitDto>, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.UnitNotFound)]));

        var nameAz = request.NameAz.Trim();
        var nameTaken = await _repository.GetAll()
            .AnyAsync(x => x.NameAz == nameAz && x.Id != request.Id, cancellationToken);
        if (nameTaken)
            return Result.Failure<DomainSuccess<GetUnitDto>, DomainError>(
                DomainError.Conflict(_localizer[nameof(ResponseMessages.UnitAlreadyExists)]));

        unit.NameAz = nameAz;
        unit.NameEn = request.NameEn?.Trim();
        unit.NameRu = request.NameRu?.Trim();
        unit.ShortName = request.ShortName?.Trim();
        unit.IsActive = request.IsActive;

        _repository.Update(unit);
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
            DomainSuccess<GetUnitDto>.OK(dto,
                _localizer[nameof(ResponseMessages.UnitUpdatedSuccessfully)]));
    }
}
