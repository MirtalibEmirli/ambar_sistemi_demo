using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using Application.Dtos.StockMovementDtos;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Queries.StockMovementQueries;

public class GetAllStockMovementsQuery : IRequest<IResult<DomainSuccess<List<GetStockMovementDto>>, DomainError>>
{
    public int? WarehouseId { get; set; }
    public int? ProductId { get; set; }
    public StockMovementType? MovementType { get; set; }
}

public class GetAllStockMovementsQueryHandler
    : IRequestHandler<GetAllStockMovementsQuery, IResult<DomainSuccess<List<GetStockMovementDto>>, DomainError>>
{
    private readonly IRepository<StockMovement, int> _repository;
    private readonly ILocalizationService _localizer;

    public GetAllStockMovementsQueryHandler(IRepository<StockMovement, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<List<GetStockMovementDto>>, DomainError>> Handle(
        GetAllStockMovementsQuery request, CancellationToken cancellationToken)
    {
        var query = _repository.GetAll().AsNoTracking();

        if (request.WarehouseId.HasValue)
            query = query.Where(s => s.WarehouseId == request.WarehouseId.Value);

        if (request.ProductId.HasValue)
            query = query.Where(s => s.ProductId == request.ProductId.Value);

        if (request.MovementType.HasValue)
            query = query.Where(s => s.MovementType == request.MovementType.Value);

        var items = await query
            .OrderByDescending(s => s.MovementDate)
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

        return Result.Success<DomainSuccess<List<GetStockMovementDto>>, DomainError>(
            DomainSuccess<List<GetStockMovementDto>>.OK(items,
                _localizer[nameof(ResponseMessages.StockMovementsRetrievedSuccessfully)]));
    }
}
