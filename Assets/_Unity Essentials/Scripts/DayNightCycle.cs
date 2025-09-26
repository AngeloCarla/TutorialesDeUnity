using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Header("Tiempo de un día completo en segundos")]
    public float dayDuration = 120f; // 120 segundos = 2 minutos por día completo

    private float rotationSpeed;

    void Start()
    {
        // Calcula la velocidad de rotación en grados por segundo
        rotationSpeed = 360f / dayDuration;
    }

    void Update()
    {
        // Rota la luz alrededor del eje X
        transform.Rotate(Vector3.right * rotationSpeed * Time.deltaTime);
    }
}
