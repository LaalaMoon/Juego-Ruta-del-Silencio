using UnityEngine;
using TMPro;

public class PlayerInteraction : MonoBehaviour
{
    public float interactDistance = 3f;
    public Camera playerCamera;
    public TextMeshProUGUI interactText;

    private bool canInteract = false;
    private GameObject currentObject;

    void Update()
    {
        CheckForObject();

        if (canInteract && Input.GetKeyDown(KeyCode.E))
        {
            PickUpObject();
        }
    }

    void CheckForObject()
    {
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, interactDistance))
        {
            if (hit.collider.CompareTag("Interactable"))
            {
                currentObject = hit.collider.gameObject;
                interactText.gameObject.SetActive(true);
                canInteract = true;
                return;
            }
        }

        interactText.gameObject.SetActive(false);
        canInteract = false;
        currentObject = null;
    }

    void PickUpObject()
    {
         interactText.gameObject.SetActive(false);
        Destroy(currentObject);
        currentObject = null;
        canInteract = false;
        Debug.Log("Objeto recogido");
    }
}
