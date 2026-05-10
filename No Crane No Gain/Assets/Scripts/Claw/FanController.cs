using System.Collections;
using UnityEngine;

public class FanController : MonoBehaviour
{
    [Header ("REFERENCIAS")]
    [SerializeField] private Animator fanAnimator;
    [SerializeField] private TrolleyMovement trolley;
    [SerializeField] private RopeController rope;

    [Header ("VENTILADOR CONFIG")]
    [SerializeField] private float maxFanForce = 10f;
    [SerializeField] private float baseFrequency = 1f;
    [SerializeField] private float frequencyVariation = 0.5f;
    [SerializeField] private float minActiveTime = 3f;
    [SerializeField] private float maxActiveTime = 15f;
    [SerializeField] private float minInactiveTime = 2f;
    [SerializeField] private float maxInactiveTime = 4f;

    private bool isFanActive = false;
    private float currentFanForce = 0f;

    private IEnumerator fanCycleCoroutine;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        fanCycleCoroutine = FanCycle();

    }

    // Update is called once per frame
    public void StartFanCycle()
    {
        if(fanCycleCoroutine != null)
            StopCoroutine(fanCycleCoroutine);

        StartCoroutine(fanCycleCoroutine);
    }

    public void StopFanCycle()
    {
        if(fanCycleCoroutine != null)
            StopCoroutine(fanCycleCoroutine);
        
        currentFanForce = 0f;
        currentFanForce = 0f;
        trolley.SetFanForce(0f);
        isFanActive = false;
    }

    private IEnumerator FanCycle()
    {
        while (true)
        {
            // Fase apagado
            isFanActive = false;
            currentFanForce = 0f;
            trolley.SetFanForce(0f);
            yield return new WaitForSeconds(Random.Range(minInactiveTime, maxInactiveTime));

            // Fase encendido
            isFanActive = true;
            yield return new WaitForSeconds(Random.Range(minActiveTime, maxActiveTime));
        }
    }

    private void Update()
    {
        if (fanAnimator != null)
            fanAnimator.SetBool("isSpinning", isFanActive);

        if (!isFanActive) return;
        RopeController.RopeState currentRopeState = rope.getCurrentState();
        if (rope.isWaiting()) return;

        float currentFrequency = baseFrequency + Mathf.Sin(Time.time * 0.7f) * frequencyVariation;
        currentFanForce = Mathf.Abs(Mathf.Sin(Time.time + currentFrequency) * maxFanForce);
        trolley.SetFanForce(currentFanForce);


       

    }
}
