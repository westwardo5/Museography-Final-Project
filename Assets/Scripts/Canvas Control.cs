using UnityEngine;

public class CanvasControl : MonoBehaviour
{
    public Camera cam;

    void LateUpdate()
    {
        if (cam == null) return;
        transform.rotation = cam.transform.rotation;
    }
}
