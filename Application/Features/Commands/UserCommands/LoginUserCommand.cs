using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using Application.Dtos.UserDtos;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Common.Utility;
using Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Commands.UserCommands;

public class LoginUserCommand : IRequest<IResult<DomainSuccess<AccessTokenDto>, DomainError>>
{
    public string Email { get; set; } = default!;
    public string Password { get; set; } = default!;
}

public class LoginUserCommandValidator : AbstractValidator<LoginUserCommand>
{
    public LoginUserCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty();
    }
}

public class LoginUserCommandHandler
    : IRequestHandler<LoginUserCommand, IResult<DomainSuccess<AccessTokenDto>, DomainError>>
{
    private readonly IRepository<User, Guid> _userRepository;
    private readonly IJwtTokenService _jwtTokenService;
    private readonly ILocalizationService _localizer;

    public LoginUserCommandHandler(
        IRepository<User, Guid> userRepository,
        IJwtTokenService jwtTokenService,
        ILocalizationService localizer)
    {
        _userRepository = userRepository;
        _jwtTokenService = jwtTokenService;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<AccessTokenDto>, DomainError>> Handle(
        LoginUserCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var user = await _userRepository.GetAll()
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Email.ToLower() == email, cancellationToken);

        if (user is null || !Utilities.VerifyPassword(request.Password, user.Password))
            return Result.Failure<DomainSuccess<AccessTokenDto>, DomainError>(
                DomainError.Unauthorized(_localizer[nameof(ResponseMessages.InvalidCredentials)]));

        if (!user.IsActive)
            return Result.Failure<DomainSuccess<AccessTokenDto>, DomainError>(
                DomainError.Forbidden(_localizer[nameof(ResponseMessages.UserIsInactive)]));

        if (!user.IsEmailVerified)
            return Result.Failure<DomainSuccess<AccessTokenDto>, DomainError>(
                DomainError.Forbidden(_localizer[nameof(ResponseMessages.EmailNotVerified)]));

        var roles = user.UserRoles
            .Where(ur => ur.IsActive && ur.Role != null && ur.Role.IsActive)
            .Select(ur => ur.Role!.RoleName)
            .ToList();

        var token = _jwtTokenService.GenerateToken(user, roles);

        var dto = new AccessTokenDto
        {
            Token = token.Token,
            Expiration = token.Expiration,
            RefreshToken = token.RefreshToken,
            RefreshTokenExpiration = token.RefreshTokenExpiration,
            UserId = user.Id,
            Email = user.Email,
            Roles = roles
        };

        return Result.Success<DomainSuccess<AccessTokenDto>, DomainError>(
            DomainSuccess<AccessTokenDto>.OK(dto,
                _localizer[nameof(ResponseMessages.LoginSuccessful)]));
    }
}
