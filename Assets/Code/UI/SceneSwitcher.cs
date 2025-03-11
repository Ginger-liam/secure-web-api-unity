using UnityEngine;
using UnityEngine.SceneManagement;

namespace Code.UI
{
    public class SceneSwitcher : MonoBehaviour
    {
        public void GoToLogin()
        {
            SceneManager.LoadScene("LoginScene");
        }

        public void GoToRegister()
        {
            SceneManager.LoadScene("RegisterScene");
        }
        
        public void GoToAuthSelectionScene()
        {
            SceneManager.LoadScene("AuthSelectionScene");
        }
        
        public void GoToEnvironmentCreationScene()
        {
            SceneManager.LoadScene("EnvironmentCreationScene");
        }
        
        public void GoToEnvironmentSelectionScene()
        {
            SceneManager.LoadScene("EnvironmentSelectionScene");
        }
    }
}