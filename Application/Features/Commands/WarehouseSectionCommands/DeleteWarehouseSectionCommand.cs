using Application.Common.Constants;
using Application.Common.Interfaces.Repos;
using Application.Common.Interfaces.Services;
using CSharpFunctionalExtensions;
using Domain.Common.Entities;
using Domain.Entities;
using MediatR;

namespace Application.Features.Commands.WarehouseSectionCommands;

public class DeleteWarehouseSectionCommand : IRequest<IResult<DomainSuccess, DomainError>>
{
    public int Id { get; set; }
}

public class DeleteWarehouseSectionCommandHandler
    : IRequestHandler<DeleteWarehouseSectionCommand, IResult<DomainSuccess, DomainError>>
{
    private readonly IRepository<WarehouseSection, int> _repository;
    private readonly ILocalizationService _localizer;

    public DeleteWarehouseSectionCommandHandler(IRepository<WarehouseSection, int> repository, ILocalizationService localizer)
    {
        _repository = repository;
        _localizer = localizer;
    }

    public async Task<IResult<DomainSuccess, DomainError>> Handle(
        DeleteWarehouseSectionCommand request, CancellationToken cancellationToken)
    {
        var warehouseSection = await _repository.GetFirstAsync(request.Id, cancellationToken);
        if (warehouseSection is null)
            return Result.Failure<DomainSuccess, DomainError>(
                DomainError.NotFound(_localizer[nameof(ResponseMessages.WarehouseSectionNotFound)]));

        await _repository.DeleteAsync(warehouseSection);
        await _repository.CommitAsync(cancellationToken);

        return Result.Success<DomainSuccess, DomainError>(
            DomainSuccess.OK(_localizer[nameof(ResponseMessages.WarehouseSectionDeletedSuccessfully)]));
    }
}
