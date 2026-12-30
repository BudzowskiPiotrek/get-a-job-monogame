namespace GetAJob.Core.Domain;

public interface IContainer
{
    Inventory Inventory { get; }

    Rect Bounds { get; }
}
