using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Raycast")]
    [SerializeField] private Transform rayOrigin;
    [SerializeField] private float interactDistance = 4f;
    [SerializeField] private LayerMask interactMask = ~0;
    [SerializeField] private KeyCode interactKey = KeyCode.E;

    [Header("Debug")]
    [SerializeField] private bool enableDebugLogs = true;

    private IInteractable currentInteractable;

    private void Awake()
    {
        if (rayOrigin == null && Camera.main != null)
        {
            rayOrigin = Camera.main.transform;
        }
    }

    private void Update()
    {
        UpdateCurrentInteractable();

        if (PressedInteractKey())
        {
            if (enableDebugLogs)
            {
                Debug.Log($"Tecla {interactKey} pressionada. Alvo atual: {(currentInteractable != null ? ((MonoBehaviour)currentInteractable).name : "nenhum")}");
            }

            if (currentInteractable != null)
            {
                currentInteractable.Interact(gameObject);
            }
        }
    }

    private void UpdateCurrentInteractable()
    {
        currentInteractable = null;

        if (rayOrigin == null)
        {
            if (enableDebugLogs) Debug.LogWarning("PlayerInteraction: rayOrigin está null!");
            return;
        }

        Ray ray = new Ray(rayOrigin.position, rayOrigin.forward);
        Debug.DrawRay(ray.origin, ray.direction * interactDistance, Color.yellow);

        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance, interactMask, QueryTriggerInteraction.Ignore))
        {
            IInteractable interactable = hit.collider.GetComponent<IInteractable>()
                                       ?? hit.collider.GetComponentInParent<IInteractable>();

            if (interactable != null)
            {
                currentInteractable = interactable;
            }
            else if (enableDebugLogs && Input.GetKeyDown(interactKey))
            {
                Debug.Log($"Acertou '{hit.collider.name}', mas não achou IInteractable nele nem nos pais.");
            }
        }
    }

    private bool PressedInteractKey()
    {
        if (Input.GetKeyDown(interactKey))
        {
            return true;
        }

        // Fallback caso esteja usando o novo Input System para a tecla E
        if (interactKey == KeyCode.E && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            return true;
        }

        return false;
    }

    private void OnDrawGizmosSelected()
    {
        if (rayOrigin == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(rayOrigin.position, rayOrigin.forward * interactDistance);
    }
}