using System.Collections;
using UnityEngine;
using DG.Tweening;

public class SplashTitle : MonoBehaviour
{
    [SerializeField] private GameObject[] titleParts;

    [Space(5)]
    [Header("Timing Settings")]
    [SerializeField] private float betweenAnimAndSound = 0.25f;

    private AudioSource impactSound;

    private void OnEnable()
    {
        impactSound = GetComponent<AudioSource>();
        StartCoroutine(TitleOnEnterAnimation());
    }

    IEnumerator TitleOnEnterAnimation()
    {

        //TOTAL TIME: 

        yield return new WaitForSeconds(1);

        titleParts[0].transform.DOLocalMoveX(0, 0.3f).SetEase(Ease.OutBounce);
        yield return new WaitForSeconds(betweenAnimAndSound);
        impactSound.PlayOneShot(impactSound.clip);
        yield return new WaitForSeconds(0.5f);

        titleParts[1].transform.DOLocalMoveX(0, 0.3f).SetEase(Ease.OutBounce);
        yield return new WaitForSeconds(betweenAnimAndSound);
        impactSound.PlayOneShot(impactSound.clip);
        yield return new WaitForSeconds(0.4f);

        titleParts[2].transform.DOLocalMoveX(0, 0.3f).SetEase(Ease.OutBounce);
        yield return new WaitForSeconds(betweenAnimAndSound);
        impactSound.PlayOneShot(impactSound.clip);
        yield return new WaitForSeconds(0.2f);

        titleParts[3].transform.DOLocalMoveX(0, 0.3f).SetEase(Ease.OutBounce);
        yield return new WaitForSeconds(betweenAnimAndSound);
        impactSound.PlayOneShot(impactSound.clip);
    }

}
