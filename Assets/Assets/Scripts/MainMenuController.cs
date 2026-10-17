using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuController : MonoBehaviour
{
    [Header("Best Time Display")]
    public TMP_Text bestTimeText;

    void Start()
    {
        // Ambil data rekor yang tersimpan di PlayerPrefs
        float saved = PlayerPrefs.GetFloat("BestTime_Track01", Mathf.Infinity);
        
        if (bestTimeText != null)
        {
            bestTimeText.text = (saved == Mathf.Infinity) 
                ? "Belum ada rekor" 
                : "Rekor Terbaik: " + FormatDisplayTime(saved);
        }
    }

    public void PlayGame()
    {
        // Pindah ke scene gameplay
        SceneManager.LoadScene("Track01");
    }

    public void ExitGame()
    {
        Debug.Log("Keluar dari game...");
        Application.Quit();

        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

    string FormatDisplayTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60);
        int seconds = Mathf.FloorToInt(time % 60);
        return string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}