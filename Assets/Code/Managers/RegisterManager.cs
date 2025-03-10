using Code;
using TMPro;
using UnityEngine;

public class RegisterManager : MonoBehaviour
{

    public GameObject userNameInputField;
    public GameObject passwordInputField;
    public TextMeshProUGUI errorMessageText;
    
    // access fields from exampleApp
    private ExampleApp _exampleApp;

    void Start()
    {
        _exampleApp = ExampleApp.instance;
    }
    
    public void Register()
    {
        string email = userNameInputField.GetComponent<TMPro.TMP_InputField>().text;
        string password = passwordInputField.GetComponent<TMPro.TMP_InputField>().text;
        
        User user = new User
        {
            email = email,
            password = password
        };

        _exampleApp.Register(user);
    }
    
    public void ShowErrorMessage(string message)
    {
        errorMessageText.enabled = true;
        errorMessageText.text = message;
    }
}
