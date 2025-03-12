using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using Code;
using UnityEngine.SceneManagement;

public class EnvironmentSelectionManager : MonoBehaviour
{
    [SerializeField] private GameObject environmentButtonPrefab; // Prefab for environment buttons
    [SerializeField] private Transform contentPanel;             // ScrollView's Content transform
    // [SerializeField] private Button createNewButton;             // Button to create new environment

    // private List<> environments = new List<EnvironmentData>();
    private List<Environment2D> environments = new List<Environment2D>(); // Replace with actual environment data class
    private Environment2DApiClient _environment2dApiClient;
    private ExampleApp _exampleApp;
    // private GameObject apiClient;
    void Start()
    {
        // GameObject buttonObj = Instantiate(environmentButtonPrefab, contentPanel);
        // buttonObj.GetComponent<Button>().onClick.AddListener(() => Debug.Log("Button Clicked!"));
        
        _exampleApp = ExampleApp.instance;
        
        if (_exampleApp != null)
        {
            LoadEnvironments();
        }
    }
    
    async void LoadEnvironments()
    {
        environments = await _exampleApp.ReadEnvironment2Ds();
        PopulateEnvironmentList();
    }
    
    void PopulateEnvironmentList()
    {
        // Clear existing buttons
        foreach (Transform child in contentPanel)
        {
            Destroy(child.gameObject);
        }
    
        // check if environments is not empty
        if (environments == null)
        {
            Debug.Log("Environments is null");
            return;
        }
        
        // Create a button for each environment
        foreach (var environment in environments)
        {
            GameObject buttonObj = Instantiate(environmentButtonPrefab, contentPanel);
            buttonObj.tag = "EnvironmentButton";
            buttonObj.GetComponent<Button>().name = environment.id;
            buttonObj.GetComponentInChildren<TextMeshProUGUI>().text = environment.name;
            buttonObj.GetComponent<Button>().onClick.AddListener(() => OnEnvironmentSelected(environment.id));
            // Debug.Log($"Listener added for environment: {environment.id}");
        }
    }
    
    void OnEnvironmentSelected(string environmentId)
    {
        // Store the selected environment ID (e.g., in PlayerPrefs or a static class)
        // PlayerPrefs.SetInt("SelectedEnvironmentId", environmentId);
        _exampleApp.selectedEnvironmentId = environmentId;
        SceneManager.LoadScene("EnvironmentDetailScene");
    }

    // void OnCreateNewEnvironment()
    // {
    //     // Open a popup or switch to a creation screen (see Step 5)
    //     Debug.Log("Create new environment clicked!");
    // }
}