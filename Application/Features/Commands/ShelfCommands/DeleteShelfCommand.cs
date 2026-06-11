using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using MediatR;

namespace Application.Features.Commands.ShelfCommands;

public class DeleteShelfCommand : IRequest<IResult<DomainSuccess, DomainError>>
{
    public int Id { get; set; }
}

public class DeleteShelfCommandHandler
    : IRequestHandler<DeleteShelfCommand, IResult<DomainSuccess, DomainError>>
{
    private readonly IRepository<Shelf, int> _repository;
    private readonly ILocalizationService _localizer;

    public DeleteShelfCommandHandler(IRepository<Shelf, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess, DomainError>> Handle(
        DeleteShelfCommand request, CancellationToken cancellationToken)
    {
        var shelf = await _repository.GetFirstAsync(request.Id, cancellationToken);
        if (shelf is null)
            return Result.Failure<DomainSuccess, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.ShelfNotFound)]));

        await _repository.DeleteAsync(shelf);
        await _repository.CommitAsync(cancellationToken);

        return Result.Success<DomainSuccess, DomainError>(
            DomainSuccess.OK(_localizer[nameof(ResponseMessages.ShelfDeletedSuccessfully)]));
    }
}
