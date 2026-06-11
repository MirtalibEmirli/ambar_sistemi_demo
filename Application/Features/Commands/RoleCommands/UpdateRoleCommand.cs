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

public class UpdateRoleCommand : IRequest<IResult<DomainSuccess<GetRoleDto>, DomainError>>
{
    public int Id { get; set; }
    public string RoleName { get; set; } = default!;
    public bool IsActive { get; set; } = true;
}

public class UpdateRoleCommandValidator : AbstractValidator<UpdateRoleCommand>
{
    public UpdateRoleCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.RoleName).NotEmpty().MaximumLength(100);
    }
}

public class UpdateRoleCommandHandler
    : IRequestHandler<UpdateRoleCommand, IResult<DomainSuccess<GetRoleDto>, DomainError>>
{
    private readonly IRepository<Role, int> _repository;
    private readonly ILocalizationService _localizer;

    public UpdateRoleCommandHandler(IRepository<Role, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<GetRoleDto>, DomainError>> Handle(
        UpdateRoleCommand request, CancellationToken cancellationToken)
    {
        var role = await _repository.GetFirstAsync(request.Id, cancellationToken);
        if (role is null)
            return Result.Failure<DomainSuccess<GetRoleDto>, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.RoleNotFound)]));

        var name = request.RoleName.Trim();
        var nameTaken = await _repository.GetAll()
            .AnyAsync(r => r.RoleName == name && r.Id != request.Id, cancellationToken);
        if (nameTaken)
            return Result.Failure<DomainSuccess<GetRoleDto>, DomainError>(
                DomainError.Conflict(_localizer[nameof(ResponseMessages.RoleAlreadyExists)]));

        role.RoleName = name;
        role.IsActive = request.IsActive;

        _repository.Update(role);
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
            DomainSuccess<GetRoleDto>.OK(dto,
                _localizer[nameof(ResponseMessages.RoleUpdatedSuccessfully)]));
    }
}
