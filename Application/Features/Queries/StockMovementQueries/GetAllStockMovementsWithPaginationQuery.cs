using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using Application.Common.Pagination;
using Application.Dtos.StockMovementDtos;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Queries.StockMovementQueries;

public class GetAllStockMovementsWithPaginationQuery
    : IRequest<IResult<DomainSuccess<PaginatedList<GetStockMovementDto>>, DomainError>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public int? WarehouseId { get; set; }
    public int? ProductId { get; set; }
    public string? SearchQuery { get; set; }
}

public class GetAllStockMovementsWithPaginationQueryHandler
    : IRequestHandler<GetAllStockMovementsWithPaginationQuery, IResult<DomainSuccess<PaginatedList<GetStockMovementDto>>, DomainError>>
{
    private readonly IRepository<StockMovement, int> _repository;
    private readonly ILocalizationService _localizer;

    public GetAllStockMovementsWithPaginationQueryHandler(IRepository<StockMovement, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<PaginatedList<GetStockMovementDto>>, DomainError>> Handle(
        GetAllStockMovementsWithPaginationQuery request, CancellationToken cancellationToken)
    {
        var query = _repository.GetAll().AsNoTracking();

        if (request.WarehouseId.HasValue)
            query = query.Where(s => s.WarehouseId == request.WarehouseId.Value);

        if (request.ProductId.HasValue)
            query = query.Where(s => s.ProductId == request.ProductId.Value);

        if (!string.IsNullOrWhiteSpace(request.SearchQuery))
        {
            var term = request.SearchQuery.Trim();
            query = query.Where(s => s.DocumentNo != null && s.DocumentNo.Contains(term));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        var pageNumber = request.PageNumber < 1 ? 1 : request.PageNumber;
        var pageSize = request.PageSize < 1 ? 10 : request.PageSize;

        var items = await query
            .OrderByDescending(s => s.MovementDate)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(s => new GetStockMovementDto
            {
                Id = s.Id,
                WarehouseId = s.WarehouseId,
                ProductId = s.ProductId,
                SupplierId = s.SupplierId,
                Quantity = s.Quantity,
                MovementType = s.MovementType,
                DocumentNo = s.DocumentNo,
                Note = s.Note,
                MovementDate = s.MovementDate,
                CreatedDate = s.CreatedDate
            })
            .ToListAsync(cancellationToken);

        var paginated = new PaginatedList<GetStockMovementDto>(items, totalCount, pageNumber, pageSize);

        return Result.Success<DomainSuccess<PaginatedList<GetStockMovementDto>>, DomainError>(
            DomainSuccess<PaginatedList<GetStockMovementDto>>.OK(paginated,
                _localizer[nameof(ResponseMessages.StockMovementsRetrievedSuccessfully)]));
    }
}
