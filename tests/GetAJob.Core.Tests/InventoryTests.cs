using GetAJob.Core.Abstractions;
using GetAJob.Core.Domain.Common;
using GetAJob.Core.Domain.Items;
using GetAJob.Core.Domain.Objects;
using GetAJob.Core.Domain.World;
using GetAJob.Core.Systems;

namespace GetAJob.Core.Tests;

public class InventoryTests
{
    [Fact]
    public void PlayerInventory_MatchesConfiguredSizeWithEmptySlots()
    {
        var player = new Player(Vec2.Zero, GameSettings.PlayerSize);
        var expectedSlots = GameSettings.InventoryColumns * GameSettings.InventoryRows;

        Assert.Equal(GameSettings.InventoryColumns, player.Inventory.Columns);
        Assert.Equal(GameSettings.InventoryRows, player.Inventory.Rows);
        Assert.Equal(expectedSlots, player.Inventory.SlotCount);
        Assert.All(player.Inventory.Slots, slot => Assert.Null(slot));
    }

    [Fact]
    public void TryAdd_FillsSlotsAndFailsWhenFull()
    {
        var inventory = new Inventory(
            GameSettings.InventoryColumns,
            GameSettings.InventoryRows);

        for (var i = 0; i < inventory.SlotCount; i++)
        {
            Assert.True(inventory.TryAdd(new Item($"item-{i}", $"Item {i}")));
        }

        Assert.False(inventory.TryAdd(new Item("extra", "Extra")));
    }

    [Fact]
    public void RemoveAt_EmptiesSlotAndAllowsAddingAgain()
    {
        var inventory = new Inventory(
            GameSettings.InventoryColumns,
            GameSettings.InventoryRows);
        var slotIndex = inventory.SlotCount / 2;

        for (var i = 0; i < inventory.SlotCount; i++)
        {
            inventory.TryAdd(new Item($"item-{i}", $"Item {i}"));
        }

        var removed = inventory.RemoveAt(slotIndex);

        Assert.NotNull(removed);
        Assert.Null(inventory.GetSlot(slotIndex));
        Assert.True(inventory.TryAdd(new Item("replacement", "Replacement")));
        Assert.NotNull(inventory.GetSlot(slotIndex));
    }

    [Fact]
    public void Update_TogglesInventoryOpenState()
    {
        var world = new World();
        PlacePlayerFarFromContainers(world);

        Assert.False(world.IsInventoryOpen);

        world.Update(new InputSnapshot(false, false, false, false, ToggleInventory: true), 0f);
        Assert.True(world.IsInventoryOpen);

        world.Update(InputSnapshot.None, 0f);
        Assert.True(world.IsInventoryOpen);

        world.Update(new InputSnapshot(false, false, false, false, ToggleInventory: true), 0f);
        Assert.False(world.IsInventoryOpen);
    }

    [Fact]
    public void BookshelfInventory_MatchesConfiguredSizeWithEmptySlots()
    {
        var bookshelf = new Bookshelf(Vec2.Zero, GameSettings.BookshelfWidth, GameSettings.BookshelfHeight);
        AssertInventoryMatchesContainerSettings(bookshelf.Inventory);
    }

    [Fact]
    public void CounterInventory_MatchesConfiguredSizeWithEmptySlots()
    {
        var counter = new Counter(Vec2.Zero, GameSettings.CounterWidth, GameSettings.CounterHeight);
        AssertInventoryMatchesContainerSettings(counter.Inventory);
    }

    [Fact]
    public void Update_WithInventoryKeyNearBookshelf_OpensAndClosesIt()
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
    public void Update_WithInventoryKeyNearCounter_OpensCounterInventory()
    {
        var world = new World();
        PlacePlayerNear(world, world.Counter);

        world.Update(new InputSnapshot(false, false, false, false, ToggleInventory: true), 0f);

        Assert.Same(world.Counter, world.OpenContainer);
        Assert.True(world.IsInventoryOpen);
    }

    [Fact]
    public void Update_WithInventoryKeyFarFromContainers_OpensOnlyPlayerInventory()
    {
        var world = new World();
        PlacePlayerFarFromContainers(world);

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

        PlacePlayerFarFromContainers(world);
        world.Update(InputSnapshot.None, 1f / 60f);

        Assert.Null(world.OpenContainer);
        Assert.True(world.IsInventoryOpen);
    }

    private static void AssertInventoryMatchesContainerSettings(Inventory inventory)
    {
        var expectedSlots = GameSettings.ContainerInventoryColumns * GameSettings.ContainerInventoryRows;

        Assert.Equal(GameSettings.ContainerInventoryColumns, inventory.Columns);
        Assert.Equal(GameSettings.ContainerInventoryRows, inventory.Rows);
        Assert.Equal(expectedSlots, inventory.SlotCount);
        Assert.All(inventory.Slots, slot => Assert.Null(slot));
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

    private static void PlacePlayerFarFromContainers(World world)
    {
        var size = world.Player.Size;
        var maxX = world.Room.Width - size;
        var maxY = world.Room.Height - size;

        for (var yIndex = 0; yIndex <= 32; yIndex++)
        {
            for (var xIndex = 0; xIndex <= 32; xIndex++)
            {
                var position = new Vec2(
                    maxX * xIndex / 32f,
                    maxY * yIndex / 32f);
                var bounds = new Rect(position.X, position.Y, size, size);
                var isFar = true;

                foreach (var container in world.Containers)
                {
                    if (InteractionSystem.IsNear(bounds, container.Bounds, GameSettings.InteractionRange))
                    {
                        isFar = false;
                        break;
                    }
                }

                if (isFar)
                {
                    world.Player.Position = position;
                    return;
                }
            }
        }

        throw new InvalidOperationException("No position far from containers found.");
    }
}
