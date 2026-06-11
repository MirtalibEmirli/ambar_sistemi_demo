using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using Application.Dtos.ShelfDtos;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Queries.ShelfQueries;

public class GetAllShelvesQuery : IRequest<IResult<DomainSuccess<List<GetShelfDto>>, DomainError>>
{
    public bool? IsActive { get; set; }
}

public class GetAllShelvesQueryHandler
    : IRequestHandler<GetAllShelvesQuery, IResult<DomainSuccess<List<GetShelfDto>>, DomainError>>
{
    private readonly IRepository<Shelf, int> _repository;
    private readonly ILocalizationService _localizer;

    public GetAllShelvesQueryHandler(IRepository<Shelf, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<List<GetShelfDto>>, DomainError>> Handle(
        GetAllShelvesQuery request, CancellationToken cancellationToken)
    {
        var query = _repository.GetAll().AsNoTracking();

        if (request.IsActive.HasValue)
            query = query.Where(s => s.IsActive == request.IsActive.Value);

        var items = await query
            .OrderByDescending(s => s.Id)
            .Select(s => new GetShelfDto
            {
                Id = s.Id,
                RackId = s.RackId,
                Name = s.Name,
                Code = s.Code,
                IsActive = s.IsActive,
                CreatedDate = s.CreatedDate,
                LastModifiedDate = s.LastModifiedDate
            })
            .ToListAsync(cancellationToken);

        return Result.Success<DomainSuccess<List<GetShelfDto>>, DomainError>(
            DomainSuccess<List<GetShelfDto>>.OK(items,
                _localizer[nameof(ResponseMessages.ShelvesRetrievedSuccessfully)]));
    }
}
