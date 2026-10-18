using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
using VehicleTest;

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
    public TMP_Text finishTitleText;       // "YOU WIN!" / "PODIUM!" / "KALAH"
    public TMP_Text finishSubtitleText;    // kalimat penyemangat
    public TMP_Text finalPositionText;     // "Posisi 2/3"
    public TMP_Text finalTimeText;
    public TMP_Text finalBestLapText;
    public TMP_Text resultListText;        // daftar urutan finish (boleh multi-baris)

    [Header("Warna Judul")]
    public Color winColor = new Color(1f, 0.84f, 0f);        // emas
    public Color podiumColor = new Color(0.75f, 0.85f, 1f);  // perak kebiruan
    public Color loseColor = new Color(1f, 0.4f, 0.3f);      // merah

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

        AICarController[] aiCars = FindObjectsByType<AICarController>(FindObjectsSortMode.None);
        int totalRacers = 1 + aiCars.Length;
        int pos = (lapManager != null && lapManager.finishPosition > 0) ? lapManager.finishPosition : 1;

        // --- Judul + kalimat sesuai hasil ---
        string title;
        string subtitle;
        Color color;

        if (pos == 1)
        {
            title = "YOU WIN!";
            subtitle = "Kamu juara 1. Mantap!";
            color = winColor;
        }
        else if (pos <= 3 && pos < totalRacers)
        {
            title = "PODIUM!";
            subtitle = "Posisi " + pos + ". Sedikit lagi untuk juara 1!";
            color = podiumColor;
        }
        else
        {
            title = (pos == totalRacers) ? "KALAH" : "FINISH";
            subtitle = "Kamu finis di posisi " + pos + ". Coba lagi, pasti bisa lebih cepat!";
            color = loseColor;
        }

        if (finishTitleText != null)
        {
            finishTitleText.text = title;
            finishTitleText.color = color;
        }
        if (finishSubtitleText != null) finishSubtitleText.text = subtitle;
        if (finalPositionText != null) finalPositionText.text = "Posisi " + pos + "/" + totalRacers;

        // --- Waktu dan best lap ---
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

        // --- Daftar urutan finish ---
        if (resultListText != null && raceManager != null)
        {
            string list = "";
            for (int i = 0; i < raceManager.finishOrder.Count; i++)
            {
                string name = raceManager.finishOrder[i];
                string line = (i + 1) + ". " + name;

                // sorot baris pemain
                if (name == "Kamu")
                    line = "<color=#FFD700>" + line + "</color>";

                list += line + "\n";
            }

            // AI yang belum sempat finish
            foreach (var ai in aiCars)
            {
                if (ai != null && !ai.finished)
                    list += "-  " + ai.racerName + " (belum finish)\n";
            }

            resultListText.text = list;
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