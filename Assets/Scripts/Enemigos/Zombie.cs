using UnityEngine;

// Enemigo de tipo zombie: avanza hacia el jugador y muere si choca con un vehiculo.
public class Zombie : ElementoDestruible
{
    [Header("Movimiento")]
    public float velocidad = 3f;
    public Animator animator;

    [Header("Deteccion de vehiculo")]
    public float distanciaDeteccion = 1f;
    public float alturaRayo         = 0.5f;

    void Start()
    {
        transform.rotation = Quaternion.Euler(0f, 180f, 0f);
    }

    void Update()
    {
        transform.Translate(Vector3.back * velocidad * Time.deltaTime, Space.World);
        DetectarVehiculo();
    }

    void DetectarVehiculo()
    {
        Vector3 origen = transform.position
            + Vector3.up   * alturaRayo
            + Vector3.back * 0.5f;

        if (Physics.Raycast(origen, Vector3.back, out RaycastHit golpe, distanciaDeteccion))
        {
            if (golpe.collider.CompareTag("Obstacle"))
                Morir();
        }
    }
}