using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameMenu : MonoBehaviour
{
    public AudioSource ambience;
    public CameraInteraction interaction;
    public FirstPersonController player;

    public enum ScreenMode { Main, Controls, Playing, Paused, Victory }
    public ScreenMode mode { get; private set; }
    static bool restarting;

    void Start()
    {
        ambience.volume = PlayerPrefs.GetFloat("Ambience", 0.25f);
        Show(restarting ? ScreenMode.Playing : ScreenMode.Main);
        restarting = false;
    }

    void Show(ScreenMode next)
    {
        mode = next;
        bool playing = mode == ScreenMode.Playing;
        player.enabled = playing;
        interaction.enabled = playing;
        Time.timeScale = playing ? 1f : 0f;
        Cursor.lockState = playing ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !playing;
    }

    void Update()
    {
        Keyboard keys = Keyboard.current;
        if (keys == null) return;

        if (keys.escapeKey.wasPressedThisFrame)
        {
            if (mode == ScreenMode.Playing) Show(ScreenMode.Paused);
            else if (mode == ScreenMode.Paused) Show(ScreenMode.Playing);
            else if (mode == ScreenMode.Controls) Show(ScreenMode.Main);
        }

        if (mode == ScreenMode.Victory && keys.rKey.wasPressedThisFrame)
            Reload(true);
    }

    public void Victory()
    {
        Show(ScreenMode.Victory);
    }

    public void Reload(bool playImmediately)
    {
        restarting = playImmediately;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Play() => Show(ScreenMode.Playing);
    public void Controls() => Show(ScreenMode.Controls);
    public void Back() => Show(ScreenMode.Main);

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#elif !UNITY_WEBGL
        Application.Quit();
#endif
    }
}
