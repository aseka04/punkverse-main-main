using UnityEngine;

public class PlayerUI : MonoBehaviour
{
       [SerializeField] private GameObject [] hearts;
       public GameObject gameOverPanel; 


       public void SetHealth(int health)
    {
        if(health > hearts.Length) return;

        for (int i = 0; i < hearts.Length; i++)
        {
            hearts[i].SetActive(health >i);
        }
    }
}
