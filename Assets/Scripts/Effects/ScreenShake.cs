using UnityEngine;

public class ScreenShake : MonoBehaviour
{
    public static ScreenShake Instance { get; private set; }
    Vector3 originalPos;
    float shakeTime, shakeIntensity;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        originalPos = transform.localPosition;
    }

    public void Shake(float intensity, float time)
    {
        shakeIntensity = intensity;
        shakeTime = time;
    }

    void Update()
    {
        if (shakeTime > 0)
        {
            transform.localPosition = originalPos + Random.insideUnitSphere * shakeIntensity;
            shakeTime -= Time.deltaTime;
        }
        else
            transform.localPosition = originalPos;
    }
}