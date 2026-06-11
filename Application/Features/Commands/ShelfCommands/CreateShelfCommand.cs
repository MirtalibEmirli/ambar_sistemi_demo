using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using Application.Dtos.ShelfDtos;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using FluentValidation;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Features.Commands.ShelfCommands;

public class CreateShelfCommand : IRequest<IResult<DomainSuccess<GetShelfDto>, DomainError>>
{
    public int RackId { get; set; }
    public string Name { get; set; } = default!;
    public string Code { get; set; } = default!;
    public bool IsActive { get; set; } = true;
}

public class CreateShelfCommandValidator : AbstractValidator<CreateShelfCommand>
{
    public CreateShelfCommandValidator()
    {
        RuleFor(x => x.RackId).GreaterThan(0);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
    }
}

public class CreateShelfCommandHandler
    : IRequestHandler<CreateShelfCommand, IResult<DomainSuccess<GetShelfDto>, DomainError>>
{
    private readonly IRepository<Shelf, int> _repository;
    private readonly IRepository<Rack, int> _rackRepository;
    private readonly ILocalizationService _localizer;

    public CreateShelfCommandHandler(
        IRepository<Shelf, int> repository,
        IRepository<Rack, int> rackRepository,
        ILocalizationService localizer)
    {
        _repository = repository;
        _rackRepository = rackRepository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<GetShelfDto>, DomainError>> Handle(
        CreateShelfCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return Result.Failure<DomainSuccess<GetShelfDto>, DomainError>(
                DomainError.BadRequest(_localizer[nameof(ResponseMessages.ShelfNameRequired)]));

        if (string.IsNullOrWhiteSpace(request.Code))
            return Result.Failure<DomainSuccess<GetShelfDto>, DomainError>(
                DomainError.BadRequest(_localizer[nameof(ResponseMessages.ShelfCodeRequired)]));

        var rackExists = await _rackRepository.GetAll()
            .AnyAsync(r => r.Id == request.RackId, cancellationToken);
        if (!rackExists)
            return Result.Failure<DomainSuccess<GetShelfDto>, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.RackNotFound)]));

        var code = request.Code.Trim();
        var exists = await _repository.GetAll()
            .AnyAsync(s => s.RackId == request.RackId && s.Code == code, cancellationToken);
        if (exists)
            return Result.Failure<DomainSuccess<GetShelfDto>, DomainError>(
                DomainError.Conflict(_localizer[nameof(ResponseMessages.ShelfAlreadyExists)]));

        var shelf = new Shelf
        {
            RackId = request.RackId,
            Name = request.Name.Trim(),
            Code = code,
            IsActive = request.IsActive
        };

        await _repository.AddAsync(shelf, cancellationToken);
        await _repository.CommitAsync(cancellationToken);

        var dto = new GetShelfDto
        {
            Id = shelf.Id,
            RackId = shelf.RackId,
            Name = shelf.Name,
            Code = shelf.Code,
            IsActive = shelf.IsActive,
            CreatedDate = shelf.CreatedDate,
            LastModifiedDate = shelf.LastModifiedDate
        };

        return Result.Success<DomainSuccess<GetShelfDto>, DomainError>(
            DomainSuccess<GetShelfDto>.Created(dto,
                _localizer[nameof(ResponseMessages.ShelfCreatedSuccessfully)]));
    }
}
