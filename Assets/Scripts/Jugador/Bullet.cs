using UnityEngine;

// Controla el comportamiento del proyectil disparado por el jugador.
// Se mueve en linea recta y se destruye al impactar o al expirar su tiempo de vida.
public class Bullet : MonoBehaviour
{
    [Header("Configuracion")]
    public float velocidad    = 30f;
    public float tiempoDeVida = 0.8f;

    void Start()
    {
        Destroy(gameObject, tiempoDeVida);
    }

    void Update()
    {
        transform.Translate(Vector3.forward * velocidad * Time.deltaTime);
    }

    void OnTriggerEnter(Collider col)
    {
        Impactar(col.gameObject);
    }

    void OnCollisionEnter(Collision col)
    {
        Impactar(col.gameObject);
    }

    void Impactar(GameObject obj)
    {
        if (!obj.CompareTag("Enemy") && !obj.CompareTag("Obstacle")) return;

        // Los vehiculos son indestructibles — solo se destruye el proyectil
        if (obj.GetComponent<Vehiculo>() != null)
        {
            Destroy(gameObject);
            return;
        }

        ElementoDestruible destruible = obj.GetComponent<ElementoDestruible>();

        if (destruible != null)
            destruible.Morir();
        else
            Destroy(obj);

        Destroy(gameObject);
    }
}