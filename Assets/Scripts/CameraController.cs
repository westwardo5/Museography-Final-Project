using JetBrains.Annotations;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
public class CameraController : MonoBehaviour
{
    public InputAction look;
    public CinemachineCamera ccam;
    public CinemachineFollowZoom zoom;
    public Transform pivot;
    public float mouseSensitivity; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       look.Disable();


    }

    // Update is called once per frame
    void Update()
    {
        if (Mouse.current == null) return;

        float currWidth = zoom.Width;

        Vector2 scroll = Mouse.current.scroll.ReadValue();
        if ((currWidth >= 0) && (currWidth <= 100))
        {
            zoom.Width = currWidth += scroll.y;
        }
        else
            zoom.Width = 0;

        float clickLeft = Mouse.current.leftButton.ReadValue();
        float clickRight = Mouse.current.rightButton.ReadValue();

        if (clickLeft > 0)
        {
            look.Enable();
        }

        Vector2 movement = Mouse.current.delta.ReadValue();
        Vector3 cameraForward = Camera.main.transform.forward;

        if (clickRight > 0)
        {
            float zoomFactor = zoom.Width * 0.1f;

            Vector3 right = Camera.main.transform.right;
            Vector3 up = Camera.main.transform.up;
            Vector3 pan =   (-movement.x * right + -movement.y * up) * zoomFactor / mouseSensitivity;
            pivot.position += pan; 
        }
       
    }
}
