using UnityEngine;
using UnityEngine.InputSystem;
public class CameraRaycaster : MonoBehaviour
{
    public Camera viewCamera;
    public float maxDistance = 5f;

    public LayerMask interactLayerMask = 0;

     IInteractable current;

    void OnEnable()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (viewCamera == null) viewCamera = Camera.main;
        if (viewCamera == null) return;

        Ray ray = new Ray(viewCamera.transform.position, viewCamera.transform.forward);
        IInteractable hit = null;
        float rayLength = maxDistance;

        if (Physics.Raycast(ray, out RaycastHit info, maxDistance, interactLayerMask))
        {
            hit = info.collider.GetComponentInParent<IInteractable>();
            rayLength = info.distance;
        }
        Debug.DrawRay(ray.origin, ray.direction * rayLength, Color.red);

        if (hit != current)
        {
            current?.OnHoverExit();
            hit?.OnHoverEnter();
            current = hit;
        }

        if (current != null && Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
            current.OnClick();

        // Sağ tık: Targeting mode iptal
        if (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame)
        {
            BattleUIManager uiManager = FindAnyObjectByType<BattleUIManager>();
            if (uiManager != null)
            {
                uiManager.CancelTargeting();
            }
        }
    }
}
