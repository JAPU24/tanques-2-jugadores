using Tanks.Complete;
using UnityEngine;

[System.Serializable]
public class TankManager
{
    public Color playerColor;
    public Transform spawnPoint;
    [HideInInspector] public int playerNumber;
    [HideInInspector] public string coloredPlayerText;
    public GameObject instance;
    [HideInInspector] public int wins;

    private TankMovement movement;
    private TankShooting shooting;
    private GameObject canvasGameObject;

    public void Setup()
    {
        movement = instance.GetComponent<TankMovement>();
        shooting = instance.GetComponent<TankShooting>();
        canvasGameObject = instance.GetComponent<TankHealth>().canvasGameObject;

        coloredPlayerText = $"<color=#{ColorUtility.ToHtmlStringRGB(playerColor)}>Jugador {playerNumber}</color>";

        MeshRenderer[] renderers = instance.GetComponentsInChildren<MeshRenderer>();
        foreach (MeshRenderer r in renderers)
            r.material.color = playerColor;
    }

    public void DisableControl()
    {
        if (movement != null)
            movement.enabled = false;

        if (shooting != null)
            shooting.enabled = false;

        if (canvasGameObject != null)
            canvasGameObject.SetActive(false);
    }


    public void EnableControl()
    {
        // 🔹 Verificar que los componentes no se hayan perdido
        if (movement == null || shooting == null)
        {
            movement = instance.GetComponent<TankMovement>();
            shooting = instance.GetComponent<TankShooting>();
            canvasGameObject = instance.GetComponent<TankHealth>()?.canvasGameObject;
        }

        // 🔹 Activar scripts solo si existen
        if (movement != null)
            movement.enabled = true;
        if (shooting != null)
            shooting.enabled = true;
        if (canvasGameObject != null)
            canvasGameObject.SetActive(true);
    }


    public void ResetTank()
    {
        instance.transform.position = spawnPoint.position;
        instance.transform.rotation = spawnPoint.rotation;

        // Reactivar por seguridad
        instance.SetActive(true);

        // Restaurar la vida completa
        TankHealth health = instance.GetComponent<TankHealth>();
        if (health != null)
        {
            health.ResetHealth();
        }

        // 🔹 Reactivar el modelo visual del tanque
        foreach (var r in instance.GetComponentsInChildren<Renderer>())
            r.enabled = true;

        // 🔹 Reactivar los colliders (por si se desactivaron)
        foreach (var c in instance.GetComponentsInChildren<Collider>())
            c.enabled = true;


        // 🔹 Reiniciar el input (por si se desconectó al morir)
        TankInput input = instance.GetComponent<TankInput>();
        if (input != null)
        {
            input.enabled = false;
            input.enabled = true;
        }

    }





}
