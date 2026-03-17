using UnityEngine;
using UnityEngine.Events;

public class Basket : MonoBehaviour
{

    [Header("LINKS")]

    [SerializeField] UnityEvent<GameObject> onItemTrigger;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        collision.gameObject.GetComponent<CircleCollider2D>().enabled = false;

        Debug.Log("INVOKING ON TRIGGER");
        onItemTrigger?.Invoke(collision.gameObject);
    }


}
