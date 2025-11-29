using UnityEngine;
using TMPro;

public class EnterTaxiSimple : MonoBehaviour
{
    [Header("Referencias (arrastrar en el Inspector)")]
    public GameObject player;                 // Player completo (capsula/FPS)
    public Camera playerCamera;               // ÚNICA cámara que tienes
    public Transform driverSeat;              // Lugar donde se colocará la cámara al conducir
    public TextMeshProUGUI interactText;      // Texto UI "Presiona E..."
    


    bool isNear = false;
    bool isInTaxi = false;

    Transform originalCamParent = null;
    Vector3 originalCamLocalPos;
    Quaternion originalCamLocalRot;

    Renderer[] playerRenderers;

    // ➤ Referencia al script de conducir
    TaxiDriveSimple driveScript;

    void Start()
    {
        if (interactText != null) interactText.gameObject.SetActive(false);
        if (player != null)
            playerRenderers = player.GetComponentsInChildren<Renderer>(true);

        // Obtener el script de conducir desde el taxi
        driveScript = GetComponentInParent<TaxiDriveSimple>();
    }

    void Update()
    {
        if (isNear && !isInTaxi && Input.GetKeyDown(KeyCode.E))
        {
            EnterTaxi();
        }

        if (isInTaxi && Input.GetKeyDown(KeyCode.Q))
        {
            ExitTaxi();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isNear = true;
            if (!isInTaxi && interactText != null)
            {
                interactText.text = "Presiona E para entrar al taxi";
                interactText.gameObject.SetActive(true);
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            isNear = false;
            if (!isInTaxi && interactText != null)
                interactText.gameObject.SetActive(false);
        }
    }

    void EnterTaxi()
    {
        if (playerCamera == null)
        {
            Debug.LogError("No hay cámara asignada.");
            return;
        }
        if (driverSeat == null)
        {
            Debug.LogError("driverSeat no asignado.");
            return;
        }

        if (interactText != null) interactText.gameObject.SetActive(false);

        originalCamParent = playerCamera.transform.parent;
        originalCamLocalPos = playerCamera.transform.localPosition;
        originalCamLocalRot = playerCamera.transform.localRotation;

        // Mover la cámara al asiento del conductor
        playerCamera.transform.SetParent(driverSeat, false);
        playerCamera.transform.localPosition = new Vector3(0f, 1.2f, 0.35f);
        playerCamera.transform.localRotation = Quaternion.identity;

        // Ocultar renderers del jugador
        if (playerRenderers != null)
        {
            foreach (var r in playerRenderers)
                if (r != null) r.enabled = false;
        }

        isInTaxi = true;

        // ➤ Activar conducción
        if (driveScript != null)
            driveScript.EnableDriving(true);
    }

    void ExitTaxi()
    {
        if (playerCamera == null) return;

        // Restaurar cámara
        playerCamera.transform.SetParent(originalCamParent, false);
        playerCamera.transform.localPosition = originalCamLocalPos;
        playerCamera.transform.localRotation = originalCamLocalRot;

        // Mostrar jugador
        if (playerRenderers != null)
        {
            foreach (var r in playerRenderers)
                if (r != null) r.enabled = true;
        }

        if (isNear && interactText != null)
        {
            interactText.text = "Presiona E para entrar al taxi";
            interactText.gameObject.SetActive(true);
        }

        isInTaxi = false;

        // ➤ Desactivar conducción
        if (driveScript != null)
            driveScript.EnableDriving(false);
    }
}
