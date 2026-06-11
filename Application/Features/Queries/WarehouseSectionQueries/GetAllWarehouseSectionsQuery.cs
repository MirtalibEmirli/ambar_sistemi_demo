using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using Application.Dtos.WarehouseSectionDtos;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Queries.WarehouseSectionQueries;

public class GetAllWarehouseSectionsQuery : IRequest<IResult<DomainSuccess<List<GetWarehouseSectionDto>>, DomainError>>
{
    public bool? IsActive { get; set; }
}

public class GetAllWarehouseSectionsQueryHandler
    : IRequestHandler<GetAllWarehouseSectionsQuery, IResult<DomainSuccess<List<GetWarehouseSectionDto>>, DomainError>>
{
    private readonly IRepository<WarehouseSection, int> _repository;
    private readonly ILocalizationService _localizer;

    public GetAllWarehouseSectionsQueryHandler(IRepository<WarehouseSection, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<List<GetWarehouseSectionDto>>, DomainError>> Handle(
        GetAllWarehouseSectionsQuery request, CancellationToken cancellationToken)
    {
        var query = _repository.GetAll().AsNoTracking();

        if (request.IsActive.HasValue)
            query = query.Where(x => x.IsActive == request.IsActive.Value);

        var items = await query
            .OrderByDescending(x => x.Id)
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

        return Result.Success<DomainSuccess<List<GetWarehouseSectionDto>>, DomainError>(
            DomainSuccess<List<GetWarehouseSectionDto>>.OK(items,
                _localizer[nameof(ResponseMessages.WarehouseSectionsRetrievedSuccessfully)]));
    }
}
