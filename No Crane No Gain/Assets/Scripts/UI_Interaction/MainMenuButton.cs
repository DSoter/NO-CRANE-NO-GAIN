using DG.Tweening.Core;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using DG.Tweening;

public class MainMenuButton : MonoBehaviour
{
    [Header("Waving Settings")]
    [SerializeField] private float initialOffset = 0;
    [SerializeField] private float maxOffset = 0.2f;
    [SerializeField] private float wavingVelocity = 1;

    private float acumulativeAngle = 0;
    private float startingY;

    [Header("Hover Settings")]
    [SerializeField] private float maxScale = 1.2f;


    // Update is called once per frame

    private void Start()
    {
        startingY = transform.position.y;
    }
    void Update()
    {
        Waving();
    }

    private void Waving()
    {
        transform.position = new Vector2(transform.position.x, startingY + Mathf.Sin(Mathf.Deg2Rad * (initialOffset + acumulativeAngle)) * maxOffset);
        acumulativeAngle += Time.deltaTime * wavingVelocity;

        if(acumulativeAngle > 360)
        {
            acumulativeAngle -= 360;
        }

    }

    private void OnMouseEnter()
    {
        transform.DOKill();
        transform.DOScale(maxScale, 0.2f);
    }

    private void OnMouseExit() {
        transform.DOKill();
        transform.DOScale(1f, 0.2f);
    }
}
