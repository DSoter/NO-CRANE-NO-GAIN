using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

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

    [Header("MOVEMENT CONFIG")]
    [SerializeField] private float maxOffset = 0.5f;
    [SerializeField] private float movementVelocity = 1f;
    private float acumulatedMovement = 0;
    private Vector2 initialPos;

    private bool isFanActive = false;
    private float currentFanForce = 0f;
    private bool clawInZone = false;
    public bool IsFanActive => isFanActive;
    public float CurrentFanForce => currentFanForce;

    private IEnumerator fanCycleCoroutine;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        fanCycleCoroutine = FanCycle();
        initialPos = transform.position;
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

    void FixedUpdate()
    {
        if (fanAnimator != null)
            fanAnimator.SetBool("isSpinning", isFanActive);

        if (!isFanActive)
        {
            currentFanForce = 0f;
            trolley.SetFanForce(0f);
            return;
        }

        float currentFrequency = baseFrequency + Mathf.Sin(Time.time * 0.7f) * frequencyVariation;
        currentFanForce = Mathf.Abs(Mathf.Sin(Time.time + currentFrequency) * maxFanForce);

        if(clawInZone && !rope.isWaiting())
            trolley.SetFanForce(currentFanForce);
        else
            trolley.SetFanForce(0f);

    }

    private void Update()
    {
        transform.position = initialPos + new Vector2(0, maxOffset * Mathf.Sin(acumulatedMovement));
        acumulatedMovement += movementVelocity*Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Claw"))
            clawInZone = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Claw"))
        {
            clawInZone = false; 
            trolley.SetFanForce(0f);
        }
    }


}