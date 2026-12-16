using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.InputSystem;

public class ControlPages : MonoBehaviour
{
    public Transform pivot;
    Vector3 centerpoint; 
    Animator myAnimator;
    public Canvas canvas;
    public GameObject[] currPanels;
    int currentPanel;
    public float y_offset;
    public Vector3[] coordinateList; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myAnimator = GetComponent<Animator>();
        foreach (GameObject panel in currPanels) 
        {
        panel.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            bool current = myAnimator.GetBool("isPaused");
            myAnimator.SetBool("isPaused", !current);
        }

        
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            currPanels[currentPanel].SetActive(false);
        }



    }


    public void HotspotClicked(string objectName)
    {
        if (objectName == "BW")
        {
            currentPanel = 0;
        }

        if (objectName == "CW")
        {
            currentPanel = 3;
        }

        if (objectName == "LP")
        {
            currentPanel = 1;
        }

        if (objectName == "SP")
        {
            currentPanel = 2; 
        }

        foreach (GameObject panel in currPanels)
        {
            panel.SetActive(false);
        }
        

        currPanels[currentPanel].SetActive(true);

        pivot.position = coordinateList[currentPanel];

    }

}
