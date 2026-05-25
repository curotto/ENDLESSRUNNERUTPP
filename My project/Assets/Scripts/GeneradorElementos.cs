using System.Collections.Generic;
using UnityEngine;

public class GeneradorElementos : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject prefabObstaculo;
    public GameObject prefabMoneda;

    [Header("Configuración General")]
    public float distanciaCarril = 6.5f; 

    [Header("La Combi")]
    [Range(0f, 1f)] public float probObstaculo = 0.7f;
    public float alturaObstaculo = 0f; 

    [Header("Las Monedas")]
    [Range(0f, 1f)] public float probMonedas = 0.5f;
    public float alturaMoneda = 1f;

    void Start()
    {
        
        List<int> carrilesLibres = new List<int> { 0, 1, 2 };

        
        if (Random.value <= probObstaculo)
        {
            
            int indiceAlAzar = Random.Range(0, carrilesLibres.Count);
            int carrilElegido = carrilesLibres[indiceAlAzar];
            
            
            carrilesLibres.RemoveAt(indiceAlAzar);

            GenerarCombi(carrilElegido);
        }

       
        if (Random.value <= probMonedas && carrilesLibres.Count > 0)
        {
            int indiceAlAzar = Random.Range(0, carrilesLibres.Count);
            int carrilElegido = carrilesLibres[indiceAlAzar];

            GenerarFilaMonedas(carrilElegido);
        }
    }

    private void GenerarCombi(int carril)
    {
        float posicionX = ObtenerPosicionX(carril);
        float posicionZ = Random.Range(2f, 8f);

        GameObject nuevaCombi = Instantiate(prefabObstaculo, transform);
        nuevaCombi.transform.localPosition = new Vector3(posicionX, alturaObstaculo, posicionZ);
    }

    private void GenerarFilaMonedas(int carril)
    {
        float posicionX = ObtenerPosicionX(carril);
        int cantidadMonedas = 3;
        float espacioEntreMonedas = 2.5f;
        float inicioZ = 1f;

        for (int i = 0; i < cantidadMonedas; i++)
        {
            Vector3 posicionFinal = new Vector3(posicionX, alturaMoneda, inicioZ + (i * espacioEntreMonedas));
            GameObject nuevaMoneda = Instantiate(prefabMoneda, transform);
            nuevaMoneda.transform.localPosition = posicionFinal;
        }
    }

    
    private float ObtenerPosicionX(int carril)
    {
        if (carril == 0) return -distanciaCarril;
        if (carril == 2) return distanciaCarril;
        return 0f; 
    }
}