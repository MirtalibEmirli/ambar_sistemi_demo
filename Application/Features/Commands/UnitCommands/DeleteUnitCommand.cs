using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using MediatR;

namespace Application.Features.Commands.UnitCommands;

public class DeleteUnitCommand : IRequest<IResult<DomainSuccess, DomainError>>
{
    public int Id { get; set; }
}

public class DeleteUnitCommandHandler
    : IRequestHandler<DeleteUnitCommand, IResult<DomainSuccess, DomainError>>
{
    private readonly IRepository<Unit, int> _repository;
    private readonly ILocalizationService _localizer;

    public DeleteUnitCommandHandler(IRepository<Unit, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess, DomainError>> Handle(
        DeleteUnitCommand request, CancellationToken cancellationToken)
    {
        var unit = await _repository.GetFirstAsync(request.Id, cancellationToken);
        if (unit is null)
            return Result.Failure<DomainSuccess, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.UnitNotFound)]));

        await _repository.DeleteAsync(unit);
        await _repository.CommitAsync(cancellationToken);

        return Result.Success<DomainSuccess, DomainError>(
            DomainSuccess.OK(_localizer[nameof(ResponseMessages.UnitDeletedSuccessfully)]));
    }
}
