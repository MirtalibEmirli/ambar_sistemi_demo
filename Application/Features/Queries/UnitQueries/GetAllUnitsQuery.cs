using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using Application.Dtos.UnitDtos;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Queries.UnitQueries;

public class GetAllUnitsQuery : IRequest<IResult<DomainSuccess<List<GetUnitDto>>, DomainError>>
{
    public bool? IsActive { get; set; }
}

public class GetAllUnitsQueryHandler
    : IRequestHandler<GetAllUnitsQuery, IResult<DomainSuccess<List<GetUnitDto>>, DomainError>>
{
    private readonly IRepository<Unit, int> _repository;
    private readonly ILocalizationService _localizer;

    public GetAllUnitsQueryHandler(IRepository<Unit, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<List<GetUnitDto>>, DomainError>> Handle(
        GetAllUnitsQuery request, CancellationToken cancellationToken)
    {
        var query = _repository.GetAll().AsNoTracking();

        if (request.IsActive.HasValue)
            query = query.Where(x => x.IsActive == request.IsActive.Value);

        var items = await query
            .OrderByDescending(x => x.Id)
            .Select(x => new GetUnitDto
            {
                Id = x.Id,
                NameAz = x.NameAz,
                NameEn = x.NameEn,
                NameRu = x.NameRu,
                ShortName = x.ShortName,
                IsActive = x.IsActive,
                CreatedDate = x.CreatedDate,
                LastModifiedDate = x.LastModifiedDate
            })
            .ToListAsync(cancellationToken);

        return Result.Success<DomainSuccess<List<GetUnitDto>>, DomainError>(
            DomainSuccess<List<GetUnitDto>>.OK(items,
                _localizer[nameof(ResponseMessages.UnitsRetrievedSuccessfully)]));
    }
}
