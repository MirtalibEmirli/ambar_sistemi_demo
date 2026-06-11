using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using MediatR;

namespace Application.Features.Commands.StockCommands;

public class DeleteStockCommand : IRequest<IResult<DomainSuccess, DomainError>>
{
    public int Id { get; set; }
}

public class DeleteStockCommandHandler
    : IRequestHandler<DeleteStockCommand, IResult<DomainSuccess, DomainError>>
{
    private readonly IRepository<Stock, int> _repository;
    private readonly ILocalizationService _localizer;

    public DeleteStockCommandHandler(IRepository<Stock, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess, DomainError>> Handle(
        DeleteStockCommand request, CancellationToken cancellationToken)
    {
        var stock = await _repository.GetFirstAsync(request.Id, cancellationToken);
        if (stock is null)
            return Result.Failure<DomainSuccess, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.StockNotFound)]));

        await _repository.DeleteAsync(stock);
        await _repository.CommitAsync(cancellationToken);

        return Result.Success<DomainSuccess, DomainError>(
            DomainSuccess.OK(_localizer[nameof(ResponseMessages.StockDeletedSuccessfully)]));
    }
}
