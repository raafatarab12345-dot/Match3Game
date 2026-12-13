using UnityEngine;
using UnityEngine.UI;

public class StarDisplay : MonoBehaviour
{
    public Image[] stars;
    public Sprite full, empty;

    public void SetStars(int count)
    {
        for (int i = 0; i < stars.Length; i++)
            stars[i].sprite = i < count ? full : empty;
    }
}