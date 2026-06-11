using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using MediatR;

namespace Application.Features.Commands.RackCommands;

public class DeleteRackCommand : IRequest<IResult<DomainSuccess, DomainError>>
{
    public int Id { get; set; }
}

public class DeleteRackCommandHandler
    : IRequestHandler<DeleteRackCommand, IResult<DomainSuccess, DomainError>>
{
    private readonly IRepository<Rack, int> _repository;
    private readonly ILocalizationService _localizer;

    public DeleteRackCommandHandler(IRepository<Rack, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess, DomainError>> Handle(
        DeleteRackCommand request, CancellationToken cancellationToken)
    {
        var rack = await _repository.GetFirstAsync(request.Id, cancellationToken);
        if (rack is null)
            return Result.Failure<DomainSuccess, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.RackNotFound)]));

        await _repository.DeleteAsync(rack);
        await _repository.CommitAsync(cancellationToken);

        return Result.Success<DomainSuccess, DomainError>(
            DomainSuccess.OK(_localizer[nameof(ResponseMessages.RackDeletedSuccessfully)]));
    }
}
