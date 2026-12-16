using UnityEngine;
using UnityEngine.InputSystem;

public class Hotspot : MonoBehaviour
{

    public Camera cam;
    public ControlPages controlPages;
    public Vector3 coordinates; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        int hotspotMask = LayerMask.GetMask("Hotspot");

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());

            if (Physics.Raycast(ray, out RaycastHit hit, hotspotMask))
            {
                
                controlPages.HotspotClicked(hit.collider.name);
            }
        }
    }


    void OnClick()
    {
        Debug.Log("Test");
    }
}
