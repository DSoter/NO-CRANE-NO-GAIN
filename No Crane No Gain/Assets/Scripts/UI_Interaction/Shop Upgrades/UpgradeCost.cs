using System;
using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class UpgradeCost : MonoBehaviour
{
    private TextMeshProUGUI _tmp;
    [SerializeField] private TemporalAbility _habiltyScript;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _tmp = GetComponent<TextMeshProUGUI>();
    }

    // Update is called once per frame
    void Update()
    {
        _tmp.text = EconomyManager.Instance.FormatUnits(_habiltyScript.GetCurrentCost()) + " $";
    }

}
