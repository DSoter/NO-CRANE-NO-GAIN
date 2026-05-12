using UnityEngine;

public class WindAffectedItem : MonoBehaviour
{

    [SerializeField] private float forceMultiplier = 1f;
    private Rigidbody2D rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private FanController fan;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        fan = FindObjectOfType<FanController>();
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (rb == null) return;
        if (fan == null || !fan.IsFanActive) return;

        Debug.Log($"Item {name}: aplicando fuerza {fan.CurrentFanForce}");
        rb.AddForce(new Vector2(fan.CurrentFanForce * forceMultiplier, 0));
    }


}
