using System.Collections.Generic;
using System.Data.SqlTypes;
using UnityEngine.Events;

using UnityEngine;

public class EconomyManager : Singleton<EconomyManager>
{
    

    //CURRENCY COUNTERS
    private int coins = 0;
    private int habilityPoints = 0;

    [Header("LINKS")]

    [SerializeField] UnityEvent<bool,int> onCollectibleEarned;


    [SerializeField] private int totalCollectibles = 1;
    [SerializeField] private Dictionary<int, bool> collection = new Dictionary<int, bool>();

    public void Start()
    {
        for (int i = 1; i <= totalCollectibles; i++)
        {
            collection[i] = false;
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

    public void collectableEarned(GameObject obj)
    {
        Debug.Log("Collectible earned");
        // para acceder a sus atributos
        Collectible script = obj.GetComponent<Collectible>();

        // Comprueba si el objeto ha sido desbloqueado
        if (collection[script.ID] == false)
        {
            onCollectibleEarned?.Invoke(false, script.habilityPointsValue);
            collection[script.ID] = true;
        }
        else
        {
            onCollectibleEarned?.Invoke(true, script.value);

        }
        
        //Destroy(obj);

        
    }


}
