using UnityEngine;
using UnityEditor;
using System.Collections;
using System.Collections.Generic;

using System.IO;

public class SkillTreeEditor : MonoBehaviour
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

    // MANAGER VARIABLES

    private Skills skillTree;

    [SerializeField] string defaultSkillTreeName = "defaultSkillTree";

    [SerializeField] GameObject SkillTreeParent;

    [SerializeField] GameObject buttonPrefav;
    [SerializeField] GameObject skillLevelPrefav;
 
    [SerializeField] float distance;
    [SerializeField] int maxLevelPosible;

    // Diccionario utilidad para la creación del arbol de habilidades (DSF)
    Dictionary<int, bool> visited = new Dictionary<int,bool>();

    // Diccionario que relaciona los ids de las habilidades con su gameobject
    Dictionary<int, SkillButton> gameObjects = new Dictionary<int, SkillButton>();    


    [SerializeField] float s_ScrollVelocity = 3.0f;

    private Vector3 current_mousePos = new Vector3(0.0f,0.0f,0.0f);
    private Vector3 prev_mousePos = new Vector3(0.0f,0.0f,0.0f);


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        LoadSkillTree();
        CreateSkillTree();

    }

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
                SkillTreeParent.transform.position += new Vector3(0.0f, s_ScrollVelocity * Time.deltaTime, 0.0f);
            }
            // Hacia abajo
            if (Input.GetKey("s") || Input.GetKey(KeyCode.DownArrow))
            {
                SkillTreeParent.transform.position -= new Vector3(0.0f, s_ScrollVelocity * Time.deltaTime, 0.0f);
            }
            // izquierda
            if (Input.GetKey("a") || Input.GetKey(KeyCode.LeftArrow))
            {
                SkillTreeParent.transform.position -=  new Vector3(s_ScrollVelocity * Time.deltaTime, 0.0f, 0.0f);

            }
            // derecha
            if (Input.GetKey("d") || Input.GetKey(KeyCode.RightArrow))
            {
                SkillTreeParent.transform.position += new Vector3(s_ScrollVelocity * Time.deltaTime, 0.0f, 0.0f);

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
  
            // obtiene el TextAsset desde el directorio "/Resources"
            TextAsset saveFile = Resources.Load<TextAsset>("Persistence/SkillTree/" + defaultSkillTreeName);
            skillTree = JsonUtility.FromJson<Skills>(saveFile.text);
        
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
        List<Skill> skillList = new List<Skill>();  
        Skills newSkillTree = new Skills();    
            
        foreach(Transform child in SkillTreeParent.transform)
        {

            Skill skill = new Skill();

            GameObject obj = child.gameObject;
            SkillButton skill_description = obj.GetComponent<SkillButton>();

            List<float> pos = new List<float>();
            // update skill position to match the gameObject position
            pos.Add(obj.transform.position.x);
            pos.Add(obj.transform.position.y);
            pos.Add(obj.transform.position.z);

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

        File.WriteAllText(Application.dataPath + "/Resources/Persistence/SkillTree/" + defaultSkillTreeName + ".json", newFile);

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

     /***
    *
    *   Función auxiliar que espawnea y configura un gameobject 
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

        // CONFIGURACIÓN VISUAL

        // Deshabilitado en editor
        // if (!script.isVisible){ skillObj.SetActive(false); }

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


        float angle = 0.0f;
        float angleOffset = 360.0f/ maxLevelPosible; 

        for(int i = 2; i <= script.maxLevel; i++ ) // [2, maxLevel]
        {
            // TODO --> Calcular el offset para que aparezcan al rededor del botón
            angle += angleOffset;

            Vector3 childPos = new Vector3(skillPos.x + (Mathf.Cos(angle * Mathf.Deg2Rad) * distance), skillPos.y + (Mathf.Sin(angle * Mathf.Deg2Rad) * distance) ,0.0f);

            // Crea el objeto que representa un nivel de la habilidad
            GameObject child = Instantiate(skillLevelPrefav, childPos, Quaternion.identity, skillObj.transform); 

            MultiSprite child_Script = child.GetComponent<MultiSprite>();
            auxList.Add(child_Script);
        }  
        script.skillLevels = auxList.ToArray();

        // añadir el script a el diccionario gameObjects
        gameObjects[skill.ID] = script;

    }


    void flushTree()
    {
        
        foreach(Transform child in SkillTreeParent.transform)
        {
            Destroy(child.gameObject);
        }
    }

    // Guarda el estado del arbol y lo vuelve a crear
    public void save()
    {
        SaveSkillTreeState();
    }

}



