using UnityEngine;

/// <summary>
/// Gestisce l'interazione del player con gli oggetti (raycast da centro schermo)
/// </summary>
public class PlayerInteractor : MonoBehaviour
{
    [Header("Configurazione Interazione")]
    public float interactDistance = 4f;
    public LayerMask interactLayerMask = -1;

    private Camera playerCamera;

    private void Awake()
    {
        playerCamera = Camera.main;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            TryInteract();
        }
    }

    /// <summary>
    /// Esegue raycast da centro schermo per interagire con collectible
    /// </summary>
    private void TryInteract()
    {
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        
        if (Physics.Raycast(ray, out RaycastHit hit, interactDistance, interactLayerMask))
        {
            Collectible3D collectible = hit.collider.GetComponent<Collectible3D>();
            
            if (collectible != null)
            {
                collectible.Collect();
            }
        }
        else
        {
            // Prova senza layer mask se non impostata
            if (Physics.Raycast(ray, out hit, interactDistance))
            {
                Collectible3D collectible = hit.collider.GetComponent<Collectible3D>();
                
                if (collectible != null)
                {
                    collectible.Collect();
                }
            }
        }
    }
}
