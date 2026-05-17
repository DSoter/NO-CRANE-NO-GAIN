using System.Collections.Generic;
using System.Collections;

using System.Data.SqlTypes;
using UnityEngine.Events;

using UnityEngine;
using System;

public class EconomyManager : Singleton<EconomyManager>
{
    

    //CURRENCY COUNTERS
    [SerializeField] private int coins = 0;
    [SerializeField] private int habilityPoints = 0;

    [Header("REFERENCES")]

    [Header("Bucket List")]
    [SerializeField] GameObject BucketList;
    [SerializeField] GameObject BucketItem;

    [Header("Pitonise Events")]
    [SerializeField] GameObject EventPrefavSmall;
    [SerializeField] GameObject EventPrefavBig;
    [SerializeField] GameObject ItemListPrefav;
    [SerializeField] GameObject PitoniseEventsParent;
    [SerializeField] GameObject PitoniseSprite;

    [SerializeField] int MaxPitoniseEvents;
    [SerializeField] float EventSpawnRate;
    [SerializeField] int HabilityPointsReward;
    [SerializeField] float maxOffset;
    [SerializeField] private AudioSource dingSound;

 
    [Space(10)]
    [Header("COLLECTIBLES")]
    
    [SerializeField] public  GameObject[] collectibles;
    [SerializeField] public GameObject[] collectiblesMachine2;
    
    [Space(5)]
    [Header("Spawner Settings")]
    
    [SerializeField] private Vector3      spawnPoint;           // Punto donde spawnean los coleccionables
    [SerializeField] private GameObject   spawnParent;          // Los coleccionables, al spawnear serán hijos de este objeto
    [SerializeField] private int          maxItemCount;         // cantidad máxima de objetos que pueden spawnear
    [SerializeField] private int          itemCountThreshold;   // si "objetos en la máquina" < "itemCountThreshold" se hace una llamada a spawnItems() para rellenar la máquina 
    [SerializeField] private float        spawnFrequenzy;       // tiempo entre spawn de un objeto y 
    [SerializeField] private AudioSource popSpawnSound;

    [Space(30)]
    [Header("EVENTS")]
    [Space(5)]
    [SerializeField] UnityEvent<bool,int, int> onCollectibleEarned;



    private int itemCount;
    private int event_Count;
    private bool isLoopStarted;
    private int current_machine;

    private IEnumerator pitonise_Coroutine;


    private Dictionary<int, bool>         collection = new Dictionary<int, bool>();            // pareja {ID, unloked} que relaciona el ID de un objeto con saber si está desbloqueado o no
    private Dictionary<int, GameObject[]> itemReference = new Dictionary<int, GameObject[]>(); // pareja {ID, BucketListItem} relaciona el ID de un objeto con su representación en el BucketList
    private List<PrizeEvent>              Event_List = new List<PrizeEvent>();                 // Eventos de la pitonisa


    public int bonusHpPerNewItem = 0;

    public void Start()
    {

        // Recorre la lista de objetos coleccionables y los añade al diccionario
        foreach(GameObject collect in collectibles)
        {
            Collectible script = collect.GetComponent<Collectible>(); 
            collection[script.ID] = false;
        }

        foreach(GameObject collect in collectiblesMachine2)
        {
            Collectible script = collect.GetComponent<Collectible>();
            if (!collection.ContainsKey(script.ID)) { collection[script.ID] = false; }
        }
        
        spawnParent.transform.localPosition = spawnPoint;
        itemCount = 0;
        event_Count = 0; 
        isLoopStarted = false;
        current_machine = 0;

        pitonise_Coroutine = _spawnPitoniseEvents();
    }

    public void Update()
    {
        if(isLoopStarted)
            Animate_Pitonise_Events();
    }

    /***
    *
    *   SpawnItems() llama a la corrutina _spawnItems(), que se encarga
    *   de hacer aparecer tantos items como la variable maxItemCount especifique.
    *
    *   La variable spawnFrequenzy especifica cuanto tiempo pasa entre el spawn de un
    *   objeto y otro.
    *
    */
    public void SpawnItems(int currentMachine)
    {
        current_machine = currentMachine;

        Debug.Log($"EconomyManager ha recibido la orden de generar premios para la Máquina: {current_machine}");

        if (isLoopStarted){ 
            StartCoroutine(_spawnItems());
        }
    }

    private void playPopSound()
    {
        popSpawnSound.pitch = UnityEngine.Random.Range(0.5f, 1.5f);
        popSpawnSound.PlayOneShot(popSpawnSound.clip);
    }

    
    IEnumerator _spawnItems()
    {
        GameObject[] activeCollectibles = (current_machine == 1) ? collectiblesMachine2 : collectibles;

        if(activeCollectibles == null || activeCollectibles.Length == 0)
        {
            Debug.LogError($"¡OJO! El array de coleccionables para la máquina {current_machine} está VACÍO en el Inspector.");
        }

            while (itemCount <= maxItemCount && isLoopStarted)
            {
                itemCount++;
                Instantiate(activeCollectibles[UnityEngine.Random.Range(0, activeCollectibles.Length)], spawnPoint + new Vector3(UnityEngine.Random.Range(-0.2f, 0.2f), UnityEngine.Random.Range(-0.2f, 0.2f), 0.0f), Quaternion.identity, spawnParent.transform);
                playPopSound();
                yield return new WaitForSeconds(spawnFrequenzy);
            }    
    }



    IEnumerator _spawnPitoniseEvents()
    {
        while(true)
        {
            yield return new WaitForSeconds(EventSpawnRate);

            if(event_Count < MaxPitoniseEvents && isLoopStarted)
            {
                Spawn_Pitonise_Event();
                event_Count++;
            }
        }
    }

    private void Spawn_Pitonise_Event()
    {
        GameObject[] activeCollectibles = (current_machine == 1) ? collectiblesMachine2 : collectibles;

        int item_count = UnityEngine.Random.Range(2,4);

        GameObject obj;
        if(item_count == 2)
        {
            obj = Instantiate(EventPrefavSmall, PitoniseEventsParent.transform);
        }
        else 
        {
            obj = Instantiate(EventPrefavBig, PitoniseEventsParent.transform);


        }
        PrizeEvent script = obj.GetComponent<PrizeEvent>();

        script.item_count = item_count;
        Event_List.Add(script);

        // TODO -> randomize item count

        List<int> already_Spawned = new List<int>();
        // Creacion de los objetos
        for (int i = 0; i < script.item_count; i++)
        {
            int  random_item = 0;
            bool random_item_found = false;
            while (!random_item_found)
            {
                random_item_found = true;
                random_item = UnityEngine.Random.Range(0,activeCollectibles.Length);

                foreach(int id in already_Spawned)
                {
                    if(random_item == id)
                    {
                        random_item_found = false;
                    }
                }
            }
            already_Spawned.Add(random_item);


            Collectible item_info = activeCollectibles[random_item].GetComponent<Collectible>();
            SpriteRenderer item_renderer = activeCollectibles[random_item].GetComponent<SpriteRenderer>();

            GameObject item = Instantiate(ItemListPrefav, script.s_Item_List.transform); 

            ItemList item_script = item.GetComponent<ItemList>();
            item_script.ID = item_info.ID;
            item.GetComponent<SpriteRenderer>().sprite = activeCollectibles[random_item].GetComponent<SpriteRenderer>().sprite;

            script.items[item_info.ID] = item;

        }

        dingSound.PlayOneShot(dingSound.clip);
    }


    void Animate_Pitonise_Events()
    {
        PitoniseSprite.transform.position += new Vector3(Mathf.Cos(Time.time) * maxOffset * Time.deltaTime * 0.05f, Mathf.Sin(Time.time) * maxOffset * Time.deltaTime * 0.05f, 0.0f);

        float index = 0.0f;
        foreach(PrizeEvent _event in Event_List)
        {   
            // TODO --> Añadir offset según su  posición 
            _event.gameObject.transform.position += new Vector3((Mathf.Sin(Time.time + index/MaxPitoniseEvents)) * maxOffset * Time.deltaTime, 0.0f, 0.0f); 
            index++;
        }

    }


    void Destroy_Pitonise_Events()
    {
        foreach (PrizeEvent pitonise_event in Event_List)
        {
            Destroy(pitonise_event.gameObject);
        }

        Event_List.Clear();
        event_Count = 0;
    }

    /***
    *
    *   DestroyItems() destruye todos los coleccionables que 
    *   han spawneado en la máquina 
    *
    */
    public void DestroyItems()
    {
        foreach(Transform obj in spawnParent.transform)
        {
            Destroy(obj.gameObject);
        }

        itemCount = 0;
    }

    /***
    *
    *   LoadBucketList() se ejecuta al ser llamado por un evento
    *   desde el SceneManager, al principio del bucle o al cambiar de
    *   máquina.
    *   Se encarga de leer los coleccionables que hay dentro de 
    *   la lista collectibles, y mostrarlos en la lista que se
    *   encuentra al lado de la máquina.
    *
    *   el valor que se le pasa es la máquina seleccionada,
    *   y dependiendo de la máquina, se mostrarán unos coleccionables
    *   u otros.
    *
    */ 
    public void LoadBucketList(int currentMachine)
    {
        GameObject[] activeCollectibles = (currentMachine == 0) ? collectibles : collectiblesMachine2;

        foreach(GameObject obj in activeCollectibles)
        {
            GameObject instance = Instantiate(BucketItem,BucketList.transform);
            GameObject[] aux =  new GameObject[2];
            aux[0] = instance.transform.GetChild(1).gameObject;
            aux[1] = instance.transform.GetChild(3).gameObject;

            if(collection[obj.GetComponent<Collectible>().ID] == true)
            {
                aux[0].SetActive(true);
                aux[1].SetActive(true);
            }

            // almacena las referencias al item en el diccionario 
            itemReference[obj.GetComponent<Collectible>().ID] = aux;

            // Actualiza el sprite del objeto por el del coleccionable
            Transform child = instance.transform.GetChild(3+1);
            child.gameObject.GetComponent<SpriteRenderer>().sprite = obj.GetComponent<SpriteRenderer>().sprite;
            child.localScale -= new Vector3(0.30f, 0.30f,0.0f);
            child.localPosition += new Vector3(0.05f, 0.05f, 0.0f);

                
        }
    }  

    /***
    *
    *   DestroyBucketList() se ejecuta al ser llamado por un evento
    *   desde el SceneManager, al final del bucle o al cambiar de
    *   máquina.
    *   Se encarga de destruir la lista de coleccionables que se encuentra
    *   en pantalla en el momento de la llamada.
    *
    */ 
    public void DestroyBucketList()
    {
        foreach(Transform obj in BucketList.transform)
        {
            Destroy(obj.gameObject);
        }
    }

    /***
    *
    *   UnlockBucketListItem() muestra visualmente que se ha desbloqueado un
    *   item de la bucket list, haciendo visible el botón verde del prefab
    *
    */

    private void UnlockBucketListItem(int itemID)
    {
        if (itemReference[itemID][0] != null && itemReference[itemID][1] != null)
        {
            itemReference[itemID][0].SetActive(true);
            itemReference[itemID][1].SetActive(true);
        }
 
    }  

    /***
    *   
    *   collectableEarned() es llamado mediante un evento por la cesta de 
    *   la máquina, al entrar en contacto con un coleccionable 
    *   (es decir, que ha caido en la cesta y cuenta como premio).
    *   Se encarga de comprobar el id del coleccionable para comprobar si
    *   ya había sido desbloqueado.
    *   
    *   Si no lo había desbloqueado, se actualiza la bucketList y se envía
    *   la información de los puntos al SceneManager mediante un evento. 
    *
    */
    public void collectableEarned(GameObject obj)
    {
        // para acceder a sus atributos
        Collectible script = obj.GetComponent<Collectible>();


        // Busca en la lista de eventos si el objeto obtenido está en uno de estos eventos
        foreach(PrizeEvent pitonise_event in Event_List)
        {
            bool item_found = false;
            if(pitonise_event.items.ContainsKey(script.ID))
            {
                GameObject item = pitonise_event.items[script.ID];
                pitonise_event.items.Remove(script.ID); 
                pitonise_event.item_count--;
                Destroy(item);
                item_found = true;
            }

            if (pitonise_event.item_count <= 0)
            {
                Event_List.Remove(pitonise_event);
                Destroy(pitonise_event.gameObject);
                onCollectibleEarned?.Invoke(false, 0, HabilityPointsReward);
                event_Count--;

            }

            if(item_found == true)
                break;
            
        }

        // Comprueba si el objeto ha sido desbloqueado
        bool found = collection[script.ID];

        int hpToGive = script.habilityPointsValue;
        if (!found)
        {
            collection[script.ID] = true;
            UnlockBucketListItem(script.ID);

            hpToGive += bonusHpPerNewItem;
        }
        onCollectibleEarned?.Invoke(found, script.value , hpToGive);
        
        itemCount--;
        if(itemCount <= itemCountThreshold) {SpawnItems(current_machine);}
        Destroy(obj);

    }

    /***
    *
    *  startLoop() es un método invocado desde el SceneManager al comienzo del
    *  loop.
    *
    */ 

    public void startLoop()
    {
        DestroyItems();
        Destroy_Pitonise_Events();
        isLoopStarted = true;
        StartCoroutine(pitonise_Coroutine);

    }

    /***
    *
    *  endLoop() es un método invocado desde el SceneManager al final del
    *  loop.
    * 
    *  Se emplea basicamente que  no spawneen objetos fuera del loop
    *
    */ 
    public void endLoop()
    {
        isLoopStarted = false;
        StopCoroutine(pitonise_Coroutine);
    }

    public int getCoins() { return coins; }
    public int setCoins(int amount) { coins = amount; return coins; }
    public int getHabilityPoints() { return habilityPoints; }






























    // VARIABLES EN DESUSO 

    public bool checkCollectable(int id)
    {
        return collection[id];
    }

    //COINS FUNCTIONS
    public void resetCoins() 
    {
        coins = 0;
    }

    public void addCoins(int amount) 
    { 
        coins += amount;
        Debug.Log("Coins: " + coins);
    }

    public void removeCoins(int amount)
    {
        coins -= amount;
    }

    public bool hasCoins(int amount) 
    {
        return coins >= amount;
    }


    //HABILITY POINTS FUNCTIONS
    public void addPoints(int amount) 
    {
        habilityPoints += amount;
        Debug.Log("Points: " + habilityPoints);
    }

    public void removePoints(int amount) 
    {
        habilityPoints -= amount;
    }

    public bool hasPoints(int amount)
    {
        return habilityPoints >= amount;
    }

    public string FormatUnits(float number)
    {
        int milion = 1000000;
        int thousand = 1000;

        if (number >= milion)
        {
            int countOfMilions = (int)(number / milion);
            int decimalsOfMilions = (int)(number % milion / 10000);

            return countOfMilions + "." +decimalsOfMilions + "M";
        }
        if (number >= thousand)
        {
            int countOfThousands = (int)(number / thousand);
            int decimalsOfThousands = (int)(number % thousand / 10);

            return countOfThousands + "." + decimalsOfThousands + "K";
        }

        return ((int)number).ToString();
    }

}
