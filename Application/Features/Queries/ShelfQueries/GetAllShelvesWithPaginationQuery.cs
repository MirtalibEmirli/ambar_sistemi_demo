using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using Application.Common.Pagination;
using Application.Dtos.ShelfDtos;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Queries.ShelfQueries;

public class GetAllShelvesWithPaginationQuery
    : IRequest<IResult<DomainSuccess<PaginatedList<GetShelfDto>>, DomainError>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public bool? IsActive { get; set; }
    public string? SearchQuery { get; set; }
}

public class GetAllShelvesWithPaginationQueryHandler
    : IRequestHandler<GetAllShelvesWithPaginationQuery, IResult<DomainSuccess<PaginatedList<GetShelfDto>>, DomainError>>
{
    private readonly IRepository<Shelf, int> _repository;
    private readonly ILocalizationService _localizer;

    public GetAllShelvesWithPaginationQueryHandler(IRepository<Shelf, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<PaginatedList<GetShelfDto>>, DomainError>> Handle(
        GetAllShelvesWithPaginationQuery request, CancellationToken cancellationToken)
    {
        var query = _repository.GetAll().AsNoTracking();

        if (request.IsActive.HasValue)
            query = query.Where(s => s.IsActive == request.IsActive.Value);

        if (!string.IsNullOrWhiteSpace(request.SearchQuery))
        {
            var term = request.SearchQuery.Trim();
            query = query.Where(s => s.Name.Contains(term) || s.Code.Contains(term));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var pageNumber = request.PageNumber < 1 ? 1 : request.PageNumber;
        var pageSize = request.PageSize < 1 ? 10 : request.PageSize;

        var items = await query
            .OrderByDescending(s => s.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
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

        var paginated = new PaginatedList<GetShelfDto>(items, totalCount, pageNumber, pageSize);

        return Result.Success<DomainSuccess<PaginatedList<GetShelfDto>>, DomainError>(
            DomainSuccess<PaginatedList<GetShelfDto>>.OK(paginated,
                _localizer[nameof(ResponseMessages.ShelvesRetrievedSuccessfully)]));
    }
}
