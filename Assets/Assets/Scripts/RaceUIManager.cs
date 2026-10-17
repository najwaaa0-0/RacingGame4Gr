using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class RaceUIManager : MonoBehaviour
{
    [Header("References")]
    public LapManager lapManager;
    public RaceManager raceManager;

    [Header("Panels")]
    public GameObject pausePanel;
    public GameObject finishPanel;

    [Header("Finish Texts")]
    public TMP_Text finalTimeText;
    public TMP_Text finalBestLapText;

    [Header("Pengaturan")]
    public string mainMenuSceneName = "";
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

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) Resume();
            else Pause();
        }
    }

    public void Pause()
    {
        isPaused = true;
        if (pausePanel != null) pausePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Resume()
    {
        isPaused = false;
        if (pausePanel != null) pausePanel.SetActive(false);
        Time.timeScale = 1f;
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
    }

    public void RestartRace()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f;
        if (!string.IsNullOrEmpty(mainMenuSceneName))
            SceneManager.LoadScene(mainMenuSceneName);
        else
            QuitGame();
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}