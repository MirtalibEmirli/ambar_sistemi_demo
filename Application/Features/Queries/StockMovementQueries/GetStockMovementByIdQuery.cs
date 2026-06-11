using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using Application.Dtos.StockMovementDtos;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Queries.StockMovementQueries;

public class GetStockMovementByIdQuery : IRequest<IResult<DomainSuccess<GetStockMovementDto>, DomainError>>
{
    public int Id { get; set; }
}

public class GetStockMovementByIdQueryHandler
    : IRequestHandler<GetStockMovementByIdQuery, IResult<DomainSuccess<GetStockMovementDto>, DomainError>>
{
    private readonly IRepository<StockMovement, int> _repository;
    private readonly ILocalizationService _localizer;

    public GetStockMovementByIdQueryHandler(IRepository<StockMovement, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<GetStockMovementDto>, DomainError>> Handle(
        GetStockMovementByIdQuery request, CancellationToken cancellationToken)
    {
        var dto = await _repository.GetAll()
            .AsNoTracking()
            .Where(s => s.Id == request.Id)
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
            .FirstOrDefaultAsync(cancellationToken);

        if (dto is null)
            return Result.Failure<DomainSuccess<GetStockMovementDto>, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.StockMovementNotFound)]));

        return Result.Success<DomainSuccess<GetStockMovementDto>, DomainError>(
            DomainSuccess<GetStockMovementDto>.OK(dto,
                _localizer[nameof(ResponseMessages.StockMovementRetrievedSuccessfully)]));
    }
}
