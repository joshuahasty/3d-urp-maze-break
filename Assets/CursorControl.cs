using FishNet.Object;

using UnityEngine;
using UnityEngine.Rendering;

public class CursorControl : NetworkBehaviour
{
    float lastClickTime = 0f;
    float doubleClickThreshold = 0.2f;

    void Update()
    {
        if (!IsOwner) return;

        // Check if the Escape key is pressed
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            // Unlock the cursor and make it visible
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        // Check if the mouse button is clicked
        if (Input.GetMouseButtonDown(0))
        {
            if (Time.time - lastClickTime <= doubleClickThreshold)
            {
                // Lock the cursor to the center of the screen and hide it
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;

                lastClickTime = 0f;
            }
            else
            {
                lastClickTime = Time.time;
            }
        }
    }
}
