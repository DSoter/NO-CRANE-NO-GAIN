using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class CollectibleInfo : PrizeInfo
{
    [Space(5)]

    [Header("Collectible Info")]
    [SerializeField] private int id = 0;
    [SerializeField] private int habilityPoints = 1;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!isCollected && collision.gameObject.layer == 8)
        {
            StartCoroutine(CollectCollectable());
        }
    }

    IEnumerator CollectCollectable() {

        isCollected = true;

        //Si es la primera vez que se consigue el coleccionable
        if (!EconomyManager.Instance.checkCollectable(id))
        {
            //EconomyManager.Instance.collectableEarned(id);
            EconomyManager.Instance.addPoints(habilityPoints);
        }

        yield return new WaitForSeconds(1);
        EconomyManager.Instance.addCoins(coins);
               
        Destroy(gameObject);

    }
}
