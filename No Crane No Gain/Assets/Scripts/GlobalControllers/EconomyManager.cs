using System.Collections.Generic;
using System.Collections;

using System.Data.SqlTypes;
using UnityEngine.Events;

using UnityEngine;

public class EconomyManager : Singleton<EconomyManager>
{
    

    //CURRENCY COUNTERS
    private int coins = 0;
    private int habilityPoints = 0;

    [Header("LINKS")]

    [SerializeField] UnityEvent<bool,int, int> onCollectibleEarned;

    [Space(10)]
    [Header("COLLECTIBLES")]

    [SerializeField] public  GameObject[] collectibles;
    [SerializeField] private Vector3      spawnPoint;
    [SerializeField] private GameObject   spawnParent;
    [SerializeField] private int          maxItemCount;
    [SerializeField] private int          itemCountThreshold;
    [SerializeField] private float        spawnFrequenzy;


    private int itemCount;
    private Dictionary<int, bool> collection = new Dictionary<int, bool>();

    public void Start()
    {
        // Recorre la lista de objetos coleccionables y los añade al diccionario
        foreach(GameObject collect in collectibles)
        {
            Collectible script = collect.GetComponent<Collectible>(); 
            collection[script.ID] = false;
        }
        spawnParent.transform.localPosition = spawnPoint;
        itemCount = 0;
    }

    public void spawnItems()
    {
        StartCoroutine(_spawnItems());
    }


    IEnumerator _spawnItems()
    {
        while (itemCount <= maxItemCount)
        {
            itemCount++;
            Instantiate(collectibles[Random.Range(0, collectibles.Length)], spawnPoint + new Vector3(Random.Range(-0.2f, 0.2f), Random.Range(-0.2f, 0.2f), 0.0f), Quaternion.identity,spawnParent.transform);

            yield return new WaitForSeconds(spawnFrequenzy);
        }    
    }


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


    
    // Metodo llamado por la cesta cuando un objeto colisiona
    // con ella

    public void collectableEarned(GameObject obj)
    {
        
        Debug.Log("Collectible earned");
        // para acceder a sus atributos
        Collectible script = obj.GetComponent<Collectible>();
        bool found = collection[script.ID];

        // Comprueba si el objeto ha sido desbloqueado
        if (!found)
        {
            collection[script.ID] = true;
        }
        onCollectibleEarned?.Invoke(found, script.value ,script.habilityPointsValue);
        
        itemCount--;
        if(itemCount <= itemCountThreshold) {spawnItems();}
        Destroy(obj);

    }


}
