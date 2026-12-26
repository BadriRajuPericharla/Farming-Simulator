using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class LandscapeInsets : MonoBehaviour
{
    Rect previous;
    Vector2 size;
    void OnEnable() => Refresh();
    void Update() => Refresh();
    void Refresh()
    {
        Rect safe = Screen.safeArea;
        Vector2 current = new Vector2(Screen.width, Screen.height);
        if ((safe == previous && current == size) || current.x < 1 || current.y < 1) return;
        var rect = (RectTransform)transform;
        rect.anchorMin = safe.min / current;
        rect.anchorMax = safe.max / current;
        previous = safe;
        size = current;
    }
}
