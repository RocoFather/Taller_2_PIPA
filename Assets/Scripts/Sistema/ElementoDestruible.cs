using UnityEngine;

// Clase base para cualquier objeto que pueda ser destruido en el juego.
// Reproduce un sonido opcional antes de eliminarse.
public class ElementoDestruible : MonoBehaviour
{
    public AudioClip sonidoMuerte;

    public virtual void Morir()
    {
        if (sonidoMuerte != null)
            AudioSource.PlayClipAtPoint(sonidoMuerte, transform.position);

        Destroy(gameObject);
    }
}