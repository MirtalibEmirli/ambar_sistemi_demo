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

public class UpdateShelfCommand : IRequest<IResult<DomainSuccess<GetShelfDto>, DomainError>>
{
    public int Id { get; set; }
    public int RackId { get; set; }
    public string Name { get; set; } = default!;
    public string Code { get; set; } = default!;
    public bool IsActive { get; set; } = true;
}

public class UpdateShelfCommandValidator : AbstractValidator<UpdateShelfCommand>
{
    public UpdateShelfCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.RackId).GreaterThan(0);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(50);
    }
}

public class UpdateShelfCommandHandler
    : IRequestHandler<UpdateShelfCommand, IResult<DomainSuccess<GetShelfDto>, DomainError>>
{
    private readonly IRepository<Shelf, int> _repository;
    private readonly IRepository<Rack, int> _rackRepository;
    private readonly ILocalizationService _localizer;

    public UpdateShelfCommandHandler(
        IRepository<Shelf, int> repository,
        IRepository<Rack, int> rackRepository,
        ILocalizationService localizer)
    {
        _repository = repository;
        _rackRepository = rackRepository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess<GetShelfDto>, DomainError>> Handle(
        UpdateShelfCommand request, CancellationToken cancellationToken)
    {
        var shelf = await _repository.GetFirstAsync(request.Id, cancellationToken);
        if (shelf is null)
            return Result.Failure<DomainSuccess<GetShelfDto>, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.ShelfNotFound)]));

        var rackExists = await _rackRepository.GetAll()
            .AnyAsync(r => r.Id == request.RackId, cancellationToken);
        if (!rackExists)
            return Result.Failure<DomainSuccess<GetShelfDto>, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.RackNotFound)]));

        var code = request.Code.Trim();
        var codeTaken = await _repository.GetAll()
            .AnyAsync(s => s.RackId == request.RackId && s.Code == code && s.Id != request.Id, cancellationToken);
        if (codeTaken)
            return Result.Failure<DomainSuccess<GetShelfDto>, DomainError>(
                DomainError.Conflict(_localizer[nameof(ResponseMessages.ShelfAlreadyExists)]));

        shelf.RackId = request.RackId;
        shelf.Name = request.Name.Trim();
        shelf.Code = code;
        shelf.IsActive = request.IsActive;

        _repository.Update(shelf);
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
            DomainSuccess<GetShelfDto>.OK(dto,
                _localizer[nameof(ResponseMessages.ShelfUpdatedSuccessfully)]));
    }
}
