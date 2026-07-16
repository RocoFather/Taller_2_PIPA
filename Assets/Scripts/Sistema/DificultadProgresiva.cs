using UnityEngine;
using TMPro;

// Aumenta la velocidad del jugador con el tiempo para incrementar la dificultad.
// Cada intervalo definido se multiplica la velocidad por el factor configurado.
public class DificultadProgresiva : MonoBehaviour
{
    [Header("Referencias")]
    public Player jugador;

    [Header("Dificultad")]
    public float intervaloAumento    = 60f;
    public float factorMultiplicador = 1.10f;
    public float velocidadMaxima     = 40f;

    [Header("UI (opcional)")]
    public TMP_Text textoVelocidad;

    private float _acumulado  = 0f;
    private int   _nivel      = 1;

    void Update()
    {
        if (Time.timeScale <= 0f) return;

        if (jugador == null)
        {
            GameObject pj = GameObject.FindGameObjectWithTag("Player");
            if (pj != null) jugador = pj.GetComponent<Player>();
            return;
        }

        _acumulado += Time.deltaTime;

        if (_acumulado >= intervaloAumento)
        {
            _acumulado -= intervaloAumento;
            SubirDificultad();
        }
    }

    void SubirDificultad()
    {
        float nueva = jugador.velocidadAdelante * factorMultiplicador;

        if (velocidadMaxima > 0f)
            nueva = Mathf.Min(nueva, velocidadMaxima);

        jugador.velocidadAdelante = nueva;
        _nivel++;

        if (textoVelocidad != null)
            textoVelocidad.text = $"VEL x{_nivel}";

        Debug.Log($"[Dificultad] Nivel {_nivel} — Velocidad: {nueva:F1}");
    }

    public void Reiniciar()
    {
        _acumulado = 0f;
        _nivel     = 1;
    }
}
