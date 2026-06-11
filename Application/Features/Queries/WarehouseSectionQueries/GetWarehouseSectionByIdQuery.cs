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

public class GetWarehouseSectionByIdQuery : IRequest<IResult<DomainSuccess<GetWarehouseSectionDto>, DomainError>>
{
    public int Id { get; set; }
}

public class GetWarehouseSectionByIdQueryHandler
    : IRequestHandler<GetWarehouseSectionByIdQuery, IResult<DomainSuccess<GetWarehouseSectionDto>, DomainError>>
{
    private readonly IRepository<WarehouseSection, int> _repository;
    private readonly ILocalizationService _localizer;

    public GetWarehouseSectionByIdQueryHandler(IRepository<WarehouseSection, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<GetWarehouseSectionDto>, DomainError>> Handle(
        GetWarehouseSectionByIdQuery request, CancellationToken cancellationToken)
    {
        var dto = await _repository.GetAll()
            .AsNoTracking()
            .Where(x => x.Id == request.Id)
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
            .FirstOrDefaultAsync(cancellationToken);

        if (dto is null)
            return Result.Failure<DomainSuccess<GetWarehouseSectionDto>, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.WarehouseSectionNotFound)]));

        return Result.Success<DomainSuccess<GetWarehouseSectionDto>, DomainError>(
            DomainSuccess<GetWarehouseSectionDto>.OK(dto,
                _localizer[nameof(ResponseMessages.WarehouseSectionRetrievedSuccessfully)]));
    }
}
