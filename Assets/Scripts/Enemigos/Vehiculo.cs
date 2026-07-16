using UnityEngine;

// Los vehiculos son obstaculos fijos e indestructibles.
// Una bala que los toca simplemente se elimina; el auto permanece.
public class Vehiculo : MonoBehaviour
{
    void OnTriggerEnter(Collider col)
    {
        if (col.GetComponent<Bullet>() != null)
            Destroy(col.gameObject);
    }
}