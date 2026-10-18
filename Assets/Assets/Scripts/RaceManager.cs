using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class RaceManager : MonoBehaviour
{
    [Header("Countdown Settings")]
    public float countdownTime = 3f;
    public TMP_Text countdownText;

    [Header("Race State")]
    public bool raceStarted = false;
    public float raceTimer = 0f;

    [Header("Lap Timing")]
    public float bestLapTime = Mathf.Infinity;
    private float currentLapTime = 0f;

    [Header("Hasil Balapan (Read Only)")]
    public List<string> finishOrder = new List<string>();
    public int playerPosition = 0;

    void Start()
    {
        StartCoroutine(StartCountdown());
    }

    IEnumerator StartCountdown()
    {
        float t = countdownTime;
        while (t > 0)
        {
            if (countdownText != null)
                countdownText.text = Mathf.Ceil(t).ToString();
            yield return new WaitForSeconds(1f);
            t -= 1f;
        }

        if (countdownText != null)
            countdownText.text = "GO!";

        raceStarted = true; // Membuka kunci gas mobil

        yield return new WaitForSeconds(1f);
        if (countdownText != null)
            countdownText.gameObject.SetActive(false);
    }

    void Update()
    {
        if (raceStarted)
        {
            raceTimer += Time.deltaTime;
            currentLapTime += Time.deltaTime;
        }
    }

    public void OnLapCompleted()
    {
        if (currentLapTime < bestLapTime)
        {
            bestLapTime = currentLapTime;
            Debug.Log("Best Lap baru: " + FormatTime(bestLapTime));
        }
        currentLapTime = 0f;
    }

    public void StopRace()
    {
        raceStarted = false;
    }

    // Dipanggil saat pemain atau AI menyentuh garis finish di lap terakhir.
    // Mengembalikan posisi finish (1 = juara).
    public int RegisterFinish(string racerName, bool isPlayer)
    {
        finishOrder.Add(racerName);
        int position = finishOrder.Count;

        if (isPlayer) playerPosition = position;

        Debug.Log($"{racerName} finish di posisi {position}");
        return position;
    }

    public string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60);
        int seconds = Mathf.FloorToInt(time % 60);
        int milliseconds = Mathf.FloorToInt((time * 100) % 100);
        return string.Format("{0:00}:{1:00}.{2:00}", minutes, seconds, milliseconds);
    }
}