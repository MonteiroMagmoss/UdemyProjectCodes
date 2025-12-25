using UnityEngine;

public class GameStart : MonoBehaviour
{
    private void Awake()
    {
        gameObject.SetActive(true);
        Time.timeScale = 0f;
    }
    public void IniciandoGame() 
    {
        Time.timeScale = 1f;
        gameObject.SetActive(false);
    }
}
