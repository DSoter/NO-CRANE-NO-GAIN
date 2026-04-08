using UnityEngine;
using UnityEngine.Events;
using UnityEditor;
using System.Collections;
using System.Collections.Generic;
using System.IO;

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
    }

    [System.Serializable]
    public class Skills {

        public Skill[] skills;
        
    }



    // MANAGER VARIABLES

    private Skills skillTree;

    [SerializeField] string defaultSkillTreeName = "defaultSkillTree";
    [SerializeField] string saveFileName = "playerSkillTree";

    [SerializeField] GameObject SkillTreeParent;
    [SerializeField] GameObject buttonPrefav;

    [SerializeField] float angleOffset;
    [SerializeField] float distanceOffset;
 
    [SerializeField] SceneManager sceneScript;

    [SerializeField] UnityEvent<int,int> onUnlokedSkill;
    
    // Diccionario utilidad para la creación del arbol de habilidades (DSF)
    Dictionary<int, bool> visited = new Dictionary<int,bool>();

    // Diccionario que relaciona los ids de las habilidades con su gameobject
    Dictionary<int, GameObject> gameObjects = new Dictionary<int, GameObject>();    


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        LoadSkillTree();
        CreateSkillTree();
    }

    // Update is called once per frame
    void Update()
    {
        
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

        
        foreach (Skill skill in skillTree.skills)
        {

            visited[skill.ID] = false;
            //Debug.Log("Name: " + skill.name + " ID: " + skill.ID + " MaxLevel: " + skill.maxLevel);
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
        // Recorre todas las habilidades
        foreach(Skill skill in skillTree.skills)
        {
            // Caso especial por ser la primera habilidad (siempre se renderizará)
            if(skill.ID == 1)
            {
                visited[skill.ID] = true;


                _SpawnSkillInstance(skill.ID, new Vector3(skill.position[0], skill.position[1], skill.position[2]));
                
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
                _SpawnSkillInstance(skill.ID, new Vector3(3.0f, 0.0f, 0.0f));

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
                _SpawnSkillInstance(ID, new Vector3(skill.position[0], skill.position[1], skill.position[2]));


                foreach(int id in skill.adyacentSkillIDs)
                {
                    _CreateSkillTree(id);
                }
                return;
            }
            
        }
    }


    /***
    *
    *   Función auxiliar que espawnea y configura un gameobject 
    *
    */
    private void _SpawnSkillInstance(int ID, Vector3 position)
    {
        //Debug.Log(offset);
        GameObject obj = Instantiate(buttonPrefav, position, Quaternion.identity, SkillTreeParent.transform);
    }

    /***
    *
    *   DrawSkillTree() debe ser llamado únicamente cuando se cambie de escena a la de 
    *   la pitonisa. Este método se encarga de mostrar todos los gameobjects (botones) que representarán 
    *   a las habilidades desbloqueadas, o las cercanas.
    *
    +   Basicamente Recorre la lista global "skillTree" en busca de habilidades desbloqueadas. Si encuentra
    *   una habilidad desbloqueada, tambien mostrara todas sus habilidades adyacentes para que sean visibles.
    *   El resto de habilidades que no estén habilitadas quedarán inhabilitadas. 
    *
    */
    void DrawSkillTree()
    {

    }


    /***
    *
    *   Método llamado cada vez que se pulse un boton de habilidad. Se obtendrá el id de la 
    *   Habilidad 
    *
    */

    public void TryUnlockSkill(int skill_ID, int skill_cost)
    {
        // Recorre el array de skills en busqueda del ID del skill
        foreach(Skill skill in skillTree.skills)
        {
            if (skill.ID == skill_ID)
            {   
                // si el coste de la habilidad es menor que la cantidad de
                // puntos de habilidades disponibles se desbloquea la habilidad
                if( skill_cost <= sceneScript.GetHabilityPoints())
                {

                    onUnlokedSkill?.Invoke(skill_ID, skill_cost);
                    

                    // TODO
                    // Hacer el sonido de desbloqueado


                } 
                else
                {  
                    // TODO 
                    // Hacer un sonido de error o algo

                }
                return;
            }
        }

    }
}
