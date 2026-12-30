using GetAJob.Core.Domain.Common;
using GetAJob.Core.Domain.Items;

namespace GetAJob.Core.Domain.Objects;

public interface IContainer
{
    Inventory Inventory { get; }

    Rect Bounds { get; }
}
