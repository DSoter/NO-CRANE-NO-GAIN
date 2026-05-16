using System.Runtime.CompilerServices;
using UnityEngine;

public class SkillEffectManager : MonoBehaviour
{
    [Header("Game Controllers")]
    [SerializeField] private TrolleyMovement trolley;
    [SerializeField] private ClawController claw;
    [SerializeField] private EconomyManager economy;

    [Header("Managers")]
    [SerializeField] private SceneManager sceneManager;

    [SerializeField] private GameObject machine1;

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
        MoreValueMachine2 = 12,
        UnlockShop = 3,
        KeepMoney = 8
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (trolley != null) baseTrolleyVelocity = trolley.velocity;
        if (claw != null) baseClawForce = claw.MaxForce;

        LoadSavedEffects();   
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
        if(sceneManager != null)
        {
            sceneManager.SpendHabilityPoints(cost);
        }

        ApplySkillEffect(skillID, level);
    }

    /***
     * 
     * ApplySkillEffect(int skillID, int level) es un método que consulta el ID
     * del JSON para identificar la habilidad y llama a la función correspondiente
     * 
     */
    private void ApplySkillEffect(int skillID, int level)
    {
        switch ((SkillIDs)skillID)
        {
            case SkillIDs.FreeMachine:
                ApplyFreeMachine(level); 
                break;
            case SkillIDs.MoreMoney:
                MoreMoneyFirst(level);
                break;
            case SkillIDs.MoreHabPoints:
                MoreHabPoints(level);
                break;
            case SkillIDs.ExtraValueLastMinute:
                ExtraValueLastMinute(level);
                break;
            case SkillIDs.OneMinuteMore:
                MoreTimeForRound(level);
                break;
            case SkillIDs.RareItems:
                RareItems(level);
                break;
            case SkillIDs.OneLvlExtra1:
                TempHabLvl1(level);
                break;
            case SkillIDs.OneLvlExtra2:
                TempHabLvl2(level);
                break;
            case SkillIDs.SaveLvlTemp:
                SaveStateTempHab();
                break;
            case SkillIDs.MoreValueMachine1:
                MoreValueMachine1(level);
                break;
            case SkillIDs.MoreValueMachine2:
                MoreValueMachine2(level);
                break;
            case SkillIDs.UnlockShop:
                UnlockShop();
                break;
            case SkillIDs.KeepMoney:
                KeepMoney();
                break;

            default:
                Debug.LogWarning($"Habilidad con ID {skillID} no tiene un efecto programado aún.");
                break;
        }    
    }


    // Implementación de los perks

    private void ApplyFreeMachine(int level)
    {

        sceneManager.isFirstMachineUnlocked = true;
        machine1.GetComponent<MachineInfo>().MachineInitialCost_s = 0;

        Debug.Log("Perk Activado: ¡La primera partida es gratis!");
        
    }

    private void MoreMoneyFirst(int level)
    {
        int bonusMoney = 30 * level;
        sceneManager.initialMoney = 10 + bonusMoney;
        Debug.Log($"Perk activado: Ahora empiezas la partida con {sceneManager.initialMoney} monedas");

    }

    private void MoreHabPoints(int level) 
    { 

        EconomyManager.Instance.bonusHpPerNewItem = level;
        Debug.Log($"Perk Activado: Ahora los nuevos coleccionables dan {level} puntos extra de habilidad.");

    }

    private void ExtraValueLastMinute(int level) 
    { 

        sceneManager.lastMinuteMultiplier = 1+ level;
        Debug.Log($"Perk Activado: En el último minuto, los premios valen x{sceneManager.lastMinuteMultiplier}");

    }
 

    private void MoreTimeForRound(int level)
    {

        sceneManager.startingTimeMultiplier = 1.5f;
        Debug.Log($"Perk Activado: Ahora el tiempo de la ronda se verá incrementado en un factor {sceneManager.startingTimeMultiplier}");

    }

    private void RareItems(int level)
    {
    }

    private void TempHabLvl1(int level) 
    {
        
        sceneManager.SetStartingTemporalLevel(TemporalAbility.e_AbilityID.CRANE_SIZE, level);
        Debug.Log($"Perk activado: Ahora empiezas cada loop con Nivel {level} en Tamaño de Garra");
        
    }
    private void TempHabLvl2(int level) 
    {

        sceneManager.SetStartingTemporalLevel(TemporalAbility.e_AbilityID.CRANE_SPEED, level);
        Debug.Log($"Perk activado: Ahora empiezas cada loop con Nivel {level} en Velocidad horizontal");
        
    }
    private void SaveStateTempHab()
    {

        sceneManager.saveStateTempHabs = true;
        Debug.Log("Perk Activado: Ahora el estado de las mejoras temporales debe guardarse");

    }
    private void MoreValueMachine1(int level) 
    {
        sceneManager.machine1Multiplier = 1 + level;
        Debug.Log("Perk activado: ahora los items de la máquina 1 han incrementado su valor");
    }
    private void MoreValueMachine2(int level) 
    {
        sceneManager.machine2Multiplier = 1 + level;
        Debug.Log("Perk activado: ahora los items de la máquina 2 han incrementado su valor");
    }

    private void UnlockShop()
    {
        sceneManager.unlockedShop = true;
        Debug.Log("Perk activado: ahora aparecerá la tienda a la izquierda de la máquina");
    }

    private void KeepMoney()
    {
        sceneManager.saveMoneyLoop = true;
        Debug.Log("Perk activado: ahora el dinero que tengas al morir se guardará para la siguiente partida");
    }
}
