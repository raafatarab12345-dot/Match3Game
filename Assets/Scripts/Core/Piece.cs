using UnityEngine;
using System.Collections;

public class Piece : MonoBehaviour
{
    public int X { get; private set; }
    public int Y { get; private set; }
    public PieceType Type { get; private set; }
    public GridManager Grid { get; private set; }
    public bool IsMoving { get; private set; }
    public bool IsClearing { get; private set; }

    private SpriteRenderer spriteRenderer;
    private Vector3 targetPosition;
    private Coroutine moveCoroutine;

    public void Initialize(int x, int y, PieceType type, GridManager grid)
    {
        X = x; Y = y; Type = type; Grid = grid;
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null) spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
        UpdateVisual();
        transform.position = Grid.GetWorldPosition(x, y);
    }

    public void SetType(PieceType newType)
    {
        Type = newType;
        UpdateVisual();
    }

    void UpdateVisual()
    {
        spriteRenderer.color = Type.GetColor();
        name = $"Piece_{Type}_{X}_{Y}";
    }

    public void MoveTo(int newX, int newY, float duration = 0.2f)
    {
        X = newX; Y = newY;
        targetPosition = Grid.GetWorldPosition(newX, newY);
        if (moveCoroutine != null) StopCoroutine(moveCoroutine);
        moveCoroutine = StartCoroutine(MoveRoutine(duration));
    }

    IEnumerator MoveRoutine(float duration)
    {
        IsMoving = true;
        Vector3 start = transform.position;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            transform.position = Vector3.Lerp(start, targetPosition, EaseOutCubic(t));
            yield return null;
        }
        transform.position = targetPosition;
        IsMoving = false;
    }

    public void Clear(float delay = 0f, float duration = 0.15f)
    {
        if (IsClearing) return;
        IsClearing = true;
        StartCoroutine(ClearRoutine(delay, duration));
    }

    IEnumerator ClearRoutine(float delay, float duration)
    {
        yield return new WaitForSeconds(delay);
        Vector3 startScale = transform.localScale;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            transform.localScale = Vector3.Lerp(startScale, Vector3.zero, EaseInBack(t));
            yield return null;
        }
        Grid.OnPieceCleared(this);
        Destroy(gameObject);
    }

    public void PopIn(float duration = 0.2f)
    {
        transform.localScale = Vector3.zero;
        StartCoroutine(PopInRoutine(duration));
    }

    IEnumerator PopInRoutine(float duration)
    {
        Vector3 target = Vector3.one;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            transform.localScale = Vector3.Lerp(Vector3.zero, target, EaseOutBack(t));
            yield return null;
        }
        transform.localScale = target;
    }

    static float EaseOutCubic(float t) => 1f - Mathf.Pow(1f - t, 3f);
    static float EaseInBack(float t) => t * t * (2.70158f * t - 1.70158f);
    static float EaseOutBack(float t) => 1f + Mathf.Pow(t - 1f, 3f) + 1.70158f * Mathf.Pow(t - 1f, 2f);

    void OnMouseDown() => Grid.OnPieceSelected(this);
    void OnMouseEnter() => Grid.OnPieceHovered(this);
}