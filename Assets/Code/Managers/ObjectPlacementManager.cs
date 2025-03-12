using System.Collections.Generic;
using System.Linq;
using Code;
using UnityEngine;

public class ObjectPlacementManager : MonoBehaviour
{
    public List<GameObject> prefabs;
    private GameObject _currentObject;
    private bool _isPlacing = false;
    private ExampleApp _exampleApp;
    private int _selectedPrefabIndex;

    private async void Start()
    {
        _exampleApp = ExampleApp.instance;

        // Retrieve objects from api and create world objects for them
        var object2Ds = await _exampleApp.ReadObject2Ds();
        if (object2Ds != null)
        {
            LoadObjects(object2Ds);
        }
            
    }
    
    private void LoadObjects(List<Object2D> object2Ds)
    {
        foreach (var object2D in object2Ds)
        {
            if (object2D.prefabId < 0 || object2D.prefabId >= prefabs.Count)
            {
                Debug.LogError($"Invalid prefabId: {object2D.prefabId}. It must be between 0 and {prefabs.Count - 1}.");
                continue;
            }
            // Debug.Log(object2D.prefabId);
            // Debug.Log(prefabs.Count);
            //
            var prefab = prefabs[object2D.prefabId];
            var position = new Vector3(object2D.positionX, object2D.positionY, 0);
            var rotation = Quaternion.Euler(0, 0, object2D.rotationZ);
            var scale = new Vector3(object2D.scaleX, object2D.scaleY, 1);
            // var sortingLayer = object2D.sortingLayer;
            
            var obj = Instantiate(prefab, position, rotation);
            obj.transform.localScale = scale;
            // obj.GetComponent<SpriteRenderer>().sortingLayerName = sortingLayer.ToString();
        }
    }
    
    private void Update()
    {
        if (!_isPlacing || !_currentObject) return;
        // Move Object to follow the mouse
        Vector3 mousePosition = GetMouseWorldPosition();
        _currentObject.transform.position = mousePosition;

        // Place Object when left-clicking
        if (Input.GetMouseButtonDown(0))
        {
            PlaceObject();
        }
    }

    public void StartPlacingObject(int index)
    {
        if (_isPlacing) return;
        _selectedPrefabIndex = index;
        _currentObject = Instantiate(prefabs[index]);
        _isPlacing = true;
    }

    void PlaceObject()
    {
        if (_currentObject)
        {
            Debug.Log("Sorting Layer" + _currentObject.GetComponent<SpriteRenderer>().sortingLayerID);
            Object2D object2D = new Object2D
            {
                environmentId = _exampleApp.selectedEnvironmentId,
                prefabId = _selectedPrefabIndex,
                positionX = _currentObject.transform.position.x,
                positionY = _currentObject.transform.position.y,
                scaleX = _currentObject.transform.localScale.x,
                scaleY = _currentObject.transform.localScale.y,
                rotationZ = _currentObject.transform.rotation.eulerAngles.z,
                sortingLayer = _currentObject.GetComponent<SpriteRenderer>().sortingLayerID
            };
            
            // Log all object2D properties
            // Debug.Log("Object2D: " + object2D.environmentId + " " + object2D.prefabId + " " + object2D.positionX + " " + object2D.positionY + " " + object2D.scaleX + " " + object2D.scaleY + " " + object2D.rotationZ + " " + object2D.sortingLayer);
            object2D.id = null;
            
            _exampleApp.CreateObject2D(object2D);
            _currentObject = null; // Reset to allow a new Object to be placed
        }
        _isPlacing = false;
    }

    private Vector3 GetMouseWorldPosition()
    {
            Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            return new Vector3(mousePosition.x, mousePosition.y, 0f); // Keep z = 0 for 2D
    }
}