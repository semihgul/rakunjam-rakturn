using Unity.VisualScripting;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    [SerializeField] Camera playCamera;
    [SerializeField] float gameplayFOV = 100f;
    void Start()
    {
        playCamera = FindAnyObjectByType<Camera>();
        if (playCamera == null)
        {
            Debug.LogError("Camera not found");
        }
        
        EvntManager.StartListening<Transform>("SetCameraPose", SetCameraPose);
    }

    void SetCameraPose(Transform targetTransform)
    {
        playCamera.transform.position = targetTransform.position;
        playCamera.transform.rotation = targetTransform.rotation;
        playCamera.fieldOfView = gameplayFOV;
        
    }
}
