using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace Draw___Guess.Services;

/// <summary>
/// Kết quả cấp phát icon cho người chơi khi tham gia phòng.
/// </summary>
public readonly record struct AssignedIcon(int IconIndex, Color? FallbackBackgroundColor);

/// <summary>
/// Quản lý việc cấp phát icon ngẫu nhiên không trùng lặp trong một phòng chơi.
/// Đảm bảo số lượng icon trong ICON_POOL >= số lượng người chơi tối đa (12).
/// </summary>
public sealed class IconPoolManager
{
    public const int DefaultPoolSize = 16;

    private static readonly Color[] FallbackColors =
    [
        Color.FromArgb(244, 63, 94),
        Color.FromArgb(234, 88, 12),
        Color.FromArgb(202, 138, 4),
        Color.FromArgb(22, 163, 74),
        Color.FromArgb(13, 148, 136),
        Color.FromArgb(37, 99, 235),
        Color.FromArgb(124, 58, 237),
        Color.FromArgb(219, 39, 119)
    ];

    private readonly int[] _iconPool;
    private readonly Random _random;

    public IconPoolManager(int poolSize = DefaultPoolSize, Random? random = null)
    {
        if (poolSize < 1)
            throw new ArgumentOutOfRangeException(nameof(poolSize), "ICON_POOL must contain at least 1 icon.");

        _iconPool = Enumerable.Range(0, poolSize).ToArray();
        _random = random ?? Random.Shared;
    }

    public IReadOnlyList<int> IconPool => _iconPool;

    /// <summary>
    /// Chọn ngẫu nhiên 1 icon chưa được sử dụng bởi những người chơi đang có mặt trong phòng.
    /// Nếu phòng vượt quá kích thước ICON_POOL, fallback bằng icon ngẫu nhiên + màu nền ngẫu nhiên.
    /// </summary>
    public AssignedIcon AllocateIcon(IEnumerable<int>? usedIcons)
    {
        var usedSet = ToUsedSet(usedIcons);
        var availableIcons = _iconPool.Where(icon => !usedSet.Contains(icon)).ToList();

        if (availableIcons.Count > 0)
        {
            int chosen = availableIcons[_random.Next(availableIcons.Count)];
            return new AssignedIcon(chosen, null);
        }

        // Edge case: phòng vượt quá số lượng icon thiết kế
        int fallbackIcon = _iconPool[_random.Next(_iconPool.Length)];
        Color fallbackColor = FallbackColors[_random.Next(FallbackColors.Length)];
        return new AssignedIcon(fallbackIcon, fallbackColor);
    }

    /// <summary>
    /// Lấy danh sách các icon hiện đang khả dụng.
    /// </summary>
    public IReadOnlyList<int> GetAvailableIcons(IEnumerable<int>? usedIcons)
    {
        var usedSet = ToUsedSet(usedIcons);
        return _iconPool.Where(icon => !usedSet.Contains(icon)).ToList();
    }

    private static ISet<int> ToUsedSet(IEnumerable<int>? usedIcons) =>
        usedIcons as ISet<int> ?? (usedIcons ?? []).ToHashSet();
}
