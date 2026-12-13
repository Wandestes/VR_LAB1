
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Lab3UIController : MonoBehaviour
{
    [Header("Main Panel")]
    [SerializeField] private GameObject mainPanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject wizardPanel;
    [SerializeField] private GameObject networkDashboard;
    [SerializeField] private GameObject anchorPanel;

    [Header("Settings")]
    [SerializeField] private Toggle soundToggle;
    [SerializeField] private Slider brightnessSlider;
    [SerializeField] private TMP_Text brightnessText;
    [SerializeField] private TMP_InputField userNameInput;
    [SerializeField] private TMP_Text settingsStatusText;

    [Header("Wizard")]
    [SerializeField] private TMP_Text questionText;
    [SerializeField] private TMP_Text progressText;
    [SerializeField] private Button[] answerButtons;
    [SerializeField] private TMP_Text[] answerTexts;
    [SerializeField] private Button nextButton;
    [SerializeField] private TMP_Text resultText;

    private readonly string[] questions =
    {
        "Що потрібно перевірити перед початком роботи?",
        "Як слід поводитися з інструментом?",
        "Що потрібно зробити після завершення інструктажу?"
    };

    private readonly string[,] answerOptions =
    {
        {
            "Стан обладнання та робочої зони",
            "Лише колір стін",
            "Нічого не перевіряти"
        },
        {
            "Кидати після використання",
            "Утримувати та переміщувати обережно",
            "Залишати у проході"
        },
        {
            "Одразу закрити програму",
            "Ігнорувати попередження",
            "Підтвердити результат та зберегти його"
        }
    };

    private readonly int[] correctAnswers = { 0, 1, 2 };

    private int currentQuestion = 0;
    private int selectedAnswer = -1;
    private int score = 0;
    private bool wizardFinished = false;

    [Header("Network Telemetry")]
    [SerializeField]
    private NetworkTelemetryClient networkTelemetryClient;

    [SerializeField]
    private string reportUserId = "student-01";

    private float wizardStartTime;

    private void Start()
    {
        soundToggle.isOn = PlayerPrefs.GetInt("Lab3_Sound", 1) == 1;

        brightnessSlider.value =
            PlayerPrefs.GetFloat("Lab3_Brightness", 70f);

        userNameInput.text =
            PlayerPrefs.GetString("Lab3_UserName", "");

        UpdateBrightnessText(brightnessSlider.value);

        mainPanel.SetActive(false);
        settingsPanel.SetActive(true);
        wizardPanel.SetActive(false);
        networkDashboard.SetActive(false);
        anchorPanel.SetActive(false);

        resultText.gameObject.SetActive(false);
        nextButton.interactable = false;
    }

    private void Update()
    {
        // M - відкриття або закриття панелі в Simulator.
        if (Input.GetKeyDown(KeyCode.M))
        {
            TogglePanel();
        }
    }

    public void TogglePanel()
    {
        mainPanel.SetActive(!mainPanel.activeSelf);
    }

    public void ShowSettingsPanel()
    {
        mainPanel.SetActive(true);

        settingsPanel.SetActive(true);
        wizardPanel.SetActive(false);
        networkDashboard.SetActive(false);
        anchorPanel.SetActive(false);
    }

    public void ShowWeatherPanel()
    {
        mainPanel.SetActive(true);

        settingsPanel.SetActive(false);
        wizardPanel.SetActive(false);
        networkDashboard.SetActive(true);
        anchorPanel.SetActive(false);
    }

    public void ShowAnchorPanel()
    {
        mainPanel.SetActive(true);

        settingsPanel.SetActive(false);
        wizardPanel.SetActive(false);
        networkDashboard.SetActive(false);
        anchorPanel.SetActive(true);
    }

    public void UpdateBrightnessText(float value)
    {
        brightnessText.text = "Рівень яскравості: "
                              + Mathf.RoundToInt(value) + "%";
    }

    public void SaveSettings()
    {
        PlayerPrefs.SetInt(
            "Lab3_Sound",
            soundToggle.isOn ? 1 : 0
        );

        PlayerPrefs.SetFloat(
            "Lab3_Brightness",
            brightnessSlider.value
        );

        PlayerPrefs.SetString(
            "Lab3_UserName",
            userNameInput.text
        );

        PlayerPrefs.Save();

        settingsStatusText.text = "Налаштування успішно збережено!";
    }

    public void ResetSettings()
    {
        soundToggle.isOn = true;
        brightnessSlider.value = 70f;
        userNameInput.text = "";

        UpdateBrightnessText(70f);

        settingsStatusText.text = "Налаштування скинуто.";
    }

    public void StartWizard()
    {
        mainPanel.SetActive(true);

        settingsPanel.SetActive(false);
        wizardPanel.SetActive(true);
        networkDashboard.SetActive(false);

        currentQuestion = 0;
        selectedAnswer = -1;
        score = 0;
        wizardFinished = false;

        wizardStartTime = Time.realtimeSinceStartup;

        ShowQuestion();
    }

    public void SelectAnswer(int answerIndex)
    {
        if (wizardFinished)
            return;

        if (answerIndex < 0 || answerIndex >= 3)
            return;

        selectedAnswer = answerIndex;
        nextButton.interactable = true;

        progressText.text =
            "Крок " + (currentQuestion + 1)
            + " з " + questions.Length
            + ". Відповідь вибрана.";
    }

    public void NextQuestion()
    {
        if (wizardFinished)
        {
            StartWizard();
            return;
        }

        if (selectedAnswer == -1)
        {
            resultText.text = "Спочатку виберіть відповідь.";
            resultText.gameObject.SetActive(true);
            return;
        }

        if (selectedAnswer == correctAnswers[currentQuestion])
        {
            score++;
        }

        currentQuestion++;
        selectedAnswer = -1;

        if (currentQuestion < questions.Length)
        {
            ShowQuestion();
        }
        else
        {
            FinishWizard();
        }
    }

    private void ShowQuestion()
    {
        questionText.text = questions[currentQuestion];

        progressText.text =
            "Крок " + (currentQuestion + 1)
            + " з " + questions.Length;

        resultText.gameObject.SetActive(false);

        for (int i = 0; i < 3; i++)
        {
            answerTexts[i].text = answerOptions[currentQuestion, i];
            answerButtons[i].interactable = true;
        }

        nextButton.interactable = false;

        TMP_Text buttonLabel =
            nextButton.GetComponentInChildren<TMP_Text>();

        if (buttonLabel != null)
        {
            buttonLabel.text =
                currentQuestion == questions.Length - 1
                ? "ЗАВЕРШИТИ"
                : "ДАЛІ";
        }
    }

    private void FinishWizard()
    {
        wizardFinished = true;

        questionText.text = "Інструктаж завершено!";
        progressText.text = "Підсумковий результат";

        resultText.text =
            "Правильних відповідей: "
            + score + " з " + questions.Length;

        resultText.gameObject.SetActive(true);

        for (int i = 0; i < answerButtons.Length; i++)
        {
            answerButtons[i].interactable = false;
        }

        nextButton.interactable = true;

        TMP_Text buttonLabel =
            nextButton.GetComponentInChildren<TMP_Text>();

        if (buttonLabel != null)
        {
            buttonLabel.text = "ПРОЙТИ ЩЕ РАЗ";
        }

        PlayerPrefs.SetInt("Lab3_LastScore", score);
        PlayerPrefs.SetInt("Lab3_TotalQuestions", questions.Length);
        PlayerPrefs.Save();
        float duration =
            Time.realtimeSinceStartup - wizardStartTime;

        int errors = questions.Length - score;

        if (networkTelemetryClient != null)
        {
            networkTelemetryClient.SendWizardReport(
                reportUserId,
                duration,
                score,
                questions.Length,
                errors
            );
        }
        else
        {
            Debug.LogWarning(
                "NetworkTelemetryClient is not assigned!"
            );
        }
    }
}