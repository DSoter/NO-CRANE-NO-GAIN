using System.Collections;
using System.Net.Http.Headers;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEditor.PlayerSettings;

public class TrolleyMovement : MonoBehaviour
{
    [SerializeField] private RopeRenderer ropeRenderer;
    [SerializeField] private float cageSize = 17f;
    [SerializeField] private float velocity = 4f;

    public float Velocity {
        set
        {
            if (value > 0)
                velocity = value;        
        }
        get {
            return velocity;
        }
    }

    private Rigidbody2D rb;
    private float xInput;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        xInput = Input.GetAxis("Horizontal");

        //if (transform.position.x >= cageSize / 2 && xInput > 0)
        //{
        //    xInput = 0;
        //}
        //else if (transform.position.x <= -cageSize / 2 && xInput < 0)
        //{
        //    xInput = 0;
        //}

        rb.linearVelocityX = xInput * velocity;
    }

    private void Update()
    {
        Vector3 pos = transform.position;
        if (pos.x > cageSize / 2)
        {
            pos.x = cageSize / 2;
        }
        else if (pos.x < -cageSize / 2)
        {
            pos.x = -cageSize / 2;
        }
        transform.position = pos;
        ropeRenderer.setTrolleyPosition(transform.position);
    }
}