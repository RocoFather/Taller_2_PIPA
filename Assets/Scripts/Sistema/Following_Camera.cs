using UnityEngine;

// Camara que sigue al jugador suavemente por el eje Z.
public class Following_Camera : MonoBehaviour
{
    public Transform jugador;
    public float distanciaAtras = 7f;
    public float altura         = 5f;
    public float suavizado      = 5f;

    private float _xFija = 0f;

    void LateUpdate()
    {
        Vector3 destino = new Vector3(
            _xFija,
            altura,
            jugador.position.z - distanciaAtras
        );

        transform.position = Vector3.Lerp(transform.position, destino, suavizado * Time.deltaTime);
    }
}