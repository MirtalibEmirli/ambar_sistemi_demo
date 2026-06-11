using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using Application.Common.Pagination;
using Application.Dtos.RackDtos;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Queries.RackQueries;

public class GetAllRacksWithPaginationQuery
    : IRequest<IResult<DomainSuccess<PaginatedList<GetRackDto>>, DomainError>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public bool? IsActive { get; set; }
    public string? SearchQuery { get; set; }
}

public class GetAllRacksWithPaginationQueryHandler
    : IRequestHandler<GetAllRacksWithPaginationQuery, IResult<DomainSuccess<PaginatedList<GetRackDto>>, DomainError>>
{
    private readonly IRepository<Rack, int> _repository;
    private readonly ILocalizationService _localizer;

    public GetAllRacksWithPaginationQueryHandler(IRepository<Rack, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<PaginatedList<GetRackDto>>, DomainError>> Handle(
        GetAllRacksWithPaginationQuery request, CancellationToken cancellationToken)
    {
        var query = _repository.GetAll().AsNoTracking();

        if (request.IsActive.HasValue)
            query = query.Where(r => r.IsActive == request.IsActive.Value);

        if (!string.IsNullOrWhiteSpace(request.SearchQuery))
        {
            var term = request.SearchQuery.Trim();
            query = query.Where(r => r.Name.Contains(term) || r.Code.Contains(term));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var pageNumber = request.PageNumber < 1 ? 1 : request.PageNumber;
        var pageSize = request.PageSize < 1 ? 10 : request.PageSize;

        var items = await query
            .OrderByDescending(r => r.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(r => new GetRackDto
            {
                Id = r.Id,
                WarehouseSectionId = r.WarehouseSectionId,
                Name = r.Name,
                Code = r.Code,
                IsActive = r.IsActive,
                CreatedDate = r.CreatedDate,
                LastModifiedDate = r.LastModifiedDate
            })
            .ToListAsync(cancellationToken);

        var paginated = new PaginatedList<GetRackDto>(items, totalCount, pageNumber, pageSize);

        return Result.Success<DomainSuccess<PaginatedList<GetRackDto>>, DomainError>(
            DomainSuccess<PaginatedList<GetRackDto>>.OK(paginated,
                _localizer[nameof(ResponseMessages.RacksRetrievedSuccessfully)]));
    }
}
