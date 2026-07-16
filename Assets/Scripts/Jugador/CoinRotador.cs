using UnityEngine;

// Anima la moneda con rotacion continua y flotacion senoidal.
public class CoinRotador : MonoBehaviour
{
    [Header("Rotacion")]
    public float velocidadRotacion = 180f;

    [Header("Flotacion")]
    public float amplitudFlotacion  = 0.15f;
    public float frecuenciaFlotacion = 1.5f;

    private Vector3 _origen;

    void Start()
    {
        _origen = transform.position;
    }

    void Update()
    {
        transform.Rotate(0f, velocidadRotacion * Time.deltaTime, 0f, Space.World);

        float onda = Mathf.Sin(Time.time * frecuenciaFlotacion * Mathf.PI * 2f) * amplitudFlotacion;
        transform.position = new Vector3(_origen.x, _origen.y + onda, _origen.z);
    }
}
