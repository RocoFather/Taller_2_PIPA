using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Gestiona el reciclado de plataformas para generar el nivel infinito.
public class PlataformManager : MonoBehaviour
{
    private List<GameObject> _plataformas;
    private float _ultimaZ;
    private const float SEPARACION = 10f;

    void Start()
    {
        _plataformas = new List<GameObject>();

        foreach (GameObject obj in GameObject.FindGameObjectsWithTag("Translator"))
        {
            _plataformas.Add(obj);

            if (obj.transform.position.z > _ultimaZ)
                _ultimaZ = obj.transform.position.z;
        }
    }

    public void ReciclarPlataforma(GameObject plataforma)
    {
        StartCoroutine(ReposicionarDespues(plataforma));
    }

    IEnumerator ReposicionarDespues(GameObject plataforma)
    {
        yield return new WaitForSeconds(3f);

        float nuevaZ = _ultimaZ + SEPARACION;

        plataforma.transform.position = new Vector3(
            plataforma.transform.position.x,
            plataforma.transform.position.y,
            nuevaZ
        );

        _ultimaZ = nuevaZ;

        GeneradorContenido gen = plataforma.GetComponent<GeneradorContenido>();
        if (gen != null) gen.Generar();
    }
}
