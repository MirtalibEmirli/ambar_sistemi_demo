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

public class GetUnitByIdQuery : IRequest<IResult<DomainSuccess<GetUnitDto>, DomainError>>
{
    public int Id { get; set; }
}

public class GetUnitByIdQueryHandler
    : IRequestHandler<GetUnitByIdQuery, IResult<DomainSuccess<GetUnitDto>, DomainError>>
{
    private readonly IRepository<Unit, int> _repository;
    private readonly ILocalizationService _localizer;

    public GetUnitByIdQueryHandler(IRepository<Unit, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<GetUnitDto>, DomainError>> Handle(
        GetUnitByIdQuery request, CancellationToken cancellationToken)
    {
        var dto = await _repository.GetAll()
            .AsNoTracking()
            .Where(x => x.Id == request.Id)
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
            .FirstOrDefaultAsync(cancellationToken);

        if (dto is null)
            return Result.Failure<DomainSuccess<GetUnitDto>, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.UnitNotFound)]));

        return Result.Success<DomainSuccess<GetUnitDto>, DomainError>(
            DomainSuccess<GetUnitDto>.OK(dto,
                _localizer[nameof(ResponseMessages.UnitRetrievedSuccessfully)]));
    }
}
