using UnityEngine;
using UnityEngine.SceneManagement;

public class RecarregandoCena : MonoBehaviour
{
    public void RecarregarCena()
    {
        int cenaAtual = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(cenaAtual);
    }
}
