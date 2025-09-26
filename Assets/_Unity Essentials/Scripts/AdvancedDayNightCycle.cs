using UnityEngine;

[ExecuteAlways] // Hace que funcione incluso en el editor
public class AdvancedDayNightCycle : MonoBehaviour
{
    [Header("Configuración del ciclo")]
    public float dayDuration = 120f; // segundos que dura un día completo
    public Light directionalLight;

    [Header("Colores de la luz")]
    public Color morningColor = new Color(1f, 0.6f, 0.4f); // amanecer
    public Color noonColor = Color.white; // mediodía
    public Color eveningColor = new Color(1f, 0.5f, 0.3f); // atardecer
    public Color nightColor = new Color(0.1f, 0.1f, 0.35f); // noche

    [Header("Intensidad de la luz")]
    public float minIntensity = 0f;  // noche
    public float maxIntensity = 1f;  // mediodía

    private float rotationSpeed;

    void Start()
    {
        if (directionalLight == null)
            directionalLight = GetComponent<Light>();

        rotationSpeed = 360f / dayDuration;
    }

    void Update()
    {
        // Rotación de la luz
        transform.Rotate(Vector3.right * rotationSpeed * Time.deltaTime);

        // Normalizamos el ángulo de 0 a 360
        float angle = transform.eulerAngles.x;
        float t = Mathf.InverseLerp(0, 360, angle); // 0 = amanecer, 0.25 = mediodía, 0.5 = atardecer, 0.75 = noche

        // Cambiar color según el ángulo
        if (t < 0.25f)
            directionalLight.color = Color.Lerp(morningColor, noonColor, t / 0.25f);
        else if (t < 0.5f)
            directionalLight.color = Color.Lerp(noonColor, eveningColor, (t - 0.25f) / 0.25f);
        else if (t < 0.75f)
            directionalLight.color = Color.Lerp(eveningColor, nightColor, (t - 0.5f) / 0.25f);
        else
            directionalLight.color = Color.Lerp(nightColor, morningColor, (t - 0.75f) / 0.25f);

        // Cambiar intensidad de la luz
        directionalLight.intensity = Mathf.Lerp(minIntensity, maxIntensity, Mathf.Sin(t * Mathf.PI));
    }
}
