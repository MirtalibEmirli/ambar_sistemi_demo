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

public class GetStockByIdQuery : IRequest<IResult<DomainSuccess<GetStockDto>, DomainError>>
{
    public int Id { get; set; }
}

public class GetStockByIdQueryHandler
    : IRequestHandler<GetStockByIdQuery, IResult<DomainSuccess<GetStockDto>, DomainError>>
{
    private readonly IRepository<Stock, int> _repository;
    private readonly ILocalizationService _localizer;

    public GetStockByIdQueryHandler(IRepository<Stock, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<GetStockDto>, DomainError>> Handle(
        GetStockByIdQuery request, CancellationToken cancellationToken)
    {
        var dto = await _repository.GetAll()
            .AsNoTracking()
            .Where(s => s.Id == request.Id)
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
            .FirstOrDefaultAsync(cancellationToken);

        if (dto is null)
            return Result.Failure<DomainSuccess<GetStockDto>, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.StockNotFound)]));

        return Result.Success<DomainSuccess<GetStockDto>, DomainError>(
            DomainSuccess<GetStockDto>.OK(dto,
                _localizer[nameof(ResponseMessages.StockRetrievedSuccessfully)]));
    }
}
