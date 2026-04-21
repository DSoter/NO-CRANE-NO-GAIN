using UnityEngine;
using UnityEngine.Events;
using System.Collections;



public class TransitionState : MonoBehaviour
{
    
    [SerializeField] GameObject icon;
    [SerializeField] Sprite[] sprites;
    [SerializeField] float animationTime;

    [SerializeField] UnityEvent<int> EndLoadEvent;

    private SpriteRenderer _renderer;

    float tiltAngle = 0.0f;

    void OnAwake()
    {
        _renderer = gameObject.GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        tiltAngle += 60.0f * Time.deltaTime;
        if(tiltAngle >= 360.0f)
            tiltAngle = 0.0f;
        // Dampen towards the target rotation
        icon.transform.rotation = Quaternion.Euler(0,0,tiltAngle);
    }

    public void EndTransition()
    {
        StartCoroutine(_endTransition());
    }

    public void StartTransition(int newScene)
    {
        StartCoroutine(_startTransition(newScene));
    }


    IEnumerator _startTransition(int newScene)
    {
        // Do Animation

        for(int i = 0; i < sprites.Length; i++)
        {
            // TODO -> hacer una animación que abarque toda la pantalla,
            // y hacerla independiente de la resolución
            gameObject.GetComponent<SpriteMask>().sprite = sprites[i];
            yield return new WaitForSeconds(animationTime/sprites.Length);

        } 

        
        // Load noseke
        // TODO -> manejar la carga de recursos dependiendo de cual es la 
        // nueva escena a la que hay que viajar

        yield return new WaitForSeconds(2);

        // Invoke method EndTransition on SceneManager
        EndLoadEvent?.Invoke(newScene);
    }

    IEnumerator _endTransition()
    {
        // Do Animation

        for(int i = sprites.Length-1; i >= 0; i--)
        {
            gameObject.GetComponent<SpriteMask>().sprite = sprites[i];
            yield return new WaitForSeconds(animationTime/sprites.Length);

        }

        // Load noseke
    }

}
