using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using MediatR;

namespace Application.Features.Commands.StockMovementCommands;

public class DeleteStockMovementCommand : IRequest<IResult<DomainSuccess, DomainError>>
{
    public int Id { get; set; }
}

public class DeleteStockMovementCommandHandler
    : IRequestHandler<DeleteStockMovementCommand, IResult<DomainSuccess, DomainError>>
{
    private readonly IRepository<StockMovement, int> _repository;
    private readonly ILocalizationService _localizer;

    public DeleteStockMovementCommandHandler(IRepository<StockMovement, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess, DomainError>> Handle(
        DeleteStockMovementCommand request, CancellationToken cancellationToken)
    {
        var stockMovement = await _repository.GetFirstAsync(request.Id, cancellationToken);
        if (stockMovement is null)
            return Result.Failure<DomainSuccess, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.StockMovementNotFound)]));

        await _repository.DeleteAsync(stockMovement);
        await _repository.CommitAsync(cancellationToken);

        return Result.Success<DomainSuccess, DomainError>(
            DomainSuccess.OK(_localizer[nameof(ResponseMessages.StockMovementDeletedSuccessfully)]));
    }
}
