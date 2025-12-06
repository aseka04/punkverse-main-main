// Скрипт для префаба финишной линии
using UnityEngine;
using TMPro;

public class FinishLine : MonoBehaviour
{
    [SerializeField] private LineRenderer lineRenderer;
    [SerializeField] private TextMeshPro finishText;
    [SerializeField] private BoxCollider finishCollider;

    void Start()
    {
        SetupFinishLine();
    }

    void SetupFinishLine()
    {
        // Настройка Line Renderer
        if (lineRenderer != null)
        {
            lineRenderer.startWidth = 0.5f;
            lineRenderer.endWidth = 0.5f;
            lineRenderer.startColor = Color.red;
            lineRenderer.endColor = Color.red;

            // Создаем линию
            Vector3[] positions = new Vector3[]
            {
                new Vector3(-10, 0, 0),
                new Vector3(10, 0, 0)
            };
            lineRenderer.positionCount = 2;
            lineRenderer.SetPositions(positions);
        }

        // Настройка текста
        if (finishText != null)
        {
            finishText.text = "FINISH";
            finishText.fontSize = 10;
            finishText.color = Color.red;
            finishText.alignment = TextAlignmentOptions.Center;
        }

        // Настройка коллайдера (триггер)
        if (finishCollider != null)
        {
            finishCollider.isTrigger = true;
            finishCollider.size = new Vector3(20, 2, 1);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Игрок пересек финишную линию!");
            // Здесь можно вызвать событие завершения уровня
        }
    }
}