using UnityEngine;

public class Collectible : MonoBehaviour
{
    public struct Item_Info
    {
        public int ID; 
        public int value;
        public int habilityPointsValue;
    };

        [Header("STATS")]

        [SerializeField] public int ID;
        [SerializeField] public int value; 
        [SerializeField] public int habilityPointsValue;

        private Item_Info entInfo;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Awake()
        {
            entInfo.ID = ID;
            entInfo.value = value;
            entInfo.habilityPointsValue = habilityPointsValue;
        }
}
