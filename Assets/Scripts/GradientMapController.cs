using UnityEngine;

// Builds a gradient strip texture and sends it to the gradient-map materials.
// Switch palettes at runtime with the on-screen panel.
public class GradientMapController : MonoBehaviour
{
    public Material[] gradientMaterials;

    [Tooltip("Edit this in the Inspector, then pick 'Custom' in the panel")]
    public Gradient customGradient = MakeGradient(Color.black, new Color(0.2f, 0.4f, 1f), Color.white);

    // 0 = original image, 1 = fully gradient-mapped
    [Range(0f, 1f)] public float blend = 1f;

    int preset = 1; // which palette is picked (starts on Sunset)
    string[] presetNames = { "Custom (Inspector)", "Sunset", "Toxic", "Ice", "Thermal" };
    Texture2D ramp; // the 256x1 strip the shader reads colours from

    // Makes a gradient from a list of colours, spaced evenly from left (0) to right (1)
    static Gradient MakeGradient(params Color[] cols)
    {
        Gradient g = new Gradient();

        GradientColorKey[] keys = new GradientColorKey[cols.Length];
        for (int i = 0; i < cols.Length; i++)
        {
            float time = i / (float)(cols.Length - 1); // e.g. 3 colours -> 0, 0.5, 1
            keys[i] = new GradientColorKey(cols[i], time);
        }

        // Fully opaque the whole way across
        GradientAlphaKey[] alphaKeys = new GradientAlphaKey[2];
        alphaKeys[0] = new GradientAlphaKey(1, 0);
        alphaKeys[1] = new GradientAlphaKey(1, 1);

        g.SetKeys(keys, alphaKeys);
        return g;
    }

    // Returns the gradient for the palette picked in the panel (dark colours first, bright last)
    Gradient CurrentGradient()
    {
        switch (preset)
        {
            case 1: // Sunset
                return MakeGradient(new Color(0.1f, 0f, 0.2f),
                                    new Color(0.8f, 0.1f, 0.3f),
                                    new Color(1f, 0.6f, 0.1f),
                                    new Color(1f, 1f, 0.7f));
            case 2: // Toxic
                return MakeGradient(new Color(0f, 0.05f, 0f),
                                    new Color(0.2f, 0.6f, 0f),
                                    new Color(0.8f, 1f, 0.2f),
                                    new Color(1f, 0.3f, 0.9f));
            case 3: // Ice
                return MakeGradient(new Color(0f, 0f, 0.15f),
                                    new Color(0.1f, 0.4f, 0.8f),
                                    new Color(0.6f, 0.9f, 1f),
                                    Color.white);
            case 4: // Thermal
                return MakeGradient(Color.black,
                                    Color.blue,
                                    Color.magenta,
                                    Color.red,
                                    Color.yellow,
                                    Color.white);
            default: // 0 = Custom
                return customGradient;
        }
    }

    void Start()
    {
        // 256 pixels wide, 1 pixel tall, no mipmaps
        ramp = new Texture2D(256, 1, TextureFormat.RGBA32, false);
        ramp.wrapMode = TextureWrapMode.Clamp; // don't wrap around at the ends
    }

    void Update()
    {
        // Rebuild the strip from the current gradient every frame,
        // so Inspector edits to the custom gradient show up straight away
        Gradient g = CurrentGradient();
        for (int x = 0; x < 256; x++)
        {
            float t = x / 255f; // 0 at the left pixel, 1 at the right pixel
            ramp.SetPixel(x, 0, g.Evaluate(t));
        }
        ramp.Apply(); // upload the new pixels to the GPU

        foreach (Material m in gradientMaterials)
        {
            if (m == null)
            {
                continue;
            }

            m.SetTexture("_GradientTex", ramp);
            m.SetFloat("_Blend", blend);
        }
    }

    // Draws the on-screen panel
    void OnGUI()
    {
        GUILayout.BeginArea(new Rect(10, 10, 260, 260), GUI.skin.box);
        GUILayout.Label("<b>Gradient Map Controls</b>");

        // One button per palette, stacked in 1 column
        GUILayout.Label("Palette:");
        preset = GUILayout.SelectionGrid(preset, presetNames, 1);

        GUILayout.Space(8);
        GUILayout.Label("Blend with original: " + blend.ToString("F2"));
        blend = GUILayout.HorizontalSlider(blend, 0f, 1f);

        GUILayout.EndArea();
    }
}