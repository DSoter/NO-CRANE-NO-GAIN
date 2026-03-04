using UnityEngine;
using UnityEngine.Rendering;
using static UnityEditor.PlayerSettings;

public class TrolleyMovement : MonoBehaviour
{
    [SerializeField] float cageSize = 17f;
    [SerializeField] float velocity = 4f;

    private Rigidbody2D rb;
    private float xInput;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        xInput = Input.GetAxis("Horizontal");

        if (transform.position.x >= cageSize/2 && xInput > 0)
        {
            xInput = 0;
        }
        else if (transform.position.x <= -cageSize/2 && xInput < 0)
        {
            xInput = 0;
        }

        rb.linearVelocityX = xInput * velocity;

    }

}
