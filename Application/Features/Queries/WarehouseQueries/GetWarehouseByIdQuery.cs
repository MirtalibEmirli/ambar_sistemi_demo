using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using Application.Dtos.WarehouseDtos;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Queries.WarehouseQueries;

public class GetWarehouseByIdQuery : IRequest<IResult<DomainSuccess<GetWarehouseDto>, DomainError>>
{
    public int Id { get; set; }
}

public class GetWarehouseByIdQueryHandler
    : IRequestHandler<GetWarehouseByIdQuery, IResult<DomainSuccess<GetWarehouseDto>, DomainError>>
{
    private readonly IRepository<Warehouse, int> _repository;
    private readonly ILocalizationService _localizer;

    public GetWarehouseByIdQueryHandler(IRepository<Warehouse, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<GetWarehouseDto>, DomainError>> Handle(
        GetWarehouseByIdQuery request, CancellationToken cancellationToken)
    {
        var dto = await _repository.GetAll()
            .AsNoTracking()
            .Where(w => w.Id == request.Id)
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
            .FirstOrDefaultAsync(cancellationToken);

        if (dto is null)
            return Result.Failure<DomainSuccess<GetWarehouseDto>, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.WarehouseNotFound)]));

        return Result.Success<DomainSuccess<GetWarehouseDto>, DomainError>(
            DomainSuccess<GetWarehouseDto>.OK(dto,
                _localizer[nameof(ResponseMessages.WarehouseRetrievedSuccessfully)]));
    }
}
