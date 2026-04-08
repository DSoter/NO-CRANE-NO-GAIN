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
        // Recorre todas las habilidades
        foreach(Skill skill in skillTree.skills)
        {
            // Caso especial por ser la primera habilidad (siempre se renderizará)
            if(skill.ID == 1)
            {
                visited[skill.ID] = true;

                Vector3 position = new Vector3(skill.position[0], skill.position[1], skill.position[2]);
                
                _SpawnSkillInstance(skill.ID, position, skill);
                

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
                Vector3 position = new Vector3(skill.position[0], skill.position[1], skill.position[2]);

                _SpawnSkillInstance(skill.ID, position, skill);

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
                _SpawnSkillInstance(ID, new Vector3(skill.position[0], skill.position[1], skill.position[2]), skill);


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
    private void _SpawnSkillInstance(int ID, Vector3 position, Skill skill)
    {
        //Debug.Log(offset);
        
        GameObject obj = Instantiate(buttonPrefav, position, Quaternion.identity, SkillTreeParent.transform);
        SkillButton script = obj.GetComponent<SkillButton>();

        script.m_name           = skill.name;
        script.description      = skill.description;
        script.position         = skill.position;
        script.ID               = skill.ID;
        script.adyacentSkillIDs = skill.adyacentSkillIDs;
        script.maxLevel         = skill.maxLevel;
        script.currentLevel     = skill.currentLevel;
        script.cost             = skill.cost;
        script.isUnlocked       = skill.isUnlocked;

    }


    public void save()
    {
        SaveSkillTreeState();
    }

}



