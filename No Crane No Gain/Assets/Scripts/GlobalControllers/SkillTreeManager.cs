using UnityEngine;
using UnityEngine.Events;
using UnityEditor;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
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

    struct Line {
        public SkillButton button1;
        public SkillButton button2;

        public LineRenderer renderer;

    }

    List<Line> lines = new List<Line>();

    [Header("REFERENCES")]
    [Header("Json Files")]

    [SerializeField] string defaultSkillTreeName = "defaultSkillTree";
    [SerializeField] string saveFileName = "playerSkillTree";

    [Space(10)]
    [Header("Scene References")]

    [SerializeField] GameObject SkillTreeParent;

    [SerializeField] GameObject buttonPrefav;
    [SerializeField] GameObject skillLevelPrefav;
    [SerializeField] GameObject GenericButtonPrefav;
    [SerializeField] GameObject p_linePrefav;
    [SerializeField] SceneManager sceneScript;

    [Space(10)]
    [Header("UI Interface")]

    [SerializeField] TextMeshProUGUI SkillNameText;
    [SerializeField] TextMeshProUGUI SkillDescriptionText;
    [SerializeField] TextMeshProUGUI SkillCostText;
    [SerializeField] TextMeshProUGUI SkillPointsText;

    //////////////////////////////////////////////////////

    [Space(20)]
    [Header("PARAMETERS")]

    [SerializeField] bool  s_inEditor;
    [SerializeField] bool  s_overrideEvents;
    [SerializeField] bool  s_dontSave;

    [SerializeField] bool  s_freeHabilities;
    [SerializeField] float s_ScrollVelocity = 3.0f;
    [SerializeField] float maxOffset = 0.2f;


    /////////////////////////////////////////////////////

    [Space(20)]
    [Header("EVENTS")]
    [SerializeField] UnityEvent<int,int,int> onUnlokedSkill;

    ////////////////////////////////////////////////////

    [Space(20)]
    [Header("Scroll Limits")]
    [SerializeField] float minX = 14.46f;
    [SerializeField] float maxX = -12.46f;
    [SerializeField] float minY = 1.5f;
    [SerializeField] float maxY = -9f;

    // Private Variables

    [HideInInspector] public Dictionary<int, bool> visited = new Dictionary<int,bool>();
    [HideInInspector] public Dictionary<int, SkillButton> gameObjects = new Dictionary<int, SkillButton>();    

    private Vector3 current_mousePos = new Vector3(0.0f,0.0f,0.0f);
    private Vector3 prev_mousePos = new Vector3(0.0f,0.0f,0.0f);

    private bool inPitoniseScene;

    // para la build
    private string savePath;
    private string fileName = "skillTreeSave.json";

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        savePath = Path.Combine(Application.persistentDataPath, saveFileName + ".json");

        LoadSkillTree();
        InitializeSkillTree();

        if (s_inEditor || s_overrideEvents) {

            GameObject saveButton = Instantiate(GenericButtonPrefav, new Vector3(7.898893f,2.949447f,0.0f), Quaternion.identity);
            GenericButton script = saveButton.GetComponent<GenericButton>();
            script.onReleaseEnter.AddListener(save);
        }

        current_mousePos = Input.mousePosition;
        prev_mousePos = current_mousePos;

        inPitoniseScene = false;

        // Muestra los Puntos de habilidad
        if(!s_inEditor)
        {
            SkillPointsText.text = sceneScript?.GetHabilityPoints().ToString() + " HP";
        }

    }

    // Update is called once per frame
    // Se encarga de mover el arbol de habilidades para que el jugador pueda explorarlo
    void Update()
    {


        current_mousePos = Input.mousePosition;
        
        if(inPitoniseScene || s_inEditor || s_overrideEvents)
        {
            if (Input.GetButton("Fire1"))
            {
                Vector3 current_world_mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                Vector3 prev_world_mousePos = Camera.main.ScreenToWorldPoint(prev_mousePos);

                Vector3 offset = current_world_mousePos - Camera.main.ScreenToWorldPoint(prev_mousePos);

                Vector3 newPos = SkillTreeParent.transform.position += offset; 
                
                newPos.x = Mathf.Clamp(newPos.x, maxX, minX);
                newPos.y = Mathf.Clamp(newPos.y, maxY, minY);

                SkillTreeParent.transform.position = newPos;

                UpdateLines();


            }
            else{

                // MOVIMIENTO POR TECLADO
                // Movimiento hacia arriba
                if (Input.GetKey("w") || Input.GetKey(KeyCode.UpArrow) && SkillTreeParent.transform.position.y > maxY)
                {
                    SkillTreeParent.transform.position -= new Vector3(0.0f, s_ScrollVelocity * Time.deltaTime, 0.0f);
                    UpdateLines();
                }
                // Hacia abajo
                if (Input.GetKey("s") || Input.GetKey(KeyCode.DownArrow) && SkillTreeParent.transform.position.y < minY)
                {
                    SkillTreeParent.transform.position += new Vector3(0.0f, s_ScrollVelocity * Time.deltaTime, 0.0f);
                    UpdateLines();
                }
                // izquierda
                if (Input.GetKey("a") || Input.GetKey(KeyCode.LeftArrow) && SkillTreeParent.transform.position.x > maxX)
                {
                    SkillTreeParent.transform.position +=  new Vector3(s_ScrollVelocity * Time.deltaTime, 0.0f, 0.0f);
                    UpdateLines();
                }
                // derecha
                if (Input.GetKey("d") || Input.GetKey(KeyCode.RightArrow) && SkillTreeParent.transform.position.x < minX)
                {
                    SkillTreeParent.transform.position -= new Vector3(s_ScrollVelocity * Time.deltaTime, 0.0f, 0.0f);
                    UpdateLines();
                }
            }


        }
        prev_mousePos = current_mousePos;

        if(!s_inEditor)
        {
            UpdateOffset();
        }
        
        
    }

    void OnApplicationQuit()
    {

        SaveSkillTreeState();
    }


    void InitializeSkillTree()
    {
        SkillTreeParent.transform.position = new Vector3(0.0f,0.0f,0.0f);
        CreateSkillTree();
        DrawLines();
    }


    /***
    *
    *   LoadSkillTree() Se llama una vez por inicio del juego.
    *   Este método busca el archivo que almacena el estado de las habilidades 
    *   desbloqueadas por el jugador y lo carga en memoria . Si no lo encuentra,
    *   entonces accederá al archivo de habilidades por defecto.
    *
    */
    /*
    void LoadSkillTree()
    {
        string persistencePath = Application.dataPath + "/Resources/Persistence/SkillTree";
        skillTree = new Skills();

        // Comprueba que el directorio con los .json existe
        if(Directory.Exists(persistencePath))
        {
            DirectoryInfo dirInf = new DirectoryInfo(persistencePath);

            // si no se encuentra en modo editor, o si no encunetra el saveFile en el directorio "/Resources" entonces busca el .json por defecto 
            if (s_dontSave || s_inEditor || (dirInf.GetFiles(saveFileName)).Length == 0 )
            {

                string filepath = Application.dataPath + "/Resources/Persistence/SkillTree/" + defaultSkillTreeName + ".json";
                string text = File.ReadAllText(filepath);

                skillTree = JsonUtility.FromJson<Skills>(text);

            }
            else
            {
                Debug.Log("Found SaveFile");

                string filepath = Application.dataPath + "/Resources/Persistence/SkillTree/" + saveFileName + ".json";
                string text = File.ReadAllText(filepath);

                skillTree = JsonUtility.FromJson<Skills>(text);
  
            }
        }
    }*/

    void LoadSkillTree()
    {
        skillTree = new Skills();


        // Intentamos cargar el progreso guardado del jugador (si existe y no estamos en editor/dontSave)
        if (!s_dontSave && !s_inEditor && File.Exists(savePath))
        {
            string text = File.ReadAllText(savePath);
            skillTree = JsonUtility.FromJson<Skills>(text);
            Debug.Log("Progreso cargado con éxito desde: " + savePath);
        }
        else
        {
            // Si es la primera vez (o estamos forzando valores por defecto), cargamos la plantilla de Resources.
            string resourcePath = "Persistence/SkillTree/" + defaultSkillTreeName; // Ruta relativa dentro de Resources
            TextAsset defaultData = Resources.Load<TextAsset>(resourcePath);
            if (defaultData != null)
            {
                skillTree = JsonUtility.FromJson<Skills>(defaultData.text);
                Debug.Log("Plantilla inicial cargada desde Resources.");
            }
            else
            {
                Debug.LogError("No se pudo cargar la plantilla inicial desde Resources. Verifica la ruta: " + resourcePath);
            }
            /*
            string filepath = Application.dataPath + "/Resources/Persistence/SkillTree/" + defaultSkillTreeName + ".json";
            string text = File.ReadAllText(filepath);

            skillTree = JsonUtility.FromJson<Skills>(text);
            Debug.Log("Plantilla inicial cargada desde Resources.");*/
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
        if (s_dontSave) {return;}
        List<Skill> skillList = new List<Skill>();  
        Skills newSkillTree   = new Skills();    
            
        foreach(Transform child in SkillTreeParent.transform)
        {
            if(child.gameObject.name == "LinePrefab(Clone)") {continue;}

            Skill skill = new Skill();
            GameObject obj = child.gameObject;
            SkillButton skill_description = obj.GetComponent<SkillButton>();

            List<float> pos = new List<float>();
            // update skill position to match the gameObject position
            pos.Add(obj.transform.localPosition.x);
            pos.Add(obj.transform.localPosition.y);
            pos.Add(obj.transform.localPosition.z);

            skill.position = pos.ToArray();
            
            // get information of the skill

            skill.name        = skill_description.m_name;
            skill.description = skill_description.description;
            skill.ID          = skill_description.ID;
            skill.adyacentSkillIDs = skill_description.adyacentSkillIDs;
            skill.maxLevel         = skill_description.maxLevel;
            skill.currentLevel     = skill_description.currentLevel;
            skill.cost             = skill_description.cost;
            skill.isUnlocked       = skill_description.isUnlocked;
            skill.isUnlockable     = skill_description.isUnlockable;
            skill.isVisible        = skill_description.isVisible;

            skillList.Add(skill);

        }
        newSkillTree.skills = skillList.ToArray();

        string newFile = JsonUtility.ToJson(newSkillTree, true);


        if(s_inEditor || s_overrideEvents)
        {
            string filepath = Application.dataPath + "/Resources/Persistence/SkillTree/" + defaultSkillTreeName + ".json";

            FileStream fs = new FileStream(filepath, FileMode.Create, FileAccess.Write, FileShare.ReadWrite);

            byte[] text = Encoding.UTF8.GetBytes(newFile);

            fs.Write(text, 0, text.Length);
            //File.WriteAllText(filepath, newFile);
            fs.Close();
            
        }
        else
        {
            string filepath = Application.dataPath + "/Resources/Persistence/SkillTree/" + defaultSkillTreeName + ".json";

            FileStream fs = new FileStream(filepath, FileMode.Create, FileAccess.Write, FileShare.ReadWrite);

            byte[] text = Encoding.UTF8.GetBytes(newFile);

            fs.Write(text, 0, text.Length);
            //File.WriteAllText(filepath, newFile);
            fs.Close();        }

    }
    /*
    void SaveSkillTreeState()
    {
        if (s_dontSave) { return; }

        List<Skill> skillList = new List<Skill>();
        Skills newSkillTree = new Skills();

        foreach (Transform child in SkillTreeParent.transform)
        {
            if (child.gameObject.name == "LinePrefab(Clone)") { continue; }

            Skill skill = new Skill();
            GameObject obj = child.gameObject;
            SkillButton skill_description = obj.GetComponent<SkillButton>();

            List<float> pos = new List<float>();
            pos.Add(obj.transform.localPosition.x);
            pos.Add(obj.transform.localPosition.y);
            pos.Add(obj.transform.localPosition.z);

            skill.position = pos.ToArray();

            skill.name = skill_description.m_name;
            skill.description = skill_description.description;
            skill.ID = skill_description.ID;
            skill.adyacentSkillIDs = skill_description.adyacentSkillIDs;
            skill.maxLevel = skill_description.maxLevel;
            skill.currentLevel = skill_description.currentLevel;
            skill.cost = skill_description.cost;
            skill.isUnlocked = skill_description.isUnlocked;
            skill.isUnlockable = skill_description.isUnlockable;
            skill.isVisible = skill_description.isVisible;

            skillList.Add(skill);
        }

        newSkillTree.skills = skillList.ToArray();
        string newFile = JsonUtility.ToJson(newSkillTree, true);

        // Si estamos creando/editando el árbol en el Editor, sobreescribimos la plantilla base
        if (s_inEditor || s_overrideEvents)
        {
            string filepath = Application.dataPath + "/Resources/Persistence/SkillTree/" + defaultSkillTreeName + ".json";
            File.WriteAllText(filepath, newFile);
            Debug.Log("Plantilla del árbol actualizada en el Editor: " + filepath);
        }
        else
        {
            // EN LA BUILD: Guardamos el progreso del jugador en la ruta persistente
            File.WriteAllText(savePath, newFile);
            Debug.Log("Progreso del jugador guardado en: " + savePath);
        }
    }
    */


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
        foreach (Skill skill in skillTree.skills) { visited[skill.ID] = false; }

        foreach(Skill skill in skillTree.skills)
        {
            if (!visited[skill.ID])
            {
                visited[skill.ID] = true;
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
        foreach(Skill skill in skillTree.skills)
        {
            if(ID == skill.ID && !visited[ID])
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

            if(!s_inEditor){ child.SetActive(false); }

            auxList.Add(child_Script);
        }  
        script.skillLevels = auxList.ToArray();

        if(!s_inEditor)
        {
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
        }

        gameObjects[script.ID] = script;

    }

    /***
    *
    *   DrawLines()
    *
    */
    void DrawLines()
    {
        foreach(Skill skill in skillTree.skills)
        {
            visited[skill.ID] = false;
        }

        foreach(Skill skill in skillTree.skills)
        {
            SkillButton button = gameObjects[skill.ID];

            foreach (int ID in button.adyacentSkillIDs)
            {
                Line newLine = new Line();

                SkillButton adyacentButton = gameObjects[ID];

                GameObject line = Instantiate(p_linePrefav, SkillTreeParent.transform);
                LineRenderer lineRenderer = line.GetComponent<LineRenderer>(); 

                newLine.button1 = button;
                newLine.button2 = adyacentButton;
                newLine.renderer = lineRenderer;


                

                lineRenderer.SetPosition(0, button.gameObject.transform.position);
                lineRenderer.SetPosition(1, adyacentButton.gameObject.transform.position);

                if (!s_inEditor && !adyacentButton.isVisible) { line.SetActive(false);}

                lines.Add(newLine);

            }
        }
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
    *   - Se sube de nivel la habilidad y se actualizan los sprites del botón que representa
    *     a la habilidad en la escena
    *
    *   - Se invoca al evento Upgradehability() del sceneManager, que actualizará el estado 
    *     del jugador.
    *   
    */

    public void TryUnlockSkill(int skill_ID)
    {
        if((s_inEditor || !inPitoniseScene) && !s_overrideEvents) {return;}

        // Recupera la referencia al botón skill  
        SkillButton skill = gameObjects[skill_ID];

        // Si es POSIBLE desbloquearla Y (el nivel de la habilidad es menor que su nivel máximo (nivel 0 es bloqueada))
        if (skill.isUnlockable && (skill.currentLevel < skill.maxLevel))
        {   
            
            // si el coste de la habilidad es menor que la cantidad de
            // puntos de habilidades disponibles se desbloquea la habilidad
            if(s_freeHabilities || skill.cost <= sceneScript.GetHabilityPoints())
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

                            foreach(Line line in lines)
                            {
                                // mach
                                if(line.button1.ID == gameObjects[id].ID && line.button2.ID == gameObjects[_id].ID)
                                {
                                    line.renderer.gameObject.SetActive(true);
                                }
                            }
                        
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
                onUnlokedSkill?.Invoke(skill.ID, skill.cost, skill.currentLevel);

                // Actualiza los Puntos de habilidad
                if(!s_inEditor)
                {
                    SkillPointsText.text = sceneScript?.GetHabilityPoints().ToString() + " HP";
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


   

     void UpdateLines()    
    {
        foreach(Line line in lines)
        {
            line.renderer.SetPosition(0, line.button1.gameObject.transform.position);
            line.renderer.SetPosition(1, line.button2.gameObject.transform.position);
        }
    }
    

    void UpdateOffset()
    {
        int index = 0;
        foreach(Transform child in SkillTreeParent.transform)
        {
            child.position += new Vector3(0.0f, (Mathf.Sin(Time.time + index/SkillTreeParent.transform.hierarchyCount)) * maxOffset * Time.deltaTime,0.0f);
            index++;
        }
        UpdateLines();

    }



    // EVENT METHODS


    public void enterPitoniseScene()
    {
        SkillNameText.enabled = true;
        SkillDescriptionText.enabled = true;
        SkillCostText.enabled = true;
        SkillPointsText.enabled = true;

        inPitoniseScene = true;
        
        SkillPointsText.text = sceneScript?.GetHabilityPoints().ToString() + " HP";

    }

    public void exitPitoniseScene()
    {
        SkillNameText.enabled = false;
        SkillDescriptionText.enabled = false;
        SkillCostText.enabled = false;
        SkillPointsText.enabled = false;

        inPitoniseScene = false;
        

    }




    // EDITOR METHODS

    void flushTree()
    {
        
        foreach(Transform child in SkillTreeParent.transform)
        {
            Destroy(child.gameObject);
        }
        lines.Clear();
           
    }

  

    // Guarda el estado del arbol y lo vuelve a crear ( NO VA)
    public void save( )
    {
        SaveSkillTreeState();
        flushTree();
        LoadSkillTree();
        InitializeSkillTree();
    }


    /**
     *  GetActiveSkills() es una función que devuelve una lista con todas 
     *  las habilidades que están al menos a nivel 1
     */
    public List<Skill> GetActiveSkills()
    {
        List<Skill> activeSkills = new List<Skill>();
        if(skillTree != null && skillTree.skills != null)
        {
            foreach(Skill skill in skillTree.skills)
            {
                if(skill.currentLevel > 0)
                    activeSkills.Add(skill);
            }
        } 
        return activeSkills;
    }

}