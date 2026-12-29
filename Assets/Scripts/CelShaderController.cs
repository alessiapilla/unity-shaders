using UnityEngine;

// On-screen panel that changes the cel-shader settings while the game is running.
public class CelShaderController : MonoBehaviour
{
    public Material[] celMaterials; // drag your Cel materials in here

    // true = tint the texture per band (bonus mode), false = flat colour per band (basic mode)
    bool useTexture = true;

    // Light intensity (0-1) where bands 1, 2 and 3 start
    float t1 = 0.15f;
    float t2 = 0.45f;
    float t3 = 0.8f;

    // Bonus mode: darken/lighten multiplier per band
    float[] shades = { 0.3f, 0.6f, 1.0f, 1.3f };

    // Basic mode: hue per band
    float[] hues = { 0.65f, 0.6f, 0.55f, 0.15f };

    void Start()
    {
        Apply();
    }

    // Sends the current settings to every material
    void Apply()
    {
        foreach (Material m in celMaterials)
        {
            if (m == null)
            {
                continue;
            }

            // The shader wants a number, not a bool
            float useTextureValue;
            if (useTexture)
            {
                useTextureValue = 1f;
            }
            else
            {
                useTextureValue = 0f;
            }
            m.SetFloat("_UseTexture", useTextureValue);

            m.SetFloat("_Threshold1", t1);
            m.SetFloat("_Threshold2", t2);
            m.SetFloat("_Threshold3", t3);

            for (int i = 0; i < 4; i++)
            {
                m.SetFloat("_Shade" + i, shades[i]);

                // Each band is brighter than the last: 0.25, 0.5, 0.75, 1.0
                float brightness = 0.25f + 0.25f * i;
                Color bandColor = Color.HSVToRGB(hues[i], 0.6f, brightness);
                m.SetColor("_BandColor" + i, bandColor);
            }
        }
    }

    // Draws the panel every frame
    void OnGUI()
    {
        GUILayout.BeginArea(new Rect(10, 10, 300, 520), GUI.skin.box);
        GUILayout.Label("<b>Cel-Shader Controls</b>");

        useTexture = GUILayout.Toggle(useTexture, " Use texture colour (bonus mode)");

        GUILayout.Space(8);
        GUILayout.Label("Light intensity where each band starts:");
        t1 = Slider("Band 1", t1, 0f, 1f);
        t2 = Slider("Band 2", t2, 0f, 1f);
        t3 = Slider("Band 3", t3, 0f, 1f);

        // Keep the thresholds in order (t1 <= t2 <= t3)
        t2 = Mathf.Max(t2, t1);
        t3 = Mathf.Max(t3, t2);

        // Only show the sliders for the current mode
        GUILayout.Space(8);
        if (useTexture)
        {
            GUILayout.Label("Darken / lighten per band:");
            for (int i = 0; i < 4; i++)
            {
                shades[i] = Slider("Band " + i + " multiplier", shades[i], 0f, 2f);
            }
        }
        else
        {
            GUILayout.Label("Colour (hue) per band:");
            for (int i = 0; i < 4; i++)
            {
                hues[i] = Slider("Band " + i + " hue", hues[i], 0f, 1f);
            }
        }

        GUILayout.EndArea();

        // Only update the materials if something was changed
        if (GUI.changed)
        {
            Apply();
        }
    }

    // Draws a label showing the value, then a slider, and returns the new value
    float Slider(string label, float value, float min, float max)
    {
        GUILayout.Label(label + ": " + value.ToString("F2"));
        float newValue = GUILayout.HorizontalSlider(value, min, max);
        return newValue;
    }
}