using System.Collections.Generic;
using UnityEngine;

// Genera obstaculos y monedas sobre cada plataforma del nivel.
public class GeneradorContenido : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject[] zombies;
    public GameObject[] vehiculos;
    public GameObject monedaPrefab;

    [Header("Posicion")]
    public float[] carriles       = { -3f, 0f, 3f };
    public float alturaSpawn      = 0.5f;
    public float distanciaSegura  = 25f;

    [Header("Obstaculos")]
    [Range(0f, 1f)] public float probabilidadVacio   = 0.4f;
    [Range(0f, 1f)] public float probabilidadZombie  = 0.65f;

    [Header("Monedas")]
    [Range(0f, 1f)] public float probabilidadMonedas = 0.5f;
    public int   cantidadMonedas    = 5;
    public float separacionMonedas  = 2f;
    public float alturaMoneda       = 0.7f;

    private List<GameObject> _generados = new List<GameObject>();
    private Transform _jugador;

    void Start()
    {
        GameObject pj = GameObject.FindGameObjectWithTag("Player");
        if (pj != null) _jugador = pj.transform;

        Generar();
    }

    public void Generar()
    {
        foreach (GameObject g in _generados)
            if (g != null) Destroy(g);
        _generados.Clear();

        bool zonaSegura = _jugador != null
            && transform.position.z - _jugador.position.z < distanciaSegura;

        if (zonaSegura) return;

        int carrilObstaculo = -1;

        if (Random.value >= probabilidadVacio)
        {
            GameObject prefab = ElegirPrefab();
            if (prefab != null)
            {
                carrilObstaculo = Random.Range(0, carriles.Length);
                Vector3 pos = new Vector3(
                    carriles[carrilObstaculo],
                    transform.position.y + alturaSpawn,
                    transform.position.z
                );
                GameObject obj = Instantiate(prefab, pos, Quaternion.identity);
                obj.transform.parent = transform;
                _generados.Add(obj);
            }
        }

        if (monedaPrefab != null && Random.value < probabilidadMonedas)
            GenerarFila(carrilObstaculo);
    }

    void GenerarFila(int carrilEvitar)
    {
        int carril = Random.Range(0, carriles.Length);
        if (carril == carrilEvitar)
            carril = (carril + 1) % carriles.Length;

        float x      = carriles[carril];
        float zInicio = transform.position.z - ((cantidadMonedas - 1) * separacionMonedas) / 2f;

        for (int i = 0; i < cantidadMonedas; i++)
        {
            float z   = zInicio + i * separacionMonedas;
            Vector3 p = new Vector3(x, transform.position.y + alturaMoneda, z);
            GameObject m = Instantiate(monedaPrefab, p, Quaternion.identity);
            m.transform.parent = transform;
            _generados.Add(m);
        }
    }

    GameObject ElegirPrefab()
    {
        bool esZombie = Random.value < probabilidadZombie;

        if (esZombie && zombies.Length > 0)
            return zombies[Random.Range(0, zombies.Length)];
        if (vehiculos.Length > 0)
            return vehiculos[Random.Range(0, vehiculos.Length)];
        if (zombies.Length > 0)
            return zombies[Random.Range(0, zombies.Length)];

        return null;
    }
}