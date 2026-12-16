using UnityEngine;
using UnityEngine.EventSystems;

public class HotspotUI : MonoBehaviour
{
    public ControlPages pageController;
    public string hotspotID;

    public void OnPointerClick(PointerEventData eventData)
    {
        //pageController.HotspotClicked(hotspotID);
    }
}
