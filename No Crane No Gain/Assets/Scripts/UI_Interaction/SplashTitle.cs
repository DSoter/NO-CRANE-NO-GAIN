using System.Collections;
using UnityEngine;
using DG.Tweening;

public class SplashTitle : MonoBehaviour
{
    [SerializeField] private GameObject[] titleParts;

    private void OnEnable()
    {
        Debug.Log("Start");

        StartCoroutine(TitleOnEnterAnimation());
    }

    IEnumerator TitleOnEnterAnimation()
    {
        Debug.Log("Corroutine");
        yield return new WaitForSeconds(1);
        titleParts[0].transform.DOLocalMoveX(0, 0.2f).SetEase(Ease.InBounce);
        yield return new WaitForSeconds(0.2f);
        titleParts[1].transform.DOLocalMoveX(0, 0.2f).SetEase(Ease.InBounce);
        yield return new WaitForSeconds(0.2f);
        titleParts[2].transform.DOLocalMoveX(0, 0.2f).SetEase(Ease.InBounce);
        yield return new WaitForSeconds(0.2f);
        titleParts[3].transform.DOLocalMoveX(0, 0.2f).SetEase(Ease.InBounce);
    }

}
