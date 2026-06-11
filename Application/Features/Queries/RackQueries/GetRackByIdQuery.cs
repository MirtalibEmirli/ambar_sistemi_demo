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

public class GetRackByIdQuery : IRequest<IResult<DomainSuccess<GetRackDto>, DomainError>>
{
    public int Id { get; set; }
}

public class GetRackByIdQueryHandler
    : IRequestHandler<GetRackByIdQuery, IResult<DomainSuccess<GetRackDto>, DomainError>>
{
    private readonly IRepository<Rack, int> _repository;
    private readonly ILocalizationService _localizer;

    public GetRackByIdQueryHandler(IRepository<Rack, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<GetRackDto>, DomainError>> Handle(
        GetRackByIdQuery request, CancellationToken cancellationToken)
    {
        var dto = await _repository.GetAll()
            .AsNoTracking()
            .Where(r => r.Id == request.Id)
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
            .FirstOrDefaultAsync(cancellationToken);

        if (dto is null)
            return Result.Failure<DomainSuccess<GetRackDto>, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.RackNotFound)]));

        return Result.Success<DomainSuccess<GetRackDto>, DomainError>(
            DomainSuccess<GetRackDto>.OK(dto,
                _localizer[nameof(ResponseMessages.RackRetrievedSuccessfully)]));
    }
}
