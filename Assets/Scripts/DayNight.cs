using UnityEngine;
using UnityEngine.Rendering.Universal;

public class DayNight : MonoBehaviour {
    [SerializeField] private Light2D sunLight;
    [SerializeField] private float rotationSpeed = 0.2f;
    private float currentRotation = 300f;


    public void fixedUpdate() {
        // Вращаем свет вокруг оси X
        currentRotation += rotationSpeed * Time.deltaTime;

        if (currentRotation >= 360f)
            currentRotation -= 360f;

        // Меняем интенсивность света
        float intensity = Mathf.Abs(Mathf.Sin(currentRotation * Mathf.Deg2Rad));
        sunLight.intensity = intensity;

        // Меняем цвет окружающего света
        Color ambientColor = Color.Lerp(
            new Color(0.2f, 0.2f, 0.3f), // Ночь
            Color.white,                   // День
            intensity
        );
        RenderSettings.ambientLight = ambientColor;
    }
}
