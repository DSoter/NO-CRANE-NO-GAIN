using DG.Tweening;
using NUnit.Framework.Constraints;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;


public class SceneManager : MonoBehaviour
{


    /***
    *
    *   Las Escenas en el inspector DEBEN SEGUIR ESTE ORDEN
    *   porque su index se mapeará de la misma forma.
    *
    *   MAIN_MENU -> Scenes[0]
    *   PAUSE     -> Scenes[1]
    *   PITONISE  -> Scenes[2]
    *   MACHINE1  -> Scenes[3]
    *   MACHINEn  -> Scenes[n]
    *
    */
    private enum e_Scenes
    {
        SPLASH = 0,
        MAIN_MENU = 1,
        PITONISE = 2,
        MACHINE_ELECTION = 3,
        MACHINE = 4,
        WIN = 5
    }

    private enum e_MachineNumber
    {
        MACHINE1 = 0,
        MACHINE2 = 1,
        MACHINE3 = 2,
    }

    [Header("REFERENCES")]

    [SerializeField] TextMeshProUGUI timer;
    [SerializeField] TextMeshProUGUI money;
    [SerializeField] TextMeshProUGUI money2;
    [SerializeField] GameObject UI;
    [SerializeField] GameObject EndLoopButton;
    [SerializeField] TrolleyMovement Trolley;
    [SerializeField] GameObject ClawBase;
    [SerializeField] GameObject shop;
    [SerializeField] GameObject shopTrigger;

    [Space(10)]

    [Header("Background")]
    [SerializeField] GameObject BackGround;
    [SerializeField] Color[] colors;
    [SerializeField] float lerpTime;



    [Space(20)]

    [Header("SCENES")]

    [SerializeField] GameObject[] Scenes;
    [SerializeField] GameObject[] Machines;

    [Header("HABILITIES")]
    [SerializeField] GameObject[] Abilities;

    [Header("STATS")]

    [Header("Multipliers")]
    // Multiplicadores 
    [SerializeField] float sizeMultiplier;
    [SerializeField] float speedMultiplier;
    [SerializeField] float itemValueMultiplier;
    [SerializeField] public float startingTimeMultiplier;
    [SerializeField] float debuffMultiplier; // a menor el numero, menor tiempo de debufo

    [Space(10)]

    [Header("Probabilities")]
    // Probabilidades de que aparezcan distintos objetos
    [SerializeField] float commonItemChance;
    [SerializeField] float rareItemChance;
    [SerializeField] float ultraItemChance;
    [SerializeField] float LegendItemChance;
    [SerializeField] float doubleValueChance; // probabilidad de que el valor de un objeto se duplique al obtenerlo 

    [Space(10)]

    [Header("Initial Values")]
    // Valores iniciales y niveles base

    [SerializeField] e_Scenes startingScene;
    [SerializeField] float startingTime;
    [SerializeField] public int initialMoney = 10;
    [SerializeField] int craneSizeLevel;
    [SerializeField] int craneSpeedLevel;
    [SerializeField] int bonusTime;

    [Space(10)]

    [Header("Skills")]

    public bool isFirstMachineUnlocked;
    public int lastMinuteMultiplier = 1;
    public bool isBonusTimeUnlocked;
    public bool isMagnetUnlocked;
    public bool isGhostHookUnlocked;
    public bool saveMoneyLoop;
    public bool saveStateTempHabs = false;
    public int machine1Multiplier = 1;
    public int machine2Multiplier = 1;
    public bool unlockedShop = false;


    [Space(10)]

    [Header("State Variables")]
    // Variables de estado y activas
    [SerializeField] bool isKeepMoneyUnlocked;
    [SerializeField] bool bonusTimeEnable;
    //[SerializeField] bool LastMinuteEnabled;

    [Space(5)]
    [SerializeField] bool s_disableTimer;

    [Space(30)]
    [Header("EVENTS")]

    [Space(5)]
    [Header("Global state signals")]
    [SerializeField] UnityEvent startLoop;
    [SerializeField] UnityEvent endLoop;

    [SerializeField] UnityEvent<int> StartTransitionEvent;
    [SerializeField] UnityEvent EndTransitionEvent;

    [SerializeField] UnityEvent EnterSelectionScene;
    [SerializeField] UnityEvent ExitSelectionScene;


    [Space(5)]
    [Header("Spawn/Destro objects")]
    [SerializeField] UnityEvent<int> spawnObjects;
    [SerializeField] UnityEvent destroyObjects;

    [Space(5)]
    [Header("Bucket list manipulation")]
    [SerializeField] UnityEvent<int> loadBucketList;
    [SerializeField] UnityEvent destroyBucketList;

    [Space(5)]
    [Header("Splash")]
    [SerializeField] private GameObject flashCanvas;

    [Space(5)]
    [Header("Pause")]
    [SerializeField] private GameObject pauseMenu;

    [Space(5)]
    [Header("Credits")]
    [SerializeField] private GameObject creditsParticleSystem1;
    [SerializeField] private GameObject creditsParticleSystem2;
    [SerializeField] private Collider2D[] mainMenuButtons;

    [Space(5)]
    [Header("Machines Settings")]
    public int[] machinesEntryPrice;



    /////////////////////////////////////////

    private AudioManager audioManager;

    private Dictionary<TemporalAbility.e_AbilityID, TemporalAbility> tempAbilities = new Dictionary<TemporalAbility.e_AbilityID, TemporalAbility>();
    private Dictionary<ActiveAbility.e_AbilityID, GameObject> activeAbilities = new Dictionary<ActiveAbility.e_AbilityID, GameObject>();

    private e_Scenes prevScene;
    private e_Scenes currentScene;
    private e_MachineNumber selectedMachine;

    // Variables per run
    private bool isInLoop;
    private float currentTime;
    private int currentMoney;
    //private int habilityPoints;
    private GenericButton endLoopScript;

    private int baseCraneSizeLevel = 0;
    private int baseCraneSpeedLevel = 0;
    private int deUpgradeSize;
    private int deUpgradeSpeed;
    private TrolleyMovement currentTrolley;
    private GameObject currentClawBase;

    private bool pause = false;
    private bool credits = false;

    private bool initialLock = true;
    private float initialTimer = 0;


    private void Awake()
    {
        InputSystem.settings.maxEventBytesPerUpdate = 0;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioManager = GetComponent<AudioManager>();

        endLoopScript = EndLoopButton.GetComponent<GenericButton>();

        currentScene = startingScene;
        prevScene = (e_Scenes)((int)currentScene - 1);

        currentTime = startingTime;
        SetUpShopOnStartup();
        SetUpStats();

        DisableUI();
        DisableAllScenes();

        EnableScene(Scenes[(int)currentScene]);

        if (currentScene == e_Scenes.SPLASH)
        {
            StartCoroutine(WaitForInitialFade());
        }
        else
        {
            initialLock = false;
        }

        changeBackGroundColor(colors[(int)currentScene]);
    }

    // Update is called once per frame
    void Update()
    {

        switch (currentScene)
        {
            // Splash Inicial
            case e_Scenes.SPLASH:
                {
                    if (!initialLock && Input.anyKeyDown)
                    {
                        StartCoroutine(SkipSplash());
                    }
                    //Sino, esperamos 5s y SkipSplashAutomatico
                    else
                    {
                        initialTimer += Time.deltaTime;

                        if(initialTimer >= 4.5f)
                        {
                            StartCoroutine(SkipSplash());
                        }
                    }

                    break;
                }

            // Menú principal
            case e_Scenes.MAIN_MENU:
                {
                    EnableScene(Scenes[(int)currentScene]);
                    break;
                }

            // selección de máquinas
            case e_Scenes.MACHINE_ELECTION:
                {
                    if (prevScene != currentScene)
                    {
                        if (!saveMoneyLoop || EconomyManager.Instance.getCoins() < initialMoney)
                        {
                            EconomyManager.Instance.setCoins(initialMoney);
                            //UpdateMoneyUI();
                            Debug.Log($"El dinero inicial es {EconomyManager.Instance.getCoins()}");

                        }

                        prevScene = currentScene;
                        changeBackGroundColor(colors[(int)currentScene]);
                        EnterSelectionScene?.Invoke();
                    }





                    /*
                    selectedMachine = e_MachineNumber.MACHINE1;
                    // al pulsar "enter" se inicia el loop
                    if(Input.GetKeyDown(KeyCode.Return))  
                    {
                        goToScene((int) e_Scenes.MACHINE);
                    }*/
                    break;
                }
            // Escena de la máquina donde ocurre el game loop
            case e_Scenes.MACHINE:
                {
                    if (prevScene != currentScene)
                    {
                        prevScene = currentScene;
                        changeBackGroundColor(colors[(int)currentScene]);

                        StartLoop();
                        Debug.Log($"Loop Started on machine {selectedMachine}");
                    }

                    if (currentTime <= 0 && isInLoop)
                    {
                        EndLoop();
                    }

                    break;
                }
            case e_Scenes.PITONISE:
                {
                    // Solo se ejecuta cuando se cambia de escena
                    if (prevScene != currentScene)
                    {
                        prevScene = currentScene;

                        Debug.Log("Loop Ended");
                        changeBackGroundColor(colors[(int)currentScene]);
                        EnableScene(Scenes[(int)e_Scenes.PITONISE]);
                    }

                    break;
                }
        }

        string updatedMoney = EconomyManager.Instance.FormatUnits(EconomyManager.Instance.getCoins()) + "$";

        // Si está en loop, actualizar el tiempo
        if (isInLoop && !s_disableTimer)
        {
            CheckTime();
            money.text = updatedMoney; // ¿Se puede sacar?

        }

        money2.text = updatedMoney;

        // Gestionar menú de Pausa en cualquier escena menos el menú principal
        if (Input.GetKeyDown(KeyCode.Escape) && ((currentScene != e_Scenes.MAIN_MENU) && currentScene != e_Scenes.SPLASH))
        {
            TogglePauseMenu();
        }

        // Gestionar creditos solo en el menú principal
        if (Input.GetKeyDown(KeyCode.Escape) && credits)
        {
            HideCredits();
        }


    }

    /***
    *
    *   SetUpShopOnStartup() se llamará solo al principio del juego,
    *   cuando los assets están cargandose por primera vez.
    *   
    *   Esta función se encarga de almacenar todas las habilidades
    *   y categorizarlas entre Temporales o activas.
    *   Las habilidades temporales serán inicializadas a 0, que tengan,
    *   y las activas serán iniciadas en estado "locked", es
    *   decir que no estarán disponibles para el jugador.
    *
    *   Luego estas variables se actualizarán cuando se llame a SetUpShop().
    *
    */
    void SetUpShopOnStartup()
    {

        // Recorre la lista de botones añadidos 
        // en el inspector y los separa en habilidades
        // temporales o en habilidades activa

        foreach (GameObject Ability in Abilities)
        {
            if (Ability.tag == "Temporal_Ability")
            {
                TemporalAbility script = Ability.GetComponent<TemporalAbility>();
                script.updateLevel(0);
                // Añade el script al diccionario de habilidades
                tempAbilities.Add(script.AbilityID, script);
            }
            else if (Ability.tag == "Active_Ability")
            {
                ActiveAbility script = Ability.GetComponent<ActiveAbility>();
                Ability.SetActive(false);
                activeAbilities.Add(script.AbilityID, Ability);
            }
        }
    }


    void DisableAllScenes()
    {
        foreach (GameObject scene in Scenes)
        {
            scene.SetActive(false);
        }
        foreach (GameObject machine in Machines)
        {
            machine.SetActive(false);
        }
    }

    void EnableScene(GameObject scene)
    {
        scene.SetActive(true);
    }

    void DisableScene(GameObject scene)
    {
        scene.SetActive(false);
    }

    void DisableUI()
    {
        UI.SetActive(false);
    }

    void EnableUI()
    {
        UI.SetActive(true);
    }

    /***
    *
    *   SetUpStats() se encargará de mostrar o esconder las 
    *   habilidades disponibles en función a las mejoras
    *   que se han desbloqueado hasta el momento
    *
    */
    void SetUpStats()
    {
        configureTemporalAbilities();
        configureActiveAbilities();

    }


    /***
    *
    *   configureTemporalAbilities() se encarga de cargar y actualizar los niveles de las
    *   habilidades del jugador
    *
    */
    void configureTemporalAbilities()
    {
        foreach (KeyValuePair<TemporalAbility.e_AbilityID, TemporalAbility> temporal in tempAbilities)
        {
            switch (temporal.Key)
            {
                case TemporalAbility.e_AbilityID.CRANE_SIZE:
                    {
                        // Saturación de niveles
                        if (craneSizeLevel > temporal.Value.maxLevel) { craneSizeLevel = temporal.Value.maxLevel; }
                        if (craneSizeLevel < 0) { craneSpeedLevel = 0; }

                        temporal.Value.updateLevel(craneSizeLevel);
                        break;
                    }
                case TemporalAbility.e_AbilityID.CRANE_SPEED:
                    {
                        // Saturación de niveles
                        if (craneSpeedLevel > temporal.Value.maxLevel) { craneSpeedLevel = temporal.Value.maxLevel; }
                        if (craneSpeedLevel < 0) { craneSpeedLevel = 0; }

                        temporal.Value.updateLevel(craneSpeedLevel);
                        break;
                    }
                default:
                    {
                        Debug.Log("Couldn't recognize Temporal ability: " + temporal.Key);
                        break;
                    }
            }
        }
    }



    /***
    *
    *   configureActiveAbilities() se encarga de cargar y mostrar las abilidades que el 
    *   jugador ha desbloqueado de forma permanente  
    *
    */
    void configureActiveAbilities()
    {
        foreach (KeyValuePair<ActiveAbility.e_AbilityID, GameObject> active in activeAbilities)
        {
            switch (active.Key)
            {
                case ActiveAbility.e_AbilityID.MAGNET:
                    {
                        if (isMagnetUnlocked) { active.Value.SetActive(true); }
                        break;
                    }
                default:
                    {
                        Debug.Log("Couldn't recognize Active ability: " + active.Key);
                        break;
                    }
            }
        }

    }

    /***
    *
    *   StartLoop() será llamada cuando el estado de la escena cambie de 
    *   MACHINE_ELECTION a MACHINE, y basicamente iniciará todo el entorno del bucle
    *   (el tiempo basicamente)
    *   
    */
    void StartLoop()
    {
        isInLoop = true;

        //Reseteamos las estadísticas temporales a la base que nos da el skillTree
        if (!saveStateTempHabs)
        {
            craneSizeLevel = baseCraneSizeLevel;
            craneSpeedLevel = baseCraneSpeedLevel;

        }

        if (unlockedShop)
        {
            shop.SetActive(true);
            shopTrigger.SetActive(true);
        }
        else
        {
            shop.SetActive(false);
            shopTrigger.SetActive(false);
        }



        // Muestra la UI del juego y la máquina que se ha seleccionado
        configureTemporalAbilities();
        EnableUI();

        GameObject currentMachineObj = Machines[(int)selectedMachine];
        EnableScene(currentMachineObj);

        currentTrolley = currentMachineObj.GetComponentInChildren<TrolleyMovement>();

        if (selectedMachine == e_MachineNumber.MACHINE1) currentClawBase = currentMachineObj.transform.Find("Claw/ClawBase").gameObject;
        else currentClawBase = currentMachineObj.transform.Find("Claw_2/ClawBase_2").gameObject;


        // Busca el script ControllerManager solo en la máquina activa
        ControllerManager machineController = currentMachineObj.GetComponent<ControllerManager>();
        if (!machineController) { Debug.LogWarning("No se encontró ControllerManager en " + currentMachineObj.name); }

        machineController.startLoop();

        // Mantener para cuando se implemente el perk de conservar el dinero


        currentTime = startingTime * startingTimeMultiplier;

        // EVENTS

        // Global
        startLoop?.Invoke();

        // Economy manager
        spawnObjects?.Invoke((int)selectedMachine); // spawn de objetos (el argumento pasado es el número de máquina)
        loadBucketList?.Invoke((int)selectedMachine); // carga la lista de coleccionables

    }

    public void EndLoop()
    {
        isInLoop = false;

        deUpgradeSize = craneSizeLevel - baseCraneSizeLevel;
        deUpgradeSpeed = craneSpeedLevel - baseCraneSpeedLevel;
        DeUpgradeAbility(TemporalAbility.e_AbilityID.CRANE_SIZE);
        DeUpgradeAbility(TemporalAbility.e_AbilityID.CRANE_SPEED);


        DisableUI();

        GameObject currentMachineObj = Machines[(int)selectedMachine];

        ControllerManager machineController = currentMachineObj.GetComponent<ControllerManager>();
        if (!machineController) return;
        machineController.endLoop();

        DisableScene(currentMachineObj);

        currentTime = 0;

        // EVENTS

        // Global
        endLoop?.Invoke(); // este evento puede ser utilizado por todos los scritps para saber el estado del juego 

        // Economy manager
        destroyObjects?.Invoke(); // destruye los objetos
        destroyBucketList?.Invoke(); // destruye la lista de coleccionables

        goToScene((int)e_Scenes.PITONISE);
    }

    public void ExitPitoniseScene()
    {
        goToScene((int)e_Scenes.MACHINE_ELECTION);
    }


    public void goToScene(int newScene)
    {
        StartTransition(newScene);
    }

    /***
    *
    *   El método StartTransition() es invocado cada vez que se cambie de escena, y 
    *   es el encargado de realizar la transición entre una escena y otra.
    *   
    *   Llamará al script de transición para que realice la transición, y además 
    *   Se comunique con la escena a cargar para que esta realice las operaciones
    *   necesarias (cargar objetos, destruir objetos, etc.)
    *
    *   Cuando el periodo de transición se pase, se invocará el método EndTransition(),
    *   Que cambiará la escena actual a la correspondiente.
    */

    public void StartTransition(int targetScene)
    {
        StartTransitionEvent?.Invoke(targetScene);

    }

    public void EndTransition(int targetScene)
    {
        changeScene((e_Scenes)targetScene);
        EndTransitionEvent?.Invoke();
    }

    /**
    *
    *   ***DEPRECATED***
    *
    *   Mantener el contexto de la escena previa es importante 
    *   para cambiar a la escena correcta en función a la 
    *   escena de la que provienes
    *   
    */
    void changeScene(e_Scenes newScene)
    {
        prevScene = currentScene;
        currentScene = newScene;

        changeMusic(newScene);

        DisableScene(Scenes[(int)prevScene]);
        EnableScene(Scenes[(int)currentScene]);

    }

    public void OnMachineElection(int MachineIndex)
    {
        if (MachineIndex != 2)
        {
            selectedMachine = (e_MachineNumber)MachineIndex;
            goToScene((int)e_Scenes.MACHINE);
        }
        else
        {
            DisableUI();
            goToScene((int) e_Scenes.WIN);
        }
            ExitSelectionScene?.Invoke();
    }

    private void changeMusic(e_Scenes newScene)
    {

        switch (newScene)
        {

            case e_Scenes.SPLASH:

                audioManager.changeMusic(AudioManager.e_Music.NONE);

                break;

            case e_Scenes.MAIN_MENU:

                audioManager.changeMusic(AudioManager.e_Music.MAIN_MENU);

                break;

            case e_Scenes.MACHINE_ELECTION:

                //audioManager.changeMusic(AudioManager.e_Music.SELECTION);

                break;

            case e_Scenes.MACHINE:

                audioManager.changeMusic(AudioManager.e_Music.CLAW_MACHINE);

                break;

            case e_Scenes.PITONISE:

                audioManager.changeMusic(AudioManager.e_Music.PYTHONESS);


                break;

        }
        ;

    }


    public void changeBackGroundColor(Color newColor)
    {
        StartCoroutine(_changeBackGroundColor(newColor));
    }

    private IEnumerator _changeBackGroundColor(Color newColor)
    {

        float time = 0.0f;

        Material _mat = BackGround.GetComponent<Renderer>().material;
        Color startValue = _mat.color;

        while (time < lerpTime)
        {
            _mat.SetColor("_Color", Color.Lerp(startValue, newColor, time / lerpTime));


            time += Time.deltaTime;

            yield return null;
        }

        _mat.SetColor("_Color", newColor);

    }

    /***
    *
    *   CheckTime() actualizará el tiempo restante, y se encargará
    *   de actualizar las variables relacionadas con el tiempo 
    *   (lastMinute, BonusTime, etc.)
    *   Además, si el tiempo se ha acabado, cambiará automaticamente 
    *   de escena
    *
    */
    void CheckTime()
    {
        currentTime -= 1.0f * Time.deltaTime;

        timer.text = ((int)currentTime).ToString();
    }

    public void UpgradeAbility(TemporalAbility.e_AbilityID id)
    {
        switch (id)
        {
            case TemporalAbility.e_AbilityID.CRANE_SPEED:
                {
                    if (craneSpeedLevel < tempAbilities[id].maxLevel)
                    {
                        craneSpeedLevel++;
                        tempAbilities[id].updateLevel(craneSpeedLevel);

                        //float speed = Trolley.Velocity * speedMultiplier;
                        currentTrolley.velocity = currentTrolley.velocity * speedMultiplier;
                        currentTrolley.velocitySecondary = currentTrolley.velocitySecondary * speedMultiplier;
                    }
                    break;
                }
            case TemporalAbility.e_AbilityID.CRANE_SIZE:
                {
                    if (craneSizeLevel < tempAbilities[id].maxLevel)
                    {
                        craneSizeLevel++;
                        tempAbilities[id].updateLevel(craneSizeLevel);

                        currentClawBase.transform.localScale = new Vector3(currentClawBase.transform.localScale.x * sizeMultiplier, currentClawBase.transform.localScale.y * sizeMultiplier, 1f);

                    }
                    break;

                }
            default:
                {
                    Debug.Log("Habilidad Comprada no reconocida");
                    break;
                }
        }
    }

    public void DeUpgradeAbility(TemporalAbility.e_AbilityID id)
    {
        switch (id)
        {
            case TemporalAbility.e_AbilityID.CRANE_SPEED:
                {
                    if (!saveStateTempHabs)
                    {
                        for (int i = 0; i < deUpgradeSpeed; i++)
                        {
                            craneSpeedLevel--;
                            //tempAbilities[id].updateLevel(craneSpeedLevel);
                            currentTrolley.velocity = currentTrolley.velocity / speedMultiplier;
                            currentTrolley.velocitySecondary = currentTrolley.velocitySecondary / speedMultiplier;

                        }
                    }
                    break;
                }
            case TemporalAbility.e_AbilityID.CRANE_SIZE:
                {
                    if (!saveStateTempHabs)
                    {
                        for (int i = 0; i < deUpgradeSize; i++)
                        {
                            craneSizeLevel--;
                            currentClawBase.transform.localScale = new Vector3(currentClawBase.transform.localScale.x / sizeMultiplier, currentClawBase.transform.localScale.y / sizeMultiplier, 1f);
                        }
                    }
                    break;

                }
            default:
                {
                    Debug.Log("Habilidad Comprada no reconocida");
                    break;
                }
        }

    }

    public void checkCollectable(bool wasUnlocked, int moneyValue, int hpValue)
    {
        if (!wasUnlocked)
        {
            EconomyManager.Instance.addPoints(hpValue);
            //habilityPoints += hpValue;
        }

        int finalMoneyValue = moneyValue;

        if (lastMinuteMultiplier > 1 && currentTime <= 60f)
        {
            finalMoneyValue *= lastMinuteMultiplier;
            Debug.Log($"¡Último minuto! Premio multiplicado: +{finalMoneyValue} Monedas");
        }

        if (selectedMachine == e_MachineNumber.MACHINE1) finalMoneyValue *= machine1Multiplier;

        else if (selectedMachine == e_MachineNumber.MACHINE2) finalMoneyValue *= machine2Multiplier;

        EconomyManager.Instance.addCoins(finalMoneyValue);

    }




    /***
    *
    *   UnlockHability() es un método llamado desde el SkillTreeManager, tras
    *   Desbloquear una habilidad. 
    *
    *   Se encarga de actualizar los puntos de habilidad del jugador, restando
    *   el coste de la habilidad a la cantidad total de puntos del jugador.
    *
    *   Adicionalmente, se añade un parámetro skill_level, que indica el nivel
    *   al que se ha mejorado la habilidad. Este parámetro se pasa para poder
    *   ajustar la configuración de las habilidades para opciones con varios
    *   niveles. 
    *
    *   Es necesario escribir manualmente el comportamiento de cada habilidad en
    *   el switch() de la función.
    *   
    *   
    * JAVI: DEJO ESTA FUNCIÓN COMENTADA PORQUE LA IDEA ES LLEVAR ESTE COMPORTAMIENTO AL SKILLEFFECTMANAGER
    *       PARA ALIVIAR UN POCO EL SCENEMANAGER Y QUE TENGA MENOS RESPONSABILIDADES
    *
    *
    public void unlockHability(int skill_ID, int skill_cost, int skill_level)
    {

        // podemos hacer esta operación sin comprobación ya que en el
        // script "SkillTreeManager" (que es el que invoca este método)
        // ya hacemos la comprobación de saber si tenemos los suficientes
        // puntos de habilidad para desbloquear la habilidad.

        habilityPoints -= skill_cost;
        
        // CADA HABILIDAD EN EL ARBOL DE HABILIDADES TIENE UN ID
        // CHECKEAR "defaultSkillTree.json" en el directorio
        // "Assets/Resources/Persistence/SkillTree/defaultSkillTree.json"
        switch(skill_ID)
        {   
            // SKILL ID -> 1
            case 1:
                {
                    isFirstMachineUnlocked = true;
                    break;
                }
            default: 
                {
                    Debug.Log("Skill Not Implemented");
                    break;
                }
        }

    }
    */

    public int GetHabilityPoints()
    {
        return EconomyManager.Instance.getHabilityPoints();
        //return habilityPoints;
    }

    public void SpendHabilityPoints(int cost)
    {
        EconomyManager.Instance.removePoints(cost);
        //habilityPoints -= cost;
    }

    /***
     * 
     * SetStartingTemporalLevel() es llamado por el SkillEffectManager
     * Actualiza el nivel base con el que el jugador empieza el loop
     * 
     */
    public void SetStartingTemporalLevel(TemporalAbility.e_AbilityID iD, int newBaseLevel)
    {
        switch (iD)
        {
            case TemporalAbility.e_AbilityID.CRANE_SIZE:
                baseCraneSizeLevel = newBaseLevel;
                craneSizeLevel = newBaseLevel;
                UpgradeAbility(iD);
                break;
            case TemporalAbility.e_AbilityID.CRANE_SPEED:
                baseCraneSpeedLevel = newBaseLevel;
                craneSpeedLevel = newBaseLevel;
                UpgradeAbility(iD);
                break;
            default:
                Debug.LogWarning("Intento de subir nivel base a una habilidad no reconocida");
                break;
        }

        configureTemporalAbilities();
    }

    /*
    public void UpdateMoneyUI()
    {
        money.text = currentMoney.ToString();
    }
    */
    public void exitGame()
    {
#if UNITY_EDITOR
        EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void returnToMenu()
    {
        if (currentScene == e_Scenes.MACHINE)
        {
            EndLoop();

        }
        goToScene((int)e_Scenes.MAIN_MENU);
    }

    public void TogglePauseMenu()
    {
        if (pause)
        {
            pauseMenu.SetActive(false);
            pause = false;
            Time.timeScale = 1;
        }
        else
        {
            pauseMenu.SetActive(true);
            pause = !pause;
            Time.timeScale = 0;
        }
    }

    public void ShowCredits()
    {
        StartCoroutine(ShowCreditsCorroutine());

    }

    public void HideCredits()
    {
        StartCoroutine(HideCreditsCorroutine());


    }

    private void DisableMainMenuButtons()
    {
        foreach (Collider2D button in mainMenuButtons)
        {
            button.enabled = false;
        }

    }

    private void EnableMainMenuButtons()
    {
        foreach (Collider2D button in mainMenuButtons)
        {
            button.enabled = true;
        }

    }

    IEnumerator ShowCreditsCorroutine()
    {

        credits = true;
        DisableMainMenuButtons();

        Camera.main.transform.DOLocalMoveY(-15, 3).SetEase(Ease.OutBounce);
        yield return new WaitForSeconds(3f);

        creditsParticleSystem1.SetActive(true);
        creditsParticleSystem2.SetActive(true);


    }

    IEnumerator HideCreditsCorroutine()
    {
        Camera.main.transform.DOLocalMoveY(0, 3).SetEase(Ease.OutBounce);
        yield return new WaitForSeconds(3);

        creditsParticleSystem1.SetActive(false);
        creditsParticleSystem2.SetActive(false);

        EnableMainMenuButtons();
        credits = false;

    }

    // Fuerza a esperar el primer segundo de pantalla de Splash, antes de poder skipearla. 
    IEnumerator WaitForInitialFade() {
        yield return new WaitForSeconds(1);
        initialLock = false;
    }

    IEnumerator SkipSplash() {

        flashCanvas.SetActive(true);  
        yield return new WaitForSeconds(0.1f);
        changeScene(e_Scenes.MAIN_MENU);
        yield return new WaitForSeconds(0.1f);
        flashCanvas.SetActive(false);

    }
}


