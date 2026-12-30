using GetAJob.Core.Abstractions;
using GetAJob.Core.Domain.Common;
using GetAJob.Core.Domain.Items;
using GetAJob.Core.Domain.Objects;
using GetAJob.Core.Domain.World;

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

    [Fact]
    public void BookshelfInventory_IsThreeByThreeWithNineEmptySlots()
    {
        var bookshelf = new Bookshelf(Vec2.Zero, GameSettings.BookshelfWidth, GameSettings.BookshelfHeight);

        Assert.Equal(3, bookshelf.Inventory.Columns);
        Assert.Equal(3, bookshelf.Inventory.Rows);
        Assert.Equal(9, bookshelf.Inventory.SlotCount);
        Assert.All(bookshelf.Inventory.Slots, slot => Assert.Null(slot));
    }

    [Fact]
    public void CounterInventory_IsThreeByThreeWithNineEmptySlots()
    {
        var counter = new Counter(Vec2.Zero, GameSettings.CounterWidth, GameSettings.CounterHeight);

        Assert.Equal(3, counter.Inventory.Columns);
        Assert.Equal(3, counter.Inventory.Rows);
        Assert.Equal(9, counter.Inventory.SlotCount);
        Assert.All(counter.Inventory.Slots, slot => Assert.Null(slot));
    }

    [Fact]
    public void Update_WithContainerKeyNearBookshelf_OpensAndClosesIt()
    {
        var world = new World();
        var bookshelf = world.Bookshelves[0];
        PlacePlayerNear(world, bookshelf);

        world.Update(new InputSnapshot(false, false, false, false, ToggleInventory: true), 0f);

        Assert.Same(bookshelf, world.OpenContainer);
        Assert.True(world.IsInventoryOpen);

        world.Update(new InputSnapshot(false, false, false, false, ToggleInventory: true), 0f);

        Assert.Null(world.OpenContainer);
        Assert.False(world.IsInventoryOpen);
    }

    [Fact]
    public void Update_WithContainerKeyNearCounter_OpensCounterInventory()
    {
        var world = new World();
        PlacePlayerNear(world, world.Counter);

        world.Update(new InputSnapshot(false, false, false, false, ToggleInventory: true), 0f);

        Assert.Same(world.Counter, world.OpenContainer);
        Assert.True(world.IsInventoryOpen);
    }

    [Fact]
    public void Update_WithContainerKeyFarFromContainers_OpensOnlyPlayerInventory()
    {
        var world = new World();

        world.Update(new InputSnapshot(false, false, false, false, ToggleInventory: true), 0f);

        Assert.Null(world.OpenContainer);
        Assert.True(world.IsInventoryOpen);
    }

    [Fact]
    public void Update_WhenPlayerLeavesOpenContainer_ClosesIt()
    {
        var world = new World();
        var bookshelf = world.Bookshelves[0];
        PlacePlayerNear(world, bookshelf);
        world.Update(new InputSnapshot(false, false, false, false, ToggleInventory: true), 0f);
        Assert.NotNull(world.OpenContainer);

        world.Player.Position = new Vec2(80f, 80f);
        world.Update(InputSnapshot.None, 1f / 60f);

        Assert.Null(world.OpenContainer);
        Assert.True(world.IsInventoryOpen);
    }

    private static void PlacePlayerNear(World world, IContainer container)
    {
        var bounds = container.Bounds;
        var x = bounds.X + (bounds.Width / 2f) - (world.Player.Size / 2f);
        var y = bounds.Y + (bounds.Height / 2f) - (world.Player.Size / 2f);
        var maxX = world.Room.Width - world.Player.Size;
        var maxY = world.Room.Height - world.Player.Size;

        world.Player.Position = new Vec2(
            Math.Clamp(x, 0f, maxX),
            Math.Clamp(y, 0f, maxY));
    }
}
