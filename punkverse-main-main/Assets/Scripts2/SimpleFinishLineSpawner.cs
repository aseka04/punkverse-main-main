using UnityEngine;
using System.Collections;
using TMPro;

public class SimpleFinishLineSpawner : MonoBehaviour
{
    public GameObject finishLinePrefab;
    public float distanceFromPlayer = 20f;
    public float spawnDuration = 5f;

    private GameObject currentFinishLine;

    public void StartSpawningFinishLine()
    {
        StartCoroutine(SpawnGradually());
    }

    IEnumerator SpawnGradually()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null || finishLinePrefab == null) yield break;

        // Создаем линию сразу
        Vector3 spawnPos = player.transform.position + player.transform.forward * distanceFromPlayer;
        currentFinishLine = Instantiate(finishLinePrefab, spawnPos, Quaternion.identity);

        // Находим компоненты
        LineRenderer lineRend = currentFinishLine.GetComponent<LineRenderer>();
        TextMeshPro textMesh = currentFinishLine.GetComponentInChildren<TextMeshPro>();

        // Начальные значения (прозрачные)
        if (lineRend != null)
        {
            Gradient gradient = lineRend.colorGradient;
            GradientAlphaKey[] alphaKeys = new GradientAlphaKey[]
            {
                new GradientAlphaKey(0f, 0f),
                new GradientAlphaKey(0f, 1f)
            };
            gradient.alphaKeys = alphaKeys;
            lineRend.colorGradient = gradient;
        }

        if (textMesh != null)
        {
            textMesh.alpha = 0f;
        }

        // Постепенно делаем видимым
        float timer = 0f;
        while (timer < spawnDuration)
        {
            float progress = timer / spawnDuration;

            if (lineRend != null)
            {
                Gradient gradient = lineRend.colorGradient;
                GradientAlphaKey[] alphaKeys = new GradientAlphaKey[]
                {
                    new GradientAlphaKey(progress, 0f),
                    new GradientAlphaKey(progress, 1f)
                };
                gradient.alphaKeys = alphaKeys;
                lineRend.colorGradient = gradient;
            }

            if (textMesh != null)
            {
                textMesh.alpha = progress;
            }

            timer += Time.deltaTime;
            yield return null;
        }

        // Финальные значения (полностью видимые)
        if (lineRend != null)
        {
            Gradient finalGradient = lineRend.colorGradient;
            GradientAlphaKey[] finalAlphaKeys = new GradientAlphaKey[]
            {
                new GradientAlphaKey(1f, 0f),
                new GradientAlphaKey(1f, 1f)
            };
            finalGradient.alphaKeys = finalAlphaKeys;
            lineRend.colorGradient = finalGradient;
        }

        if (textMesh != null)
        {
            textMesh.alpha = 1f;
        }
    }
}