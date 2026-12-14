using UnityEngine;
using UnityEngine.InputSystem;

public class CameraInteraction : MonoBehaviour
{
    [SerializeField] float reach = 2.5f;
    Inspectable target;
    float showUntil;

    void LateUpdate()
    {
        Inspectable previous = target;
        target = null;
        if (Cursor.lockState != CursorLockMode.Locked) return;

        // Only the nearest collider counts, so walls block interaction.
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, reach))
            target = hit.collider.GetComponentInParent<Inspectable>();

        if (target != previous) showUntil = 0;
        if (target && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            showUntil = Time.time + 2f;
    }

    void OnGUI()
    {
        float x = Screen.width / 2f;
        float y = Screen.height / 2f;
        if (Cursor.lockState != CursorLockMode.Locked)
        {
            GUI.Box(new Rect(x - 145, y - 14, 290, 28), "Click to play   |   WASD to move   |   Esc to release");
            return;
        }

        GUI.DrawTexture(new Rect(x - 2, y - 2, 4, 4), Texture2D.whiteTexture);
        if (target)
        {
            string message = Time.time < showUntil ? target.description : "[E] Inspect " + target.name;
            GUI.Box(new Rect(x - 125, y + 24, 250, 28), message);
        }
    }
}
