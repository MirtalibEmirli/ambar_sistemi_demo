using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using MediatR;

namespace Application.Features.Commands.SupplierCommands;

public class DeleteSupplierCommand : IRequest<IResult<DomainSuccess, DomainError>>
{
    public int Id { get; set; }
}

public class DeleteSupplierCommandHandler
    : IRequestHandler<DeleteSupplierCommand, IResult<DomainSuccess, DomainError>>
{
    private readonly IRepository<Supplier, int> _repository;
    private readonly ILocalizationService _localizer;

    public DeleteSupplierCommandHandler(IRepository<Supplier, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess, DomainError>> Handle(
        DeleteSupplierCommand request, CancellationToken cancellationToken)
    {
        var supplier = await _repository.GetFirstAsync(request.Id, cancellationToken);
        if (supplier is null)
            return Result.Failure<DomainSuccess, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.SupplierNotFound)]));

        await _repository.DeleteAsync(supplier);
        await _repository.CommitAsync(cancellationToken);

        return Result.Success<DomainSuccess, DomainError>(
            DomainSuccess.OK(_localizer[nameof(ResponseMessages.SupplierDeletedSuccessfully)]));
    }
}
