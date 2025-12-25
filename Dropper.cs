using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Dropper : MonoBehaviour
{
    [SerializeField] int timer = 3;
    float timeInGame = 0.1f;

    Rigidbody droppingRB;
    MeshRenderer droppingMR;

    private void Awake()
    {
        timeInGame = 0.1f;
    }
    void Start()
    {
        droppingRB = GetComponent<Rigidbody>();
        droppingMR = GetComponent<MeshRenderer>();

        droppingRB.useGravity = false;
        droppingMR.enabled = false;
    }
    void Update()
    {
        CairObjeto();
    }
    void CairObjeto() 
    {
        timeInGame += Time.deltaTime;
        //Debug.Log("Tempo em jogo: " + timeInGame + "s");
        if (timeInGame >= timer)
        {
            droppingRB.useGravity = true;
            droppingMR.enabled = true;
        }
        else if (timeInGame < timer)
        {
            return;
        }
    }
}
