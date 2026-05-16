using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem.XR.Haptics;

public class TemporalAbility : MonoBehaviour
{
    
    /***
    *
    *   Id que identificará el tipo de mejora
    *   en la función SetUpShop() del script SceneManager
    *   se actualizara el botón en función al 
    *   id del botón
    *
    */
    public enum e_AbilityID
    {
        CRANE_SIZE,
        CRANE_SPEED

    }

    [Header("CONFIG")]
    public e_AbilityID AbilityID;
    
    [Space(10)]

    public int startingLevel;
    public int maxLevel;
    [SerializeField] private int pricePerLevel;

    [Space(20)] 
    [Header("LINKS")]

    [SerializeField] GameObject abilityButton;  
    [SerializeField] GameObject levelGrid;
    [SerializeField] GameObject gridUnit;
    
    [Space(10)] 

    public UnityEvent<e_AbilityID> onPressedButton;

    

    private GenericButton abilityButtonScript;
    private Grid g_levelGrid;
    private GameObject[] levelTiles;
    private int currentLevel;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        gameObject.tag = "Temporal_Ability";

        levelTiles = new GameObject[maxLevel];

        abilityButton = transform.GetChild(0).gameObject;
        levelGrid     = transform.GetChild(1).gameObject;
        currentLevel  = startingLevel;

        abilityButtonScript  = abilityButton.GetComponent<GenericButton>();
        g_levelGrid = levelGrid.GetComponent<Grid>();  

        setupHabilityLevel();
    }

    /***
    *
    * setupHabilityLevel() basicamente crea un Sprite negro 
    * (cada sprite representa un nivel) por cada nivel que pueda 
    * tener la habilidad, y pinta de naranja los niveles que ya 
    * están desbloquedaos
    *
    */
    void setupHabilityLevel()
    {
        int x_offset = 0;
        Vector3Int  cellPosition;
        for (int i = 0; i < maxLevel; i++)
        {  
            if ((i % 5 == 0) && i != 0) {x_offset += 1;}
            cellPosition = new Vector3Int(x_offset, i%5, 0);

            levelTiles[i] = Instantiate(gridUnit, levelGrid.transform);
            levelTiles[i].transform.localPosition = g_levelGrid.GetCellCenterLocal(cellPosition);
            
            // Change color if the level is unlocked 
            if(i <= currentLevel && i != 0)
            {
                SpriteRenderer renderer = levelTiles[i-1].GetComponent<SpriteRenderer>();
                renderer.color = new Color(1.0f, 0.5f, 0.0f, 1.0f);
            }
        }
    }


    /***
    *
    *   updateLevel(int newLevel) es un método llamado por el SceneManager
    *   para actualizar el nivel de una habilidad por cada loop.
    *
    */
    public void updateLevel(int newLevel)
    {
        currentLevel = newLevel;
        for(int i = 0; i < newLevel; i++)
        {
            SpriteRenderer renderer = levelTiles[i].GetComponent<SpriteRenderer>();
            renderer.color = new Color(1.0f, 0.5f, 0.0f, 1.0f);
        }
        for(int i = newLevel; i < maxLevel; i++)
        {
            SpriteRenderer renderer = levelTiles[i].GetComponent<SpriteRenderer>();
            renderer.color = new Color(0.0f, 0.0f, 0.0f, 1.0f);

        }
    }

    /***
    *
    * checkButtonPressDown() observa activamente el
    * cambio de estado del botón de la habilidad.
    * Si el botón cambia de estado, se le suma un 
    * nivel a la habilidad y se dibuja en pantalla.
    *
    * Idealmente en el futuro se enviará un evento al 
    * SceneManager para actualizar el estado del jugador.
    *
    */
    void checkButtonPressDown()
    {
        if(abilityButtonScript.state != GenericButton.e_ButtonStates.released ) {return;}

        currentLevel++;
        if(currentLevel <= maxLevel)
        {
            SpriteRenderer renderer = levelTiles[currentLevel-1].GetComponent<SpriteRenderer>();
            renderer.color = new Color(1.0f, 0.5f, 0.0f, 1.0f);

            onPressedButton?.Invoke(AbilityID);

        }

    }


    /***
    *
    *   OnButtonPressDown() es una derivada de
    *   checkButtonPressDown(), pero en lugar de
    *   espera activa, solo es activado con un evento
    *   invocado desde su botón, por lo que nos libramos
    *   de condiciones de carrera y mejoramos la latencia.
    *
    */
    public void OnButtonPressDown()
    {
        int cost = GetCurrentCost();
        if (cost > EconomyManager.Instance.getCoins())
            return;

        currentLevel++;
        if(currentLevel <= maxLevel)
        {
            SpriteRenderer renderer = levelTiles[currentLevel-1].GetComponent<SpriteRenderer>();
            renderer.color = new Color(1.0f, 0.5f, 0.0f, 1.0f);
            EconomyManager.Instance.removeCoins(cost);

            onPressedButton?.Invoke(AbilityID);

        }
    }

    public int GetCurrentCost()
    {
        return (int) Mathf.Pow(pricePerLevel, currentLevel + 1);
    }
    int getMaxLevel()
    {
        return maxLevel;
    }

}
