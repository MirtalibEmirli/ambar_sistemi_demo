using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using Application.Common.Pagination;
using Application.Dtos.StockDtos;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Queries.StockQueries;

public class GetAllStocksWithPaginationQuery
    : IRequest<IResult<DomainSuccess<PaginatedList<GetStockDto>>, DomainError>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public int? WarehouseId { get; set; }
    public int? ProductId { get; set; }
}

public class GetAllStocksWithPaginationQueryHandler
    : IRequestHandler<GetAllStocksWithPaginationQuery, IResult<DomainSuccess<PaginatedList<GetStockDto>>, DomainError>>
{
    private readonly IRepository<Stock, int> _repository;
    private readonly ILocalizationService _localizer;

    public GetAllStocksWithPaginationQueryHandler(IRepository<Stock, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<PaginatedList<GetStockDto>>, DomainError>> Handle(
        GetAllStocksWithPaginationQuery request, CancellationToken cancellationToken)
    {
        var query = _repository.GetAll().AsNoTracking();

        if (request.WarehouseId.HasValue)
            query = query.Where(s => s.WarehouseId == request.WarehouseId.Value);

        if (request.ProductId.HasValue)
            query = query.Where(s => s.ProductId == request.ProductId.Value);

        var totalCount = await query.CountAsync(cancellationToken);

        var pageNumber = request.PageNumber < 1 ? 1 : request.PageNumber;
        var pageSize = request.PageSize < 1 ? 10 : request.PageSize;

        var items = await query
            .OrderByDescending(s => s.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(s => new GetStockDto
            {
                Id = s.Id,
                WarehouseId = s.WarehouseId,
                ProductId = s.ProductId,
                Quantity = s.Quantity,
                MinimumQuantity = s.MinimumQuantity,
                MaximumQuantity = s.MaximumQuantity,
                CreatedDate = s.CreatedDate,
                LastModifiedDate = s.LastModifiedDate
            })
            .ToListAsync(cancellationToken);

        var paginated = new PaginatedList<GetStockDto>(items, totalCount, pageNumber, pageSize);

        return Result.Success<DomainSuccess<PaginatedList<GetStockDto>>, DomainError>(
            DomainSuccess<PaginatedList<GetStockDto>>.OK(paginated,
                _localizer[nameof(ResponseMessages.StocksRetrievedSuccessfully)]));
    }
}
