using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class MenuController : MonoBehaviour
{
    public GameObject startScreen;
    public GameObject page1;
    public GameObject page2;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        page1.SetActive(false);
        page2.SetActive(false);
        startScreen.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void BeginButton ()
    {
        startScreen.SetActive(false);
        page1.SetActive(true);
    }

    public void NextButton ()
    {
        page1.SetActive(false);
        page2.SetActive(true);
    }

    public void EnterButton ()
    {
        SceneManager.LoadScene(1);
    }
}

    
