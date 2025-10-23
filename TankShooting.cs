using UnityEngine;
using UnityEngine.InputSystem;

public class TankShooting : MonoBehaviour
{
    [Header("Configuración del disparo")]
    public Rigidbody shellPrefab;       // Prefab de la bala
    public Transform fireTransform;     // Punto de disparo (FireTransform)
    public float launchForce = 20f;     // Velocidad inicial del proyectil
    public float fireRate = 1f;         // Disparos por segundo

    private float nextFireTime = 0f;    // Tiempo para controlar la cadencia

    // Llamado automáticamente cuando el jugador presiona la acción "Fire" (nuevo Input System)
    public void OnFire(InputValue value)
    {
        // Solo dispara si ya pasó suficiente tiempo desde el último disparo
        if (Time.time >= nextFireTime)
        {
            Fire();
            nextFireTime = Time.time + 1f / fireRate;
        }
    }

    // Dispara una bala (instancia el prefab y le aplica velocidad)
    void Fire()
    {
        if (!shellPrefab || !fireTransform)
        {
            Debug.LogWarning("Faltan referencias en TankShooting.");
            return;
        }

        // Crear la bala
        Rigidbody shellInstance = Instantiate(shellPrefab, fireTransform.position, fireTransform.rotation);

        // Decirle a la bala quién la disparó
        ShellExplosion shell = shellInstance.GetComponent<ShellExplosion>();
        if (shell != null)
            shell.shooter = gameObject;   // referencia al tanque que disparó

        // Aplicar velocidad hacia adelante
        shellInstance.linearVelocity = fireTransform.forward * launchForce;
    }
}
