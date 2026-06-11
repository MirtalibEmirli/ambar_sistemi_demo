using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using MediatR;

namespace Application.Features.Commands.ProductCategoryCommands;

public class DeleteProductCategoryCommand : IRequest<IResult<DomainSuccess, DomainError>>
{
    public int Id { get; set; }
}

public class DeleteProductCategoryCommandHandler
    : IRequestHandler<DeleteProductCategoryCommand, IResult<DomainSuccess, DomainError>>
{
    private readonly IRepository<ProductCategory, int> _repository;
    private readonly ILocalizationService _localizer;

    public DeleteProductCategoryCommandHandler(IRepository<ProductCategory, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess, DomainError>> Handle(
        DeleteProductCategoryCommand request, CancellationToken cancellationToken)
    {
        var productCategory = await _repository.GetFirstAsync(request.Id, cancellationToken);
        if (productCategory is null)
            return Result.Failure<DomainSuccess, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.ProductCategoryNotFound)]));

        await _repository.DeleteAsync(productCategory);
        await _repository.CommitAsync(cancellationToken);

        return Result.Success<DomainSuccess, DomainError>(
            DomainSuccess.OK(_localizer[nameof(ResponseMessages.ProductCategoryDeletedSuccessfully)]));
    }
}
