namespace Application.Common.Mappings;

/// <summary>
/// Marker interface declaring that a DTO is projected from <typeparamref name="T"/>.
/// Handlers project explicitly with LINQ <c>Select</c> (no runtime mapper dependency),
/// so this interface documents intent and supports future tooling.
/// </summary>
public interface IMapFrom<T>
{
}
