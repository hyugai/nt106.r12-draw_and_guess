using System;
using System.Collections.Generic;
using System.Text;

namespace Draw___Guess.Services;

/// <summary>
/// Tạo chuỗi gợi ý cho người đoán theo mức độ hintLevel (0 | 1 | 2 | 3)
/// và giới hạn bảo mật không làm lộ toàn bộ cụm từ ngắn.
/// </summary>
public static class WordHintGenerator
{
    public const int MinHintLevel = 0;
    public const int MaxHintLevel = 3;

    public static int ClampHintLevel(int hintLevel) => Math.Clamp(hintLevel, MinHintLevel, MaxHintLevel);

    public static int[] GetWordLengths(string word)
    {
        string[] parts = SplitWords(word);
        if (parts.Length == 0) return [];
        int[] lengths = new int[parts.Length];
        for (int i = 0; i < parts.Length; i++)
        {
            lengths[i] = parts[i].Length;
        }
        return lengths;
    }

    /// <summary>
    /// Tạo chuỗi hintDisplay cho người đoán.
    /// Ví dụ với "CON MÈO":
    /// - hintLevel 0: "_ _ _   _ _ _"
    /// - hintLevel 1: "_ O _   _ _ _"
    /// - hintLevel 2: "_ O _   _ È _"
    /// - hintLevel 3: "C O _   _ È _"
    /// </summary>
    public static string GenerateHintDisplay(string word, int hintLevel, Random? random = null)
    {
        string[] words = SplitWords(word);
        if (words.Length == 0) return string.Empty;
        var letterPositions = new List<(int WordIdx, int CharIdx)>();

        for (int w = 0; w < words.Length; w++)
        {
            string part = words[w];
            for (int c = 0; c < part.Length; c++)
            {
                if (char.IsLetterOrDigit(part[c]))
                {
                    letterPositions.Add((w, c));
                }
            }
        }

        // Fallback nếu cụm từ chỉ chứa ký tự đặc biệt
        bool maskAllCharsFallback = letterPositions.Count == 0;
        if (maskAllCharsFallback)
        {
            for (int w = 0; w < words.Length; w++)
            {
                for (int c = 0; c < words[w].Length; c++)
                {
                    letterPositions.Add((w, c));
                }
            }
        }

        int totalLetters = letterPositions.Count;
        int clampedLevel = ClampHintLevel(hintLevel);
        int revealCount = totalLetters <= 1 ? 0 : Math.Min(clampedLevel, totalLetters - 1);

        var revealed = new HashSet<(int WordIdx, int CharIdx)>();
        if (revealCount > 0)
        {
            Random rng = random ?? Random.Shared;
            // Fisher-Yates partial shuffle để chọn ngẫu nhiên revealCount vị trí khác nhau
            for (int i = 0; i < revealCount; i++)
            {
                int j = rng.Next(i, letterPositions.Count);
                (letterPositions[i], letterPositions[j]) = (letterPositions[j], letterPositions[i]);
                revealed.Add(letterPositions[i]);
            }
        }

        var sb = new StringBuilder();
        for (int w = 0; w < words.Length; w++)
        {
            if (w > 0) sb.Append("   ");
            string part = words[w];
            for (int c = 0; c < part.Length; c++)
            {
                if (c > 0) sb.Append(' ');
                char ch = part[c];
                bool isMaskable = char.IsLetterOrDigit(ch) || maskAllCharsFallback;
                if (!isMaskable || revealed.Contains((w, c)))
                {
                    sb.Append(ch);
                }
                else
                {
                    sb.Append('_');
                }
            }
        }

        return sb.ToString();
    }

    private static string[] SplitWords(string word)
    {
        if (string.IsNullOrWhiteSpace(word)) return [];
        string normalized = word.Normalize(NormalizationForm.FormC).Trim();
        return normalized.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
    }
}
