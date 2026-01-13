using UnityEngine;

public class BallMovement : MonoBehaviour
{
    [SerializeField] Vector2 launchForce;
    Rigidbody2D rb;
    bool isBallLaunched;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>(); //casheo de referencias
    }

    void Update()
    {
        if (Input.GetButtonDown("Jump") && !isBallLaunched)
        {
            rb.AddForce(launchForce);
            transform.parent = null;
            isBallLaunched = true;
        }
    }
}
