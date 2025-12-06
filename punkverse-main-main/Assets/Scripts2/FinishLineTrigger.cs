using UnityEngine;

public class FinishLineTrigger : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Игрок пересёк финиш!");
        }
    }
}
