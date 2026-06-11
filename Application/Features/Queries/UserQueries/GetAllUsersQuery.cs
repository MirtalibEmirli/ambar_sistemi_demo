using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using Application.Dtos.UserDtos;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Queries.UserQueries;

public class GetAllUsersQuery : IRequest<IResult<DomainSuccess<List<GetUserDto>>, DomainError>>
{
    public bool? IsActive { get; set; }
}

public class GetAllUsersQueryHandler
    : IRequestHandler<GetAllUsersQuery, IResult<DomainSuccess<List<GetUserDto>>, DomainError>>
{
    private readonly IRepository<User, Guid> _userRepository;
    private readonly ILocalizationService _localizer;

    public GetAllUsersQueryHandler(IRepository<User, Guid> userRepository, ILocalizationService localizer)
    {
        _userRepository = userRepository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<List<GetUserDto>>, DomainError>> Handle(
        GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        var query = _userRepository.GetAll().AsNoTracking();

        if (request.IsActive.HasValue)
            query = query.Where(u => u.IsActive == request.IsActive.Value);

        var items = await query
            .OrderBy(u => u.Name)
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

        return Result.Success<DomainSuccess<List<GetUserDto>>, DomainError>(
            DomainSuccess<List<GetUserDto>>.OK(items,
                _localizer[nameof(ResponseMessages.UsersRetrievedSuccessfully)]));
    }
}
