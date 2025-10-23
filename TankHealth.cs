using Tanks.Complete;
using UnityEngine;
using UnityEngine.UI;

public class TankHealth : MonoBehaviour
{
    [Header("Health")]
    public float startingHealth = 100f;
    public Slider healthSlider;        // arrastra aqu� el HealthSlider
    public Image fillImage;            // arrastra aqu� el Fill (Image) del slider
    public Color fullHealthColor = Color.green;
    public Color zeroHealthColor = Color.red;
    public GameObject canvasGameObject; // referencia al Canvas de la barra de vida

    [Header("Explosion")]
    public GameObject explosionPrefab; // arrastra el prefab de explosi�n
    private AudioSource explosionAudio;
    private ParticleSystem explosionParticles;

    private float currentHealth;
    private bool dead;

    void OnEnable()
    {
        dead = false;
        currentHealth = startingHealth;
        UpdateUI();
    }

    void Awake()
    {
        if (explosionPrefab)
        {
            var obj = Instantiate(explosionPrefab);
            explosionParticles = obj.GetComponentInChildren<ParticleSystem>();
            explosionAudio = obj.GetComponentInChildren<AudioSource>();
            obj.SetActive(false); // se activar� al morir
        }
    }

    public void TakeDamage(float amount)
    {
        if (dead) return;

        currentHealth = Mathf.Max(0f, currentHealth - amount);
        UpdateUI();
        // ?? Reducir el deslizamiento (si tiene Rigidbody)
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb)
        {
            // Mitigar la velocidad tras recibir da�o (frena suavemente)
            rb.linearVelocity *= 0.5f;
            rb.angularVelocity = Vector3.zero;
        }


        if (currentHealth <= 0f && !dead)
            OnDeath();
    }

    void UpdateUI()
    {
        if (healthSlider) healthSlider.value = currentHealth;
        if (fillImage && healthSlider)
        {
            float t = currentHealth / startingHealth;
            fillImage.color = Color.Lerp(zeroHealthColor, fullHealthColor, t);
        }
    }

    void OnDeath()
    {
        if (dead) return;  // Evita repetir la muerte
        dead = true;

        // Mover y reproducir explosión
        if (explosionParticles)
        {
            explosionParticles.transform.position = transform.position;
            explosionParticles.gameObject.SetActive(true);
            explosionParticles.Play();
        }
        if (explosionAudio)
            explosionAudio.Play();

        StartCoroutine(DisableAfterDelay());

        // 🔹 Desactivar control / movimiento / disparo
        var input = GetComponent<TankInput>();
        if (input) input.enabled = false;

        var movement = GetComponent<TankMovement>();
        if (movement) movement.enabled = false;

        var shooting = GetComponent<TankShooting>();
        if (shooting) shooting.enabled = false;

        // 🔹 Ocultar la barra de vida (canvas)
        if (canvasGameObject != null)
            canvasGameObject.SetActive(false);

        // 🔹 Ocultar el tanque visualmente
        foreach (var r in GetComponentsInChildren<Renderer>())
            r.enabled = false;

        // 🔹 Desactivar colisiones
        var colls = GetComponentsInChildren<Collider>();
        foreach (var c in colls)
            c.enabled = false;

        // 🔹 Desactivar completamente el tanque para que el GameManager lo detecte como muerto
        gameObject.SetActive(false);

        // Opcional: destruir tras 2s
        // Destroy(gameObject, 0f);
    }



    private System.Collections.IEnumerator DisableAfterDelay()
    {
        yield return new WaitForSeconds(1f);

        var input = GetComponent<TankInput>();
        if (input) input.enabled = false;

        foreach (var r in GetComponentsInChildren<Renderer>())
            r.enabled = false;

        foreach (var c in GetComponentsInChildren<Collider>())
            c.enabled = false;
    }

    // DEBUG: tecla H para probar da�o
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.H))
            TakeDamage(20f);
    }

    public void ResetHealth()
    {
        dead = false;
        currentHealth = startingHealth;
        UpdateUI();
    }

}
