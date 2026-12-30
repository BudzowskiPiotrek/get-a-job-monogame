using GetAJob.Core.Domain.Common;
using GetAJob.Core.Domain.Items;

namespace GetAJob.Core.Domain.Objects;

public sealed class Bookshelf : WorldObject, IContainer
{
    public Bookshelf(Vec2 position, float width, float height)
        : base(position, width, height)
    {
    }

    public Inventory Inventory { get; } = new(
        GameSettings.ContainerInventoryColumns,
        GameSettings.ContainerInventoryRows);
}
