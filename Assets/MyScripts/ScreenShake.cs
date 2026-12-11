using UnityEngine;

public class ScreenShake : MonoBehaviour
{
    // Shake parameters
    public float shakeDuration = 0.5f;
    public float shakeMagnitude = 0.1f;
    public float dampingSpeed = 1.0f;

    // Initial position of the Canvas
    private Vector3 initialPosition;

    // Shake variables
    private float shakeTimer = 0f;
    private float shakeIntensity = 0f;

    public static ScreenShake instance;

    private void Awake()
    {
        instance = this;
        // Store the initial position of the Canvas
        initialPosition = transform.localPosition;
    }

    private void Update()
    {
        if (shakeTimer > 0)
        {
            // Move the Canvas position randomly based on the shake intensity
            transform.localPosition = initialPosition + Random.insideUnitSphere * shakeIntensity;

            // Decrease the shake timer
            shakeTimer -= Time.deltaTime * dampingSpeed;
        }
        else
        {
            // Reset the position of the Canvas after the shake
            shakeTimer = 0f;
            transform.localPosition = initialPosition;
        }
    }

    public void Shake()
    {
        // Start the screen shake
        shakeTimer = shakeDuration;
        shakeIntensity = shakeMagnitude;
    }
}