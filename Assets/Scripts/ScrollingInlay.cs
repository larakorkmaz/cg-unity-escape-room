using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class ScrollingInlay : MonoBehaviour
{
    public float scrollSpeed = 0.2f;
    Material band;
    Texture2D pattern;
    float offset;

    void Start()
    {
        // Use a private material so only this band scrolls.
        band = GetComponent<Renderer>().material;
        pattern = CreatePattern();
        band.mainTexture = pattern;
    }

    public static Texture2D CreatePattern()
    {
        const int size = 64;
        Texture2D tile = new Texture2D(size, size, TextureFormat.RGBA32, true);
        tile.wrapMode = TextureWrapMode.Repeat;
        tile.filterMode = FilterMode.Trilinear;

        Color navy = new Color32(12, 29, 47, 255);
        Color gold = new Color32(255, 191, 89, 255);
        Color cyan = new Color32(87, 244, 235, 255);

        float center = (size - 1) * 0.5f;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                // Adding the horizontal and vertical distances makes a diamond.
                float dx = Mathf.Abs(x - center);
                float dy = Mathf.Abs(y - center);
                float distance = dx + dy;
                Color color = navy;
                if (distance < 11f) color = cyan;
                if (distance >= 20f && distance <= 23f) color = gold;
                if (dy >= 28f || (dy < 2f && dx >= 23f)) color = gold;
                tile.SetPixel(x, y, color);
            }
        }

        tile.Apply();
        return tile;
    }

    void Update()
    {
        offset = Mathf.Repeat(offset + Time.deltaTime * scrollSpeed, 1f);
        band.mainTextureOffset = new Vector2(offset, 0f);
    }

    void OnDestroy()
    {
        Destroy(pattern);
        Destroy(band);
    }
}
