using UnityEngine;
using System.Collections.Generic;


public class PrizeEvent : MonoBehaviour
{

    [SerializeField] public GameObject s_Event_Parent;
    [SerializeField] public GameObject s_Item_List;

    public int item_count;
    public Dictionary<int, GameObject> items = new Dictionary<int, GameObject>();

}