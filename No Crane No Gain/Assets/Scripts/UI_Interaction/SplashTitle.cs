using System.Collections;
using UnityEngine;
using DG.Tweening;

public class SplashTitle : MonoBehaviour
{
    [SerializeField] private GameObject[] titleParts;

    private void OnEnable()
    {
        StartCoroutine(TitleOnEnterAnimation());
    }

    IEnumerator TitleOnEnterAnimation()
    {

        //TOTAL TIME: 

        yield return new WaitForSeconds(1);

        titleParts[0].transform.DOLocalMoveX(0, 0.8f).SetEase(Ease.OutBounce);
        yield return new WaitForSeconds(0.8f);
        titleParts[1].transform.DOLocalMoveX(0, 0.8f).SetEase(Ease.OutBounce);
        yield return new WaitForSeconds(0.8f);
        titleParts[2].transform.DOLocalMoveX(0, 0.8f).SetEase(Ease.OutBounce);
        yield return new WaitForSeconds(0.8f);
        titleParts[3].transform.DOLocalMoveX(0, 0.8f).SetEase(Ease.OutBounce);
    }

}
