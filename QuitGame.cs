using UnityEngine;
using UnityEngine.InputSystem;

public class QuitGame : MonoBehaviour
{
    void Update()
    {
        FechandoJogo();
    }
    void FechandoJogo()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Debug.Log("Saindo do jogo...");
            Application.Quit();
        }
    }
    public void FecharJogo()
    {
        Debug.Log("Saindo do jogo...");
        Application.Quit();
    }
}
