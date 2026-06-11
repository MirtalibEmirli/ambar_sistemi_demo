using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using Application.Dtos.UserDtos;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Commands.UserCommands;

public class UpdateUserCommand : IRequest<IResult<DomainSuccess<GetUserDto>, DomainError>>
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public string? Surname { get; set; }
    public string? PhoneNumber { get; set; }
    public bool IsActive { get; set; } = true;
}

public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
{
    public UpdateUserCommandValidator()
    {
        RuleFor(x => x.Id).NotEmpty();
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
    }
}

public class UpdateUserCommandHandler
    : IRequestHandler<UpdateUserCommand, IResult<DomainSuccess<GetUserDto>, DomainError>>
{
    private readonly IRepository<User, Guid> _userRepository;
    private readonly ILocalizationService _localizer;

    public UpdateUserCommandHandler(IRepository<User, Guid> userRepository, ILocalizationService localizer)
    {
        _userRepository = userRepository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<GetUserDto>, DomainError>> Handle(
        UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetFirstAsync(request.Id, cancellationToken);
        if (user is null)
            return Result.Failure<DomainSuccess<GetUserDto>, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.UserNotFound)]));

        user.Name = request.Name.Trim();
        user.Surname = request.Surname?.Trim();
        user.PhoneNumber = request.PhoneNumber?.Trim();
        user.IsActive = request.IsActive;

        _userRepository.Update(user);
        await _userRepository.CommitAsync(cancellationToken);

        var dto = new GetUserDto
        {
            Id = user.Id,
            Name = user.Name,
            Surname = user.Surname,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            IsActive = user.IsActive,
            IsEmailVerified = user.IsEmailVerified,
            CreatedDate = user.CreatedDate
        };

        return Result.Success<DomainSuccess<GetUserDto>, DomainError>(
            DomainSuccess<GetUserDto>.OK(dto,
                _localizer[nameof(ResponseMessages.UserUpdatedSuccessfully)]));
    }
}
