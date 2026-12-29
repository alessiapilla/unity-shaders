using UnityEngine;
using UnityEngine.Rendering;

// Builds a colourful closed room with floating, spinning objects and coloured lights.
// The room is built when you press Play.
public class ColourfulRoom : MonoBehaviour
{
    public Vector3 roomSize = new Vector3(20, 8, 20);
    public Texture[] wallTextures; // drag your colourful textures in here
    public int objectCount = 25;

    // Info about each floating object, so Update can move it
    Transform[] objs;
    Vector3[] basePos;    // where it floats around
    Vector3[] spinAxes;   // which way it spins
    float[] bobOffsets;   // so they don't all bob up and down in sync

    void Start()
    {
        BuildRoom();
        SpawnObjects();
        AddLights();
    }

    // Makes a new material with a colour, and a texture if one is given
    Material MakeMat(Color c, Texture tex, Vector2 tiling)
    {
        Material m = new Material(Shader.Find("Standard"));
        m.color = c;

        if (tex != null)
        {
            m.mainTexture = tex;
            m.mainTextureScale = tiling; // how many times the texture repeats
        }

        return m;
    }

    // Makes one wall (a flattened cube) and gives it a texture or a colour
    void MakeWall(string name, Vector3 pos, Vector3 scale, int index, Vector2 tiling)
    {
        GameObject w = GameObject.CreatePrimitive(PrimitiveType.Cube);
        w.name = name;
        w.transform.SetParent(transform);
        w.transform.localPosition = pos;
        w.transform.localScale = scale;

        // Pick a texture from the list, looping back to the start if there are more walls than textures
        Texture tex = null;
        if (wallTextures != null && wallTextures.Length > 0)
        {
            tex = wallTextures[index % wallTextures.Length];
        }

        // With a texture, use white so the texture shows its real colours.
        // Without one, give each wall its own colour around the colour wheel.
        Color col;
        if (tex != null)
        {
            col = Color.white;
        }
        else
        {
            col = Color.HSVToRGB(index / 6f, 0.7f, 0.9f);
        }

        Renderer r = w.GetComponent<Renderer>();
        r.material = MakeMat(col, tex, tiling);
        r.shadowCastingMode = ShadowCastingMode.Off; // so the ceiling doesn't block the sun
    }

    // Builds the floor, ceiling and four walls
    void BuildRoom()
    {
        float x = roomSize.x;
        float y = roomSize.y;
        float z = roomSize.z;
        float t = 0.2f; // wall thickness

        // Each wall is moved out by half its thickness so the inside of the room is exactly roomSize
        MakeWall("Room Floor",   new Vector3(0, -t / 2, 0),             new Vector3(x, t, z), 0, new Vector2(4, 4));
        MakeWall("Room Ceiling", new Vector3(0, y + t / 2, 0),          new Vector3(x, t, z), 1, new Vector2(4, 4));
        MakeWall("Wall North",   new Vector3(0, y / 2, z / 2 + t / 2),  new Vector3(x, y, t), 2, new Vector2(4, 2));
        MakeWall("Wall South",   new Vector3(0, y / 2, -z / 2 - t / 2), new Vector3(x, y, t), 3, new Vector2(4, 2));
        MakeWall("Wall East",    new Vector3(x / 2 + t / 2, y / 2, 0),  new Vector3(t, y, z), 4, new Vector2(4, 2));
        MakeWall("Wall West",    new Vector3(-x / 2 - t / 2, y / 2, 0), new Vector3(t, y, z), 5, new Vector2(4, 2));
    }

    // Creates the floating objects at random spots in the room
    void SpawnObjects()
    {
        // Fixed seed so the "random" layout is the same every time you press Play
        Random.InitState(42);

        PrimitiveType[] types = { PrimitiveType.Sphere, PrimitiveType.Cube,
                                  PrimitiveType.Capsule, PrimitiveType.Cylinder };

        objs = new Transform[objectCount];
        basePos = new Vector3[objectCount];
        spinAxes = new Vector3[objectCount];
        bobOffsets = new float[objectCount];

        for (int i = 0; i < objectCount; i++)
        {
            // Cycle through the shapes: sphere, cube, capsule, cylinder, sphere, ...
            GameObject go = GameObject.CreatePrimitive(types[i % types.Length]);
            go.name = "Floating " + i;
            go.transform.SetParent(transform);

            // Random position, kept away from the walls, floor and ceiling
            float posX = Random.Range(-roomSize.x / 2 + 2, roomSize.x / 2 - 2);
            float posY = Random.Range(0.7f, roomSize.y - 1.5f);
            float posZ = Random.Range(-roomSize.z / 2 + 2, roomSize.z / 2 - 2);
            go.transform.position = new Vector3(posX, posY, posZ);

            // Random size and starting rotation
            go.transform.localScale = Vector3.one * Random.Range(0.6f, 1.8f);
            go.transform.rotation = Random.rotation;

            // Random bright colour
            Color col = Color.HSVToRGB(Random.value, 0.85f, 1f);
            go.GetComponent<Renderer>().material = MakeMat(col, null, Vector2.one);

            // Save what Update needs to move this object
            objs[i] = go.transform;
            basePos[i] = go.transform.position;
            spinAxes[i] = Random.onUnitSphere;
            bobOffsets[i] = Random.Range(0f, 6.28f); // 6.28 is about one full sine wave (2 * pi)
        }
    }

    // Adds four coloured point lights near the corners of the room
    void AddLights()
    {
        Color[] cols = { new Color(1f, 0.3f, 0.3f),   // red
                         new Color(0.3f, 1f, 1f),     // cyan
                         new Color(1f, 1f, 0.3f),     // yellow
                         new Color(1f, 0.3f, 1f) };   // magenta

        float h = roomSize.y * 0.75f; // height of the lights
        float ox = roomSize.x / 4;    // how far out from the centre on x
        float oz = roomSize.z / 4;    // how far out from the centre on z

        Vector3[] spots = { new Vector3(ox, h, oz),  new Vector3(-ox, h, oz),
                            new Vector3(ox, h, -oz), new Vector3(-ox, h, -oz) };

        for (int i = 0; i < 4; i++)
        {
            GameObject go = new GameObject("Coloured Light " + i);
            go.transform.SetParent(transform);
            go.transform.position = spots[i];

            Light l = go.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = cols[i];
            l.range = roomSize.x * 0.75f;
            l.intensity = 2f;
        }
    }

    // Spin and bob the floating objects so there's lots of motion for the effect
    void Update()
    {
        for (int i = 0; i < objs.Length; i++)
        {
            // Spin at 40 degrees per second around this object's own axis
            objs[i].Rotate(spinAxes[i] * 40f * Time.deltaTime);

            // Move up and down by up to 0.3 around its starting spot
            float bob = Mathf.Sin(Time.time + bobOffsets[i]) * 0.3f;
            objs[i].position = basePos[i] + Vector3.up * bob;
        }
    }
}