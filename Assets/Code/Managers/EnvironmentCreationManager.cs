using Code;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EnvironmentCreationManager : MonoBehaviour
{
    public GameObject environmentNameInputField;
    public TMPro.TextMeshProUGUI errorMessageText;
    private ExampleApp _exampleApp;

    void Start()
    {
        _exampleApp = ExampleApp.instance;
    }
    
    public void CreateEnvironment()
    {
        string environmentName = environmentNameInputField.GetComponent<TMPro.TMP_InputField>().text;
        Debug.Log($"Creating environment with name: {environmentName}");
        
        Environment2D environment = new Environment2D
        {
            name = environmentName,
            // TODO: Set other properties
            maxLength = 10,
            maxHeight = 10
        };
        
        _exampleApp.CreateEnvironment2D(environment);
    }
    
    public void ShowErrorMessage(string message)
    {
        errorMessageText.enabled = true;
        errorMessageText.text = message;
    }
}
