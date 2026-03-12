using System.Collections;
using UnityEngine;

public class PrizeInfo : MonoBehaviour
{
    protected bool isCollected;

    [Header("Prize Info")]
    [SerializeField] protected int coins;


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(!isCollected && collision.gameObject.layer == 8)
        {
            StartCoroutine(CollectPrize());
        }
    }


    IEnumerator CollectPrize() {

        isCollected = true;
        yield return new WaitForSeconds(1);
        EconomyManager.Instance.addCoins(coins);
        Destroy(gameObject);

    }
}
