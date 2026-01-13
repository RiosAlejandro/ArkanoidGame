using UnityEngine;
using UnityEngine.SceneManagement;

public class ControllerSplash : MonoBehaviour
{
    [SerializeField] private float splashTime = 5f;

    void Start()
    {
        Invoke("NextScene", splashTime);
    }


    void NextScene()
    {
        SceneManager.LoadScene("StartScreen");
    }
}
