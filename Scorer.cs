using UnityEngine;

public class Scorer : MonoBehaviour
{
    [SerializeField] int hitScore = 3;
    [SerializeField] GameObject losePainel;
    private void Awake()
    {
        losePainel.SetActive(false);
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag != "Hit") 
        {
            hitScore--;
            Debug.Log("Eu bati algumas vezes, quantas vidas ainda tenho? " + hitScore + " Vida(s)");
            if (hitScore <= 0) 
            {
                losePainel.SetActive(true);
                Time.timeScale = 0f;
            }
        }
    }
}
