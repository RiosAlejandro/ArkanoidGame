using UnityEngine;

public class BallCollision : MonoBehaviour
{
    GameManager gameManager;

    private void Start()
    {
        gameManager = FindAnyObjectByType<GameManager>(); //Permite encontrar un objeto en la escena
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        //Debug.Log("Nueva Colision");

        if (collision.gameObject.CompareTag("Block"))
        {
            Destroy(collision.gameObject);
            gameManager.DecreaseBlocks();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        gameManager.RestartScene();
    }
}
