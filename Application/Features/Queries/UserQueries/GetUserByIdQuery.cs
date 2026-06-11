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

public class GetUserByIdQuery : IRequest<IResult<DomainSuccess<GetUserDto>, DomainError>>
{
    public Guid Id { get; set; }
}

public class GetUserByIdQueryHandler
    : IRequestHandler<GetUserByIdQuery, IResult<DomainSuccess<GetUserDto>, DomainError>>
{
    private readonly IRepository<User, Guid> _userRepository;
    private readonly ILocalizationService _localizer;

    public GetUserByIdQueryHandler(IRepository<User, Guid> userRepository, ILocalizationService localizer)
    {
        _userRepository = userRepository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<GetUserDto>, DomainError>> Handle(
        GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var dto = await _userRepository.GetAll()
            .AsNoTracking()
            .Where(u => u.Id == request.Id)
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
            .FirstOrDefaultAsync(cancellationToken);

        if (dto is null)
            return Result.Failure<DomainSuccess<GetUserDto>, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.UserNotFound)]));

        return Result.Success<DomainSuccess<GetUserDto>, DomainError>(
            DomainSuccess<GetUserDto>.OK(dto,
                _localizer[nameof(ResponseMessages.UserRetrievedSuccessfully)]));
    }
}
