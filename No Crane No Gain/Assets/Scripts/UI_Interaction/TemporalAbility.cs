using UnityEngine;

public class TemporalAbility : MonoBehaviour
{

    [SerializeField] GameObject abilityButton;  
    [SerializeField] GameObject levelGrid;
    [SerializeField] GameObject gridUnit;
    [SerializeField] int startingLevel;
    [SerializeField] int maxLevel;
    private Grid g_levelGrid;
    private GameObject[] levelTiles;
    private int currentLevel;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        levelTiles = new GameObject[maxLevel];

        abilityButton = transform.GetChild(0).gameObject;
        levelGrid     = transform.GetChild(1).gameObject;
        currentLevel  = startingLevel;

        g_levelGrid = levelGrid.GetComponent<Grid>();  

        int x_offset = 0;
        Vector3Int  cellPosition;
        for (int i = 0; i < maxLevel; i++)
        {  
            if ((i % 5 == 0) && i != 0) {x_offset += 1;}
            cellPosition = new Vector3Int(x_offset, i%5, 0);

            levelTiles[i] = Instantiate(gridUnit, levelGrid.transform);
            levelTiles[i].transform.localPosition = g_levelGrid.GetCellCenterLocal(cellPosition);
            
            // Change color if the level is unlocked 
            if(i <= currentLevel && i != 0)
            {
                SpriteRenderer renderer = levelTiles[i-1].GetComponent<SpriteRenderer>();
                renderer.color = new Color(1.0f, 0.5f, 0.0f, 1.0f);
            }

        }


    }

    // Update is called once per frame
    void Update()
    {

    }
}
