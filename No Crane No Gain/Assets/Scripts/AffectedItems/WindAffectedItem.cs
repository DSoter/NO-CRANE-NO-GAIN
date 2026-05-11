using UnityEngine;

public class WindAffectedItem : MonoBehaviour
{
    private Rigidbody2D rb;
    private bool inWindZone = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private FanController fan;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        fan = FindObjectOfType<FanController>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if(!inWindZone || rb == null) return;
        if(fan == null || !fan.IsFanActive) return;

        Debug.Log($"Item {name}: aplicando fuerza {fan.CurrentFanForce}");
        rb.AddForce(new Vector2(fan.CurrentFanForce, 0));
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Wind"))
        {
            inWindZone = true;
            Debug.Log($"Item {name} entró en zona de viento");
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Wind"))
        {
            inWindZone = false;
        }
    }

}
