using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Interfaz de Usuario")]
    [Tooltip("Arrastra aquí tu Panel de Game Over desde la Jerarquía")]
    public GameObject panelGameOver; 

    void Start()
    {
        
        Time.timeScale = 1f; 
        
        
        if (panelGameOver != null) 
        {
            panelGameOver.SetActive(false);
        }
        else 
        {
            Debug.LogWarning("Ojo: No has asignado el Panel de Game Over en el GameManager.");
        }
    }

    
    public void MostrarGameOver()
    {
        if (panelGameOver != null) 
        {
            panelGameOver.SetActive(true); 
        }
        
        Time.timeScale = 0f; 
    }

    
    public void ReiniciarJuego()
    {
        
        Time.timeScale = 1f; 
        
        
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}