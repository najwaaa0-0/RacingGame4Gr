using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class RaceUIManager : MonoBehaviour
{
    [Header("References")]
    public LapManager lapManager;
    public RaceManager raceManager;

    [Header("Panels")]
    public GameObject pausePanel;
    public GameObject finishPanel;

    [Header("Gamepad: tombol yang terpilih pertama")]
    public Selectable pauseFirstButton;    // tombol Resume
    public Selectable finishFirstButton;   // tombol Restart

    [Header("Finish Texts")]
    public TMP_Text finalTimeText;
    public TMP_Text finalBestLapText;

    [Header("Pengaturan")]
    public string mainMenuSceneName = "DemoScene";
    public float finishDelay = 2f;

    private bool isPaused = false;
    private bool isFinished = false;
    private float finalTime;

    void Start()
    {
        Time.timeScale = 1f;
        if (pausePanel != null) pausePanel.SetActive(false);
        if (finishPanel != null) finishPanel.SetActive(false);

        if (lapManager != null)
            lapManager.OnRaceFinished += HandleRaceFinished;
    }

    void OnDestroy()
    {
        if (lapManager != null)
            lapManager.OnRaceFinished -= HandleRaceFinished;
    }

    void Update()
    {
        if (isFinished) return;

        // Masih hitungan 3-2-1: pause belum boleh dibuka
        if (!isPaused && raceManager != null && !raceManager.raceStarted) return;

        bool pressed =
            (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) ||
            (Gamepad.current != null && Gamepad.current.startButton.wasPressedThisFrame);

        if (pressed)
        {
            if (isPaused) Resume();
            else Pause();
        }
    }

    public void Pause()
    {
        isPaused = true;
        if (pausePanel != null) pausePanel.SetActive(true);

        // sembunyikan teks hitungan yang mungkin masih tersisa
        if (raceManager != null && raceManager.countdownText != null)
            raceManager.countdownText.gameObject.SetActive(false);

        Time.timeScale = 0f;
        SelectButton(pauseFirstButton);
    }

    public void Resume()
    {
        isPaused = false;
        if (pausePanel != null) pausePanel.SetActive(false);
        Time.timeScale = 1f;
        if (EventSystem.current != null)
            EventSystem.current.SetSelectedGameObject(null);
    }

    void HandleRaceFinished()
    {
        isFinished = true;
        if (raceManager != null) finalTime = raceManager.raceTimer;
        Invoke(nameof(ShowFinishPanel), finishDelay);
    }

    void ShowFinishPanel()
    {
        if (finishPanel != null) finishPanel.SetActive(true);

        if (raceManager != null)
        {
            if (finalTimeText != null)
                finalTimeText.text = "Waktu: " + raceManager.FormatTime(finalTime);

            if (finalBestLapText != null)
            {
                finalBestLapText.text = raceManager.bestLapTime == Mathf.Infinity
                    ? "Best Lap: --:--.--"
                    : "Best Lap: " + raceManager.FormatTime(raceManager.bestLapTime);
            }
        }

        Time.timeScale = 0f;
        SelectButton(finishFirstButton);
    }

    // Hanya menyorot tombol kalau gamepad terhubung (mouse/keyboard tidak perlu)
    void SelectButton(Selectable button)
    {
        if (button == null || EventSystem.current == null) return;
        if (Gamepad.current == null) return;
        EventSystem.current.SetSelectedGameObject(button.gameObject);
    }

    public void RestartRace()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainMenuSceneName);
    }
}