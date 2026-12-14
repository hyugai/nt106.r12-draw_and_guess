using Draw___Guess.Services;

namespace client.tests;

public class IconPoolManagerTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_Throws_WhenPoolSizeLessThanOne(int invalidSize)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new IconPoolManager(invalidSize));
    }

    [Fact]
    public void Constructor_DefaultPoolSize_IsSixteen()
    {
        var manager = new IconPoolManager();
        Assert.Equal(IconPoolManager.DefaultPoolSize, manager.IconPool.Count);
        Assert.Equal(Enumerable.Range(0, 16), manager.IconPool);
    }

    [Fact]
    public void AllocateIcon_ExcludesUsedIcons_AndHasNoFallbackColor_WhenAvailable()
    {
        var manager = new IconPoolManager(poolSize: 4, random: new Random(7));
        var assigned = manager.AllocateIcon([0, 1, 3]);

        Assert.Equal(2, assigned.IconIndex);
        Assert.Null(assigned.FallbackBackgroundColor);
    }

    [Fact]
    public void AllocateIcon_ReturnsFallbackColor_WhenAllIconsUsed()
    {
        var manager = new IconPoolManager(poolSize: 3, random: new Random(7));
        var assigned = manager.AllocateIcon([0, 1, 2]);

        Assert.InRange(assigned.IconIndex, 0, 2);
        Assert.NotNull(assigned.FallbackBackgroundColor);
    }

    [Fact]
    public void AllocateIcon_HandlesNullUsedIcons()
    {
        var manager = new IconPoolManager(poolSize: 3, random: new Random(1));
        var assigned = manager.AllocateIcon(null);

        Assert.InRange(assigned.IconIndex, 0, 2);
        Assert.Null(assigned.FallbackBackgroundColor);
    }

    [Fact]
    public void GetAvailableIcons_ReturnsRemainingIconsInOrder()
    {
        var manager = new IconPoolManager(poolSize: 5);
        var available = manager.GetAvailableIcons([1, 3, 99]);

        Assert.Equal([0, 2, 4], available);
    }
}
