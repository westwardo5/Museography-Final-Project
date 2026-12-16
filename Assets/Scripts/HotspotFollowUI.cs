using UnityEngine;

public class HotspotFollowUI : MonoBehaviour
{
    public Transform worldTarget;          // The 3D hotspot position
    public RectTransform uiIcon;           // The UI Image RectTransform
    public Canvas canvas;                  // Your World Space or Screen Space Canvas
    public Camera cam;                     // The camera you're using

    void LateUpdate()
    {
        if (worldTarget == null || uiIcon == null || cam == null)
            return;

        // Convert world position to screen position
        Vector3 screenPos = cam.WorldToScreenPoint(worldTarget.position);

        // If behind camera, hide the icon
        if (screenPos.z < 0)
        {
            uiIcon.gameObject.SetActive(false);
            return;
        }

        uiIcon.gameObject.SetActive(true);

        // Convert screen position to canvas position
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvas.transform as RectTransform,
            screenPos,
            canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : cam,
            out Vector2 canvasPos
        );

        uiIcon.anchoredPosition = canvasPos;
    }
}

