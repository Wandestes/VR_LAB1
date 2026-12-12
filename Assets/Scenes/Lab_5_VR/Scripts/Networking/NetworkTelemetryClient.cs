using System;
using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class NetworkTelemetryClient : MonoBehaviour
{
    [Header("API Addresses")]
    [SerializeField]
    private string weatherUrl =
        "https://api.open-meteo.com/v1/forecast?latitude=50.4501&longitude=30.5234&current=temperature_2m,relative_humidity_2m,apparent_temperature,wind_speed_10m,weather_code&timezone=Europe%2FKyiv";

    [SerializeField]
    private string postUrl =
        "https://jsonplaceholder.typicode.com/posts";

    [Header("Dashboard UI")]
    [SerializeField] private TMP_Text weatherDataText;
    [SerializeField] private TMP_Text networkStatusText;
    [SerializeField] private TMP_Text reportStatusText;
    [SerializeField] private Image networkStatusIndicator;

    private void Start()
    {
        GetWeather();
    }

    public void GetWeather()
    {
        StartCoroutine(GetWeatherCoroutine());
    }

    private IEnumerator GetWeatherCoroutine()
    {
        SetNetworkStatus(
            "Завантаження погодних даних...",
            Color.yellow
        );

        if (weatherDataText != null)
            weatherDataText.text =
                "Отримання даних із сервера...";

        using (UnityWebRequest request =
            UnityWebRequest.Get(weatherUrl))
        {
            request.timeout = 20;

            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                SetNetworkStatus(
                    "Помилка GET: " + request.error,
                    Color.red
                );

                if (weatherDataText != null)
                    weatherDataText.text =
                        "Не вдалося отримати погодні дані.";

                Debug.LogError(
                    "GET request error: " + request.error
                );

                yield break;
            }

            string json = request.downloadHandler.text;

            Debug.Log("GET response: " + json);

            WeatherResponse response =
                JsonUtility.FromJson<WeatherResponse>(json);

            if (response == null || response.current == null)
            {
                SetNetworkStatus(
                    "Помилка обробки JSON",
                    Color.red
                );

                yield break;
            }

            DisplayWeather(response.current);

            SetNetworkStatus(
                "GET-запит успішно виконано",
                Color.green
            );
        }
    }

    private void DisplayWeather(CurrentWeather weather)
    {
        if (weatherDataText == null)
            return;

        weatherDataText.text =
            "ПОТОЧНА ПОГОДА\n\n" +
            "Час: " + weather.time + "\n" +
            "Температура: " +
            weather.temperature_2m.ToString("F1") + " °C\n" +
            "Відчувається як: " +
            weather.apparent_temperature.ToString("F1") + " °C\n" +
            "Вологість: " +
            weather.relative_humidity_2m.ToString("F0") + " %\n" +
            "Швидкість вітру: " +
            weather.wind_speed_10m.ToString("F1") + " км/год\n" +
            "Погодний код: " + weather.weather_code;
    }

    public void SendWizardReport(
        string userId,
        float duration,
        int correctAnswers,
        int totalQuestions,
        int errors)
    {
        StartCoroutine(
            SendWizardReportCoroutine(
                userId,
                duration,
                correctAnswers,
                totalQuestions,
                errors
            )
        );
    }

    private IEnumerator SendWizardReportCoroutine(
        string userId,
        float duration,
        int correctAnswers,
        int totalQuestions,
        int errors)
    {
        SetNetworkStatus(
            "Надсилання звіту...",
            Color.yellow
        );

        if (reportStatusText != null)
            reportStatusText.text =
                "Відправлення звіту на сервер...";

        WizardReport report = new WizardReport();

        report.userId = 1;
        report.reportId = Guid.NewGuid().ToString();

        report.title = "VR Wizard completion report";

        report.body =
            "User: " + userId +
            "; Correct answers: " + correctAnswers +
            "; Errors: " + errors;

        report.durationSeconds = duration;
        report.correctAnswers = correctAnswers;
        report.totalQuestions = totalQuestions;
        report.errors = errors;

        report.completedAtUtc =
            DateTime.UtcNow.ToString("o");

        string json = JsonUtility.ToJson(report);

        Debug.Log("POST JSON: " + json);

        byte[] bodyRaw = Encoding.UTF8.GetBytes(json);

        using (UnityWebRequest request =
            new UnityWebRequest(postUrl, "POST"))
        {
            request.uploadHandler =
                new UploadHandlerRaw(bodyRaw);

            request.downloadHandler =
                new DownloadHandlerBuffer();

            request.SetRequestHeader(
                "Content-Type",
                "application/json; charset=UTF-8"
            );

            request.timeout = 20;

            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                SetNetworkStatus(
                    "Помилка POST: " + request.error,
                    Color.red
                );

                if (reportStatusText != null)
                    reportStatusText.text =
                        "Помилка надсилання звіту: " +
                        request.error;

                Debug.LogError(
                    "POST request error: " + request.error
                );

                yield break;
            }

            string responseJson =
                request.downloadHandler.text;

            Debug.Log("POST response: " + responseJson);

            PostResponse response =
                JsonUtility.FromJson<PostResponse>(
                    responseJson
                );

            if (response != null)
            {
                if (reportStatusText != null)
                {
                    reportStatusText.text =
                        "Звіт успішно надіслано!\n" +
                        "ID сервера: " + response.id +
                        "\nID звіту: " + report.reportId;
                }

                SetNetworkStatus(
                    "POST-запит успішно виконано",
                    Color.green
                );
            }
            else
            {
                SetNetworkStatus(
                    "Помилка обробки відповіді POST",
                    Color.red
                );
            }
        }
    }

    private void SetNetworkStatus(
        string message,
        Color color)
    {
        if (networkStatusText != null)
            networkStatusText.text =
                "Стан мережі: " + message;

        if (networkStatusIndicator != null)
            networkStatusIndicator.color = color;
    }

    [Serializable]
    public class WeatherResponse
    {
        public CurrentWeather current;
    }

    [Serializable]
    public class CurrentWeather
    {
        public string time;
        public float temperature_2m;
        public float apparent_temperature;
        public float relative_humidity_2m;
        public float wind_speed_10m;
        public int weather_code;
    }

    [Serializable]
    public class WizardReport
    {
        public int userId;
        public string reportId;
        public string title;
        public string body;

        public float durationSeconds;

        public int correctAnswers;
        public int totalQuestions;
        public int errors;

        public string completedAtUtc;
    }

    [Serializable]
    public class PostResponse
    {
        public int id;
        public int userId;
        public string title;
        public string body;
        public string reportId;
    }
}