using UnityEngine;
using System;
using TMPro;

public class Timer : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI timerText;
    [SerializeField] TextMeshProUGUI winText; // Текст победы
    [SerializeField] GameObject winPanel; // Панель победы (опционально)

    public float timeLeft = 60f;
    public Action OnTimerEnded;

    private bool _ended = false;

    void Start()
    {
        UpdateUI();

        // Скрываем текст победы при старте
        if (winText != null)
            winText.gameObject.SetActive(false);

        // Скрываем панель победы если есть
        if (winPanel != null)
            winPanel.SetActive(false);

        OnTimerEnded += () =>
        {
            Debug.Log("Таймер окончен! Победа!");
            ShowWinMessage();
        };
    }

    void Update()
    {
        if (_ended) return;

        if (timeLeft > 0f)
        {
            timeLeft -= Time.deltaTime;
            if (timeLeft <= 0f)
            {
                timeLeft = 0f;
                _ended = true;
                OnTimerEnded?.Invoke();
            }
            UpdateUI();
        }
    }

    void UpdateUI()
    {
        int minutes = Mathf.FloorToInt(timeLeft / 60f);
        int seconds = Mathf.FloorToInt(timeLeft % 60f);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    void ShowWinMessage()
    {
        // Вариант 1: Просто текст
        if (winText != null)
        {
            winText.text = "ТЫ ВЫИГРАЛ!";
            winText.gameObject.SetActive(true);

            // Добавляем анимацию (опционально)
            StartCoroutine(AnimateWinText());
        }

        // Вариант 2: Панель победы
        if (winPanel != null)
        {
            winPanel.SetActive(true);
        }

        // Останавливаем игру или делаем паузу
        Time.timeScale = 0f; // Останавливаем время игры
        // Или: Time.timeScale = 0.5f; // Замедленная съемка
    }

    System.Collections.IEnumerator AnimateWinText()
    {
        // Простая анимация текста
        float timer = 0f;
        while (true)
        {
            // Пульсация размера
            float scale = 1f + Mathf.Sin(timer * 2f) * 0.1f;
            winText.transform.localScale = Vector3.one * scale;

            // Или мигание цвета
            Color color = Color.HSVToRGB(Mathf.PingPong(timer * 0.5f, 1f), 1f, 1f);
            winText.color = color;

            timer += Time.deltaTime;
            yield return null;
        }
    }

    public void ReduceTime(float seconds)
    {
        if (_ended) return;
        timeLeft -= seconds;
        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            _ended = true;
            OnTimerEnded?.Invoke();
        }
        UpdateUI();
    }
}