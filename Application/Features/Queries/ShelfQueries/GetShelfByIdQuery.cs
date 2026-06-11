using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using Application.Dtos.ShelfDtos;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Queries.ShelfQueries;

public class GetShelfByIdQuery : IRequest<IResult<DomainSuccess<GetShelfDto>, DomainError>>
{
    public int Id { get; set; }
}

public class GetShelfByIdQueryHandler
    : IRequestHandler<GetShelfByIdQuery, IResult<DomainSuccess<GetShelfDto>, DomainError>>
{
    private readonly IRepository<Shelf, int> _repository;
    private readonly ILocalizationService _localizer;

    public GetShelfByIdQueryHandler(IRepository<Shelf, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<GetShelfDto>, DomainError>> Handle(
        GetShelfByIdQuery request, CancellationToken cancellationToken)
    {
        var dto = await _repository.GetAll()
            .AsNoTracking()
            .Where(s => s.Id == request.Id)
            .Select(s => new GetShelfDto
            {
                Id = s.Id,
                RackId = s.RackId,
                Name = s.Name,
                Code = s.Code,
                IsActive = s.IsActive,
                CreatedDate = s.CreatedDate,
                LastModifiedDate = s.LastModifiedDate
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (dto is null)
            return Result.Failure<DomainSuccess<GetShelfDto>, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.ShelfNotFound)]));

        return Result.Success<DomainSuccess<GetShelfDto>, DomainError>(
            DomainSuccess<GetShelfDto>.OK(dto,
                _localizer[nameof(ResponseMessages.ShelfRetrievedSuccessfully)]));
    }
}
