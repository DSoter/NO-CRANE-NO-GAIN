using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEditor.PlayerSettings;

public class TrolleyMovement : MonoBehaviour
{
    [SerializeField] float cageSize = 17f;
    [SerializeField] float velocity = 4f;

    private Rigidbody2D rb;
    private float xInput;
    private bool ready = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        //Evita que el gancho se quede pillado al iniciar la escena
        StartCoroutine(StartingShake());
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (ready)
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
    IEnumerator StartingShake(){
        rb.linearVelocityX = 0.5f;
        yield return new WaitForSeconds(0.1f);
        rb.linearVelocityX = 0;
        ready = true;
    }
}
