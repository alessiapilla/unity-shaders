using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

// Up/Down arrows = move forward/back
// Left/Right arrows = turn left/right
// Q/E = move down/up
// B = instantly turn around 180 degrees
// Hold RIGHT mouse = look around freely
// Shift = faster
// The camera is kept inside the room.
public class FlyCamera : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float turnSpeed = 90f; // degrees per second with the arrow keys
    public float lookSensitivity = 2f;
    public Vector3 boundsMin = new Vector3(-9.5f, 0.5f, -9.5f);
    public Vector3 boundsMax = new Vector3(9.5f, 7.5f, 9.5f);

    float yaw;   // left/right angle
    float pitch; // up/down angle

    void Start()
    {
        // Start from whatever way the camera is already facing
        Vector3 e = transform.eulerAngles;
        yaw = e.y;

        // Unity gives angles from 0 to 360, so looking slightly up shows as e.g. 350.
        // Change that to -10 so the up/down limits below work properly.
        if (e.x > 180)
        {
            pitch = e.x - 360;
        }
        else
        {
            pitch = e.x;
        }
    }

    void Update()
    {
        // --- Read input ---
        float forward = 0;  // +1 forward, -1 back
        float vertical = 0; // +1 up, -1 down
        float turn = 0;     // +1 right, -1 left
        Vector2 mouse = Vector2.zero;
        bool look = false;
        bool fast = false;
        bool turnAround = false;

        // Unity has two input systems, so this uses whichever one the project has turned on
#if ENABLE_INPUT_SYSTEM
        // New Input System
        Keyboard kb = Keyboard.current;
        Mouse ms = Mouse.current;

        if (kb != null)
        {
            if (kb.upArrowKey.isPressed)
            {
                forward += 1;
            }
            if (kb.downArrowKey.isPressed)
            {
                forward -= 1;
            }
            if (kb.rightArrowKey.isPressed)
            {
                turn += 1;
            }
            if (kb.leftArrowKey.isPressed)
            {
                turn -= 1;
            }
            if (kb.eKey.isPressed)
            {
                vertical += 1;
            }
            if (kb.qKey.isPressed)
            {
                vertical -= 1;
            }

            fast = kb.leftShiftKey.isPressed;
            turnAround = kb.bKey.wasPressedThisFrame; // only true on the frame B goes down
        }

        if (ms != null)
        {
            look = ms.rightButton.isPressed;
            mouse = ms.delta.ReadValue() * 0.1f; // scaled down to feel like the old system
        }
#else
        // Old Input Manager
        if (Input.GetKey(KeyCode.UpArrow))
        {
            forward += 1;
        }
        if (Input.GetKey(KeyCode.DownArrow))
        {
            forward -= 1;
        }
        if (Input.GetKey(KeyCode.RightArrow))
        {
            turn += 1;
        }
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            turn -= 1;
        }
        if (Input.GetKey(KeyCode.E))
        {
            vertical += 1;
        }
        if (Input.GetKey(KeyCode.Q))
        {
            vertical -= 1;
        }

        fast = Input.GetKey(KeyCode.LeftShift);
        turnAround = Input.GetKeyDown(KeyCode.B); // only true on the frame B goes down
        look = Input.GetMouseButton(1);           // 1 = right mouse button
        mouse = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
#endif

        // --- Rotation ---
        // Arrow-key turning
        yaw += turn * turnSpeed * Time.deltaTime;

        // B = face the other way
        if (turnAround)
        {
            yaw += 180f;
        }

        // Mouse look (only while right mouse is held)
        if (look)
        {
            yaw += mouse.x * lookSensitivity;
            pitch -= mouse.y * lookSensitivity;
            pitch = Mathf.Clamp(pitch, -85f, 85f); // stop it flipping upside down
        }

        transform.rotation = Quaternion.Euler(pitch, yaw, 0);

        // --- Movement ---
        // Move the way you're facing, but stay level (looking down doesn't fly you into the floor)
        Vector3 flatForward = Quaternion.Euler(0, yaw, 0) * Vector3.forward;
        Vector3 dir = flatForward * forward + Vector3.up * vertical;

        // Shift doubles the speed
        float speed = moveSpeed;
        if (fast)
        {
            speed = moveSpeed * 2f;
        }

        Vector3 p = transform.position + dir * speed * Time.deltaTime;

        // Stay inside the room
        p.x = Mathf.Clamp(p.x, boundsMin.x, boundsMax.x);
        p.y = Mathf.Clamp(p.y, boundsMin.y, boundsMax.y);
        p.z = Mathf.Clamp(p.z, boundsMin.z, boundsMax.z);
        transform.position = p;
    }
}