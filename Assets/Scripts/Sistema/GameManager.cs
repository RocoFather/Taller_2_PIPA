using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

// Singleton que coordina el estado global de la partida:
// puntuacion, monedas, paneles de UI y musica.
public class GameManager : MonoBehaviour
{
    public static GameManager instancia;

    [Header("Jugador")]
    public Transform jugador;

    [Header("HUD")]
    public TMP_Text textoPuntaje;
    public TMP_Text textoMonedas;

    [Header("Paneles")]
    public GameObject panelInicio;
    public GameObject panelGameOver;
    public TMP_Text   textoFinalPuntaje;
    public TMP_Text   textoFinalMonedas;

    [Header("Audio")]
    public AudioSource musicaInicio;    // suena en bucle en la pantalla de inicio
    public AudioSource musicaFondo;     // suena en bucle durante el juego
    public AudioSource musicaDerrota;   // suena en la pantalla de Game Over

    private int  _monedas     = 0;
    private int  _puntaje     = 0;
    private bool _juegoActivo = false;

    void Awake()
    {
        instancia = this;
    }

    void Start()
    {
        Time.timeScale = 0f;

        panelInicio?.SetActive(true);
        panelGameOver?.SetActive(false);

        // Musica de pantalla de inicio
        musicaInicio?.Play();

        RefrescarUI();
    }

    void Update()
    {
        if (!_juegoActivo || jugador == null) return;

        int dist = Mathf.Max(0, Mathf.FloorToInt(jugador.position.z));
        if (dist != _puntaje)
        {
            _puntaje = dist;
            RefrescarUI();
        }
    }

    public void IniciarPartida()
    {
        _juegoActivo   = true;
        Time.timeScale = 1f;

        panelInicio?.SetActive(false);

        // Transicion de musica: inicio -> fondo de juego
        musicaInicio?.Stop();
        musicaFondo?.Play();
    }

    public void sumarMoneda()
    {
        _monedas++;
        RefrescarUI();
    }

    public void GameOver()
    {
        if (!_juegoActivo) return;

        _juegoActivo   = false;
        Time.timeScale = 0f;

        // Transicion de musica: fondo -> derrota
        musicaFondo?.Stop();
        musicaDerrota?.Play();

        if (panelGameOver != null)
        {
            panelGameOver.SetActive(true);
            textoFinalPuntaje.text = "PUNTUACION: " + _puntaje.ToString("D8");
            textoFinalMonedas.text = "MONEDAS: "    + _monedas.ToString("D2");
        }
    }

    public void ReiniciarPartida()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void RefrescarUI()
    {
        if (textoPuntaje != null)
            textoPuntaje.text = "PUNTUACION: " + _puntaje.ToString("D8");
        if (textoMonedas != null)
            textoMonedas.text = "MONEDAS: " + _monedas.ToString("D2");
    }
}