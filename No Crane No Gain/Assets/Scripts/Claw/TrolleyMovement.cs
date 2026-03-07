using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEditor.PlayerSettings;

public class TrolleyMovement : MonoBehaviour
{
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
    private bool ready = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        if (ready || true)
        {
            xInput = Input.GetAxis("Horizontal");

            if (transform.position.x >= cageSize / 2 && xInput > 0)
            {
                xInput = 0;
            }
            else if (transform.position.x <= -cageSize / 2 && xInput < 0)
            {
                xInput = 0;
            }

            rb.linearVelocityX = xInput * velocity;
        }
    }

    //Aplica un pequeño meneo al gancho al comenzar la escena, y otorga el control al jugador
    //IEnumerator StartingShake(){
    //    rb.linearVelocityX = 0.5f;
    //    yield return new WaitForSeconds(0.2f);
    //    rb.linearVelocityX = 0;
    //    ready = true;
    //}
}
