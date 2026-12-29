using UnityEngine;

// Put this on the Main Camera. It runs the hallucination shader over the whole screen.
[RequireComponent(typeof(Camera))]
public class HallucinationEffect : MonoBehaviour
{
    public Shader shader;

    [Header("Effect Settings (tweak these live in Play mode)")]
    [Range(0f, 1f)]    public float intensity = 0.6f;         // overall strength of the effect
    [Range(0f, 0.1f)]  public float waveStrength = 0.02f;     // how far the screen wobbles
    [Range(1f, 50f)]   public float waveFrequency = 15f;      // how many wobbles across the screen
    [Range(0f, 0.05f)] public float chromaticOffset = 0.01f;  // how far apart the red/green/blue split
    [Range(0f, 0.02f)] public float blurSize = 0.004f;
    [Range(0f, 5f)]    public float hueSpeed = 1f;            // how fast the colours cycle
    [Range(0f, 0.1f)]  public float ghostOffset = 0.03f;      // how far the faded double image sits
    [Range(0f, 0.02f)] public float shakeAmount = 0.003f;

    private Material mat; // a material is needed to run a shader

    void Start()
    {
        // If no shader was dragged in, look it up by name
        if (shader == null)
        {
            shader = Shader.Find("Hidden/Hallucination");
        }

        mat = new Material(shader);
    }

    // Unity calls this after the camera finishes rendering the scene.
    // src = the rendered scene (render target), dest = the screen.
    void OnRenderImage(RenderTexture src, RenderTexture dest)
    {
        if (mat == null)
        {
            Graphics.Blit(src, dest); // no effect, just copy
            return;
        }

        // Send the current settings to the shader every frame, so Inspector changes show up live
        mat.SetFloat("_Intensity", intensity);
        mat.SetFloat("_WaveStrength", waveStrength);
        mat.SetFloat("_WaveFrequency", waveFrequency);
        mat.SetFloat("_ChromaticOffset", chromaticOffset);
        mat.SetFloat("_BlurSize", blurSize);
        mat.SetFloat("_HueSpeed", hueSpeed);
        mat.SetFloat("_GhostOffset", ghostOffset);
        mat.SetFloat("_ShakeAmount", shakeAmount);

        // Draws the scene onto a full-screen quad using our shader
        Graphics.Blit(src, dest, mat);
    }

    // Clean up the material we made, so it doesn't stay in memory
    void OnDestroy()
    {
        if (mat != null)
        {
            Destroy(mat);
        }
    }
}