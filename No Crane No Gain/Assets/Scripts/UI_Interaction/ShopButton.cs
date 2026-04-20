using UnityEngine;
using System.Collections.Generic;
using System.Collections;


public class ShopButton : MonoBehaviour
{

    [SerializeField] GameObject shop;
    [SerializeField] Vector3 closedShopPos; 
    [SerializeField] Vector3 hoverShopPos; 
    [SerializeField] Vector3 openShopPos;
    [SerializeField] float offset;

    [SerializeField] float secondsOfSuspension;

    [SerializeField] float openSpeed;

    Vector3 targetPosition;

    private List<Collider2D> triggerList;
    private Collider2D shopTrigger;
    private Vector3 currentPos;
    private float colliderOriginalPos = -8.83f;
    private float colliderOpenPos = -2f;
    private bool shopOpen;
    private bool triggerDisabled; // esta variable está para que el script no esté constantemente invocando la función enableTriggers()/disableTriggers() 
    public bool travelling;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        shopTrigger = GetComponent<Collider2D>();
        triggerList    = new List<Collider2D>();
        currentPos     = new Vector3();
        targetPosition = closedShopPos;

        triggerDisabled = true;
        shopOpen   = false;
        travelling = false;
        
        getShopChilds();
        disableTriggers();
    }

    // Update is called once per frame
    void Update()
    {
       
        currentPos = aproximatePos(shop.transform.position, targetPosition);
        shop.transform.position += currentPos * Time.deltaTime;

        //if(shopOpen && triggerDisabled){enableTriggers();}
        //else if(!shopOpen && !triggerDisabled) {disableTriggers();}

        //checkShopTrigger();

    }

    void OnMouseOver()
    {
        if(!shopOpen)
        {
            if(Input.GetButtonDown("Fire1"))
            {
                StartCoroutine(DisableTriggerOnMove());
                shopOpen = true;
                targetPosition = openShopPos;
                transform.localPosition = new Vector3(colliderOpenPos,-4.770651f,0f) ;

            }
            else
            {
                targetPosition = hoverShopPos;
            }
        }
        else
        {
            //StartCoroutine(DisableTriggerOnMove());
            shopOpen = false;
            targetPosition = closedShopPos;
            transform.localPosition = new Vector3(colliderOriginalPos,-4.770651f,0f);
            disableTriggers();

        }
    }   

    void OnMouseExit()
    {
        if(!shopOpen) { targetPosition = closedShopPos; }
    }


    IEnumerator DisableTriggerOnMove()
    {
        disableTriggers();
        GetComponent<Collider2D>().enabled = false;

        yield return new WaitForSeconds(secondsOfSuspension);

        enableTriggers();
        GetComponent<Collider2D>().enabled = true; 
    }

    /***
    *
    *   aproximatePos(Vector3, Vector3) recibe como argumentos la posición 
    *   actual de la tienda y la posición destino que se busca alcanzar.
    *
    *   Con estos dos vectores se calcula la distancia a recorrer entre ellos,
    *   y se aplica una variable de aproximación.
    *   El resultado es una función que devuelve la distancia a recorrer de
    *   forma logaritmica (cuanto más cerca esté del destino, menos espacio recorrerá)
    *
    *   Adicionalmente, esta función comprobará que la tienda ha dejado de moverse
    *   comparando la distancia a recorrer con una variable "offset" que representa
    *   el humbral de espacio en el que se considera que la tienda no está en movimiento.
    *   (Esto se hace así porque la tienda está pensada para moverse ligeramente y esto podría
    *   dar lugar a bugs).
    */


    Vector3 aproximatePos(Vector3 currentPos, Vector3 destPos)
    {
        Vector3 newPos = new Vector3(0,0,0);

        newPos.x = (destPos.x - currentPos.x) * openSpeed; 
        newPos.y = (destPos.y - currentPos.y) * openSpeed;
        //Debug.Log(newPos.x);
        
        /*
        if(newPos.x <= offset) {travelling = false;}
        else{ travelling = true;}  
        */

        return newPos; 
    }


    /***
    *
    *   getShopChilds() recorre todos los hijos del Gameobject "shop" en busca 
    *   de componentes Collider2D (de los botones), y los almacena en una lista.
    *   Esto se hace porque posteriormente será necesario recorrer dicha lista
    *   para desactivar los colliders (si la tienda está cerrada), y volver
    *   a activarlos (cuando la tienda se abra)
    *
    */

    void getShopChilds()
    {
        int i = 0;
        foreach (Transform child in shop.transform)
        {
            if(!child) {break;}
            Collider2D tempCollider;
            
            tempCollider = child.gameObject.GetComponent<Collider2D>();
            if( tempCollider != null)
            {
                triggerList.Add(tempCollider);
                i++;
            }
            
            
            i += transverseChild(child);

        }
        //Debug.Log("number of colliders: " + i);
    }   

    /***
    *
    *   transverseChild() es una función unicamente llamada por getShopChilds()
    *   que recorre los hijos del componente transform que se pasa como argumento
    *
    */
    int transverseChild(Transform objTransform)
    {
        int count = 0;
        Collider2D tempCollider;

        foreach (Transform child in objTransform)
        {
            // ignora el gameobject LevelGrid (solo contiene un montón de sprites 
            // y lo que buscamos es almacenar los Colliders2D y nada más)
            if(!child || child.gameObject.name == "LevelGrid") {break;}

            tempCollider = child.gameObject.GetComponent<Collider2D>();
            if( tempCollider != null)
            {
                triggerList.Add(tempCollider);
                count++;
            }
            
            count += transverseChild(child);
        }
        return count;
    }


    /***
    *
    *   disableTriggers() recorre la lista de colliders de los botones y los
    *   desactiva cuando la tienda está cerrada.
    *   Esto se hace principalmente para evitar bugs visuales debido a la
    *   superposición entre dos colliders.
    *
    */
    void disableTriggers()
    {
        foreach (Collider2D collider in triggerList)
        {
            collider.enabled = false;
        }
        triggerDisabled = true;
    }

    /***
    *
    *   enableTriggers() recorre la lista de colliders de los botones y los
    *   activa cuando la tienda está abierta.
    *
    */
    void enableTriggers()
    {
        foreach (Collider2D collider in triggerList)
        {
            collider.enabled = true;
        }
        triggerDisabled = false;
    }


    /***
    *   
    *   checkShopTrigger() activa o desactiva el trigger cuya función es abrir y 
    *   cerrar la tienda, dada la variable "travelling"
    *
    *   La variable travelling es un booleano que se pone a TRUE cuando la 
    *   tienda está en movimiento, y a false cuando se ha parado.
    *
    *   Está función existe para arreglar un bug visual que ocurría cuando el 
    *   jugador intentaba abrir la tienda, pero al no desactivar el trigger,
    *   la variable "shopOpen" cambiaba de estado tan rapido que la tienda 
    *   se cerraba de nuevo.
    *
    */

    void checkShopTrigger()
    {
        if(travelling)
        {
            shopTrigger.enabled = false;
        }
        else{
            shopTrigger.enabled = true;
        }
    }
}
