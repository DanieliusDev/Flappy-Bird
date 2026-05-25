using UnityEngine;

public class DestroyOnCameraExit : MonoBehaviour
{
    private Renderer[] renderers;
    private bool hasEnteredCamera = false;

    private void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>();
    }

    private void Update()
    {
        bool isVisible = false;

        foreach (var r in renderers)
        {
            if (r.isVisible)
            {
                isVisible = true;
                break;
            }
        }

        // Check if the object has entered the camera view for the first time
        if (!hasEnteredCamera && isVisible)
        {
            hasEnteredCamera = true;
        }

        // Destroy the object if it has exited the camera view after entering
        if (hasEnteredCamera && !isVisible)
        {
            Destroy(gameObject);
        }
    }
}
