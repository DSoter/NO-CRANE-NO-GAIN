using UnityEngine;
using UnityEngine.Events;

public class Basket : MonoBehaviour
{

    [Header("LINKS")]

    [SerializeField] UnityEvent<GameObject> onItemTrigger;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        collision.gameObject.GetComponent<PolygonCollider2D>().enabled = false;
        onItemTrigger?.Invoke(collision.gameObject);
    }


}
