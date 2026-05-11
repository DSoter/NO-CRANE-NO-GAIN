using System;
using UnityEngine;

public class Collectible : MonoBehaviour
{

    public enum e_Rarities
    {
        COMMON,
        UNUSUAL,
        RARE,
        LUCKY

    }

    [Header("STATS")]

    [SerializeField] public int ID;
    [SerializeField] public int value;
    [SerializeField] public int habilityPointsValue = 1;
    [SerializeField] public e_Rarities rarity;

    void Start()
    {
        // Get all colliders, including children
        Collider[] colliders = GetComponentsInChildren<Collider>();

        // Iterate through all pairs and ignore collisions
        for (int i = 0; i < colliders.Length; i++)
        {
            for (int j = i + 1; j < colliders.Length; j++)
            {
                Physics.IgnoreCollision(colliders[i], colliders[j]);
            }
        }
    }

}
