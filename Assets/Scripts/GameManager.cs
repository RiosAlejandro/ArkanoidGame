using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private int blocksLeft; //para saber cuantos bloques quedan en el nivel

    void Start()
    {
        blocksLeft = GameObject.FindGameObjectsWithTag("Block").Length;
        Debug.Log(blocksLeft);
    }

    public void DecreaseBlocks()
    {
        blocksLeft--;
        //Debug.Log(blocksLeft);

        if (blocksLeft == 0)
        {
            //Debug.Log("Pasaste de nivel");
            LoadNextScene();
        }
    }

    public void LoadNextScene()
    {
        //int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
        // SceneManager.LoadScene(nextSceneIndex);
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int nextSceneIndex = currentSceneIndex + 1;

        // Verificamos si la siguiente escena está dentro del rango de Build Settings
        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextSceneIndex);
        }
        else
        {
            // Si no hay más escenas, significa que ganaste el juego
            Debug.Log("¡Juego Completado! Cargando pantalla de victoria.");
            // Aquí puedes cargar la escena de victoria por nombre o índice específico
            SceneManager.LoadScene("WinScreen"); 
        }
    }

    public void MenuOption ()
    {
        SceneManager.LoadScene("StartScreen");
    }

    public void RestartScene()
    {
        int activeSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(activeSceneIndex);
    }

    public void ExitGame()
    {
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
