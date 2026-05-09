using System.Collections;
using System.Net.Http.Headers;
using UnityEngine;
using UnityEngine.Rendering;
//using static UnityEditor.PlayerSettings;

public class TrolleyMovement : MonoBehaviour
{
    [SerializeField] private RopeRenderer ropeRenderer;
    [SerializeField] private float cageSize = 9f;
    [SerializeField] public float velocity = 4f;
    [SerializeField] public float velocitySecondary = 4f;

    /** Creo que esto es innecesario porque no se usa en ning�n lado pero por si acaso no lo he borrado - Javi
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
    */

    private Rigidbody2D rb;
    private float xInput;
    private bool isInLoop;
    private float fanForce = 0f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        isInLoop = false;
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        if (!isInLoop) {return;}
        xInput = Input.GetAxis("Horizontal");

        //if (transform.position.x >= cageSize / 2 && xInput > 0)
        //{
        //    xInput = 0;
        //}
        //else if (transform.position.x <= -cageSize / 2 && xInput < 0)
        //{
        //    xInput = 0;
        //}

        rb.linearVelocityX = xInput * velocity + fanForce;
    }

    private void Update()
    {
        if(!isInLoop) {return;}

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


    public void StartLoop()
    {
        isInLoop = true;

        Vector3 _vec = transform.position;
        _vec.x = 0.0f;

        transform.position = _vec;
        ropeRenderer.setTrolleyPosition(_vec);
    }


    public void EndLoop()
    {
        isInLoop = false;

        Vector3 _vec = transform.position;
        _vec.x = 0.0f;

        transform.position = _vec;
        ropeRenderer.setTrolleyPosition(_vec);

    }

    public void SetFanForce(float force)
    {
        fanForce = force;
    }
}