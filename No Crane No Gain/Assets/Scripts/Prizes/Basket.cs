using UnityEngine;
using UnityEngine.Events;

public class Basket : MonoBehaviour
{

    [Header("LINKS")]

    [SerializeField] UnityEvent<GameObject> onItemTrigger;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == 7) {

            foreach(Collider2D col in collision.gameObject.GetComponents<Collider2D>()) {
                col.enabled = false;
            }

            onItemTrigger?.Invoke(collision.gameObject);

        }

    }


}
