using UnityEngine;

public class ShellExplosion : MonoBehaviour
{
    [Header("Configuración de explosión")]
    [HideInInspector] public GameObject shooter;
    public LayerMask tankMask;            // Detecta qué objetos son tanques
    public ParticleSystem explosionParticles;
    public AudioSource explosionAudio;
    public float maxDamage = 40f;
    public float explosionForce = 1000f;
    public float maxLifeTime = 2f;
    public float explosionRadius = 5f;

    void Start()
    {
        // Destruir la bala después de un tiempo si no choca
        Destroy(gameObject, maxLifeTime);
    }

    void OnTriggerEnter(Collider other)
    {
        // Reproducir la explosión (partículas + sonido)
        explosionParticles.transform.parent = null;
        explosionParticles.Play();
        explosionAudio.Play();
        // Si el que chocó es el mismo tanque que disparó, ignorar
        if (other.gameObject == shooter) return;


        // Buscar todos los tanques cerca
        Collider[] colliders = Physics.OverlapSphere(transform.position, explosionRadius, tankMask);

        foreach (Collider col in colliders)
        {
            Rigidbody targetRigidbody = col.GetComponent<Rigidbody>();
            if (col.gameObject == shooter) continue;
            

            // Empujar el tanque
            targetRigidbody.AddExplosionForce(explosionForce, transform.position, explosionRadius);

            // Calcular daño
            TankHealth targetHealth = col.GetComponent<TankHealth>();
            if (targetHealth)
            {
                float damage = CalculateDamage(col.transform.position);
                targetHealth.TakeDamage(damage);
            }
        }

        // Destruir las partículas después del efecto
        Destroy(explosionParticles.gameObject, explosionParticles.main.duration);
        Destroy(gameObject); // destruir la bala
    }

    float CalculateDamage(Vector3 targetPosition)
    {
        Vector3 explosionToTarget = targetPosition - transform.position;
        float explosionDistance = explosionToTarget.magnitude;
        float relativeDistance = (explosionRadius - explosionDistance) / explosionRadius;
        float damage = Mathf.Max(0f, relativeDistance * maxDamage);
        return damage;
    }
}
