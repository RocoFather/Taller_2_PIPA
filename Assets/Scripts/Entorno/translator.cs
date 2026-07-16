using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Detecta cuando el jugador abandona la plataforma y la recicla.
public class Transl : MonoBehaviour
{
    private void OnTriggerExit(Collider col)
    {
        if (!col.gameObject.CompareTag("Player")) return;

        PlataformManager mgr = FindObjectOfType<PlataformManager>();
        if (mgr != null)
            mgr.ReciclarPlataforma(gameObject);
    }
}
