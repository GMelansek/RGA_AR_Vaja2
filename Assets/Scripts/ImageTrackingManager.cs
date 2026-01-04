using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections.Generic;

public class ImageTrackingManager : MonoBehaviour
{
    [SerializeField] private ARTrackedImageManager trackedImageManager;
    [SerializeField] private GameObject[] arObjectsToPlace;
    
    private Dictionary<string, GameObject> arObjects = new Dictionary<string, GameObject>();
    private Dictionary<string, GameObject> spawnedObjects = new Dictionary<string, GameObject>();

    void Awake()
    {
        foreach (GameObject arObject in arObjectsToPlace)
        {
            if (arObject != null)
            {
                string cleanName = arObject.name;
                Debug.Log($"Prefab added: {cleanName}");
                arObjects.Add(cleanName, arObject);
            }
        }
    }

    void OnEnable()
    {
        trackedImageManager.trackablesChanged.AddListener(OnTrackedImagesChanged);
    }

    void OnDisable()
    {
        trackedImageManager.trackablesChanged.RemoveListener(OnTrackedImagesChanged);
    }

    private void OnTrackedImagesChanged(ARTrackablesChangedEventArgs<ARTrackedImage> eventArgs)
    {
        foreach (ARTrackedImage trackedImage in eventArgs.added)
        {
            UpdateTrackedImage(trackedImage);
        }

        foreach (ARTrackedImage trackedImage in eventArgs.updated)
        {
            UpdateTrackedImage(trackedImage);
        }

        foreach (var kvp in eventArgs.removed)
        {
            ARTrackedImage trackedImage = kvp.Value;
            string imageName = GetCleanImageName(trackedImage);
            if (!string.IsNullOrEmpty(imageName) && spawnedObjects.ContainsKey(imageName))
            {
                Destroy(spawnedObjects[imageName]);
                spawnedObjects.Remove(imageName);
            }
        }
    }

    private string GetCleanImageName(ARTrackedImage trackedImage)
    {
        if (trackedImage == null || trackedImage.referenceImage.name == null)
            return null;
            
        string fullName = trackedImage.referenceImage.name;
        int underscoreIndex = fullName.IndexOf('_');
        
        if (underscoreIndex > 0)
        {
            return fullName.Substring(0, underscoreIndex);
        }
        
        return fullName;
    }

    private void UpdateTrackedImage(ARTrackedImage trackedImage)
    {
        string imageName = GetCleanImageName(trackedImage);
        
        if (string.IsNullOrEmpty(imageName))
        {
            Debug.LogWarning("Image name is null or empty!");
            return;
        }
        
        Debug.Log($"Detected image: {imageName}");
        
        if (trackedImage.trackingState == TrackingState.Tracking && arObjects.ContainsKey(imageName))
        {
            if (!spawnedObjects.ContainsKey(imageName))
            {
                GameObject newObject = Instantiate(arObjects[imageName], trackedImage.transform);
                spawnedObjects.Add(imageName, newObject);
                Debug.Log($"Spawned: {imageName}");
            }
            else
            {
                spawnedObjects[imageName].transform.position = trackedImage.transform.position;
                spawnedObjects[imageName].transform.rotation = trackedImage.transform.rotation;
                spawnedObjects[imageName].SetActive(true);
            }
        }
        else if (trackedImage.trackingState == TrackingState.Limited && spawnedObjects.ContainsKey(imageName))
        {
            spawnedObjects[imageName].SetActive(false);
        }
    }
}