using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using MediatR;

namespace Application.Features.Commands.ProductCommands;

public class DeleteProductCommand : IRequest<IResult<DomainSuccess, DomainError>>
{
    public int Id { get; set; }
}

public class DeleteProductCommandHandler
    : IRequestHandler<DeleteProductCommand, IResult<DomainSuccess, DomainError>>
{
    private readonly IRepository<Product, int> _repository;
    private readonly ILocalizationService _localizer;

    public DeleteProductCommandHandler(IRepository<Product, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess, DomainError>> Handle(
        DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _repository.GetFirstAsync(request.Id, cancellationToken);
        if (product is null)
            return Result.Failure<DomainSuccess, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.ProductNotFound)]));

        await _repository.DeleteAsync(product);
        await _repository.CommitAsync(cancellationToken);

        return Result.Success<DomainSuccess, DomainError>(
            DomainSuccess.OK(_localizer[nameof(ResponseMessages.ProductDeletedSuccessfully)]));
    }
}
