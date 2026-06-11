using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using Application.Dtos.StockDtos;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Queries.StockQueries;

public class GetAllStocksQuery : IRequest<IResult<DomainSuccess<List<GetStockDto>>, DomainError>>
{
    public int? WarehouseId { get; set; }
    public int? ProductId { get; set; }
}

public class GetAllStocksQueryHandler
    : IRequestHandler<GetAllStocksQuery, IResult<DomainSuccess<List<GetStockDto>>, DomainError>>
{
    private readonly IRepository<Stock, int> _repository;
    private readonly ILocalizationService _localizer;

    public GetAllStocksQueryHandler(IRepository<Stock, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<List<GetStockDto>>, DomainError>> Handle(
        GetAllStocksQuery request, CancellationToken cancellationToken)
    {
        var query = _repository.GetAll().AsNoTracking();

        if (request.WarehouseId.HasValue)
            query = query.Where(s => s.WarehouseId == request.WarehouseId.Value);

        if (request.ProductId.HasValue)
            query = query.Where(s => s.ProductId == request.ProductId.Value);

        var items = await query
            .OrderByDescending(s => s.Id)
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

        return Result.Success<DomainSuccess<List<GetStockDto>>, DomainError>(
            DomainSuccess<List<GetStockDto>>.OK(items,
                _localizer[nameof(ResponseMessages.StocksRetrievedSuccessfully)]));
    }
}
