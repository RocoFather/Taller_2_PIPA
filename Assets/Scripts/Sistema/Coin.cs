using UnityEngine;

// Recolectable de moneda: suma un punto al contador cuando el jugador la toca.
public class Coin : MonoBehaviour
{
    public AudioClip sonidoRecoger;

    void OnTriggerEnter(Collider col)
    {
        if (!col.CompareTag("Player")) return;

        GameManager.instancia.sumarMoneda();

        if (sonidoRecoger != null)
            AudioSource.PlayClipAtPoint(sonidoRecoger, transform.position);

        Destroy(gameObject);
    }
}