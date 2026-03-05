using UnityEngine;

public class ShopButton : MonoBehaviour
{

    [SerializeField] GameObject shop;
    [SerializeField] Vector3 closedShopPos = new Vector3(-14.13129f, -4.65823f, 0); 
    [SerializeField] Vector3 hoverShopPos  = new Vector3(-14.13129f, -4.65823f, 0); 
    [SerializeField] Vector3 openShopPos   = new Vector3(-8.651293f, -4.65823f, 0);

    Vector3 targetPosition;

    float colliderOriginalPos = -8.83f;
    float colliderOpenPos = -2f;

    bool shopOpen = false;

    Vector3 aproximatePos(Vector3 currentPos, Vector3 destPos)
    {
        Vector3 newPos = new Vector3(0,0,0);

        newPos.x = (destPos.x - currentPos.x) * 0.2f; 
        newPos.y = (destPos.y - currentPos.y) * 0.2f;

        return newPos; 
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        targetPosition = closedShopPos;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 typeshi = new Vector3();
        typeshi = aproximatePos(shop.transform.position, targetPosition);
        shop.transform.position += typeshi;
    }

    void OnMouseOver()
    {
        if(!shopOpen)
        {
            if(Input.GetButtonDown("Fire1"))
            {
                shopOpen = true;
                targetPosition = openShopPos;
                transform.localPosition = new Vector3(colliderOpenPos,-4.770651f,0f);
            }
            else
            {
                targetPosition = hoverShopPos;
            }
        }
        else
        {
            shopOpen = false;
            targetPosition = closedShopPos;
            transform.localPosition = new Vector3(colliderOriginalPos,-4.770651f,0f);

        }
    }   

    void OnMouseExit()
    {
        
        if(!shopOpen)
        {
            targetPosition = closedShopPos;
        }


    }
}
