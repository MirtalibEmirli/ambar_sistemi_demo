using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using MediatR;

namespace Application.Features.Commands.RoleCommands;

public class DeleteRoleCommand : IRequest<IResult<DomainSuccess, DomainError>>
{
    public int Id { get; set; }
}

public class DeleteRoleCommandHandler
    : IRequestHandler<DeleteRoleCommand, IResult<DomainSuccess, DomainError>>
{
    private readonly IRepository<Role, int> _repository;
    private readonly ILocalizationService _localizer;

    public DeleteRoleCommandHandler(IRepository<Role, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess, DomainError>> Handle(
        DeleteRoleCommand request, CancellationToken cancellationToken)
    {
        var role = await _repository.GetFirstAsync(request.Id, cancellationToken);
        if (role is null)
            return Result.Failure<DomainSuccess, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.RoleNotFound)]));

        await _repository.DeleteAsync(role);
        await _repository.CommitAsync(cancellationToken);

        return Result.Success<DomainSuccess, DomainError>(
            DomainSuccess.OK(_localizer[nameof(ResponseMessages.RoleDeletedSuccessfully)]));
    }
}
