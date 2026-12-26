using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

[RequireComponent(typeof(Camera))]
public sealed class ConnectedWorld : MonoBehaviour
{
    public Transform spawn, plot;
    public GameObject[] farmWidgets, townWidgets;
    public RectTransform pad, knob, hand;
    public Text hint, count;
    public float townStart;
    Camera view;
    bool dragging, inTown;
    int previousCount = -1;

    void Awake()
    {
        view = GetComponent<Camera>();
        spawn.gameObject.SetActive(false);
    }

    public Vector2 ReadStick(out bool action)
    {
        action = false;
        var pointer = Pointer.current;
        Vector2 move = Vector2.zero;
        if (pointer != null)
        {
            Vector2 point = pointer.position.ReadValue();
            if (pointer.press.wasPressedThisFrame)
            {
                action = RectTransformUtility.RectangleContainsScreenPoint(hand, point, view);
                dragging = RectTransformUtility.RectangleContainsScreenPoint(pad, point, view);
            }
            if (!pointer.press.isPressed) dragging = false;
            if (dragging && RectTransformUtility.ScreenPointToLocalPointInRectangle(pad, point, view, out var local))
                move = Vector2.ClampMagnitude(local / 60f, 1);
        }
        knob.anchoredPosition = move * 52f;
        return move;
    }

    public Vector3 ClampPosition(Vector3 position)
    {
        position.z = Mathf.Clamp(position.z, -48, townStart + 65);
        float limit = Mathf.Lerp(46, 31, Mathf.InverseLerp(townStart - 10, townStart, position.z));
        position.x = Mathf.Clamp(position.x, -limit, limit);
        return position;
    }

    public void Follow(Vector3 feet, bool nearby, bool planted, float growth, int harvests)
    {
        bool town = feet.z >= townStart;
        if (town != inTown)
        {
            foreach (var item in farmWidgets) item.SetActive(!town);
            foreach (var item in townWidgets) item.SetActive(town);
            inTown = town;
        }
        if (previousCount != harvests)
        {
            count.text = "Harvests  " + harvests;
            previousCount = harvests;
        }
        hint.text = !nearby ? "Town straight ahead" : !planted ? "Plant  /  E" :
            growth < 1 ? "Growing..." : "Harvest  /  E";

        // Raise the camera above obstacles when walking behind buildings.
        var focus = feet + Vector3.up;
        float angle = 18;
        while (angle < 81 && Physics.Raycast(focus, Quaternion.Euler(angle,0,0) * Vector3.back, 6.3f))
            angle += 9;
        transform.rotation = Quaternion.Euler(angle,0,0);
        transform.position = focus + transform.rotation * Vector3.back * 6.3f;
    }
}
