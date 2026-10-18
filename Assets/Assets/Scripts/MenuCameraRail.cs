using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class MenuCameraRail : MonoBehaviour
{
    [System.Serializable]
    public class Room
    {
        public string name;
        [Range(0f, 1f)] public float doorPos;
        public Transform doorLook;           // rotasinya dipakai sebagai arah kamera
        public CinemachineCamera insideCam;
    }

    public CinemachineSplineDolly dolly;
    public CinemachineCamera loopCam;
    public Room[] rooms;
    public GameObject[] roomPanels;          // panel UI tiap ruangan (urutan sama dengan rooms)
    public float moveDuration = 1.5f;
    public float fadeDuration = 0.35f;       // lama fade UI
    public int startIndex = 0;

    int current = -1;
    bool isMoving;
    CanvasGroup[] groups;

    void Start()
    {
        // siapkan Canvas Group tiap panel
        groups = new CanvasGroup[roomPanels.Length];
        for (int i = 0; i < roomPanels.Length; i++)
        {
            roomPanels[i].SetActive(true);
            var g = roomPanels[i].GetComponent<CanvasGroup>();
            if (g == null) g = roomPanels[i].AddComponent<CanvasGroup>();
            groups[i] = g;
            SetGroup(g, i == startIndex ? 1f : 0f);
        }

        dolly.CameraPosition = rooms[startIndex].doorPos;
        loopCam.transform.rotation = rooms[startIndex].doorLook.rotation;
        current = startIndex;
        SetActiveCam(rooms[startIndex].insideCam);

        // langsung pindah tanpa blend di awal game
        var brain = FindFirstObjectByType<CinemachineBrain>();
        if (brain != null) brain.ResetState();
    }

    public void GoTo(int index)
    {
        if (isMoving || index == current) return;
        StartCoroutine(Travel(index));
    }

    IEnumerator Travel(int target)
    {
        isMoving = true;

        // 0. UI ruangan asal memudar hilang
        yield return Fade(groups[current], 0f);

        loopCam.transform.rotation = rooms[current].doorLook.rotation;

        // 1. Keluar ruangan -> kamera loop
        SetActiveCam(loopCam);
        yield return new WaitForSeconds(moveDuration);

        // 2. Jalan di rel (arah terpendek)
        float from = dolly.CameraPosition;
        float to = rooms[target].doorPos;
        float delta = Mathf.Repeat(to - from + 0.5f, 1f) - 0.5f;

        Quaternion rotFrom = loopCam.transform.rotation;
        Quaternion rotTo = rooms[target].doorLook.rotation;

        float dur = moveDuration * Mathf.Max(0.5f, Mathf.Abs(delta) * 4f);
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / dur;
            float e = Mathf.SmoothStep(0f, 1f, t);
            dolly.CameraPosition = Mathf.Repeat(from + delta * e, 1f);
            loopCam.transform.rotation = Quaternion.Slerp(rotFrom, rotTo, e);
            yield return null;
        }

        // 3. Masuk ruangan tujuan
        SetActiveCam(rooms[target].insideCam);
        yield return new WaitForSeconds(moveDuration);

        current = target;

        // 4. UI ruangan tujuan muncul pelan
        yield return Fade(groups[target], 1f);

        isMoving = false;
    }

    IEnumerator Fade(CanvasGroup g, float targetAlpha)
    {
        g.interactable = false;
        g.blocksRaycasts = false;

        float start = g.alpha;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / fadeDuration;
            g.alpha = Mathf.Lerp(start, targetAlpha, t);
            yield return null;
        }
        SetGroup(g, targetAlpha);
    }

    // set langsung, tombol hanya bisa diklik kalau terlihat penuh
    void SetGroup(CanvasGroup g, float alpha)
    {
        g.alpha = alpha;
        bool visible = alpha > 0.99f;
        g.interactable = visible;
        g.blocksRaycasts = visible;
    }

    void SetActiveCam(CinemachineCamera active)
    {
        loopCam.Priority = 0;
        foreach (var r in rooms) r.insideCam.Priority = 0;
        active.Priority = 10;
    }
}