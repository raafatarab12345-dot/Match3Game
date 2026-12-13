using UnityEngine;

public static class ParticleEffects
{
    public static void PlayClearEffect(Vector3 position, Color color)
    {
        var go = new GameObject("ClearEffect");
        go.transform.position = position;
        var ps = go.AddComponent<ParticleSystem>();

        var main = ps.main;
        main.duration = 0.3f;
        main.startLifetime = 0.5f;
        main.startSpeed = 2f;
        main.startSize = 0.15f;
        main.startColor = new ParticleSystem.MinMaxGradient(color, Color.white);
        main.gravityModifier = 0.5f;

        var emission = ps.emission;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 15) });

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.2f;

        Destroy(go, 1f);
    }

    public static void PlayComboText(Vector3 position, int combo)
    {
        if (combo < 2) return;
        var go = new GameObject($"ComboText_{combo}");
        go.transform.position = position;
        var text = go.AddComponent<TextMesh>();
        text.text = $"{combo}x COMBO!";
        text.fontSize = 24;
        text.color = Color.yellow;
        text.anchor = TextAnchor.MiddleCenter;
        text.alignment = TextAlignment.Center;

        var anim = go.AddComponent<ComboTextAnim>();
        anim.Initialize(combo);
    }
}

public class ComboTextAnim : MonoBehaviour
{
    float timer, duration = 1f;
    Vector3 velocity = new Vector3(0, 1f, 0);

    public void Initialize(int combo)
    {
        transform.localScale = Vector3.one * (1f + combo * 0.1f);
    }

    void Update()
    {
        timer += Time.deltaTime;
        transform.position += velocity * Time.deltaTime;
        float alpha = 1f - timer / duration;
        GetComponent<TextMesh>().color = new Color(1, 1, 0, alpha);
        if (timer >= duration) Destroy(gameObject);
    }
}