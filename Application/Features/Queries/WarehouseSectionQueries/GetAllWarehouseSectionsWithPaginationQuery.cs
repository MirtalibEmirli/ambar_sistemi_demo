using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using Application.Common.Pagination;
using Application.Dtos.WarehouseSectionDtos;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Queries.WarehouseSectionQueries;

public class GetAllWarehouseSectionsWithPaginationQuery
    : IRequest<IResult<DomainSuccess<PaginatedList<GetWarehouseSectionDto>>, DomainError>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public bool? IsActive { get; set; }
    public string? SearchQuery { get; set; }
}

public class GetAllWarehouseSectionsWithPaginationQueryHandler
    : IRequestHandler<GetAllWarehouseSectionsWithPaginationQuery, IResult<DomainSuccess<PaginatedList<GetWarehouseSectionDto>>, DomainError>>
{
    private readonly IRepository<WarehouseSection, int> _repository;
    private readonly ILocalizationService _localizer;

    public GetAllWarehouseSectionsWithPaginationQueryHandler(IRepository<WarehouseSection, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<PaginatedList<GetWarehouseSectionDto>>, DomainError>> Handle(
        GetAllWarehouseSectionsWithPaginationQuery request, CancellationToken cancellationToken)
    {
        var query = _repository.GetAll().AsNoTracking();

        if (request.IsActive.HasValue)
            query = query.Where(x => x.IsActive == request.IsActive.Value);

        if (!string.IsNullOrWhiteSpace(request.SearchQuery))
        {
            var term = request.SearchQuery.Trim();
            query = query.Where(x => x.Name.Contains(term) || x.Code.Contains(term));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var pageNumber = request.PageNumber < 1 ? 1 : request.PageNumber;
        var pageSize = request.PageSize < 1 ? 10 : request.PageSize;

        var items = await query
            .OrderByDescending(x => x.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(x => new GetWarehouseSectionDto
            {
                Id = x.Id,
                WarehouseId = x.WarehouseId,
                Name = x.Name,
                Code = x.Code,
                IsActive = x.IsActive,
                CreatedDate = x.CreatedDate,
                LastModifiedDate = x.LastModifiedDate
            })
            .ToListAsync(cancellationToken);

        var paginated = new PaginatedList<GetWarehouseSectionDto>(items, totalCount, pageNumber, pageSize);

        return Result.Success<DomainSuccess<PaginatedList<GetWarehouseSectionDto>>, DomainError>(
            DomainSuccess<PaginatedList<GetWarehouseSectionDto>>.OK(paginated,
                _localizer[nameof(ResponseMessages.WarehouseSectionsRetrievedSuccessfully)]));
    }
}
