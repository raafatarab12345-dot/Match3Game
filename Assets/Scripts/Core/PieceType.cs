using UnityEngine;

public enum PieceType
{
    Red, Blue, Green, Yellow, Purple, Orange,
    Special_Row, Special_Column, Special_Bomb, Special_Rainbow
}

public static class PieceTypeExtensions
{
    public static Color GetColor(this PieceType type)
    {
        return type switch
        {
            PieceType.Red => new Color(0.9f, 0.2f, 0.2f),
            PieceType.Blue => new Color(0.2f, 0.5f, 0.9f),
            PieceType.Green => new Color(0.2f, 0.8f, 0.3f),
            PieceType.Yellow => new Color(1f, 0.9f, 0.1f),
            PieceType.Purple => new Color(0.7f, 0.2f, 0.8f),
            PieceType.Orange => new Color(1f, 0.5f, 0.1f),
            _ => Color.white
        };
    }

    public static bool IsNormal(this PieceType type) =>
        type is >= PieceType.Red and <= PieceType.Orange;

    public static bool IsSpecial(this PieceType type) =>
        type >= PieceType.Special_Row;
}