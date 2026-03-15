using UnityEngine;
using System.Collections;

public class ActiveAbility : MonoBehaviour
{

    /***
    *
    *   Id que identificará el tipo de mejora
    *   en la función SetUpShop() del script SceneManager
    *   se actualizara el botón en función al 
    *   id del botón
    *
    */
    public enum e_AbilityID
    {
        MAGNET,

    }

    [Header("CONFIG")]
    public e_AbilityID AbilityID;
    public int price;

    [SerializeField] GameObject abilityButton;
    [SerializeField] GameObject blinkerOff;
    [SerializeField] GameObject blinkerOn;
    [SerializeField] int HabilityTime; // In seconds

    // Variable que permite mostrar o esconder la habilidad que a la
    // que corresponde en el arbol de habilidades.
    // El GameManager podrá modificar esta bariable cuando se desbloquee
    // la habilidad. 

    private GenericButton buttonScript; 
    private bool isActive = false;
    
 


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        gameObject.tag = "Active_Ability";

        // Obtener referencia a los objetos
        abilityButton = transform.GetChild(0).gameObject;
        blinkerOff    = transform.GetChild(1).gameObject;
        blinkerOn     = transform.GetChild(2).gameObject;

        buttonScript = abilityButton.GetComponent<GenericButton>();
        blinkerOn.SetActive(false);
        blinkerOff.SetActive(true);
        isActive = false;

    }

    // Update is called once per frame
    void Update()
    {
        if (buttonScript.state == GenericButton.e_ButtonStates.released && isActive != true)
        {
            StartCoroutine(ActivateAbility());
        }
    }


    /***
    *
    *   ActivateAbility() (por ahora) activa el blinker al lado del botón 
    *   y actualiza su estado a Active.
    *   
    *   Luego el hilo se duerme por "HabilityTime" segundos (ej. 5s) y 
    *   cuando despierta vuelve a actualizar su estado a false.
    *
    *   Mientras "isActive" sea == true, pulsar el botón no tendrá ningún 
    *   resultado.
    *
    *   Eventualmente, el botón actualizará una variable global (ej. Imán)
    */
    IEnumerator ActivateAbility()
    {
        isActive = true;
        blinkerOn.SetActive(true);
        blinkerOff.SetActive(false);

        yield return new WaitForSeconds(HabilityTime);

        isActive = false;
        blinkerOn.SetActive(false);
        blinkerOff.SetActive(true);
    }
}
