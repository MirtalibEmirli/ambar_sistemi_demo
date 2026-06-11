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

public class CreateUserCommand : IRequest<IResult<DomainSuccess<GetUserDto>, DomainError>>
{
    public string Name { get; set; } = default!;
    public string? Surname { get; set; }
    public string Email { get; set; } = default!;
    public string? PhoneNumber { get; set; }
    public string Password { get; set; } = default!;
    public bool IsActive { get; set; } = true;
    public List<int> RoleIds { get; set; } = new();
}

public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.Password).NotEmpty().MinimumLength(6).MaximumLength(100);
    }
}

public class CreateUserCommandHandler
    : IRequestHandler<CreateUserCommand, IResult<DomainSuccess<GetUserDto>, DomainError>>
{
    private readonly IRepository<User, Guid> _userRepository;
    private readonly IRepository<Role, int> _roleRepository;
    private readonly ILocalizationService _localizer;

    public CreateUserCommandHandler(
        IRepository<User, Guid> userRepository,
        IRepository<Role, int> roleRepository,
        ILocalizationService localizer)
    {
        _userRepository = userRepository;
        _roleRepository = roleRepository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<GetUserDto>, DomainError>> Handle(
        CreateUserCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var emailTaken = await _userRepository.GetAll()
            .AnyAsync(u => u.Email.ToLower() == email, cancellationToken);
        if (emailTaken)
            return Result.Failure<DomainSuccess<GetUserDto>, DomainError>(
                DomainError.Conflict(_localizer[nameof(ResponseMessages.EmailAlreadyExists)]));

        var validRoleIds = new List<int>();
        if (request.RoleIds.Count > 0)
        {
            validRoleIds = await _roleRepository.GetAll()
                .Where(r => request.RoleIds.Contains(r.Id))
                .Select(r => r.Id)
                .ToListAsync(cancellationToken);
        }

        var user = new User
        {
            Name = request.Name.Trim(),
            Surname = request.Surname?.Trim(),
            Email = email,
            PhoneNumber = request.PhoneNumber?.Trim(),
            Password = Utilities.HashPassword(request.Password),
            IsActive = request.IsActive,
            IsEmailVerified = true,
            UserRoles = validRoleIds.Select(roleId => new UserRole { RoleId = roleId, IsActive = true }).ToList()
        };

        await _userRepository.AddAsync(user, cancellationToken);
        await _userRepository.CommitAsync(cancellationToken);

        var roleNames = await _roleRepository.GetAll()
            .Where(r => validRoleIds.Contains(r.Id))
            .Select(r => r.RoleName)
            .ToListAsync(cancellationToken);

        var dto = new GetUserDto
        {
            Id = user.Id,
            Name = user.Name,
            Surname = user.Surname,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            IsActive = user.IsActive,
            IsEmailVerified = user.IsEmailVerified,
            Roles = roleNames,
            CreatedDate = user.CreatedDate
        };

        return Result.Success<DomainSuccess<GetUserDto>, DomainError>(
            DomainSuccess<GetUserDto>.Created(dto,
                _localizer[nameof(ResponseMessages.UserCreatedSuccessfully)]));
    }
}
