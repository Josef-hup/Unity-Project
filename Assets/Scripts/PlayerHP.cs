using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHP : MonoBehaviour
{
    public int maxLives = 3;
    private int currentLives;

    void Start()
    {
        currentLives = maxLives;
        UpdateUI();
    }

    public void TakeDamage(int damage)
    {
        currentLives -= damage;
        UpdateUI();

        if (currentLives <= 0)
        {
            GameOver();
        }
    }

    void UpdateUI()
    {
        Debug.Log("Vidas del jugador: " + currentLives);
    }

    void GameOver()
    {
        Debug.Log("¡GAME OVER!");
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}