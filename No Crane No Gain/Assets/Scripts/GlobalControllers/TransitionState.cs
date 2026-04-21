using UnityEngine;
using UnityEngine.Events;
using System.Collections;



public class TransitionState : MonoBehaviour
{
    

    [SerializeField] string MaskPath;
    [SerializeField] string AnimPath;
    [SerializeField] GameObject icon;

    [SerializeField] GameObject ciclesPrefav;
    [SerializeField] int numberOfCircles;
    [SerializeField] float distance;
    [SerializeField] float offset;

    [SerializeField] float animationTime;
    [SerializeField] bool isfakeTimeEnabled;
    [SerializeField] float fakeTime;


    [SerializeField] UnityEvent<int> EndLoadEvent;

    private SpriteRenderer _renderer;
    private SpriteMask     _mask;
    private Sprite[] maskSprites;
    private Sprite[] animSprites;
    float tiltAngle = 0.0f;

    private GameObject obj;
    

    void Start()
    {

        maskSprites = Resources.LoadAll<Sprite>(MaskPath);
        animSprites = Resources.LoadAll<Sprite>(AnimPath);

        _renderer = gameObject.GetComponent<SpriteRenderer>();
        _mask     = gameObject.GetComponent<SpriteMask>();

        
        obj = Instantiate(new GameObject("Master obj"), icon.transform.position, Quaternion.identity, transform);

        float angle = 0.0f;
        float angleOffset = 360.0f/numberOfCircles;
        Vector3 childPos = new Vector3(0.0f,0.0f,0.0f);
        for(int i = 0; i <= numberOfCircles; ++i)
        {
            childPos.x = icon.transform.position.x + (Mathf.Cos(angle * Mathf.Deg2Rad) * distance);
            childPos.y = icon.transform.position.y + (Mathf.Sin(angle * Mathf.Deg2Rad) * distance);
            Instantiate(ciclesPrefav, childPos, Quaternion.identity, obj.transform);

            angle += angleOffset;
        }

    }

    void Update()
    {
        tiltAngle += 60.0f * Time.deltaTime;
        if(tiltAngle >= 360.0f)
            tiltAngle = 0.0f;
        // Dampen towards the target rotation
        icon.transform.rotation = Quaternion.Euler(0,0,tiltAngle);
        obj.transform.rotation = Quaternion.Euler(0,0,-tiltAngle);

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

        for(int i = 0; i < maskSprites.Length; i++)
        {
            // TODO -> hacer una animación que abarque toda la pantalla,
            // y hacerla independiente de la resolución
            _mask.sprite = maskSprites[i];
            _renderer.sprite = animSprites[i];
            yield return new WaitForSeconds(animationTime/maskSprites.Length);

        } 

        
        // Load noseke
        // TODO -> manejar la carga de recursos dependiendo de cual es la 
        // nueva escena a la que hay que viajar
        if(isfakeTimeEnabled)
            yield return new WaitForSeconds(fakeTime);

        // Invoke method EndTransition on SceneManager
        EndLoadEvent?.Invoke(newScene);
    }

    IEnumerator _endTransition()
    {
        // Do Animation

        for(int i = maskSprites.Length-1; i >= 0; i--)
        {
            _mask.sprite = maskSprites[i];
            _renderer.sprite = animSprites[i];
            yield return new WaitForSeconds(animationTime/maskSprites.Length);

        }

        // Load noseke
    }

}
