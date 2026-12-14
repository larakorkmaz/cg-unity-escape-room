using UnityEngine;
using UnityEngine.InputSystem;

public class CameraInteraction : MonoBehaviour
{
    [SerializeField] float reach = 2.5f;
    Collider lastCollider;
    Inspectable target;
    string prompt;
    float descriptionUntil;

    void LateUpdate()
    {
        if (Cursor.lockState != CursorLockMode.Locked)
        {
            SetTarget(null);
            return;
        }

        // Only the closest surface can be inspected.
        Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, reach);
        SetTarget(hit.collider);

        Keyboard keyboard = Keyboard.current;
        if (target != null && keyboard != null && keyboard.eKey.wasPressedThisFrame)
        {
            descriptionUntil = Time.time + 2f;
            target.Inspect();
        }
    }

    void SetTarget(Collider surface)
    {
        // Looking at the same surface needs no new search or prompt text.
        if (surface == lastCollider) return;
        lastCollider = surface;
        Inspectable previous = target;
        target = null;
        if (surface != null)
            target = surface.GetComponentInParent<Inspectable>();

        if (target == previous) return;
        descriptionUntil = 0f;
        if (target != null)
        {
            string action = target.symbol != null ? "Activate " : "Inspect ";
            prompt = "[E] " + action + target.name;
        }
    }

    void OnGUI()
    {
        // The HUD only draws text and a crosshair.
        if (Event.current.type != EventType.Repaint) return;

        float x = Screen.width / 2f;
        float y = Screen.height / 2f;
        if (Cursor.lockState != CursorLockMode.Locked)
        {
            GUI.Box(new Rect(x - 145, y - 14, 290, 28), "Click to play   |   WASD to move   |   Esc to release");
            return;
        }

        GUI.DrawTexture(new Rect(x - 2, y - 2, 4, 4), Texture2D.whiteTexture);
        if (target != null)
        {
            string message = Time.time < descriptionUntil ? target.description : prompt;
            GUI.Box(new Rect(x - 125, y + 24, 250, 28), message);
        }
    }
}
