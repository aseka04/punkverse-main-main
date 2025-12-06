using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 3;
    public int currentHealth;

    public PlayerUI playerUI;        // сюда перетаскиваешь PlayerUI
    public GameObject gameOverPanel; // сюда перетаскиваешь GameOver Canvas

    void Start()
    {
        currentHealth = maxHealth;
        playerUI.SetHealth(currentHealth);
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        if (currentHealth < 0)
            currentHealth = 0;

        playerUI.SetHealth(currentHealth);

        if (currentHealth == 0)
        {
            Die();
        }
    }

    void Die()
    {
        Time.timeScale = 0f;
        gameOverPanel.SetActive(true);  // ѕоказываем GameOver

        // ѕоказ курсора уже делает твой GameOver.cs
    }
}
