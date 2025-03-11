using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Code.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Code
{
    public class ExampleApp : MonoBehaviour
    {
        public string selectedEnvironmentId;
        // [Header("Test data")]
        // public User user;
        // public Environment2D environment2D;
        public Object2D object2D;
        // public GameObject chair;

        [Header("Dependencies")]
        public UserApiClient userApiClient;
        public Environment2DApiClient enviroment2DApiClient;
        public Object2DApiClient object2DApiClient;

        public static ExampleApp instance;

        void Awake()
        {
            if (instance == null)
            {
                instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject); // Destroy duplicates
            }
        }
    
        #region Login

        [ContextMenu("User/Register")]
        public async void Register(User user)
        {
            IWebRequestReponse webRequestResponse = await userApiClient.Register(user);

            switch (webRequestResponse)
            {
                case WebRequestData<string> dataResponse:
                    Debug.Log("Register succes!");
                    SceneManager.LoadScene("EnvironmentSelectionScene");
                    break;
                case WebRequestError errorResponse:
                    string errorMessage = errorResponse.ErrorMessage;
                    Debug.Log("Register error: " + errorMessage);
                    
                    RegisterManager registerManager = FindFirstObjectByType<RegisterManager>();
                    if (registerManager != null)
                    {
                        registerManager.ShowErrorMessage("Something went wrong...");
                    }
                    break;
                default:
                    throw new NotImplementedException("No implementation for webRequestResponse of class: " + webRequestResponse.GetType());
            }
        }

        [ContextMenu("User/Login")]
        public async void Login(User user)
        {
            IWebRequestReponse webRequestResponse = await userApiClient.Login(user);

            switch (webRequestResponse)
            {
                case WebRequestData<string> dataResponse:
                    Debug.Log(dataResponse);
                    // switch scene
                    SceneManager.LoadScene("EnvironmentSelectionScene");
                    break;
                case WebRequestError errorResponse:
                    string errorMessage = errorResponse.ErrorMessage;
                    Debug.Log("Login error: " + errorMessage);
                    
                    LoginManager loginManager = FindFirstObjectByType<LoginManager>();
                    if (loginManager != null)
                    {
                        loginManager.ShowErrorMessage("Something went wrong...");
                    }
                    break;
                default:
                    throw new NotImplementedException("No implementation for webRequestResponse of class: " + webRequestResponse.GetType());
            }
        }

        #endregion

        #region Environment

        [ContextMenu("Environment2D/Read all")]
        public async Task<List<Environment2D>> ReadEnvironment2Ds()
        {
            IWebRequestReponse webRequestResponse = await enviroment2DApiClient.ReadEnvironment2Ds();

            switch (webRequestResponse)
            {
                case WebRequestData<List<Environment2D>> dataResponse:
                    List<Environment2D> environment2Ds = dataResponse.Data;
                    // TODO: only retrieve environments for logged in user
                    // Debug.Log("List of environment2Ds: ");
                    // environment2Ds.ForEach(environment2D => Debug.Log(environment2D.id));
                    return environment2Ds;
                case WebRequestError errorResponse:
                    string errorMessage = errorResponse.ErrorMessage;
                    Debug.Log("Read environment2Ds error: " + errorMessage);
                    // TODO: Handle error scenario. Show the error message to the user.
                    return null;
                default:
                    throw new NotImplementedException("No implementation for webRequestResponse of class: " + webRequestResponse.GetType());
            }
        }

        [ContextMenu("Environment2D/Create")]
        public async void CreateEnvironment2D(Environment2D environment2D)
        {
            IWebRequestReponse webRequestResponse = await enviroment2DApiClient.CreateEnvironment(environment2D);

            switch (webRequestResponse)
            {
                case WebRequestData<Environment2D> dataResponse:
                    SceneManager.LoadScene("EnvironmentSelectionScene");
                    break;
                case WebRequestError errorResponse:
                    string errorMessage = errorResponse.ErrorMessage;
                    Debug.Log("Create environment2D error: " + errorMessage);
                    
                    EnvironmentCreationManager environmentCreationManager = FindFirstObjectByType<EnvironmentCreationManager>();
                    if (environmentCreationManager != null)
                    {
                        environmentCreationManager.ShowErrorMessage("Something went wrong...");
                    }
                    break;
                default:
                    throw new NotImplementedException("No implementation for webRequestResponse of class: " + webRequestResponse.GetType());
            }
        }

        [ContextMenu("Environment2D/Delete")]
        public async void DeleteEnvironment2D(string environment2DId)
        {
            IWebRequestReponse webRequestResponse = await enviroment2DApiClient.DeleteEnvironment(environment2DId);

            switch (webRequestResponse)
            {
                case WebRequestData<string> dataResponse:
                    string responseData = dataResponse.Data;
                    // TODO: Handle succes scenario.
                    break;
                case WebRequestError errorResponse:
                    string errorMessage = errorResponse.ErrorMessage;
                    Debug.Log("Delete environment error: " + errorMessage);
                    // TODO: Handle error scenario. Show the errormessage to the user.
                    break;
                default:
                    throw new NotImplementedException("No implementation for webRequestResponse of class: " + webRequestResponse.GetType());
            }
        }

        #endregion Environment

        #region Object2D

        [ContextMenu("Object2D/Read all")]
        public async void ReadObject2Ds()
        {
            IWebRequestReponse webRequestResponse = await object2DApiClient.ReadObject2Ds(object2D.environmentId);

            switch (webRequestResponse)
            {
                case WebRequestData<List<Object2D>> dataResponse:
                    List<Object2D> object2Ds = dataResponse.Data;
                    Debug.Log("List of object2Ds: " + object2Ds);
                    object2Ds.ForEach(object2D =>
                    {
                        Debug.Log(object2D.id);
                        CreateWorldObject(object2D); // Create a new world object for each Object2D
                    });
                    // TODO: Succes scenario. Show the enviroments in the UI
                    break;
                case WebRequestError errorResponse:
                    string errorMessage = errorResponse.ErrorMessage;
                    Debug.Log("Read object2Ds error: " + errorMessage);
                    // TODO: Error scenario. Show the errormessage to the user.
                    break;
                default:
                    throw new NotImplementedException("No implementation for webRequestResponse of class: " + webRequestResponse.GetType());
            }
        }

        [ContextMenu("Object2D/Create")]
        public async void CreateObject2D()
        {
            IWebRequestReponse webRequestResponse = await object2DApiClient.CreateObject2D(object2D);

            switch (webRequestResponse)
            {
                case WebRequestData<Object2D> dataResponse:
                    object2D.id = dataResponse.Data.id;
                    // TODO: Handle succes scenario.
                    break;
                case WebRequestError errorResponse:
                    string errorMessage = errorResponse.ErrorMessage;
                    Debug.Log("Create Object2D error: " + errorMessage);
                    // TODO: Handle error scenario. Show the errormessage to the user.
                    break;
                default:
                    throw new NotImplementedException("No implementation for webRequestResponse of class: " + webRequestResponse.GetType());
            }
        }

        [ContextMenu("Object2D/Update")]
        public async void UpdateObject2D()
        {
            IWebRequestReponse webRequestResponse = await object2DApiClient.UpdateObject2D(object2D);

            switch (webRequestResponse)
            {
                case WebRequestData<string> dataResponse:
                    string responseData = dataResponse.Data;
                    // TODO: Handle succes scenario.
                    break;
                case WebRequestError errorResponse:
                    string errorMessage = errorResponse.ErrorMessage;
                    Debug.Log("Update object2D error: " + errorMessage);
                    // TODO: Handle error scenario. Show the errormessage to the user.
                    break;
                default:
                    throw new NotImplementedException("No implementation for webRequestResponse of class: " + webRequestResponse.GetType());
            }
        }

        private void CreateWorldObject(Object2D object2D)
        {
            // GameObject newObject = Instantiate(chair);
            // newObject.transform.position = new Vector3(object2D.positionX, object2D.positionY, 0);
            // newObject.transform.localScale = new Vector3(object2D.scaleX, object2D.scaleY, 1);
            // newObject.transform.rotation = Quaternion.Euler(0, 0, object2D.rotationZ);
            // Set other properties as needed
        }

        #endregion

    }
}
