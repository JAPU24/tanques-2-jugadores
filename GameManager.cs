using System.Collections;
using TMPro;   // si usarás texto moderno (TMP)
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class GameManager : MonoBehaviour
{
    [Header("Rondas y control")]
    public int numRoundsToWin = 5;       // cuántas rondas se necesitan para ganar
    public float startDelay = 2f;        // tiempo antes de comenzar cada ronda
    public float endDelay = 2f;          // tiempo después de terminar la ronda

    [Header("Referencias de UI")]
    public TextMeshProUGUI messageText;  // texto del mensaje central
    public TextMeshProUGUI timerText;    // texto del cronómetro
    public GameObject finalPanel;
    public TMPro.TextMeshProUGUI finalTitleText;
    public TMPro.TextMeshProUGUI finalBodyText;
    public TMPro.TextMeshProUGUI finalButtonHint;


    [Header("Jugadores")]
    public TankManager player1;
    public TankManager player2;

    private int roundNumber = 0;
    private float matchTimer = 0f;
    private bool matchRunning = true;

    void Start()
    {

        player1.playerNumber = 1;
        player2.playerNumber = 2;
        // 🔹 Configurar los tanques antes de iniciar el ciclo de rondas
        player1.Setup();
        player2.Setup();

        // 🔹 Iniciar la lógica principal del juego
        StartCoroutine(GameLoop());
    }


    void Update()
    {
        // Solo cuenta el tiempo si el match sigue
        if (matchRunning)
        {
            matchTimer += Time.deltaTime;

            // 🔹 Actualizar texto del cronómetro
            if (timerText != null)
                timerText.text = $"Tiempo: {matchTimer:F1} s";
        }

        // Permitir reiniciar al final
        if (!matchRunning && finalPanel != null && finalPanel.activeSelf)
        {
            if (UnityEngine.InputSystem.Keyboard.current != null &&
                UnityEngine.InputSystem.Keyboard.current.rKey.wasPressedThisFrame)
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene(SceneManager.GetActiveScene().name);

            }
        }

    }



    IEnumerator GameLoop()
    {
        while (true)
        {
            yield return StartCoroutine(RoundStarting());
            yield return StartCoroutine(RoundPlaying());
            yield return StartCoroutine(RoundEnding());

            if (CheckForWinner())
                break;
        }

        EndGame();
    }

    IEnumerator RoundStarting()
    {
        matchRunning = false;
        roundNumber++;

        ResetAllTanks();

        // Ocultar panel final por si quedó activo
        if (finalPanel) finalPanel.SetActive(false);

        // Asegurar que el mensaje sea visible solo ahora
        if (messageText) messageText.gameObject.SetActive(true);

        messageText.text = "RONDA " + roundNumber;
        yield return new WaitForSeconds(startDelay);
        if (messageText) messageText.gameObject.SetActive(false);

    }

    IEnumerator RoundPlaying()
    {
        matchRunning = true;
        messageText.text = "";

        // Esperar hasta que quede 1 tanque vivo
        while (!OneTankLeft())
        {
            yield return null;
        }
    }

    IEnumerator RoundEnding()
    {
        matchRunning = false;

        TankManager roundWinner = GetRoundWinner();
        if (roundWinner != null)
        {
            roundWinner.wins++;
            messageText.text = $"{roundWinner.coloredPlayerText} gana la ronda!";
        }
        else
        {
            messageText.text = "Empate!";
        }

        yield return new WaitForSeconds(endDelay);
    }

    void EndGame()
    {
        matchRunning = false;

        TankManager winner = null;
        if (player1.wins >= numRoundsToWin) winner = player1;
        else if (player2.wins >= numRoundsToWin) winner = player2;

        // Puntaje del ganador
        int puntajeGanador = (winner == player1) ? player1.wins : player2.wins;

        // Ocultar otros textos del HUD
        if (messageText) messageText.gameObject.SetActive(false);
        if (timerText) timerText.gameObject.SetActive(false);

        // Mensajes UI finales
        if (finalPanel != null)
        {
            finalPanel.SetActive(true);

            if (finalTitleText)
                finalTitleText.text = "¡GANADOR!";

            if (finalBodyText)
                finalBodyText.text =
                    $"{winner.coloredPlayerText}\n" +
                    $"Puntaje final: {puntajeGanador}\n" +
                    $"Tiempo total: {matchTimer:F1} segundos";

            if (finalButtonHint)
                finalButtonHint.text = "Pulsa R para reiniciar";
        }

        // Apaga controles por si el jugador intenta seguir
        player1.DisableControl();
        player2.DisableControl();
    }


    // -------------------------------------------------------
    // FUNCIONES AUXILIARES
    // -------------------------------------------------------

    bool OneTankLeft()
    {
        int numAlive = 0;
        if (player1.instance.activeSelf) numAlive++;
        if (player2.instance.activeSelf) numAlive++;
        return numAlive <= 1;
    }

    bool CheckForWinner()
    {
        return (player1.wins >= numRoundsToWin || player2.wins >= numRoundsToWin);
    }

    void ResetAllTanks()
    {

        // 🔹 Reactivar ambos tanques (por si alguno está desactivado)
        if (!player1.instance.activeSelf)
            player1.instance.SetActive(true);

        if (!player2.instance.activeSelf)
            player2.instance.SetActive(true);

        // 🔹 Reiniciar su posición y rotación
        player1.ResetTank();
        player2.ResetTank();

        // 🔹 Volver a habilitar control
        player1.EnableControl();
        player2.EnableControl();
    }


    TankManager GetRoundWinner()
    {
        if (player1.instance.activeSelf && !player2.instance.activeSelf)
            return player1;
        if (player2.instance.activeSelf && !player1.instance.activeSelf)
            return player2;
        return null;
    }
}
