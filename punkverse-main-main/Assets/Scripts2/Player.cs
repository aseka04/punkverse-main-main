using UnityEngine;

public class Player: MonoBehaviour
{
    [SerializeField] private int StartHealth;
    [SerializeField] private PlayerUI ui;
    [SerializeField] private GameObject gameOverPanel;
    private int _health;
   
   private void Start()
    {
        _health = StartHealth;
        ui.SetHealth(_health);
    }
    public void GetDamage(int damage)
    {
      _health -= damage;

      ui.SetHealth(_health);

      if (_health <= 0)
      {
        Debug.Log("Game over");

            gameOverPanel.SetActive(true);   
            Time.timeScale = 0f;
        }
    }
}
