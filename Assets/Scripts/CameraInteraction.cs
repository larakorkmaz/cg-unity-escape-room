using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class CameraInteraction : MonoBehaviour
{
    [SerializeField] float reach = 2.5f;
    public Inspectable exitKey;
    public Inspectable exitDoor;
    public Animator doorAnimator;
    public BoxCollider exitZone;

    bool hasExitKey;
    bool escaped;
    Collider lastCollider;
    Inspectable target;
    string prompt;
    string message;
    float messageUntil;

    void LateUpdate()
    {
        Keyboard keyboard = Keyboard.current;
        if (escaped)
        {
            if (keyboard != null && keyboard.rKey.wasPressedThisFrame)
                Restart();
            return;
        }

        // Opening the door alone does not end the game.
        if (hasExitKey && exitZone.bounds.Contains(transform.position))
        {
            escaped = true;
            GetComponentInParent<FirstPersonController>().enabled = false;
            return;
        }

        if (Cursor.lockState != CursorLockMode.Locked)
        {
            SetTarget(null);
            return;
        }

        Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, reach);
        SetTarget(hit.collider);

        if (target != null && keyboard != null && keyboard.eKey.wasPressedThisFrame)
            Interact();
    }

    void Interact()
    {
        if (target == exitKey)
        {
            hasExitKey = true;
            exitKey.gameObject.SetActive(false);
            SetTarget(null);
            message = "Exit key collected";
        }
        else if (target == exitDoor)
        {
            if (hasExitKey)
            {
                doorAnimator.SetTrigger("Open");
                message = "Door unlocked";
            }
            else
                message = "Locked. Find the exit key.";
        }
        else
        {
            target.Inspect();
            message = target.description;
        }

        messageUntil = Time.time + 2f;
    }

    void SetTarget(Collider surface)
    {
        if (surface == lastCollider) return;
        lastCollider = surface;
        target = null;
        if (surface == null) return;

        target = surface.GetComponentInParent<Inspectable>();
        if (target == null) return;

        if (target == exitKey)
            prompt = "[E] Collect exit key";
        else if (target == exitDoor && hasExitKey)
            prompt = "[E] Open exit door";
        else if (target.symbol != null)
            prompt = "[E] Activate " + target.name;
        else
            prompt = "[E] Inspect " + target.name;
    }

    void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void OnGUI()
    {
        if (Event.current.type != EventType.Repaint) return;

        float x = Screen.width / 2f;
        float y = Screen.height / 2f;
        if (escaped)
        {
            GUI.Box(new Rect(x - 125, y - 30, 250, 60), "You Escaped!\n\nPress R to play again");
            return;
        }

        if (Cursor.lockState != CursorLockMode.Locked)
        {
            GUI.Box(new Rect(x - 180, y - 14, 360, 28), "Click to play  |  WASD move  |  P projection  |  Esc release");
            return;
        }

        GUI.DrawTexture(new Rect(x - 2, y - 2, 4, 4), Texture2D.whiteTexture);
        if (target != null)
            GUI.Box(new Rect(x - 125, y + 24, 250, 28), prompt);
        if (Time.time < messageUntil)
            GUI.Box(new Rect(x - 125, y + 56, 250, 28), message);
    }
}
