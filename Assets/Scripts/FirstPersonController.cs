using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class FirstPersonController : MonoBehaviour
{
    [SerializeField] float speed = 3f;
    [SerializeField] float sensitivity = 0.12f;
    CharacterController controller;
    Transform view;
    float pitch;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        view = GetComponentInChildren<Camera>().transform;
    }

    void Update()
    {
        Keyboard keys = Keyboard.current;
        Mouse mouse = Mouse.current;
        if (keys == null || mouse == null) return;

        // Browsers require a user gesture to capture the pointer.
        if (keys.escapeKey.wasPressedThisFrame)
            Cursor.lockState = CursorLockMode.None;
        if (Cursor.lockState != CursorLockMode.Locked)
        {
            if (mouse.leftButton.wasPressedThisFrame)
                Cursor.lockState = CursorLockMode.Locked;
            return;
        }

        Vector2 look = mouse.delta.ReadValue() * sensitivity;
        transform.Rotate(0, look.x, 0);
        pitch = Mathf.Clamp(pitch - look.y, -85f, 85f);
        view.localRotation = Quaternion.Euler(pitch, 0, 0);

        float x = keys.dKey.ReadValue() - keys.aKey.ReadValue();
        float z = keys.wKey.ReadValue() - keys.sKey.ReadValue();
        Vector3 direction = transform.right * x + transform.forward * z;
        controller.SimpleMove(direction.normalized * speed);
    }

    void OnDisable()
    {
        Cursor.lockState = CursorLockMode.None;
    }
}
