using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class FirstPersonController : MonoBehaviour
{
    [SerializeField] float speed = 3f;
    [SerializeField] float sensitivity = 0.12f;
    CharacterController controller;
    Camera view;
    float pitch;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        view = GetComponentInChildren<Camera>();
    }

    void Update()
    {
        Keyboard keys = Keyboard.current;
        Mouse mouse = Mouse.current;
        if (keys == null || mouse == null) return;

        if (keys.pKey.wasPressedThisFrame)
            view.orthographic = !view.orthographic;

        // Browsers require a user gesture to capture the pointer.
        if (keys.escapeKey.wasPressedThisFrame)
            Cursor.lockState = CursorLockMode.None;
        if (Cursor.lockState != CursorLockMode.Locked)
        {
            if (mouse.leftButton.wasPressedThisFrame)
                Cursor.lockState = CursorLockMode.Locked;
            return;
        }

        LookAround(mouse.delta.ReadValue());
        MovePlayer(keys);
    }

    void LookAround(Vector2 mouseDelta)
    {
        if (mouseDelta == Vector2.zero) return;

        Vector2 look = mouseDelta * sensitivity;
        transform.Rotate(0, look.x, 0);
        pitch = Mathf.Clamp(pitch - look.y, -85f, 85f);
        view.transform.localRotation = Quaternion.Euler(pitch, 0, 0);
    }

    void MovePlayer(Keyboard keys)
    {
        float x = keys.dKey.ReadValue() - keys.aKey.ReadValue();
        float z = keys.wKey.ReadValue() - keys.sKey.ReadValue();
        Vector3 direction = transform.right * x + transform.forward * z;
        // Normalizing keeps diagonal movement at walking speed.
        controller.SimpleMove(direction.normalized * speed);
    }

    void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
    }
}
