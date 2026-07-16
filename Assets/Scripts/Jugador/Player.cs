using System.Collections.Generic;
using UnityEngine;

// Maneja el movimiento, disparo y salto del personaje principal.
public class Player : MonoBehaviour
{
    [Header("Movimiento")]
    public float velocidadAdelante     = 8f;
    public float velocidadCambioCarril = 6f;
    public float[] carriles = { -3f, 0f, 3f };

    [Header("Salto")]
    public float fuerzaSalto = 5f;

    [Header("Disparo")]
    public Transform  puntoDisparo;
    public GameObject prefabBala;
    public float      cooldownDisparo = 0.5f;

    [Header("Audio - General")]
    public AudioSource audioSource;     // para disparo (y salto como fallback)
    public AudioClip   sonidoDisparo;

    [Header("Audio - Salto")]
    public AudioClip sonidoSalto;       // clip que suena al saltar

    [Header("Audio - Pasos")]
    public AudioSource audioSourcePasos;  // AudioSource con Loop = true configurado en Inspector
    // Si quieres ajustar el volumen de los pasos desde el Inspector, hazlo
    // directamente sobre el componente AudioSource en el Prefab del jugador.

    private int       _carrilActual  = 1;
    private bool      _tocandoSuelo  = true;
    private float     _ultimoDisparo = 0f;
    private Rigidbody _rb;

    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        IniciarPasos();
    }

    void Update()
    {
        CambiarCarril();
        Saltar();
        Disparar();
    }

    void FixedUpdate()
    {
        Mover();
    }

    // -------------------------------------------------------------------------
    // Movimiento
    // -------------------------------------------------------------------------

    void CambiarCarril()
    {
        if (Input.GetKeyDown(KeyCode.A) && _carrilActual > 0)
            _carrilActual--;

        if (Input.GetKeyDown(KeyCode.D) && _carrilActual < carriles.Length - 1)
            _carrilActual++;
    }

    void Mover()
    {
        float xDestino   = carriles[_carrilActual];
        float velocidadX = (xDestino - _rb.position.x) * velocidadCambioCarril;

        _rb.velocity = new Vector3(velocidadX, _rb.velocity.y, velocidadAdelante);
    }

    // -------------------------------------------------------------------------
    // Salto
    // -------------------------------------------------------------------------

    void Saltar()
    {
        if (!Input.GetKeyDown(KeyCode.Space) || !_tocandoSuelo) return;

        _rb.velocity  = new Vector3(_rb.velocity.x, fuerzaSalto, _rb.velocity.z);
        _tocandoSuelo = false;

        // Sonido de salto
        if (sonidoSalto != null)
            audioSource.PlayOneShot(sonidoSalto);

        // Pausar pasos mientras esta en el aire
        DetenerPasos();
    }

    // -------------------------------------------------------------------------
    // Disparo
    // -------------------------------------------------------------------------

    void Disparar()
    {
        bool puedeDisparar = Time.time >= _ultimoDisparo + cooldownDisparo;

        if (Input.GetKeyDown(KeyCode.F) && puedeDisparar)
        {
            audioSource.PlayOneShot(sonidoDisparo);
            Instantiate(prefabBala, puntoDisparo.position, puntoDisparo.rotation);
            _ultimoDisparo = Time.time;
        }
    }

    // -------------------------------------------------------------------------
    // Audio de pasos
    // -------------------------------------------------------------------------

    void IniciarPasos()
    {
        if (audioSourcePasos == null) return;
        audioSourcePasos.loop = true;
        audioSourcePasos.Play();
    }

    void DetenerPasos()
    {
        if (audioSourcePasos == null) return;
        audioSourcePasos.Pause();
    }

    void ReanudarPasos()
    {
        if (audioSourcePasos == null) return;
        audioSourcePasos.UnPause();
    }

    // -------------------------------------------------------------------------
    // Colisiones
    // -------------------------------------------------------------------------

    void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.CompareTag("Translator"))
        {
            _tocandoSuelo = true;
            ReanudarPasos();    // volvio al suelo: reanudar pasos
        }

        if (col.gameObject.CompareTag("Enemy") || col.gameObject.CompareTag("Obstacle"))
            GameManager.instancia.GameOver();
    }

    void OnCollisionExit(Collision col)
    {
        if (col.gameObject.CompareTag("Translator"))
            _tocandoSuelo = false;
    }
}