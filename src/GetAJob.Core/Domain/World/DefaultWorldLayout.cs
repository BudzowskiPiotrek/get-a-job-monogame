using GetAJob.Core.Domain.Common;
using GetAJob.Core.Domain.Objects;

namespace GetAJob.Core.Domain.World;

public static class DefaultWorldLayout
{
    public static IReadOnlyList<Bookshelf> CreateBookshelves()
    {
        return
        [
            new Bookshelf(
                new Vec2(150f, 5f),
                GameSettings.BookshelfWidth,
                GameSettings.BookshelfHeight),
            new Bookshelf(
                new Vec2(4f, 5f),
                GameSettings.BookshelfWidth,
                GameSettings.BookshelfHeight),
        ];
    }

    public static Counter CreateCounter()
    {
        return new Counter(
            new Vec2(75f, 45f),
            GameSettings.CounterWidth,
            GameSettings.CounterHeight);
    }
}
