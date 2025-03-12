using System.Text.RegularExpressions;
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
    
    public bool IsPasswordValid(string password)
    {
        if (password.Length < 10)
        {
            return false;
        }

        bool hasLowerChar = Regex.IsMatch(password, "[a-z]");
        bool hasUpperChar = Regex.IsMatch(password, "[A-Z]");
        bool hasDigit = Regex.IsMatch(password, "[0-9]");
        bool hasNonAlphanumericChar = Regex.IsMatch(password, "[^a-zA-Z0-9]");

        return hasLowerChar && hasUpperChar && hasDigit && hasNonAlphanumericChar;
    }
    
    public void Register()
    {
        string email = userNameInputField.GetComponent<TMPro.TMP_InputField>().text;
        string password = passwordInputField.GetComponent<TMPro.TMP_InputField>().text;
        
        if (!IsPasswordValid(password))
        {
            // short error message
            ShowErrorMessage("Password does not meet the requirements");
            return;
        }
        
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
