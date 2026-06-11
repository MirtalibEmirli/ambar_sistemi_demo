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

public class GetAllRolesQuery : IRequest<IResult<DomainSuccess<List<GetRoleDto>>, DomainError>>
{
    public bool? IsActive { get; set; }
}

public class GetAllRolesQueryHandler
    : IRequestHandler<GetAllRolesQuery, IResult<DomainSuccess<List<GetRoleDto>>, DomainError>>
{
    private readonly IRepository<Role, int> _repository;
    private readonly ILocalizationService _localizer;

    public GetAllRolesQueryHandler(IRepository<Role, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<List<GetRoleDto>>, DomainError>> Handle(
        GetAllRolesQuery request, CancellationToken cancellationToken)
    {
        var query = _repository.GetAll().AsNoTracking();

        if (request.IsActive.HasValue)
            query = query.Where(r => r.IsActive == request.IsActive.Value);

        var items = await query
            .OrderBy(r => r.RoleName)
            .Select(r => new GetRoleDto
            {
                Id = r.Id,
                RoleName = r.RoleName,
                IsActive = r.IsActive,
                CreatedDate = r.CreatedDate,
                LastModifiedDate = r.LastModifiedDate
            })
            .ToListAsync(cancellationToken);

        return Result.Success<DomainSuccess<List<GetRoleDto>>, DomainError>(
            DomainSuccess<List<GetRoleDto>>.OK(items,
                _localizer[nameof(ResponseMessages.RolesRetrievedSuccessfully)]));
    }
}
