using UnityEngine;
using UnityEngine.Events;
using UnityEditor;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using TMPro;

public class SkillTreeManager : Singleton<SkillTreeManager>
{

    // JSON CLASSES

    [System.Serializable]
    public class Skill{

        public string name;
        public string description;

        public float[] position;

        public int ID;
        public int[] adyacentSkillIDs;
        public int maxLevel;
        public int currentLevel;
        public int cost;

        
        public bool isUnlocked;
        public bool isUnlockable;
        public bool isVisible;

    }

    [System.Serializable]
    public class Skills {

        public Skill[] skills;
        
    }
    private Skills skillTree;


    // MANAGER VARIABLES

    [Header("REFERENCES")]
    [Header("Json Files")]

    [SerializeField] string defaultSkillTreeName = "defaultSkillTree";
    [SerializeField] string saveFileName = "playerSkillTree";

    [Space(10)]
    [Header("Scene References")]

    [SerializeField] GameObject SkillTreeParent;
    [SerializeField] GameObject buttonPrefav;
    [SerializeField] GameObject skillLevelPrefav;
    [SerializeField] SceneManager sceneScript;

    [Space(10)]
    [Header("UI Interface")]

    [SerializeField] TextMeshProUGUI SkillNameText;
    [SerializeField] TextMeshProUGUI SkillDescriptionText;
    [SerializeField] TextMeshProUGUI SkillCostText;

    //////////////////////////////////////////////////////

    [Space(20)]
    [Header("PARAMETERS")]

    [SerializeField] bool s_freeHabilities;
    [SerializeField] float s_ScrollVelocity = 3.0f;

    /////////////////////////////////////////////////////

    [Space(20)]
    [Header("EVENTS")]
    [SerializeField] UnityEvent<int,int> onUnlokedSkill;

    ////////////////////////////////////////////////////
    
    // Private Variables

    // Diccionario utilidad para la creación del arbol de habilidades (DSF)
    [HideInInspector] public Dictionary<int, bool> visited = new Dictionary<int,bool>();
    // Diccionario que relaciona los ids de las habilidades con el script de su gameobject
    [HideInInspector] public Dictionary<int, SkillButton> gameObjects = new Dictionary<int, SkillButton>();    

    private Vector3 current_mousePos = new Vector3(0.0f,0.0f,0.0f);
    private Vector3 prev_mousePos = new Vector3(0.0f,0.0f,0.0f);



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        LoadSkillTree();
        CreateSkillTree();

        current_mousePos = Input.mousePosition;
        prev_mousePos = current_mousePos;
    }

    // Update is called once per frame
    // Se encarga de mover el arbol de habilidades para que el jugador pueda explorarlo
    void Update()
    {
        current_mousePos = Input.mousePosition;

        // Si el botón del ratón ha sido pulsado se emplea el movimiento 
        // por ratón, de lo contrario será por teclado
        if (Input.GetButton("Fire1"))
        {
            Vector3 current_world_mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector3 prev_world_mousePos = Camera.main.ScreenToWorldPoint(prev_mousePos);

            Vector3 offset = current_world_mousePos - Camera.main.ScreenToWorldPoint(prev_mousePos);

            SkillTreeParent.transform.position += offset;


        }
        else{

            // MOVIMIENTO POR TECLADO
            // Movimiento hacia arriba
            if (Input.GetKey("w") || Input.GetKey(KeyCode.UpArrow))
            {
                SkillTreeParent.transform.position -= new Vector3(0.0f, s_ScrollVelocity * Time.deltaTime, 0.0f);
            }
            // Hacia abajo
            if (Input.GetKey("s") || Input.GetKey(KeyCode.DownArrow))
            {
                SkillTreeParent.transform.position += new Vector3(0.0f, s_ScrollVelocity * Time.deltaTime, 0.0f);
            }
            // izquierda
            if (Input.GetKey("a") || Input.GetKey(KeyCode.LeftArrow))
            {
                SkillTreeParent.transform.position +=  new Vector3(s_ScrollVelocity * Time.deltaTime, 0.0f, 0.0f);

            }
            // derecha
            if (Input.GetKey("d") || Input.GetKey(KeyCode.RightArrow))
            {
                SkillTreeParent.transform.position -= new Vector3(s_ScrollVelocity * Time.deltaTime, 0.0f, 0.0f);

            }
        }
        
        prev_mousePos = current_mousePos;
    }

    /***
    *
    *   LoadSkillTree() Se llama una vez por inicio del juego.
    *   Este método busca el archivo que almacena el estado de las habilidades 
    *   desbloqueadas por el jugador y lo carga en memoria . Si no lo encuentra,
    *   entonces accederá al archivo de habilidades por defecto.
    *
    */
    void LoadSkillTree()
    {
        string persistencePath = Application.dataPath + "/Resources/Persistence/SkillTree";

        // Comprueba que el directorio con los .json existe
        if(Directory.Exists(persistencePath))
        {
            DirectoryInfo dirInf = new DirectoryInfo(persistencePath);

            // si no encunetra el saveFile en el directorio "/Resources" entonces busca el .json por defecto
            if ((dirInf.GetFiles(saveFileName)).Length == 0 )
            {
                Debug.Log("SaveFile Not found, Reading Default state");

                // obtiene el TextAsset desde el directorio "/Resources"
                TextAsset saveFile = Resources.Load<TextAsset>("Persistence/SkillTree/" + defaultSkillTreeName);
                skillTree = JsonUtility.FromJson<Skills>(saveFile.text);

            }
            else
            {
                Debug.Log("Found SaveFile");

                // obtiene el TextAsset desde el directorio "/Resources"
                TextAsset saveFile = Resources.Load<TextAsset>("Persistence/SkillTree/" + saveFileName);
                skillTree = JsonUtility.FromJson<Skills>(saveFile.text);
            }
        }
    }

    /***
    *
    *  SaveSkillTreeState() almacena la información en el archivo .json del jugador.
    *  Este método se debería llamar cada vez que se termina un bucle para que su estado
    *  quede guardado.  
    * 
    */
    void SaveSkillTreeState()
    {

    }


    /***
    *
    *   CreateSkillTree() se llamará justo despues de LoadSkillTree(). A diferencia de este,
    *   CreateSkillTree() recorrerá la lista que ha sido generada con el método anterior, y 
    *   hará lo siguiente:
    *   
    *   - Creará un gameObject por cada habilidad de la lista.
    *   - Posicionará los gameObject en el espacio de forma coherente.
    *   - Dibujará las lineas que relacionan las habilidades entre si.
    *
    */ 
    void CreateSkillTree()
    {
        foreach (Skill skill in skillTree.skills)
        {

            visited[skill.ID] = false;
            //Debug.Log("Name: " + skill.name + " ID: " + skill.ID + " MaxLevel: " + skill.maxLevel);
        }

        // Recorre todas las habilidades
        foreach(Skill skill in skillTree.skills)
        {
            // Caso especial por ser la primera habilidad (siempre se renderizará)
            if(skill.ID == 1)
            {
                visited[skill.ID] = true;


                _SpawnSkillInstance(skill);
                
                foreach(int ID in skill.adyacentSkillIDs)
                {   
                    if(!visited[ID])
                        _CreateSkillTree(ID);
                }
                continue;
            }
        
            // si el nodo no ha sido visitado
            if (!visited[skill.ID])
            {
                _SpawnSkillInstance(skill);

                foreach(int ID in skill.adyacentSkillIDs)
                {
                    if(visited[ID] == false)
                        _CreateSkillTree(ID);
                }
            }
        }   
    }

    /***
    *
    *   Metodo auxiliar Recursivo que realiza una Deep Search First en el array de
    *   habilidades.
    *
    */
    private void _CreateSkillTree(int ID)
    {
        //Vector3 newPosition = offset + new Vector3(1.0f,1.0f,0.0f);

        foreach(Skill skill in skillTree.skills)
        {
            if(ID == skill.ID && visited[ID] == false)
            {
                visited[ID] = true;
                _SpawnSkillInstance(skill);


                foreach(int id in skill.adyacentSkillIDs)
                {
                    _CreateSkillTree(id);
                }
                return;
            }
            
        }
    }


    int maxLevelPosible = 8;
    float distance = 1.0f;

    /***
    *
    *   Función auxiliar que espawnea y configura un gameobject que representa una habilidad
    *   en el arbol de habilidades. 
    *
    *   Asi es como funciona:
    *   - Crea una instancia del prefab del botón, 
    *     el cual almacena todos los datos necesarios
    *     que representan a la habilidad (nombre, descripción, etc)
    *
    *   - Configura visualmente el botón en el viewport
    *         -> Cambia su color dependiendo si ya ha sido desbloqueado
    *            o no.
    *
    *         -> Muestra o esconde el gameobject dependiendo si tiene que
    *            ser visto o no.
    *
    *         -> Spawnea los objetos que representan los niveles de la habilidad
    *            (si los tiene)
    *   
    *   - Registra el ID de la habilidad y lo relaciona con su respectivo GameObject
    *     para acceder a ellos en futuras operaciones, como al desbloquear una habilidad, 
    *     o subirla de nivel.
    *
    */
    private void _SpawnSkillInstance(Skill skill)
    {
        //Debug.Log(offset);
        Vector3 skillPos = new Vector3(skill.position[0], skill.position[1], skill.position[2]);
        
        GameObject skillObj = Instantiate(buttonPrefav, skillPos, Quaternion.identity, SkillTreeParent.transform);
        
        SkillButton script = skillObj.GetComponent<SkillButton>();

        // Configura el botón para que contenga la información de la habilidad
        script.m_name           = skill.name;
        script.description      = skill.description;
        script.position         = skill.position;
        script.ID               = skill.ID;
        script.adyacentSkillIDs = skill.adyacentSkillIDs;
        script.maxLevel         = skill.maxLevel;
        script.currentLevel     = skill.currentLevel;
        script.cost             = skill.cost;
        script.isUnlocked       = skill.isUnlocked;
        script.isUnlockable     = skill.isUnlockable;
        script.isVisible        = skill.isVisible;

        // configuación visual del botón 

        if(script.isUnlockable) {
            if(script.isUnlocked){
                script.idleSprite = 4;
                script.pressedSprite = 5;
                script.currentSprite.sprite  = script.sprites[script.idleSprite]; // sprite de objeto sin desbloquear (gris)
            }
            else
            {
                script.idleSprite = 0;
                script.pressedSprite = 1;
                script.currentSprite.sprite  = script.sprites[script.idleSprite]; // sprite de objeto sin desbloquear (gris)
            }
        }
        else
        {
            script.idleSprite = 2;
            script.pressedSprite = 3;
            script.currentSprite.sprite  = script.sprites[script.idleSprite]; // sprite de objeto sin desbloquear (gris)
        }
        

        // Configuracion visual de los botones que representan los niveles de la habilidad
        List<MultiSprite> auxList = new List<MultiSprite>();


        float angle = 120.0f;
        float angleOffset = 360.0f/ maxLevelPosible; 

        for(int i = 2; i <= script.maxLevel; i++ ) // [2, maxLevel]
        {
            angle -= angleOffset;

            Vector3 childPos = new Vector3(skillPos.x + (Mathf.Cos(angle * Mathf.Deg2Rad) * distance), skillPos.y + (Mathf.Sin(angle * Mathf.Deg2Rad) * distance) ,0.0f);

            // Crea el objeto que representa un nivel de la habilidad
            GameObject child = Instantiate(skillLevelPrefav, childPos, Quaternion.identity, skillObj.transform); 
            MultiSprite child_Script = child.GetComponent<MultiSprite>();

            child.GetComponent<SpriteRenderer>().sprite = child_Script.Sprites[0];
            child.SetActive(false);

            auxList.Add(child_Script);
        }  
        script.skillLevels = auxList.ToArray();

        for (int i = 2; i <= script.currentLevel; ++i )
        {
            script.skillLevels[i-2].gameObject.SetActive(true);
            script.skillLevels[i-2].gameObject.GetComponent<SpriteRenderer>().sprite = script.skillLevels[i-2].Sprites[2];

            if (i < script.maxLevel)
            {
                script.skillLevels[i-1].gameObject.SetActive(true);
                script.skillLevels[i-1].gameObject.GetComponent<SpriteRenderer>().sprite = script.skillLevels[i-1].Sprites[0];
            }

        }

        if (script.currentLevel == 1)
        {
            script.skillLevels[0].gameObject.SetActive(true);
            script.skillLevels[0].gameObject.GetComponent<SpriteRenderer>().sprite = script.skillLevels[0].Sprites[0];

        }

        // Si no es visible entonces se desactiva

        if(!script.isVisible) { skillObj.SetActive(false); }


        gameObjects[skill.ID] = script;

    }

    /***
    *
    *   DrawSkillTree() debe ser llamado únicamente cuando se cambie de escena a la de 
    *   la pitonisa. Este método se encarga de mostrar todos los gameobjects (botones) que representarán 
    *   a las habilidades desbloqueadas, o las cercanas.
    *
    *   Basicamente Recorre el diccionario gameObjects y lee el estado de cada habilidad en busca de habilidades desbloqueadas.
    *   Si encuentra una habilidad desbloqueada o desbloqueable, tambien mostrará todas sus habilidades adyacentes para que sean visibles.
    *   El resto de habilidades que no estén habilitadas no se mostrarán. 
    *
    */
    void DrawSkillTree()
    {

    }


    /***
    *
    *   Método invocado por el evento OnReleaseEnter() de un boton SkillButton. 
    *   Al triggererar este evento se le envía el id de la habilidad y el coste,
    *   para luego comprobar si el jugador tiene suficientes puntos para cangear 
    *   la habilidad.
    *
    *   Asi funciona:
    *    
    *   - Obtiene la referencia a la habilidad, que se encuentra almacenada 
    *     en el diccionario "gameObjects"
    *
    *   - Comprueba si la habilidad puede ser desbloqueada, y si todavía no ha alcanzado 
    *     su nivel máximo. En el caso de fallar, se ignora la petición.
    *
    *   - Comprueba si tiene los creditos suficientes para desbloquear la habilidad, 
    *     adicionalmente se puede sobrepasarel coste de la habilidad con la variable
    *     de entorno "s_freeHabilities".
    *
    *   - Comprueba si la habilidad ya había sido desbloqueada. En el caso de que no 
    *     haya sido desbloqueada, se cambia el sprite de la habilidad, y se actualizan 
    *     los sprites de las habilidades adyacentes a esta. Adicionalmente se activan las
    *     habilidades adyacentes a las mencionadas previamente (las adyacentes a la habilidad
    *     desbloqueads), aunque estas aparecerán bloqueadas hasta que sus precesoras se 
    *     desbloqueen. 
    *
    *   - Se sube de nivel la habilidad 
    *   
    */

    public void TryUnlockSkill(int skill_ID, int skill_cost)
    {
        // Recupera la referencia al botón skill  
        SkillButton skill = gameObjects[skill_ID];

        // Si es POSIBLE desbloquearla Y (el nivel de la habilidad es menor que su nivel máximo (nivel 0 es bloqueada))
        if (skill.isUnlockable && (skill.currentLevel < skill.maxLevel))
        {   
            
            // si el coste de la habilidad es menor que la cantidad de
            // puntos de habilidades disponibles se desbloquea la habilidad
            if(s_freeHabilities || skill_cost <= sceneScript.GetHabilityPoints())
            {
                // si la habilidad no habia sido desbloqueada
                if(!skill.isUnlocked)
                {

                    skill.isUnlocked = true;

                    // cambiar el sprite del boton a los sprites de botón desbloqueado (botón amaillo)
                    skill.currentSprite.sprite = gameObjects[skill.ID].sprites[4];
                    skill.idleSprite = 4;
                    skill.pressedSprite = 5;

                    // muestra los nodos adyacentes a esta habilidad ( ya que en teoria están ocultos )
                    foreach(int id in skill.adyacentSkillIDs)
                    {
                        
                        gameObjects[id].isUnlockable = true;

                        // actualizar los sprites del objetos al boton blanco (habilidad bloqueada, pero desbloqueable)
                        gameObjects[id].currentSprite.sprite = gameObjects[id].sprites[0];
                        gameObjects[id].idleSprite = 0;
                        gameObjects[id].pressedSprite = 1;

                        // mostrar los botones de las skills al rededor de esta 
                        foreach(int _id in gameObjects[id].adyacentSkillIDs)
                        {   

                            // activar los botones para que se rendericen
                            gameObjects[_id].gameObject.SetActive(true);

                            gameObjects[_id].isVisible = true;
                            gameObjects[_id].isUnlockable = false;

                            gameObjects[_id].currentSprite.sprite = gameObjects[_id].sprites[2];
                            gameObjects[_id].idleSprite = 2;
                            gameObjects[_id].pressedSprite = 3;
                        
                        }  // Fin Foreach

                    } // Fin Foreach
        
                } // Fin isUnloked

                skill.currentLevel++;
                if(skill.maxLevel != 1)
                {
                    if(skill.currentLevel == 1)
                    {
                        skill.skillLevels[skill.currentLevel-1].gameObject.SetActive(true);
                        skill.skillLevels[skill.currentLevel-1].gameObject.GetComponent<SpriteRenderer>().sprite = skill.skillLevels[skill.currentLevel-1].Sprites[0];

                    }
                    else{
                        skill.skillLevels[skill.currentLevel-2].gameObject.GetComponent<SpriteRenderer>().sprite = skill.skillLevels[skill.currentLevel-2].Sprites[2];
                        
                        if(skill.currentLevel < skill.maxLevel)
                        {
                            skill.skillLevels[skill.currentLevel - 1].gameObject.SetActive(true); 
                            skill.skillLevels[skill.currentLevel - 1].gameObject.GetComponent<SpriteRenderer>().sprite = skill.skillLevels[skill.currentLevel - 1].Sprites[0];
                    
                        }
                    }
                }
                                
                // TODO -> Hacer el sonido de desbloqueado




                // invocamos el evento (no se envia si s_feeHabilities está activado)
                if(!s_freeHabilities)
                {
                    onUnlokedSkill?.Invoke(skill_ID, skill_cost);
                }
            } 
            else
            {  
                // TODO -> Hacer un sonido de error o algo

            }
        }
        

    }


    public void ShowSkillDescription(GameObject skill_instance)
    {

        // CAMBIAR -> que el evento envie solo el ID del objeto, ya que ahora almacenamos 
        // el script en un diccionario 
        SkillButton script = skill_instance.GetComponent<SkillButton>();

        SkillNameText.text = script.m_name;
        SkillDescriptionText.text = script.description;
        SkillCostText.text = script.cost + "P";
    }
}
