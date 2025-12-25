using UnityEngine;

public class BolasTrigger : MonoBehaviour
{
    [SerializeField] GameObject bolasPerseguidoras1;
    [SerializeField] GameObject bolasPerseguidoras2;
    [SerializeField] GameObject bolasPerseguidoras3;
    [SerializeField] GameObject bolasPerseguidoras4;
    [SerializeField] GameObject bolasPerseguidoras5;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            bolasPerseguidoras1.SetActive(true);
            bolasPerseguidoras2.SetActive(true);
            bolasPerseguidoras3.SetActive(true);
            bolasPerseguidoras4.SetActive(true);
            bolasPerseguidoras5.SetActive(true);
        }
    }
}
