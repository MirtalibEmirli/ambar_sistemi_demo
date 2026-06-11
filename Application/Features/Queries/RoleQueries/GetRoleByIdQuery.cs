using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using Application.Dtos.RoleDtos;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Queries.RoleQueries;

public class GetRoleByIdQuery : IRequest<IResult<DomainSuccess<GetRoleDto>, DomainError>>
{
    public int Id { get; set; }
}

public class GetRoleByIdQueryHandler
    : IRequestHandler<GetRoleByIdQuery, IResult<DomainSuccess<GetRoleDto>, DomainError>>
{
    private readonly IRepository<Role, int> _repository;
    private readonly ILocalizationService _localizer;

    public GetRoleByIdQueryHandler(IRepository<Role, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<GetRoleDto>, DomainError>> Handle(
        GetRoleByIdQuery request, CancellationToken cancellationToken)
    {
        var dto = await _repository.GetAll()
            .AsNoTracking()
            .Where(r => r.Id == request.Id)
            .Select(r => new GetRoleDto
            {
                Id = r.Id,
                RoleName = r.RoleName,
                IsActive = r.IsActive,
                CreatedDate = r.CreatedDate,
                LastModifiedDate = r.LastModifiedDate
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (dto is null)
            return Result.Failure<DomainSuccess<GetRoleDto>, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.RoleNotFound)]));

        return Result.Success<DomainSuccess<GetRoleDto>, DomainError>(
            DomainSuccess<GetRoleDto>.OK(dto,
                _localizer[nameof(ResponseMessages.RoleRetrievedSuccessfully)]));
    }
}
