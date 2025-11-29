using UnityEngine;

public class TaxiDriveSimple : MonoBehaviour
{
    public float speed = 10f;
    public float turnSpeed = 60f;

    private bool canDrive = false;

    void Update()
    {
        if (!canDrive) return;

        float moveInput = Input.GetAxis("Vertical");      // W/S
        float turnInput = Input.GetAxis("Horizontal");    // A/D

        // Rotación normal (A/D)
        transform.Rotate(0, turnInput * turnSpeed * Time.deltaTime, 0);

        // --- MOVIMIENTO CORREGIDO PARA TU MODELO ROTADO ---
        // El taxi está rotado 90° hacia la izquierda, así que "adelante" es -transform.right
        Vector3 forwardCorrected = -transform.right;

        transform.position += forwardCorrected * moveInput * speed * Time.deltaTime;
    }

    public void EnableDriving(bool value)
    {
        canDrive = value;
    }
}
