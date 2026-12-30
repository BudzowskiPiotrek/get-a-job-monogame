using GetAJob.Core.Abstractions;
using GetAJob.Core.Domain;

namespace GetAJob.Core.Tests;

public class InventoryTests
{
    [Fact]
    public void PlayerInventory_IsThreeByThreeWithNineEmptySlots()
    {
        var player = new Player(Vec2.Zero, GameSettings.PlayerSize);

        Assert.Equal(3, player.Inventory.Columns);
        Assert.Equal(3, player.Inventory.Rows);
        Assert.Equal(9, player.Inventory.SlotCount);
        Assert.All(player.Inventory.Slots, slot => Assert.Null(slot));
    }

    [Fact]
    public void TryAdd_FillsSlotsAndFailsWhenFull()
    {
        var inventory = new Inventory(3, 3);

        for (var i = 0; i < 9; i++)
        {
            Assert.True(inventory.TryAdd(new Item($"item-{i}", $"Item {i}")));
        }

        Assert.False(inventory.TryAdd(new Item("extra", "Extra")));
        Assert.Equal(9, inventory.SlotCount);
    }

    [Fact]
    public void RemoveAt_EmptiesSlotAndAllowsAddingAgain()
    {
        var inventory = new Inventory(3, 3);
        for (var i = 0; i < 9; i++)
        {
            inventory.TryAdd(new Item($"item-{i}", $"Item {i}"));
        }

        var removed = inventory.RemoveAt(4);

        Assert.NotNull(removed);
        Assert.Null(inventory.GetSlot(4));
        Assert.True(inventory.TryAdd(new Item("replacement", "Replacement")));
        Assert.NotNull(inventory.GetSlot(4));
    }

    [Fact]
    public void Update_TogglesInventoryOpenState()
    {
        var world = new World();

        Assert.False(world.IsInventoryOpen);

        world.Update(new InputSnapshot(false, false, false, false, ToggleInventory: true), 0f);
        Assert.True(world.IsInventoryOpen);

        world.Update(InputSnapshot.None, 0f);
        Assert.True(world.IsInventoryOpen);

        world.Update(new InputSnapshot(false, false, false, false, ToggleInventory: true), 0f);
        Assert.False(world.IsInventoryOpen);
    }
}
