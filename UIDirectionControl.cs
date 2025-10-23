using UnityEngine;

public class UIDirectionControl : MonoBehaviour
{
    [Tooltip("Cuánto inclinar hacia la cámara (0 = plano, 1 = totalmente hacia cámara)")]
    [Range(0f, 1f)]
    public float tiltAmount = 0.5f;

    private Transform cam;

    void Start()
    {
        if (Camera.main != null)
            cam = Camera.main.transform;
    }

    void LateUpdate()
    {
        if (!cam) return;

        // Mira hacia la cámara (sin voltearse completamente)
        Vector3 forward = Vector3.Lerp(Vector3.up, cam.forward, tiltAmount);
        transform.rotation = Quaternion.LookRotation(forward, Vector3.up);
    }
}
