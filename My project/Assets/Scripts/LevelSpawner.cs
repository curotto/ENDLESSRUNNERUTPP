using System.Collections.Generic;
using UnityEngine;

public class LevelSpawner : MonoBehaviour
{
    [Header("Tus Objetos")]
    public GameObject prefabPista; 
    public Transform jugador;     
    
    [Header("Ajustes")]
    public int pistasIniciales = 5;

    private Vector3 siguientePosicion = Vector3.zero;
    private List<GameObject> pistasActivas = new List<GameObject>();

    void Start()
    {

        for (int i = 0; i < pistasIniciales; i++)
        {
            GenerarPista();
        }
    }

    void Update()
    {
        if (jugador == null || pistasActivas.Count == 0) return;


        if (jugador.position.z - 30f > pistasActivas[0].transform.position.z)
        {
            GenerarPista();
            BorrarPistaVieja();
        }
    }

    private void GenerarPista()
    {

        GameObject nuevaPista = Instantiate(prefabPista, siguientePosicion, Quaternion.identity);
        pistasActivas.Add(nuevaPista);


        Transform punto = nuevaPista.transform.Find("PuntoConexion");
        
        if (punto != null)
        {
            siguientePosicion = punto.position;
        }
        else
        {
            Debug.LogError("¡No encontré el 'PuntoConexion'! Revisa tu Prefab.");
        }
    }

    private void BorrarPistaVieja()
    {
        Destroy(pistasActivas[0]);
        pistasActivas.RemoveAt(0);
    }
}