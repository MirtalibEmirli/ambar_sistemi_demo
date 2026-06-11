// MediatR also defines a type named `Unit`, which collides with the warehouse
// domain entity Domain.Entities.Unit. We never use MediatR's Unit (handlers always
// return IResult<...>), so alias the simple name `Unit` to the domain entity
// across the whole Application project to remove the ambiguity.
global using Unit = Domain.Entities.Unit;
