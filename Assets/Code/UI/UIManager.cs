using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject selectionPanel, loginPanel, registerPanel;

    public void ShowLogin()
    {
        selectionPanel.SetActive(false);
        loginPanel.SetActive(true);
        registerPanel.SetActive(false);
    }

    public void ShowRegister()
    {
        selectionPanel.SetActive(false);
        loginPanel.SetActive(false);
        registerPanel.SetActive(true);
    }

    public void ShowSelection()
    {
        selectionPanel.SetActive(true);
        loginPanel.SetActive(false);
        registerPanel.SetActive(false);
    }
}
