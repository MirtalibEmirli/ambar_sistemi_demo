using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using Application.Common.Pagination;
using Application.Dtos.WarehouseDtos;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Queries.WarehouseQueries;

public class GetAllWarehousesWithPaginationQuery
    : IRequest<IResult<DomainSuccess<PaginatedList<GetWarehouseDto>>, DomainError>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public bool? IsActive { get; set; }
    public string? SearchQuery { get; set; }
}

public class GetAllWarehousesWithPaginationQueryHandler
    : IRequestHandler<GetAllWarehousesWithPaginationQuery, IResult<DomainSuccess<PaginatedList<GetWarehouseDto>>, DomainError>>
{
    private readonly IRepository<Warehouse, int> _repository;
    private readonly ILocalizationService _localizer;

    public GetAllWarehousesWithPaginationQueryHandler(IRepository<Warehouse, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<PaginatedList<GetWarehouseDto>>, DomainError>> Handle(
        GetAllWarehousesWithPaginationQuery request, CancellationToken cancellationToken)
    {
        var query = _repository.GetAll().AsNoTracking();

        if (request.IsActive.HasValue)
            query = query.Where(w => w.IsActive == request.IsActive.Value);

        if (!string.IsNullOrWhiteSpace(request.SearchQuery))
        {
            var term = request.SearchQuery.Trim();
            query = query.Where(w => w.Name.Contains(term) || w.Code.Contains(term));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var pageNumber = request.PageNumber < 1 ? 1 : request.PageNumber;
        var pageSize = request.PageSize < 1 ? 10 : request.PageSize;

        var items = await query
            .OrderByDescending(w => w.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(w => new GetWarehouseDto
            {
                Id = w.Id,
                Name = w.Name,
                Code = w.Code,
                Address = w.Address,
                IsActive = w.IsActive,
                CreatedDate = w.CreatedDate,
                LastModifiedDate = w.LastModifiedDate
            })
            .ToListAsync(cancellationToken);

        var paginated = new PaginatedList<GetWarehouseDto>(items, totalCount, pageNumber, pageSize);

        return Result.Success<DomainSuccess<PaginatedList<GetWarehouseDto>>, DomainError>(
            DomainSuccess<PaginatedList<GetWarehouseDto>>.OK(paginated,
                _localizer[nameof(ResponseMessages.WarehousesRetrievedSuccessfully)]));
    }
}
