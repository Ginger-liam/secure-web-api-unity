using System;
using Code;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class EnvironmentDeletionManager : MonoBehaviour
{
    public GameObject deleteButton;
    private GameObject[] _environmentButtons;
    private Boolean _deleteMode = false;
    private ExampleApp _exampleApp;
    
    void Start()
    {
        _exampleApp = ExampleApp.instance;
    }
    
    
    public void ToggleDeleteMode()
    {
        if (_deleteMode)
        {
            deleteButton.GetComponent<Image>().color = new Color(1f, 1f, 1f);
            ExitDeleteMode();
        }
        else
        {
            deleteButton.GetComponent<Image>().color = new Color(1f, 0.5f, 0.5f);
            EnterDeleteMode();
        }
    }
    
    private void ExitDeleteMode()
    {
        _deleteMode = false;
        _environmentButtons = GameObject.FindGameObjectsWithTag("EnvironmentButton");
        foreach (var button in _environmentButtons)
        {
            button.GetComponent<Button>().onClick.RemoveAllListeners();
            button.GetComponent<Image>().color = new Color(1f, 1f, 1f);
            
            // Add a listener to each button to select the environment
            button.GetComponent<Button>().onClick.AddListener(() =>
            {
                string environmentId = button.GetComponent<Button>().name;
                OnEnvironmentSelected(environmentId);
                Debug.Log($"Selected environment with ID: {environmentId}");
            });
        }
    }
    
    private void EnterDeleteMode()
    {
        _deleteMode = true;
        _environmentButtons = GameObject.FindGameObjectsWithTag("EnvironmentButton");
        foreach (var button in _environmentButtons)
        {
            button.GetComponent<Button>().onClick.RemoveAllListeners();
            button.GetComponent<Image>().color = new Color(1f, 0.5f, 0.5f);
            
            // Add a listener to each button to delete the environment
            button.GetComponent<Button>().onClick.AddListener(() =>
            {
                string environmentId = button.GetComponent<Button>().name;
                DeleteEnvironment(environmentId);
            });
        }
    }
    
    void OnEnvironmentSelected(string environmentId)
    {
        // Store the selected environment ID (e.g., in PlayerPrefs or a static class)
        // PlayerPrefs.SetInt("SelectedEnvironmentId", environmentId);
        _exampleApp.selectedEnvironmentId = environmentId;
        SceneManager.LoadScene("EnvironmentDetailScene");
    }
    
    void DeleteEnvironment(string environmentId)
    {
        _exampleApp.DeleteEnvironment2D(environmentId);
        SceneManager.LoadScene("EnvironmentSelectionScene");
        Debug.Log($"Deleting environment with ID: {environmentId}");
    }
}

