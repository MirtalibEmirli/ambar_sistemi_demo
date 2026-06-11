using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using Application.Dtos.RackDtos;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Queries.RackQueries;

public class GetAllRacksQuery : IRequest<IResult<DomainSuccess<List<GetRackDto>>, DomainError>>
{
    public bool? IsActive { get; set; }
}

public class GetAllRacksQueryHandler
    : IRequestHandler<GetAllRacksQuery, IResult<DomainSuccess<List<GetRackDto>>, DomainError>>
{
    private readonly IRepository<Rack, int> _repository;
    private readonly ILocalizationService _localizer;

    public GetAllRacksQueryHandler(IRepository<Rack, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<List<GetRackDto>>, DomainError>> Handle(
        GetAllRacksQuery request, CancellationToken cancellationToken)
    {
        var query = _repository.GetAll().AsNoTracking();

        if (request.IsActive.HasValue)
            query = query.Where(r => r.IsActive == request.IsActive.Value);

        var items = await query
            .OrderByDescending(r => r.Id)
            .Select(r => new GetRackDto
            {
                Id = r.Id,
                WarehouseSectionId = r.WarehouseSectionId,
                Name = r.Name,
                Code = r.Code,
                IsActive = r.IsActive,
                CreatedDate = r.CreatedDate,
                LastModifiedDate = r.LastModifiedDate
            })
            .ToListAsync(cancellationToken);

        return Result.Success<DomainSuccess<List<GetRackDto>>, DomainError>(
            DomainSuccess<List<GetRackDto>>.OK(items,
                _localizer[nameof(ResponseMessages.RacksRetrievedSuccessfully)]));
    }
}
