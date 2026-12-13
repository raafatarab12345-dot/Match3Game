using UnityEngine;
using System.Collections.Generic;

public class HintSystem : MonoBehaviour
{
    public static HintSystem Instance { get; private set; }

    [Header("Visual")]
    public GameObject hintArrowPrefab;
    public float hintDuration = 2f;

    GridManager grid;
    GameObject currentHint;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
    }

    public void ShowHint(GridManager gridManager)
    {
        grid = gridManager;
        var move = FindValidMove();

        if (move.HasValue)
        {
            ShowHintVisual(move.Value.from, move.Value.to);
        }
        else
        {
            StartCoroutine(ShuffleBoard());
        }
    }

    (Vector2Int from, Vector2Int to)? FindValidMove()
    {
        for (int x = 0; x < grid.width; x++)
        for (int y = 0; y < grid.height; y++)
        {
            if (grid.grid[x, y] == null) continue;

            if (x + 1 < grid.width && grid.grid[x + 1, y] != null)
                if (TestSwap(x, y, x + 1, y)) return ((x, y), (x + 1, y));

            if (y + 1 < grid.height && grid.grid[x, y + 1] != null)
                if (TestSwap(x, y, x, y + 1)) return ((x, y), (x, y + 1));
        }
        return null;
    }

    bool TestSwap(int x1, int y1, int x2, int y2)
    {
        var temp = grid.grid[x1, y1];
        grid.grid[x1, y1] = grid.grid[x2, y2];
        grid.grid[x2, y2] = temp;
        bool hasMatch = MatchDetector.FindAllMatches(grid.grid, grid.width, grid.height).Count > 0;
        grid.grid[x2, y2] = grid.grid[x1, y1];
        grid.grid[x1, y1] = temp;
        return hasMatch;
    }

    void ShowHintVisual(Vector2Int from, Vector2Int to)
    {
        ClearHint();
        Vector3 worldFrom = grid.GetWorldPosition(from);
        Vector3 worldTo = grid.GetWorldPosition(to);
        Vector3 mid = (worldFrom + worldTo) / 2f;

        currentHint = Instantiate(hintArrowPrefab, mid, Quaternion.identity);
        currentHint.transform.right = (worldTo - worldFrom).normalized;
        Destroy(currentHint, hintDuration);
    }

    public void ClearHint()
    {
        if (currentHint != null) Destroy(currentHint);
    }

    IEnumerator ShuffleBoard()
    {
        List<Piece> pieces = new List<Piece>();
        for (int x = 0; x < grid.width; x++)
        for (int y = 0; y < grid.height; y++)
            if (grid.grid[x, y] != null) pieces.Add(grid.grid[x, y]);

        for (int i = 0; i < pieces.Count; i++)
        {
            int r = Random.Range(i, pieces.Count);
            (pieces[i], pieces[r]) = (pieces[r], pieces[i]);
        }

        int idx = 0;
        for (int x = 0; x < grid.width; x++)
        for (int y = 0; y < grid.height; y++)
            if (idx < pieces.Count)
            {
                pieces[idx].MoveTo(x, y);
                grid.grid[x, y] = pieces[idx++];
            }

        yield return new WaitForSeconds(0.3f);

        if (MatchDetector.HasValidMove(grid.grid, grid.width, grid.height))
            ShowHint(grid);
    }
}