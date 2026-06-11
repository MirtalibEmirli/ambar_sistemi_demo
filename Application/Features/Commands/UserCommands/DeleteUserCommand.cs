using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using MediatR;

namespace Application.Features.Commands.UserCommands;

public class DeleteUserCommand : IRequest<IResult<DomainSuccess, DomainError>>
{
    public Guid Id { get; set; }
}

public class DeleteUserCommandHandler
    : IRequestHandler<DeleteUserCommand, IResult<DomainSuccess, DomainError>>
{
    private readonly IRepository<User, Guid> _userRepository;
    private readonly ILocalizationService _localizer;

    public DeleteUserCommandHandler(IRepository<User, Guid> userRepository, ILocalizationService localizer)
    {
        _userRepository = userRepository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess, DomainError>> Handle(
        DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetFirstAsync(request.Id, cancellationToken);
        if (user is null)
            return Result.Failure<DomainSuccess, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.UserNotFound)]));

        await _userRepository.DeleteAsync(user);
        await _userRepository.CommitAsync(cancellationToken);

        return Result.Success<DomainSuccess, DomainError>(
            DomainSuccess.OK(_localizer[nameof(ResponseMessages.UserDeletedSuccessfully)]));
    }
}
