using System.Collections.Generic;
using System.Data.SqlTypes;
using Unity.VisualScripting;
using UnityEngine;

public class EconomyManager : Singleton<EconomyManager>
{
    //CURRENCY COUNTERS
    private int coins = 0;
    private int habilityPoints = 0;

    [SerializeField] private int totalCollectibles = 1;
    private Dictionary<int, bool> collection = new Dictionary<int, bool>();

    public void Start()
    {
        for (int i = 0; i < totalCollectibles; i++)
        {
            collection[i] = false;
        }
    }

    public bool checkCollectable(int id)
    {
        return collection[id];
    }

    public void collectableEarned(int id)
    {
        collection[id] = true;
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

}
