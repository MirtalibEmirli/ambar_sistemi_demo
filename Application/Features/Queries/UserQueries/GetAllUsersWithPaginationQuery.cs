using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using Application.Common.Pagination;
using Application.Dtos.UserDtos;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Queries.UserQueries;

public class GetAllUsersWithPaginationQuery
    : IRequest<IResult<DomainSuccess<PaginatedList<GetUserDto>>, DomainError>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public bool? IsActive { get; set; }
    public string? SearchQuery { get; set; }
}

public class GetAllUsersWithPaginationQueryHandler
    : IRequestHandler<GetAllUsersWithPaginationQuery, IResult<DomainSuccess<PaginatedList<GetUserDto>>, DomainError>>
{
    private readonly IRepository<User, Guid> _userRepository;
    private readonly ILocalizationService _localizer;

    public GetAllUsersWithPaginationQueryHandler(IRepository<User, Guid> userRepository, ILocalizationService localizer)
    {
        _userRepository = userRepository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<PaginatedList<GetUserDto>>, DomainError>> Handle(
        GetAllUsersWithPaginationQuery request, CancellationToken cancellationToken)
    {
        var query = _userRepository.GetAll().AsNoTracking();

        if (request.IsActive.HasValue)
            query = query.Where(u => u.IsActive == request.IsActive.Value);

        if (!string.IsNullOrWhiteSpace(request.SearchQuery))
        {
            var term = request.SearchQuery.Trim();
            query = query.Where(u => u.Name.Contains(term) || u.Email.Contains(term)
                                     || (u.Surname != null && u.Surname.Contains(term)));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var pageNumber = request.PageNumber < 1 ? 1 : request.PageNumber;
        var pageSize = request.PageSize < 1 ? 10 : request.PageSize;

        var items = await query
            .OrderBy(u => u.Name)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(u => new GetUserDto
            {
                Id = u.Id,
                Name = u.Name,
                Surname = u.Surname,
                Email = u.Email,
                PhoneNumber = u.PhoneNumber,
                IsActive = u.IsActive,
                IsEmailVerified = u.IsEmailVerified,
                Roles = u.UserRoles
                    .Where(ur => ur.IsActive && ur.Role != null && ur.Role.IsActive)
                    .Select(ur => ur.Role!.RoleName)
                    .ToList(),
                CreatedDate = u.CreatedDate
            })
            .ToListAsync(cancellationToken);

        var paginated = new PaginatedList<GetUserDto>(items, totalCount, pageNumber, pageSize);

        return Result.Success<DomainSuccess<PaginatedList<GetUserDto>>, DomainError>(
            DomainSuccess<PaginatedList<GetUserDto>>.OK(paginated,
                _localizer[nameof(ResponseMessages.UsersRetrievedSuccessfully)]));
    }
}
