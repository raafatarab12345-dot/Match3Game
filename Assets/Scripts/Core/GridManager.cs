using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public class GridManager : MonoBehaviour
{
    [Header("Grid Settings")]
    public int width = 8;
    public int height = 8;
    public float cellSize = 1f;
    public GameObject piecePrefab;
    public Transform piecesParent;

    [Header("Piece Types")]
    public PieceType[] availableTypes = { PieceType.Red, PieceType.Blue, PieceType.Green, PieceType.Yellow, PieceType.Purple, PieceType.Orange };

    public Piece[,] grid;
    Piece selectedPiece;
    Piece hoveredPiece;
    bool isProcessing = false;

    public System.Action<int> OnScoreChanged;
    public System.Action OnMoveUsed;
    public System.Action OnBoardStable;

    void Awake()
    {
        grid = new Piece[width, height];
        GenerateGrid();
        StartCoroutine(FillEmptyCellsRoutine());
    }

    Vector3 GetWorldPosition(int x, int y) =>
        transform.position + new Vector3(x * cellSize, -y * cellSize, 0);

    public Vector3 GetWorldPosition(Vector2Int pos) => GetWorldPosition(pos.x, pos.y);

    public void GenerateGrid()
    {
        for (int x = 0; x < width; x++)
        for (int y = 0; y < height; y++)
            CreatePiece(x, y, GetRandomType());
    }

    PieceType GetRandomType() => availableTypes[Random.Range(0, availableTypes.Length)];

    Piece CreatePiece(int x, int y, PieceType type)
    {
        GameObject go = Instantiate(piecePrefab, piecesParent);
        Piece piece = go.GetComponent<Piece>() ?? go.AddComponent<Piece>();
        piece.Initialize(x, y, type, this);
        grid[x, y] = piece;
        return piece;
    }

    public void OnPieceSelected(Piece piece)
    {
        if (isProcessing || piece.IsMoving || piece.IsClearing) return;
        selectedPiece = piece;
        piece.transform.localScale = Vector3.one * 1.15f;
    }

    public void OnPieceHovered(Piece piece)
    {
        if (isProcessing || selectedPiece == null || piece == selectedPiece) return;
        hoveredPiece = piece;
        TrySwap(selectedPiece, piece);
    }

    void TrySwap(Piece a, Piece b)
    {
        if (!AreAdjacent(a, b)) return;
        SwapPieces(a, b);
        StartCoroutine(CheckMatchesAfterSwap(a, b));
    }

    bool AreAdjacent(Piece a, Piece b) =>
        Mathf.Abs(a.X - b.X) + Mathf.Abs(a.Y - b.Y) == 1;

    void SwapPieces(Piece a, Piece b)
    {
        (grid[a.X, a.Y], grid[b.X, b.Y]) = (grid[b.X, b.Y], grid[a.X, a.Y]);
        int ax = a.X, ay = a.Y;
        a.MoveTo(b.X, b.Y);
        b.MoveTo(ax, ay);
    }

    IEnumerator CheckMatchesAfterSwap(Piece a, Piece b)
    {
        yield return new WaitForSeconds(0.25f);
        var matches = MatchDetector.FindAllMatches(grid, width, height);

        if (matches.Count > 0)
        {
            OnMoveUsed?.Invoke();
            yield return ProcessMatches(matches);
        }
        else
        {
            SwapPieces(a, b);
            yield return new WaitForSeconds(0.25f);
        }

        selectedPiece.transform.localScale = Vector3.one;
        selectedPiece = null;
        hoveredPiece = null;
    }

    IEnumerator ProcessMatches(List<MatchDetector.Match> matches)
    {
        isProcessing = true;

        int totalCleared = 0;
        foreach (var match in matches)
        {
            totalCleared += match.pieces.Count;
            foreach (var p in match.pieces)
                p.Clear(Random.Range(0f, 0.1f));
        }

        int score = CalculateScore(totalCleared, matches.Count);
        OnScoreChanged?.Invoke(score);

        yield return new WaitForSeconds(0.3f);
        yield return DropPiecesRoutine();
        yield return FillEmptyCellsRoutine();

        var newMatches = MatchDetector.FindAllMatches(grid, width, height);
        if (newMatches.Count > 0)
        {
            yield return ProcessMatches(newMatches);
        }
        else
        {
            isProcessing = false;
            OnBoardStable?.Invoke();
        }
    }

    int CalculateScore(int piecesCleared, int matchCount)
    {
        int baseScore = piecesCleared * 10;
        int comboBonus = matchCount > 1 ? (matchCount - 1) * 50 : 0;
        return baseScore + comboBonus;
    }

    IEnumerator DropPiecesRoutine()
    {
        bool anyMoved = false;

        for (int x = 0; x < width; x++)
        {
            int writeY = height - 1;
            for (int y = height - 1; y >= 0; y--)
            {
                if (grid[x, y] != null && !grid[x, y].IsClearing)
                {
                    if (y != writeY)
                    {
                        grid[x, writeY] = grid[x, y];
                        grid[x, y].MoveTo(x, writeY);
                        grid[x, y] = null;
                        anyMoved = true;
                    }
                    writeY--;
                }
            }
            for (int y = writeY; y >= 0; y--)
                grid[x, y] = null;
        }

        if (anyMoved) yield return new WaitForSeconds(0.2f);
    }

    public IEnumerator FillEmptyCellsRoutine()
    {
        List<Piece> newPieces = new List<Piece>();

        for (int x = 0; x < width; x++)
        for (int y = 0; y < height; y++)
            if (grid[x, y] == null)
            {
                Piece piece = CreatePiece(x, y, GetRandomType());
                piece.transform.position = GetWorldPosition(x, -1);
                piece.MoveTo(x, y, 0.3f);
                piece.PopIn(0.2f);
                newPieces.Add(piece);
            }

        if (newPieces.Count > 0) yield return new WaitForSeconds(0.35f);
    }

    public void OnPieceCleared(Piece piece)
    {
        if (grid[piece.X, piece.Y] == piece)
            grid[piece.X, piece.Y] = null;
    }

    [ContextMenu("Print Grid")]
    void PrintGrid()
    {
        string s = "";
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
                s += grid[x, y] ? grid[x, y].Type.ToString()[0] : ".";
            s += "\n";
        }
        Debug.Log(s);
    }
}