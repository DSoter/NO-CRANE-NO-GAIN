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

        int current = 0;
        float x_offset = 0;
        for (int i = 0; i < maxLevel; i++)
        {  
            if ((i + 1) % 6 == 0) {x_offset += 0.15f;}

            Vector3Int  cellPosition = g_levelGrid.LocalToCell(transform.localPosition + new Vector3(x_offset, ((i+1) % 6) * 0.139f, 0));
            levelTiles[1] = Instantiate(gridUnit, levelGrid.transform);
            levelTiles[1].transform.localPosition = g_levelGrid.GetCellCenterLocal(cellPosition);

        }


    }

    // Update is called once per frame
    void Update()
    {

        //Debug.Log(g_levelGrid.LocalToCell(transform.localPosition));
        //Vector3Int  cellPosition = g_levelGrid.LocalToCell(transform.localPosition);
        //Debug.Log(g_levelGrid.GetCellCenterLocal(cellPosition));    
    }
}
