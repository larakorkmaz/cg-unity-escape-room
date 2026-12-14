using UnityEngine;

public class MenuPanel : MonoBehaviour
{
    public GameMenu menu;
    readonly Color gold = new Color32(232, 192, 119, 255);
    readonly Color ink = new Color32(10, 23, 33, 245);
    GUIStyle label;

    void OnGUI()
    {
        if (menu.mode == GameMenu.ScreenMode.Playing) return;
        if (label == null) label = new GUIStyle(GUI.skin.label);
        label.alignment = TextAnchor.MiddleCenter;

        // Scale one fixed layout to fit smaller Game views.
        float scale = Mathf.Min(Screen.width / 500f, Screen.height / 690f);
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));
        float width = Screen.width / scale;
        float height = Screen.height / scale;
        Fill(new Rect(0, 0, width, height), new Color(0, .03f, .08f, .38f));
        GUI.BeginGroup(new Rect((width - 440) / 2, (height - 556) / 2, 440, 556));
        Fill(new Rect(0, 0, 440, 556), ink);
        Fill(new Rect(0, 0, 440, 3), gold);
        Fill(new Rect(0, 553, 440, 3), gold);
        Text("E S C A P E     R O O M", 38, 16, gold);

        switch (menu.mode)
        {
            case GameMenu.ScreenMode.Main:
                Text("The Locked Room", 95, 40, Color.white);
                if (Button("Play", 194, true)) menu.Play();
                if (Button("Controls", 264)) menu.Controls();
#if UNITY_WEBGL && !UNITY_EDITOR
                Text("Close this tab to quit", 342, 18, gold);
#else
                if (Button("Quit", 334)) menu.Quit();
#endif
                break;
            case GameMenu.ScreenMode.Controls:
                Text("Controls", 95, 40, Color.white);
                Text("WASD    Move     /     Mouse    Look", 174, 20, Color.white);
                Text("E    Interact", 221, 20, Color.white);
                Text("P    Switch projection", 268, 20, Color.white);
                Text("Esc    Pause or resume", 315, 20, Color.white);
                Text("R    Restart after escape", 362, 20, Color.white);
                if (Button("Back", 445, true)) menu.Back();
                break;
            case GameMenu.ScreenMode.Paused:
                Text("Paused", 95, 40, Color.white);
                if (Button("Resume", 194, true)) menu.Play();
                if (Button("Restart", 264)) menu.Reload(true);
                if (Button("Main Menu", 334)) menu.Reload(false);
                break;
            case GameMenu.ScreenMode.Victory:
                Text("You Escaped!", 95, 40, Color.white);
                Text("Press R to play again", 194, 20, gold);
                if (Button("Restart", 264, true)) menu.Reload(true);
                if (Button("Main Menu", 334)) menu.Reload(false);
                break;
        }

        if (menu.mode != GameMenu.ScreenMode.Controls)
        {
            float volume = menu.ambience.volume;
            Text("Ambience    " + Mathf.RoundToInt(volume * 100) + "%", 418, 18, gold);
            float value = GUI.HorizontalSlider(new Rect(60, 480, 320, 28), volume, 0, 1);
            if (value != volume)
            {
                menu.ambience.volume = value;
                PlayerPrefs.SetFloat("Ambience", value);
            }
        }
        GUI.EndGroup();
        GUI.matrix = Matrix4x4.identity;
    }

    void Fill(Rect rect, Color color)
    {
        GUI.color = color;
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = Color.white;
    }

    void Text(string text, float y, int size, Color color)
    {
        label.fontSize = size;
        label.normal.textColor = color;
        GUI.Label(new Rect(0, y, 440, 50), text, label);
    }

    bool Button(string text, int y, bool primary = false)
    {
        Rect rect = new Rect(60, y, 320, 54);
        bool hover = rect.Contains(Event.current.mousePosition);
        Color background = primary ? gold : new Color32(36, 57, 70, 255);
        Fill(rect, hover ? Color.Lerp(background, Color.white, .21f) : background);
        Text(text, y + 2, 22, primary ? ink : Color.white);
        return GUI.Button(rect, GUIContent.none, GUIStyle.none);
    }
}
