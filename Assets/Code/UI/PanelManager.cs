using UnityEngine;

public class PanelManager : MonoBehaviour
{
    public GameObject selectionPanel;
    public GameObject carsPanel;
    public GameObject roadsPanel;
    
    public void ShowSelectionPanel()
    {
        selectionPanel.SetActive(true);
        carsPanel.SetActive(false);
        roadsPanel.SetActive(false);
    }
    
    public void ShowCarsPanel()
    {
        selectionPanel.SetActive(false);
        carsPanel.SetActive(true);
        roadsPanel.SetActive(false);
    }
    
    public void ShowRoadsPanel()
    {
        selectionPanel.SetActive(false);
        carsPanel.SetActive(false);
        roadsPanel.SetActive(true);
    }
}
