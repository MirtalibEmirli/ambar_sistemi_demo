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

public class GetAllWarehousesQuery : IRequest<IResult<DomainSuccess<List<GetWarehouseDto>>, DomainError>>
{
    public bool? IsActive { get; set; }
}

public class GetAllWarehousesQueryHandler
    : IRequestHandler<GetAllWarehousesQuery, IResult<DomainSuccess<List<GetWarehouseDto>>, DomainError>>
{
    private readonly IRepository<Warehouse, int> _repository;
    private readonly ILocalizationService _localizer;

    public GetAllWarehousesQueryHandler(IRepository<Warehouse, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<List<GetWarehouseDto>>, DomainError>> Handle(
        GetAllWarehousesQuery request, CancellationToken cancellationToken)
    {
        var query = _repository.GetAll().AsNoTracking();

        if (request.IsActive.HasValue)
            query = query.Where(w => w.IsActive == request.IsActive.Value);

        var items = await query
            .OrderByDescending(w => w.Id)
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

        return Result.Success<DomainSuccess<List<GetWarehouseDto>>, DomainError>(
            DomainSuccess<List<GetWarehouseDto>>.OK(items,
                _localizer[nameof(ResponseMessages.WarehousesRetrievedSuccessfully)]));
    }
}
