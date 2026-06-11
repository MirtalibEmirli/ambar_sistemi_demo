using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using Application.Dtos.RoleDtos;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Commands.RoleCommands;

public class CreateRoleCommand : IRequest<IResult<DomainSuccess<GetRoleDto>, DomainError>>
{
    public string RoleName { get; set; } = default!;
    public bool IsActive { get; set; } = true;
}

public class CreateRoleCommandValidator : AbstractValidator<CreateRoleCommand>
{
    public CreateRoleCommandValidator()
    {
        RuleFor(x => x.RoleName).NotEmpty().MaximumLength(100);
    }
}

public class CreateRoleCommandHandler
    : IRequestHandler<CreateRoleCommand, IResult<DomainSuccess<GetRoleDto>, DomainError>>
{
    private readonly IRepository<Role, int> _repository;
    private readonly ILocalizationService _localizer;

    public CreateRoleCommandHandler(IRepository<Role, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<GetRoleDto>, DomainError>> Handle(
        CreateRoleCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.RoleName))
            return Result.Failure<DomainSuccess<GetRoleDto>, DomainError>(
                DomainError.BadRequest(_localizer[nameof(ResponseMessages.RoleNameRequired)]));

        var name = request.RoleName.Trim();
        var exists = await _repository.GetAll().AnyAsync(r => r.RoleName == name, cancellationToken);
        if (exists)
            return Result.Failure<DomainSuccess<GetRoleDto>, DomainError>(
                DomainError.Conflict(_localizer[nameof(ResponseMessages.RoleAlreadyExists)]));

        var role = new Role { RoleName = name, IsActive = request.IsActive };

        await _repository.AddAsync(role, cancellationToken);
        await _repository.CommitAsync(cancellationToken);

        var dto = new GetRoleDto
        {
            Id = role.Id,
            RoleName = role.RoleName,
            IsActive = role.IsActive,
            CreatedDate = role.CreatedDate,
            LastModifiedDate = role.LastModifiedDate
        };

        return Result.Success<DomainSuccess<GetRoleDto>, DomainError>(
            DomainSuccess<GetRoleDto>.Created(dto,
                _localizer[nameof(ResponseMessages.RoleCreatedSuccessfully)]));
    }
}
