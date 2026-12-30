namespace GetAJob.Core.Domain.Items;

public sealed class Inventory
{
    private readonly Item?[] _slots;

    public Inventory(int columns, int rows)
    {
        if (columns <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(columns), "Inventory columns must be positive.");
        }

        if (rows <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(rows), "Inventory rows must be positive.");
        }

        Columns = columns;
        Rows = rows;
        _slots = new Item?[columns * rows];
    }

    public int Columns { get; }

    public int Rows { get; }

    public int SlotCount => _slots.Length;

    public IReadOnlyList<Item?> Slots => _slots;

    public Item? GetSlot(int index)
    {
        ValidateIndex(index);
        return _slots[index];
    }

    public bool TryAdd(Item item)
    {
        ArgumentNullException.ThrowIfNull(item);

        for (var i = 0; i < _slots.Length; i++)
        {
            if (_slots[i] is null)
            {
                _slots[i] = item;
                return true;
            }
        }

        return false;
    }

    public bool TryAddAt(int index, Item item)
    {
        ArgumentNullException.ThrowIfNull(item);
        ValidateIndex(index);

        if (_slots[index] is not null)
        {
            return false;
        }

        _slots[index] = item;
        return true;
    }

    public Item? RemoveAt(int index)
    {
        ValidateIndex(index);
        var item = _slots[index];
        _slots[index] = null;
        return item;
    }

    public bool Remove(Item item)
    {
        ArgumentNullException.ThrowIfNull(item);

        for (var i = 0; i < _slots.Length; i++)
        {
            if (Equals(_slots[i], item))
            {
                _slots[i] = null;
                return true;
            }
        }

        return false;
    }

    private void ValidateIndex(int index)
    {
        if (index < 0 || index >= _slots.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(index), "Inventory slot index is out of range.");
        }
    }
}
