using UnityEngine;
using System.Collections;
using TMPro;

public class FinishLineSpawner : MonoBehaviour
{
    public GameObject finishLinePrefab;
    public float distanceFromPlayer = 20f;
    public float spawnDuration = 5f;

    private Coroutine spawningCoroutine;
    private GameObject currentFinishLine;
    private LineRenderer lineRenderer;
    private TextMeshPro textMesh;
    private bool isSpawning = false;

    void Start()
    {
        if (finishLinePrefab == null)
        {
            Debug.LogError("FinishLine Prefab не назначен! Перетащите префаб в инспектор.");
        }
    }

    // Начинаем постепенное появление
    public void StartSpawningFinishLine()
    {
        Debug.Log("Начинаем создание финишной линии...");

        if (isSpawning) return;
        isSpawning = true;

        if (spawningCoroutine != null)
            StopCoroutine(spawningCoroutine);

        spawningCoroutine = StartCoroutine(SpawnFinishLineGradually());
    }

    // Завершаем появление (когда таймер полностью кончился)
    public void CompleteSpawning()
    {
        Debug.Log("Завершаем создание линии...");

        if (currentFinishLine == null && finishLinePrefab != null)
        {
            // Если линия еще не создавалась, создаем мгновенно
            CreateFinishLine();
            SetFinishLineAlpha(1f);
        }
        else if (currentFinishLine != null)
        {
            // Если линия уже есть, делаем ее полностью видимой
            SetFinishLineAlpha(1f);
        }

        isSpawning = false;
    }

    IEnumerator SpawnFinishLineGradually()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.LogError("Игрок не найден! Убедитесь, что у игрока есть тег 'Player'");
            yield break;
        }

        if (finishLinePrefab == null)
        {
            Debug.LogError("Префаб финишной линии не назначен!");
            yield break;
        }

        // Создаем линию (но невидимую)
        CreateFinishLine();
        if (currentFinishLine == null) yield break;

        SetFinishLineAlpha(0f);

        // Постепенно увеличиваем прозрачность
        float elapsedTime = 0f;
        while (elapsedTime < spawnDuration && currentFinishLine != null)
        {
            // Обновляем позицию (следим за игроком)
            if (player != null)
            {
                UpdateFinishLinePosition(player.transform);
            }

            // Плавное изменение прозрачности
            float alpha = Mathf.Lerp(0f, 1f, elapsedTime / spawnDuration);
            SetFinishLineAlpha(alpha);

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // В конце делаем полностью видимым
        if (currentFinishLine != null)
        {
            SetFinishLineAlpha(1f);
            Debug.Log("Финишная линия полностью создана!");
        }
    }

    void CreateFinishLine()
    {
        if (currentFinishLine != null)
        {
            Destroy(currentFinishLine);
        }

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null || finishLinePrefab == null) return;

        Vector3 spawnPos = player.transform.position + player.transform.forward * distanceFromPlayer;
        Quaternion spawnRot = Quaternion.LookRotation(player.transform.forward);

        currentFinishLine = Instantiate(finishLinePrefab, spawnPos, spawnRot);

        // Кэшируем компоненты
        lineRenderer = currentFinishLine.GetComponent<LineRenderer>();
        textMesh = currentFinishLine.GetComponentInChildren<TextMeshPro>();

        if (lineRenderer == null)
            Debug.LogWarning("LineRenderer не найден на финишной линии!");
        else
            Debug.Log($"LineRenderer найден: {lineRenderer.gameObject.name}");

        if (textMesh == null)
            Debug.LogWarning("TextMeshPro не найден на финишной линии!");
        else
            Debug.Log($"TextMeshPro найден: {textMesh.gameObject.name}");
    }

    void UpdateFinishLinePosition(Transform player)
    {
        if (currentFinishLine == null) return;

        Vector3 targetPos = player.position + player.forward * distanceFromPlayer;
        currentFinishLine.transform.position = Vector3.Lerp(
            currentFinishLine.transform.position,
            targetPos,
            Time.deltaTime * 2f
        );

        currentFinishLine.transform.rotation = Quaternion.Lerp(
            currentFinishLine.transform.rotation,
            Quaternion.LookRotation(player.forward),
            Time.deltaTime * 2f
        );
    }

    void SetFinishLineAlpha(float alpha)
    {
        if (currentFinishLine == null) return;

        // Line Renderer
        if (lineRenderer != null)
        {
            Gradient gradient = lineRenderer.colorGradient;
            GradientAlphaKey[] alphaKeys = new GradientAlphaKey[]
            {
                new GradientAlphaKey(alpha, 0f),
                new GradientAlphaKey(alpha, 1f)
            };
            gradient.alphaKeys = alphaKeys;
            lineRenderer.colorGradient = gradient;
        }

        // TextMeshPro
        if (textMesh != null)
        {
            textMesh.alpha = alpha;
        }
    }

    // Для отладки: создаем линию по нажатию кнопки
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            Debug.Log("Тест: создаем финишную линию по клавише F");
            StartSpawningFinishLine();
        }
    }
}