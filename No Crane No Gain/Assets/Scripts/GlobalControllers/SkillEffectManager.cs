using System.Runtime.CompilerServices;
using UnityEngine;

public class SkillEffectManager : MonoBehaviour
{
    [Header("Game Controllers")]
    [SerializeField] private TrolleyMovement trolley;
    [SerializeField] private ClawController claw;
    [SerializeField] private EconomyManager economy;

    [Header("Base Stats - Para cálculos porcentuales")]
    private float baseTrolleyVelocity;
    private float baseClawForce;

    public enum SkillIDs
    {
        FreeMachine = 1,
        MoreMoney = 2,
        MoreHabPoints = 5,
        RareItems = 9,
        ExtraValueLastMinute = 11,
        OneMinuteMore = 17,
        OneLvlExtra1 = 6,
        OneLvlExtra2 = 13,
        SaveLvlTemp = 14,
        MoreValueMachine1 = 7,
        MoreValueMachine2 = 12
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (trolley != null) baseTrolleyVelocity = trolley.velocity;
        if (claw != null) baseClawForce = claw.MaxForce;

        LoadSavedEffects();   
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    /**
     * LoadSavedEffects() es una función que carga las habilidades ya compradas
     */
    private void LoadSavedEffects()
    {
        var activeSkills = SkillTreeManager.Instance.GetActiveSkills();

        foreach (var skill in activeSkills)
        {
            ApplySkillEffect(skill.ID, skill.currentLevel);
        }

    }

    public void OnSkillUnlocked(int skillID, int cost, int level)
    {
        ApplySkillEffect(skillID, level);
    }

    /**
     * ApplySkillEffect(int skillID, int level) es un método que consulta el ID
     * del JSON para identificar la habilidad y llama a la función correspondiente
     */
    private void ApplySkillEffect(int skillID, int level)
    {
        switch ((SkillIDs)skillID)
        {
            case SkillIDs.FreeMachine:
                //ApplyFreeMachine(level); 
                break;
            case SkillIDs.MoreMoney:

                break;
            case SkillIDs.MoreHabPoints:

                break;
            case SkillIDs.ExtraValueLastMinute:

                break;
            case SkillIDs.OneMinuteMore:

                break;
            case SkillIDs.RareItems:

                break;
            case SkillIDs.OneLvlExtra1:

                break;
            case SkillIDs.OneLvlExtra2:

                break;
            case SkillIDs.SaveLvlTemp:

                break;
            case SkillIDs.MoreValueMachine1:

                break;
            case SkillIDs.MoreValueMachine2:

                break;
            default:

                break;

        }
    }
}
